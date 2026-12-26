using CodeBrix.GraphicsCore.Skia;
using CodeBrix.Platform.Simple;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using SimpleCbxVideoPlayer.SkiaVideo.Playback;
using SimpleCbxVideoPlayer.ViewModels;
using Windows.Foundation;
using Windows.Storage;
using Windows.Storage.Pickers;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;

namespace SimpleCbxVideoPlayer.Views;

public sealed partial class MainPage : Page
{
    //Null until the first paint, which is what finds out
    private bool? isDrawnOnGpu;

    public MainPage()
    {
        DataContextChanged += (_, _) =>
        {
            //Give the view model's SimpleDialog helpers a XamlRoot to attach dialogs to
            (DataContext as IXamlRootGetter)?.SetXamlRootGetter(() => XamlRoot);

            if (DataContext is ICanvasBridge canvasBridge)
            {
                //Asked for from whichever thread a command or the smoke run is on: marked dirty at once on the
                //  user-interface thread, and after a hop to it from any other
                canvasBridge.InvalidateVideoCanvas = () =>
                {
                    if (DispatcherQueue?.HasThreadAccess == true) { InvalidateVideoCanvas(); }
                    else { DispatcherQueue?.TryEnqueue(InvalidateVideoCanvas); }
                };
            }

            if (DataContext is IFileSaveBridge fileSave)
            {
                //The bake's destination: this head has a picker, and a head without one wires nothing
                fileSave.PickSaveCubePathAsync = PickSaveCubePathAsync;
            }
        };

        //The canvas hears nothing about its graphics device once it is unloaded, so the player lets go here:
        //  this returns when its own thread is done with the device
        Unloaded += (_, _) => ViewModel?.Shutdown();

        this.InitializeComponent(); //Leave this line last
    }

    private MainViewModel ViewModel => DataContext as MainViewModel;

    private void InvalidateVideoCanvas() => VideoSurface?.Invalidate();

    private void OnVideoSurfaceSizeChanged(object sender, SizeChangedEventArgs args) => InvalidateVideoCanvas();

    private void OnVideoSurfacePaint(SKCanvas canvas, Size area, SKGraphiteContext context)
    {
        //The context is there for the length of this call, and it is a different one, or none, after the
        //  graphics device was lost - so the presenter is told on every paint, before anything is drawn.
        ViewModel?.SetGraphicsContext(context);
        SettleVideoSurface(context != null);

        //No Clear: this is the window's own canvas, and the black behind the picture is VideoHost's background.
        ViewModel?.DrawVideo(canvas, new SKRect(0f, 0f, (float)area.Width, (float)area.Height));
    }

    //The player may be composing on a thread of its own; this returns when that thread is done with the device.
    private void OnVideoSurfaceContextGoingAway(SKGraphiteContext context) => ViewModel?.ReleaseGraphicsContext(context);

    private void SettleVideoSurface(bool isOnGpu)
    {
        if (isDrawnOnGpu == isOnGpu) { return; }

        isDrawnOnGpu = isOnGpu;

        //The window is being painted right now, so what is bound to the view model may only change afterwards.
        DispatcherQueue?.TryEnqueue(() => ViewModel?.OnVideoSurfaceReady(isOnGpu));
    }

    /// <summary>Asks where to write a baked lookup table, and returns null when the person cancels.</summary>
    /// <remarks>
    /// No SuggestedStartLocation: the dialog opens where this person last was, and the application never
    /// proposes a folder of its own. The frame-buffer head has no dialog to show, so a bake there simply
    /// says so rather than writing somewhere nobody chose.
    /// </remarks>
    private Task<string> PickSaveCubePathAsync(string suggestedFileName)
    {
        //A SimpleCommand does not promise to run its handler on the user-interface thread, and a picker
        //  belongs to the window it is shown over - so the thread is made certain rather than assumed.
        TaskCompletionSource<string> chosen =
            new TaskCompletionSource<string>(TaskCreationOptions.RunContinuationsAsynchronously);

        var enqueued = DispatcherQueue?.TryEnqueue(async () =>
        {
            try { chosen.TrySetResult(await ShowSavePickerAsync(suggestedFileName)); }
            catch (Exception exception) { chosen.TrySetException(exception); }
        });

        //No dispatcher means no window to show it over, which reads the same as declining to choose.
        if (enqueued != true) { chosen.TrySetResult(null); }

        return chosen.Task;
    }

    private static async Task<string> ShowSavePickerAsync(string suggestedFileName)
    {
        FileSavePicker picker = new FileSavePicker
        {
            SuggestedFileName = suggestedFileName,
            DefaultFileExtension = BakeLocations.LutFileExtension,
        };
        picker.FileTypeChoices.Add("Cube lookup table", new List<string> { BakeLocations.LutFileExtension });

        StorageFile file = await picker.PickSaveFileAsync();

        if (file == null) { return null; }

        //The picker creates an empty placeholder at a brand-new name. The bake is about to write over it
        //  anyway; clearing it means a bake that fails leaves nothing behind that looks like a result.
        RemoveEmptyPlaceholder(file.Path);

        return file.Path;
    }

    private static void RemoveEmptyPlaceholder(string path)
    {
        try
        {
            FileInfo info = new FileInfo(path);

            if (info.Exists && info.Length == 0) { info.Delete(); }
        }
        catch (Exception exception)
        {
            //Leaving it is harmless - the bake overwrites it either way.
            Debug.WriteLine($"SimpleCbxVideoPlayer: could not clear the placeholder - {exception.Message}");
        }
    }
}

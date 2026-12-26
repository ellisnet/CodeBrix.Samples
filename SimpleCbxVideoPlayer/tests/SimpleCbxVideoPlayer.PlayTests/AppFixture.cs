using System;
using System.Threading.Tasks;
using CodeBrix.Samples.PlayTests;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using SimpleCbxVideoPlayer.SkiaVideo;
using SimpleCbxVideoPlayer.Video;
using SimpleCbxVideoPlayer.ViewModels;
using SimpleCbxVideoPlayer.Views;

namespace SimpleCbxVideoPlayer.PlayTests;

public sealed class AppFixture : SampleFixture<MainPage>
{
    public MainViewModel Model => (MainViewModel)View.DataContext;
    public VideoPlaybackController Player => Model.Controller;
    public Grid VideoHost => (Grid)View.FindName("VideoHost");
    // The timestamp of the frame the video canvas last painted, or null before its first paint with a frame.
    public TimeSpan? PaintedTimestamp { get; private set; }
    protected override Application CreateApplication() => new App();

    protected override async Task AfterResetAsync()
    {
        // The first paint tells the page what its canvas is drawn on: here the processor, so tests start from that.
        await Application.WaitForAsync(() => Model.RenderPathText, text => text.EndsWith("CPU canvas"),
            description: "the settled video surface");
        PaintedTimestamp = null;
        await Application.EvaluateAsync(() =>
        {
            var page = View;
            // Added after the page's own handler, so it runs once the frame has been drawn.
            ((VideoCanvas)page.FindName("VideoSurface")).Paint += (_, _, _) =>
            {
                if (ReferenceEquals(page, View) && Player.IsOpen) PaintedTimestamp = Player.CurrentTimestamp;
            };
        });
    }
}

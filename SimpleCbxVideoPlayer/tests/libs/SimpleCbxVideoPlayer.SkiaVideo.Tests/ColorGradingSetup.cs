using CodeBrix.VideoPlayback.Authoring;
using System.Runtime.CompilerServices;

namespace SimpleCbxVideoPlayer.SkiaVideo.Tests;

//The application registers this in SkiaVideoRuntime.Initialize(); the tests read ".cube" files without it.
internal static class ColorGradingSetup
{
    [ModuleInitializer]
    internal static void Register() => CodeBrixVideoPlaybackAuthoring.RegisterColorGrading();
}

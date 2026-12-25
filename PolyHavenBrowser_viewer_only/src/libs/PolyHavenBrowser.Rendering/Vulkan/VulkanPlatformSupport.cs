namespace PolyHavenBrowser.Rendering;

/// <summary>
/// The CodeBrix.Platform head the application is running on, as detected from the loaded
/// head runtime assembly. Each application head loads exactly one of these runtimes.
/// </summary>
public enum PlatformHead
{
    /// <summary>The head runtime could not be identified (e.g. a unit-test host).</summary>
    Unknown,

    /// <summary>The Linux desktop head, for X11 and Wayland sessions alike (CodeBrix.Platform.UI.Runtime.Skia.Linux).</summary>
    Linux,

    /// <summary>The Linux frame-buffer head (CodeBrix.Platform.UI.Runtime.Skia.Linux.FrameBuffer).</summary>
    LinuxFrameBuffer,

    /// <summary>The macOS head (CodeBrix.Platform.UI.Runtime.Skia.MacOS).</summary>
    MacOS,

    /// <summary>The Windows head (CodeBrix.Platform.UI.Runtime.Skia.Windows).</summary>
    Windows,
}

/// <summary>
/// Declares which platforms the app's Vulkan rendering backend
/// (<c>VulkanSceneRenderer</c>) may be used on. This is a deliberate, hardcoded
/// allow-list - not a runtime driver probe - so Vulkan is only ever attempted on platforms
/// the app has okayed it for: the Linux desktop head and the Windows head.
/// macOS (no system Vulkan loader) and the Linux frame-buffer head are excluded, and an
/// unrecognized host is conservatively treated as unsupported. The renderer itself is disabled
/// for now, so the app does not consult this list; it stays the policy for when it returns.
/// </summary>
public static class VulkanPlatformSupport
{
    // Head runtime assembly names (exactly one is loaded per app) all start like this. What follows
    // is compared as a whole: "Linux" is also the start of "Linux.FrameBuffer", which is another head.
    private const string HeadAssemblyPrefix = "CodeBrix.Platform.UI.Runtime.Skia.";

    private static readonly Lazy<PlatformHead> DetectedHead = new(DetectCurrentHead);

    /// <summary>Whether Vulkan rendering is okayed for the given platform head.</summary>
    public static bool IsSupported(PlatformHead head) => head switch
    {
        PlatformHead.Linux => true,
        PlatformHead.Windows => true,
        _ => false,
    };

    /// <summary>Whether Vulkan rendering is okayed for the platform the app is running on.</summary>
    public static bool IsCurrentPlatformSupported => IsSupported(CurrentHead);

    /// <summary>The platform head the app is running on (detected once, then cached).</summary>
    public static PlatformHead CurrentHead => DetectedHead.Value;

    /// <summary>
    /// Classifies a CodeBrix.Platform head runtime assembly name (e.g.
    /// <c>CodeBrix.Platform.UI.Runtime.Skia.Linux</c>), returning
    /// <see cref="PlatformHead.Unknown"/> for anything that is not a head runtime.
    /// </summary>
    public static PlatformHead ClassifyAssemblyName(string? assemblyName)
    {
        if (assemblyName is null || !assemblyName.StartsWith(HeadAssemblyPrefix, StringComparison.Ordinal))
        {
            return PlatformHead.Unknown;
        }

        return assemblyName[HeadAssemblyPrefix.Length..] switch
        {
            "Linux" => PlatformHead.Linux,
            "Linux.FrameBuffer" => PlatformHead.LinuxFrameBuffer,
            "MacOS" => PlatformHead.MacOS,
            "Windows" => PlatformHead.Windows,
            _ => PlatformHead.Unknown,
        };
    }

    // Each head's Program.cs loads exactly one head runtime assembly (via
    // CodeBrixPlatformHostBuilder.Use*), so by the time any UI runs, scanning the loaded
    // assemblies identifies the head without this library referencing any of them.
    private static PlatformHead DetectCurrentHead()
    {
        foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
        {
            var head = ClassifyAssemblyName(assembly.GetName().Name);
            if (head != PlatformHead.Unknown)
            {
                return head;
            }
        }

        return PlatformHead.Unknown;
    }
}

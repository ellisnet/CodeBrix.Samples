using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.UI.Xaml;
using PolyHavenBrowser.Rendering;

// ReSharper disable InconsistentNaming

namespace PolyHavenBrowser.Display;

/// <summary>
/// The 3D rendering backends the app has an engine for. Only <see cref="WebGpu"/> is part of the
/// build for now; the engines behind the other members are kept in the repository, disabled.
/// </summary>
public enum RenderEngineKind
{
    /// <summary>WebGPU via CodeBrix.GraphicsCore (<see cref="WebGpuModelRenderEngine"/>) - the default, offered on every head.</summary>
    WebGpu,

    /// <summary>OpenGL via the head's native GL context (<c>OpenGlModelRenderEngine</c>) - disabled for now; where it is offered, it is the fallback when WebGPU cannot start.</summary>
    OpenGL,

    /// <summary>Vulkan via Silk.NET (<c>VulkanModelRenderEngine</c>) - disabled for now; otherwise only on platforms <see cref="VulkanPlatformSupport"/> okays.</summary>
    Vulkan,

    /// <summary>Metal via the raw Objective-C runtime (<c>MetalModelRenderEngine</c>) - disabled for now; otherwise only on platforms <see cref="MetalPlatformSupport"/> okays (macOS).</summary>
    Metal,
}

/// <summary>
/// Lets the view model choose between the available <see cref="IModelRenderEngine"/> backends
/// at runtime (the rendering-engine dropdown). This replaces registering one fixed
/// <see cref="IModelRenderEngineFactory"/> in the container: the selector owns the full list
/// of backends, knows which are supported on the running platform, and creates engines on
/// demand. The UI shows every kind the selector lists and alerts (rather than hiding the option)
/// when an unsupported one is picked.
/// </summary>
public interface IModelRenderEngineSelector
{
    /// <summary>Every engine kind the app offers, in display order (WebGPU first - the default).</summary>
    IReadOnlyList<RenderEngineKind> AvailableKinds { get; }

    /// <summary>Whether the given engine kind may be used on the platform the app is running on.</summary>
    bool IsSupported(RenderEngineKind kind);

    /// <summary>
    /// Creates a new, unused engine of the given kind. The caller owns it and disposes it.
    /// Throws <see cref="NotSupportedException"/> when <see cref="IsSupported"/> is false for it.
    /// </summary>
    /// <param name="kind">The backend to create.</param>
    /// <param name="getXamlRoot">
    /// Returns the hosting page's <see cref="XamlRoot"/>, for an engine that needs the head's native
    /// graphics context, as the OpenGL engine does (the WebGPU engine owns its own stack and ignores it).
    /// </param>
    IModelRenderEngine Create(RenderEngineKind kind, Func<XamlRoot> getXamlRoot);
}

/// <summary>
/// The default selector: WebGPU, everywhere. It needs no gate: CodeBrix.GraphicsCore ships its
/// native library for every platform the app runs on (see <see cref="WebGpuSupport"/>). The OpenGL,
/// Vulkan and Metal engines are disabled for now (PolyHavenBrowser.Core.csproj leaves them out of the
/// build), so they are neither listed nor supported. When they come back, OpenGL is for every head,
/// and Vulkan and Metal go through their hardcoded allow-lists, <see cref="VulkanPlatformSupport"/>
/// and <see cref="MetalPlatformSupport"/>, which are mirror images - Vulkan excludes macOS, Metal is
/// macOS-only.
/// </summary>
public sealed class ModelRenderEngineSelector : IModelRenderEngineSelector
{
    private static readonly RenderEngineKind[] Kinds = [RenderEngineKind.WebGpu];

    /// <inheritdoc />
    public IReadOnlyList<RenderEngineKind> AvailableKinds => Kinds;

    /// <inheritdoc />
    public bool IsSupported(RenderEngineKind kind) => Kinds.Contains(kind);

    /// <inheritdoc />
    public IModelRenderEngine Create(RenderEngineKind kind, Func<XamlRoot> getXamlRoot)
    {
        if (!IsSupported(kind))
        {
            throw new NotSupportedException($"The {kind} rendering engine is not supported on this platform.");
        }

        return kind switch
        {
            RenderEngineKind.WebGpu => new WebGpuModelRenderEngineFactory().Create(),
            _ => throw new ArgumentOutOfRangeException(nameof(kind)),
        };
    }
}

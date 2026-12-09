using System.Text;
using Avalonia;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using NksHub.Textida.App.Services;
using NksHub.Textida.Core.Markdown;
using SkiaSharp;
using Svg;
using Svg.Skia;

namespace NksHub.Textida.App.Shell;

/// <summary>
/// Draws the text of an SVG file (P9.3.5). The text goes through <see cref="SvgSanitizer"/> first, so the library gets nothing that runs or points outside the document, and the library is told the same:
/// no script, and no picture, element or entity from outside the document. The picture is kept as drawing commands and made into pixels for one zoom at a time, never more than
/// <see cref="PluginLimits.PreviewImageMaxPixels"/>.
/// </summary>
internal sealed class SvgDrawing : IDisposable
{
    private readonly SKSvg _svg;
    private readonly SKRect _bounds;

    /// <summary>The library keeps what it may fetch in settings of the whole process; nothing else in the program draws SVG with it.</summary>
    static SvgDrawing()
    {
        SvgDocument.ResolveExternalImages = ExternalType.None;
        SvgDocument.ResolveExternalElements = ExternalType.None;
        SvgDocument.ResolveExternalXmlEntites = ExternalType.None;
    }

    private SvgDrawing(SKSvg svg, SKRect bounds)
    {
        _svg = svg;
        _bounds = bounds;
    }

    /// <summary>The size of the picture in its own units, which are pixels at a zoom of 100 %.</summary>
    public double Width => _bounds.Width;

    public double Height => _bounds.Height;

    /// <summary>Reads the picture of <paramref name="text"/>; null with the reason in <paramref name="source"/> when the text is refused, and null with no reason when the library cannot draw it.</summary>
    public static SvgDrawing? Load(string text, out SvgSource source)
    {
        source = SvgSanitizer.Clean(text, PluginLimits.PreviewImageMaxPixels);
        if (source.Svg is null) return null;
        var svg = new SKSvg();
        try
        {
            svg.Settings.EnableJavaScript = false;
            using var stream = new MemoryStream(Encoding.UTF8.GetBytes(source.Svg));
            if (svg.Load(stream) is { CullRect: { Width: > 0, Height: > 0 } bounds } && float.IsFinite(bounds.Width) && float.IsFinite(bounds.Height))
                return new SvgDrawing(svg, bounds);
        }
        catch (Exception) // the library met something it cannot read or draw: the same message as for any damaged picture, and the code stays reachable
        {
        }
        svg.Dispose();
        return null;
    }

    /// <summary>Makes the pixels of the picture at <paramref name="scale"/>; a size over the pixel limit is drawn smaller, so the view stretches it.</summary>
    public Bitmap Rasterize(double scale)
    {
        double fit = Math.Min(1, Math.Sqrt(PluginLimits.PreviewImageMaxPixels / (Width * scale * Height * scale)));
        int width = Math.Max(1, (int)(Width * scale * fit)), height = Math.Max(1, (int)(Height * scale * fit));
        var bitmap = new WriteableBitmap(new PixelSize(width, height), new Vector(96, 96), PixelFormat.Bgra8888, AlphaFormat.Premul);
        using var buffer = bitmap.Lock();
        using var surface = SKSurface.Create(new SKImageInfo(width, height, SKColorType.Bgra8888, SKAlphaType.Premul), buffer.Address, buffer.RowBytes);
        surface.Canvas.Clear(SKColors.Transparent);
        surface.Canvas.Scale(width / _bounds.Width, height / _bounds.Height);
        surface.Canvas.Translate(-_bounds.Left, -_bounds.Top);
        lock (_svg.Sync) surface.Canvas.DrawPicture(_svg.Picture);
        return bitmap;
    }

    public void Dispose() => _svg.Dispose();
}

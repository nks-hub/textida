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
/// <see cref="PluginLimits.PreviewImageMaxPixels"/> and never a side over <see cref="MaxSide"/>.
/// shortcut: the library draws inside this process and a drawing it has accepted cannot be stopped, so the sanitizer bounds the work beforehand and <see cref="ImageView"/> lets one drawing run at a
/// time; draw in a helper process when a picture that passes the bounds still takes too long or brings the library down.
/// </summary>
internal sealed class SvgDrawing : IDisposable
{
    /// <summary>Longest side of a picture in pixels, of the SVG itself and of the bitmap it is drawn into. Decided: the longest side every bitmap of the platforms takes; a picture with a longer one is refused like one with too many pixels.</summary>
    public const int MaxSide = 32767;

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
        return source.Svg is null ? null : Read(source.Svg);
    }

    /// <summary>Hands <paramref name="text"/> to the library as it is; null when the library cannot draw it. Only <see cref="Load"/> calls it, and the tests of what the library does on its own.</summary>
    internal static SvgDrawing? Read(string text)
    {
        var svg = new SKSvg();
        try
        {
            svg.Settings.EnableJavaScript = false;
            using var stream = new MemoryStream(Encoding.UTF8.GetBytes(text));
            if (svg.Load(stream) is { CullRect: { Width: > 0, Height: > 0 } bounds } && float.IsFinite(bounds.Width) && float.IsFinite(bounds.Height))
                return new SvgDrawing(svg, bounds);
        }
        catch (Exception) // the library met something it cannot read or draw: the same message as for any damaged picture, and the code stays reachable
        {
        }
        svg.Dispose();
        return null;
    }

    /// <summary>True when the picture is one the view shows: no side over <see cref="MaxSide"/> and no more pixels than the limit of the previews.</summary>
    public bool Fits => Width <= MaxSide && Height <= MaxSide && Math.Ceiling(Width) * Math.Ceiling(Height) <= PluginLimits.PreviewImageMaxPixels;

    /// <summary>The size of the bitmap the picture is drawn into at <paramref name="scale"/>: a size over the pixel limit is made smaller, so the view stretches it, and each side stays between 1 and <see cref="MaxSide"/>.</summary>
    internal PixelSize PixelsAt(double scale)
    {
        double fit = Math.Min(1, Math.Sqrt(PluginLimits.PreviewImageMaxPixels / (Width * scale * Height * scale)));
        return new((int)Math.Clamp(Width * scale * fit, 1, MaxSide), (int)Math.Clamp(Height * scale * fit, 1, MaxSide));
    }

    /// <summary>Makes the pixels of the picture at <paramref name="scale"/>.</summary>
    public Bitmap Rasterize(double scale)
    {
        var size = PixelsAt(scale);
        var bitmap = new WriteableBitmap(size, new Vector(96, 96), PixelFormat.Bgra8888, AlphaFormat.Premul);
        try
        {
            using var buffer = bitmap.Lock();
            using var surface = SKSurface.Create(new SKImageInfo(size.Width, size.Height, SKColorType.Bgra8888, SKAlphaType.Premul), buffer.Address, buffer.RowBytes)
                ?? throw new InvalidOperationException("no surface for the pixels");
            surface.Canvas.Clear(SKColors.Transparent);
            surface.Canvas.Scale(size.Width / _bounds.Width, size.Height / _bounds.Height);
            surface.Canvas.Translate(-_bounds.Left, -_bounds.Top);
            lock (_svg.Sync) surface.Canvas.DrawPicture(_svg.Picture);
            return bitmap;
        }
        catch
        {
            bitmap.Dispose();
            throw;
        }
    }

    public void Dispose() => _svg.Dispose();
}

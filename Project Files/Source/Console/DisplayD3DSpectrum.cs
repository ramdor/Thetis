// MW0LGE(ai) Reuse the same dBm, peak hold, notch and measurement calculations as Classic.
namespace Thetis
{
    using System;
    using SharpDX;
    using SharpDX.DXGI;
    using SharpDX.Mathematics.Interop;
    using D2D = SharpDX.Direct2D1;

    partial class Display
    {
        private sealed partial class ShaderRenderer
        {
            private sealed class Pane : IDisposable
            {
                internal readonly Layer Target = new Layer();
                internal readonly Input Levels = new Input(), Colours = new Input();
                internal Vector2[] Points;
                private Vector4[] _lut;
                private D2D.Brush _fill, _line;
                private int _shift;

                internal void Prepare(int width, int height, int shift, D2D.Brush fill, D2D.Brush line)
                {
                    if (Target.Width != width || Target.Height != height)
                    {
                        Dispose();
                        Target.Create(width, height);
                        if (Points == null || Points.Length != width) Points = new Vector2[width];
                        Levels.Create(width, 1, Format.R32G32_Float);
                        if (_lut == null || _lut.Length != 2 * height) _lut = new Vector4[2 * height];
                        Colours.Create(height, 2, Format.R32G32B32A32_Float);
                    }

                    if (ReferenceEquals(fill, _fill) && ReferenceEquals(line, _line) && shift == _shift) return;
                    _shift = shift;
                    _fill = fill;
                    _line = line;
                    sampleBrush(fill, 0);
                    sampleBrush(line, height);
                    _device.ImmediateContext.UpdateSubresource(_lut, Colours.Texture, 0, height * 16);
                }

                private void sampleBrush(D2D.Brush brush, int offset)
                {
                    int height = Target.Height;
                    if (brush is D2D.SolidColorBrush solid)
                    {
                        Vector4 rgba = colour(solid.Color);
                        for (int i = 0; i < height; i++) _lut[offset + i] = rgba;
                        return;
                    }
                    D2D.LinearGradientBrush gradient = (D2D.LinearGradientBrush)brush;
                    float start = gradient.StartPoint.Y;
                    float span = gradient.EndPoint.Y - start;
                    using (D2D.GradientStopCollection stops = gradient.GradientStopCollection)
                    {
                        D2D.GradientStop[] points = new D2D.GradientStop[stops.GradientStopCount];
                        stops.GetGradientStops(points, points.Length);
                        for (int y = 0; y < height; y++)
                        {
                            float p = span == 0 ? 0 : (y + _shift - start) / span;
                            int i = 0;
                            while (i < points.Length - 1 && p > points[i].Position) i++;
                            D2D.GradientStop a = points[Math.Max(i - 1, 0)];
                            D2D.GradientStop b = points[i];
                            float t = b.Position <= a.Position ? 1 : Math.Max(0, Math.Min(1, (p - a.Position) / (b.Position - a.Position)));
                            _lut[offset + y] = Vector4.Lerp(colour(a.Color), colour(b.Color), t);
                        }
                    }
                }

                public void Dispose()
                {
                    Target.Dispose();
                    Levels.Dispose();
                    Colours.Dispose();
                    _fill = _line = null;
                }
            }

            private static Vector4 colour(RawColor4 c) => new Vector4(c.R, c.G, c.B, c.A);

            internal Vector2[] PrepareTrace(int rx, int width, int height, int shift, D2D.Brush fill, D2D.Brush line)
            {
                if (width <= 0 || height <= 0) return null;
                try
                {
                    Pane pane = _panes[rx - 1];
                    pane.Prepare(width, height, shift, fill, line);
                    return pane.Points;
                }
                catch (Exception ex) { shaderFailure(ex); return null; }
            }

            internal bool DrawTrace(int rx, int count, int shift, int step, float line_width, int peaks)
            {
                if (count <= 0) return true;
                try
                {
                    Pane pane = _panes[rx - 1];
                    Layer target = pane.Target;
                    Parameters values = new Parameters
                    {
                        Size = new Vector4(target.Width, target.Height, count, step),
                        Style = new Vector4(line_width, _d2dRenderTarget.AntialiasMode == D2D.AntialiasMode.PerPrimitive ? 1 : 0, pan_fill ? 1 : 0, peaks),
                        Colour = peaks == 0 ? Vector4.Zero : colour(((D2D.SolidColorBrush)m_bDX2_dataPeaks_fill_fpen_brush).Color)
                    };
                    beginLayer(target, _spectrum_vs, _spectrum_ps, ref values);
                    _commands.UpdateSubresource(pane.Points, pane.Levels.Texture, 0, target.Width * 8);
                    _commands.VertexShader.SetShaderResource(0, pane.Levels.View);
                    _commands.PixelShader.SetShaderResource(1, pane.Colours.View);
                    _commands.OutputMerger.SetBlendState(_blend);
                    _commands.Rasterizer.SetViewport(0, 0, target.Width, target.Height);
                    _commands.ClearRenderTargetView(target.View, new RawColor4(0, 0, 0, 0));
                    _commands.DrawInstanced(4, count * 3, 0, 0);
                    submit();

                    // The panadapter's pixel-centre transform is already included in the shader.
                    RawMatrix3x2 transform = _d2dRenderTarget.Transform;
                    try
                    {
                        _d2dRenderTarget.Transform = Matrix3x2.Identity;
                        _d2dRenderTarget.DrawBitmap(target.Bitmap, new RectangleF(0, shift, target.Width, target.Height),
                            1, D2D.BitmapInterpolationMode.NearestNeighbor);
                    }
                    finally { _d2dRenderTarget.Transform = transform; }
                    return true;
                }
                catch (Exception ex) { shaderFailure(ex); return false; } // MW0LGE(ai) Replay this frame through Classic.
            }
        }
    }
}

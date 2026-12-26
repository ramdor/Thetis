/*  DisplayD3DWaterfall.cs

This file is part of a program that implements a Software-Defined Radio.

This code/file can be found on GitHub : https://github.com/ramdor/Thetis

Copyright (C) 2026 Richard Samphire MW0LGE

This program is free software; you can redistribute it and/or
modify it under the terms of the GNU General Public License
as published by the Free Software Foundation; either version 2
of the License, or (at your option) any later version.

This program is distributed in the hope that it will be useful,
but WITHOUT ANY WARRANTY; without even the implied warranty of
MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
GNU General Public License for more details.

You should have received a copy of the GNU General Public License
along with this program; if not, write to the Free Software
Foundation, Inc., 51 Franklin Street, Fifth Floor, Boston, MA  02110-1301, USA.

The author can be reached by email at

mw0lge@grange-lane.co.uk
*/
//
//============================================================================================//
// Dual-Licensing Statement (Applies Only to Author's Contributions, Richard Samphire MW0LGE) //
// ------------------------------------------------------------------------------------------ //
// For any code originally written by Richard Samphire MW0LGE, or for any modifications       //
// made by him, the copyright holder for those portions (Richard Samphire) reserves the       //
// right to use, license, and distribute such code under different terms, including           //
// closed-source and proprietary licences, in addition to the GNU General Public License      //
// granted above. Nothing in this statement restricts any rights granted to recipients under  //
// the GNU GPL. Code contributed by others (not Richard Samphire) remains licensed under      //
// its original terms and is not affected by this dual-licensing statement in any way.        //
// Richard Samphire can be reached by email at :  mw0lge@grange-lane.co.uk                    //
//============================================================================================//

// MW0LGE(ai) Circular GPU history per receiver. Both axes wrap, but exposed tuning edges are cleared.
namespace Thetis
{
    using System;
    using SharpDX;
    using SharpDX.DXGI;
    using SharpDX.Mathematics.Interop;
    using D2D = SharpDX.Direct2D1;
    using Colour = System.Drawing.Color;

    partial class Display
    {
        private sealed partial class ShaderRenderer
        {
            private sealed class History : IDisposable
            {
                internal readonly Layer Target = new Layer();
                internal readonly Input Bins = new Input(), Palette = new Input();
                internal D2D.Bitmap Classic;
                internal int Left, Top;
                private readonly int[] _colours = new int[101];

                internal void Prepare(D2D.Bitmap bitmap)
                {
                    if (ReferenceEquals(Classic, bitmap)) return;
                    Dispose();
                    Size2 size = bitmap.PixelSize;
                    Target.Create(size.Width, size.Height);
                    Bins.Create(size.Width, 1, Format.R32_Float);
                    Palette.Create(101, 1, Format.B8G8R8A8_UNorm);
                    Target.Bitmap.CopyFromBitmap(bitmap);
                    Classic = bitmap;
                }

                internal void SetPalette(Colour[] colours)
                {
                    bool changed = false;
                    for (int i = 0; i < _colours.Length; i++)
                    {
                        int argb = colours[i].ToArgb();
                        if (_colours[i] != argb) changed = true;
                        _colours[i] = argb;
                    }
                    if (changed) _device.ImmediateContext.UpdateSubresource(_colours, Palette.Texture, 0, 101 * 4);
                }

                // Draw or restore at most four contiguous rectangles. Only copy into Classic when leaving this path.
                internal void Blit(int x, int y, float opacity, bool restore)
                {
                    int width = Target.Width, height = Target.Height;
                    for (int dy = 0, sy = Top; dy < height; sy = 0)
                    {
                        int h = Math.Min(height - sy, height - dy);
                        for (int dx = 0, sx = Left; dx < width; sx = 0)
                        {
                            int w = Math.Min(width - sx, width - dx);
                            if (restore)
                                Classic.CopyFromBitmap(Target.Bitmap, new Point(dx, dy), new Rectangle(sx, sy, w, h));
                            else
                                _d2dRenderTarget.DrawBitmap(Target.Bitmap, new RectangleF(x + dx, y + dy, w, h), opacity,
                                    D2D.BitmapInterpolationMode.NearestNeighbor, new RectangleF(sx, sy, w, h));
                            dx += w;
                        }
                        dy += h;
                    }
                }

                public void Dispose()
                {
                    Classic = null;
                    Top = Left = 0;
                    Array.Clear(_colours, 0, _colours.Length);
                    Target.Dispose();
                    Bins.Dispose();
                    Palette.Dispose();
                }
            }

            internal void ReleaseHistory(int rx)
            {
                History history = _history[rx - 1];
                if (history.Classic == null) return;
                try
                {
                    if (!history.Classic.IsDisposed) history.Blit(0, 0, 1, true);
                }
                catch (SharpDXException ex) { System.Diagnostics.Trace.WriteLine(ex); }
                finally { history.Dispose(); }
            }

            internal bool DrawHistory(int rx, int x, int y, float opacity)
            {
                History history = _history[rx - 1];
                if (history.Classic == null) return false;
                try
                {
                    history.Blit(x, y, opacity, false);
                    return true;
                }
                catch (Exception ex) { shaderFailure(ex); return false; }
            }

            internal bool UpdateHistory(int rx, D2D.Bitmap bitmap, bool clear, int shift, bool add, bool freeze,
                int count, ColorScheme scheme, bool tx, Colour low_colour, float low, float high, float minimum, float maximum)
            {
                if (scheme == ColorScheme.original || scheme == ColorScheme.off || count < 1 ||
                    bitmap.PixelSize.Width > waterfall_data.Length || count * m_nDecimation > bitmap.PixelSize.Width ||
                    (scheme == ColorScheme.Custom && !(tx ? _tx_waterfall_grad_ok : rx == 1 ? _rx1_waterfall_grad_ok : _rx2_waterfall_grad_ok)))
                {
                    ReleaseHistory(rx);
                    return false;
                }
                try
                {
                    History history = _history[rx - 1];
                    history.Prepare(bitmap);
                    Layer target = history.Target;
                    int width = target.Width, height = target.Height;
                    if (freeze) shift = 0;
                    int left = clear ? 0 : (history.Left - shift + width) % width;
                    int top = add && !freeze ? (history.Top + height - 1) % height : history.Top;
                    if (scheme == ColorScheme.Custom)
                        history.SetPalette(tx ? _tx_waterfall_grad : rx == 1 ? _rx1_waterfall_grad : _rx2_waterfall_grad);
                    if (scheme == ColorScheme.LinAuto)
                    {
                        low = minimum - 5;
                        high = maximum;
                    }
                    Parameters values = new Parameters
                    {
                        Size = new Vector4(width, left, m_nDecimation, count),
                        Style = new Vector4(low, high, (int)scheme, scheme == ColorScheme.LinLog ? LinLogCor :
                            scheme == ColorScheme.LinRad ? LinCor : 0),
                        Colour = new Vector4(low_colour.R, low_colour.G, low_colour.B, 0)
                    };
                    beginLayer(target, _waterfall_vs, _waterfall_ps, ref values);
                    if (clear || Math.Abs(shift) >= width)
                        _commands.ClearRenderTargetView(target.View, new RawColor4(0, 0, 0, 1));
                    else if (shift != 0)
                    {
                        int start = shift > 0 ? left : history.Left;
                        int pixels = Math.Abs(shift);
                        _commands.PixelShader.Set(_clear_ps);
                        _commands.Rasterizer.SetViewport(start, 0, Math.Min(pixels, width - start), height);
                        _commands.Draw(3, 0);
                        if (start + pixels > width)
                        {
                            _commands.Rasterizer.SetViewport(0, 0, start + pixels - width, height);
                            _commands.Draw(3, 0);
                        }
                    }
                    if (add && !freeze)
                    {
                        // Classic SPECTRAN retains the previous bin's colour between 99% and the upper threshold.
                        if (scheme == ColorScheme.SPECTRAN && high > low)
                        {
                            for (int i = 0; i < count; i++)
                            {
                                float db = waterfall_data[i];
                                if (db < high && (100f * (db - low)) / (high - low) >= 99f)
                                    waterfall_data[i] = i == 0 ? low : waterfall_data[i - 1];
                            }
                        }
                        _commands.UpdateSubresource(waterfall_data, history.Bins.Texture, 0, width * 4);
                        _commands.PixelShader.Set(_waterfall_ps);
                        _commands.PixelShader.SetShaderResource(0, history.Bins.View);
                        _commands.PixelShader.SetShaderResource(1, history.Palette.View);
                        _commands.Rasterizer.SetViewport(0, top, width, 1);
                        _commands.Draw(3, 0);
                    }
                    submit();
                    history.Top = top;
                    history.Left = left;
                    return true;
                }
                catch (Exception ex) { shaderFailure(ex); return false; }
            }
        }
    }
}

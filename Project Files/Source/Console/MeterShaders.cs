/*  MeterShaders.cs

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

// MW0LGE(ai) Each container owns its resources. Only immutable shader bytecode is shared.
namespace Thetis
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using SharpDX;
    using SharpDX.Direct3D;
    using SharpDX.Direct3D11;
    using SharpDX.DXGI;
    using SharpDX.Mathematics.Interop;
    using D2D = SharpDX.Direct2D1;
    using Gpu = SharpDX.Direct3D11.Device;
    using Colour = System.Drawing.Color;
    using Buffer = SharpDX.Direct3D11.Buffer;

    internal static partial class MeterManager
    {
        // MW0LGE(ai) Setup and the renderer list live on the UI thread. Workers only publish strings.
        internal static string RendererWarning
        {
            get
            {
                string warnings = null;
                foreach (DXRenderer renderer in _DXrenderers.Values)
                {
                    string warning = renderer.Warning;
                    if (warning != null) warnings = warnings == null ? warning : warnings + Environment.NewLine + warning;
                }
                return warnings;
            }
        }

        private partial class DXRenderer
        {
            private MeterShaders _meter_gpu;
            private volatile string _meter_shader_error;
            private volatile string _meter_render_error;
            internal string Warning => _meter_render_error ?? _meter_shader_error;

            private string meterLabel => "RX" + _rx + " " + (string.IsNullOrWhiteSpace(_meter.Name) ? _sId : _meter.Name);
            private int _shader_generation;

            private bool meterIdle()
            {
                if (_meter_gpu == null || _highlightEdge || _shader_generation != Display.ShaderGeneration ||
                    targetWidth != _newTargetWidth || targetHeight != _newTargetHeight) return false;
                try { return _meter_gpu.CanSleep(); }
                catch (Exception ex)
                {
                    lock (_DXlock) meterShaderFailure(ex);
                    return false;
                }
            }

            // MW0LGE(ai) Hidden containers observe switches too, without allocating a new shader device.
            private bool selectMeterShaders()
            {
                int generation = Display.ShaderGeneration;
                if (generation != _shader_generation)
                {
                    _shader_generation = generation;
                    _meter_shader_error = null;
                }
                if (Display.UseShaders) return true;
                releaseMeterShaders(true);
                return false;
            }

            private void prepareMeterRenderer()
            {
                if (!selectMeterShaders() || _meter_shader_error != null || _device == null) return;
                try
                {
                    if (_meter_gpu == null)
                    {
                        _meter_gpu = new MeterShaders(this);
                        _meter_gpu.Initialize();
                    }
                    _meter_gpu.BeginFrame();
                }
                catch (Exception ex) { meterShaderFailure(ex); }
            }

            private void meterShaderFailure(Exception ex)
            {
                _meter_shader_error = meterLabel + " is using Classic. " + ex.Message; // MW0LGE(ai)
                System.Diagnostics.Trace.WriteLine("Meter " + _sId + " reverting to Classic. " + ex);
                releaseMeterShaders(true);
            }

            // MW0LGE(ai) A new target can recover a transient allocation failure. Never retry per frame.
            private void meterTargetReady()
            {
                if (_meter_shader_error != null && _device.FeatureLevel >= FeatureLevel.Level_10_0)
                    _meter_shader_error = null;
            }

            private void releaseMeterShaders(bool preserve)
            {
                MeterShaders gpu = _meter_gpu;
                if (gpu == null) return;
                _meter_gpu = null;
                try { if (preserve) gpu.RestoreHistory(); }
                catch (SharpDXException ex) { System.Diagnostics.Trace.WriteLine(ex); }
                finally { gpu.Dispose(); }
            }

            private sealed partial class MeterShaders : IDisposable
            {
                private readonly DXRenderer _owner;
                private readonly Gpu _device;
                private readonly D2D.RenderTarget _screen;
                private DeviceContext _commands;
                private VertexShader _vertex;
                private PixelShader _pixel;
                private Buffer _constants;
                private RasterizerState _raster;
                private BlendState _blend;
                private float _scale;
                private int _next;
                private int _pixels;
                private const int MaxPixels = 8388608;
                private const int MaxShapes = 1024;
                private readonly List<SurfaceLayer> _pool = new List<SurfaceLayer>();
                private readonly Vector4[] _shapes = new Vector4[MaxShapes * 3];
                private int _count;
                private float _left, _top, _right, _bottom;
                private readonly Input _vertices = new Input();
                private readonly Input _levels = new Input();
                private readonly Input _palette = new Input();
                private readonly Vector2[] _bins = new Vector2[MiniSpec.PIXELS];
                private readonly SurfaceLayer[] _history = { new SurfaceLayer(), new SurfaceLayer() };
                private int _head;
                private bool _history_ready;
                private readonly Dictionary<D2D.Brush, Vector4> _colours = new Dictionary<D2D.Brush, Vector4>();
                private struct Parameters
                {
                    internal Vector4 View, Options, Grid, Range, Trace, Fill;
                }

                internal MeterShaders(DXRenderer owner)
                {
                    _owner = owner;
                    _device = owner._device;
                    _screen = owner._renderTarget;
                }

                private static readonly Lazy<byte[]> _vs = new Lazy<byte[]>(() => readShader("meterVS"));
                private static readonly Lazy<byte[]> _ps = new Lazy<byte[]>(() => readShader("meterPS"));

                private static byte[] readShader(string name)
                {
                    using (Stream stream = typeof(MeterManager).Assembly.GetManifestResourceStream("Thetis.Shaders." + name + ".cso"))
                    {
                        if (stream == null) throw new InvalidDataException("Missing meter shader " + name);
                        using (BinaryReader reader = new BinaryReader(stream)) return reader.ReadBytes((int)stream.Length);
                    }
                }

                internal void Initialize()
                {
                    if (_device.FeatureLevel < FeatureLevel.Level_10_0)
                        throw new NotSupportedException("Meter shaders need Direct3D feature level 10 or higher.");
                    _scale = _screen.DotsPerInch.Width / 96f;
                    _commands = new DeviceContext(_device);
                    _vertex = new VertexShader(_device, _vs.Value);
                    _pixel = new PixelShader(_device, _ps.Value);
                    _constants = new Buffer(_device, Utilities.SizeOf<Parameters>(), ResourceUsage.Default,
                        BindFlags.ConstantBuffer, CpuAccessFlags.None, ResourceOptionFlags.None, 0);
                    RasterizerStateDescription raster = RasterizerStateDescription.Default();
                    raster.CullMode = CullMode.None;
                    _raster = new RasterizerState(_device, raster);
                    BlendStateDescription blend = BlendStateDescription.Default();
                    blend.RenderTarget[0].IsBlendEnabled = true;
                    blend.RenderTarget[0].SourceBlend = blend.RenderTarget[0].SourceAlphaBlend = BlendOption.One;
                    blend.RenderTarget[0].DestinationBlend = blend.RenderTarget[0].DestinationAlphaBlend = BlendOption.InverseSourceAlpha;
                    _blend = new BlendState(_device, blend);
                }

                internal void BeginFrame()
                {
                    _next = _count = 0;
                    _presented = false;
                }

                private static Texture2D texture(Gpu device, int width, int height, Format format, BindFlags flags)
                {
                    return new Texture2D(device, new Texture2DDescription
                    {
                        Width = width, Height = height, Format = format, BindFlags = flags,
                        ArraySize = 1, MipLevels = 1, SampleDescription = new SampleDescription(1, 0)
                    });
                }

                private sealed class Input : IDisposable
                {
                    internal Texture2D Texture;
                    internal ShaderResourceView View;
                    internal void Ensure(Gpu device, int width, int height, Format format)
                    {
                        if (View != null) return;
                        Texture = texture(device, width, height, format, BindFlags.ShaderResource);
                        View = new ShaderResourceView(device, Texture);
                    }
                    public void Dispose()
                    {
                        Utilities.Dispose(ref View);
                        Utilities.Dispose(ref Texture);
                    }
                }

                private sealed class SurfaceLayer : IDisposable
                {
                    internal RenderTargetView View;
                    internal D2D.Bitmap Bitmap;
                    internal int Width, Height;
                    internal void Create(MeterShaders renderer, int width, int height)
                    {
                        Width = width;
                        Height = height;
                        const Format format = Format.B8G8R8A8_UNorm;
                        using (Texture2D output = texture(renderer._device, width, height, format, BindFlags.RenderTarget | BindFlags.ShaderResource))
                        using (Surface surface = output.QueryInterface<Surface>())
                        {
                            View = new RenderTargetView(renderer._device, output);
                            Bitmap = new D2D.Bitmap(renderer._screen, surface, new D2D.BitmapProperties(
                                new D2D.PixelFormat(format, _ALPHA_MODE), 96, 96));
                        }
                    }
                    public void Dispose()
                    {
                        Width = Height = 0;
                        Utilities.Dispose(ref Bitmap);
                        Utilities.Dispose(ref View);
                    }
                }

                // A target must remain immutable until Direct2D has submitted the corresponding DrawBitmap.
                private SurfaceLayer acquire(int width, int height)
                {
                    width = (width + 31) & ~31;
                    height = (height + 31) & ~31;
                    if (width * (long)height > MaxPixels) throw new NotSupportedException("Meter layer exceeds the texture budget.");
                    if (_next == _pool.Count) _pool.Add(new SurfaceLayer());
                    SurfaceLayer target = _pool[_next++];
                    if (target.Width < width || target.Height < height)
                    {
                        _pixels -= target.Width * target.Height;
                        target.Dispose();
                        if (_pixels + width * height > MaxPixels)
                        {
                            if (_drawing != null) _drawing.Target.Flush();
                            _screen.Flush();
                            foreach (SurfaceLayer layer in _pool) layer.Dispose();
                            _pixels = 0;
                            _next = 1;
                            target = _pool[0];
                        }
                        target.Create(this, width, height);
                        _pixels += width * height;
                    }
                    return target;
                }

                private void draw(SurfaceLayer layer, ref Parameters values, Input input, int count, int width, int height, int y = 0)
                {
                    bool row = values.Options.X == 2;
                    _commands.OutputMerger.SetTargets(layer.View);
                    _commands.Rasterizer.State = _raster;
                    _commands.Rasterizer.SetViewport(0, y, width, height);
                    _commands.InputAssembler.PrimitiveTopology = PrimitiveTopology.TriangleStrip;
                    _commands.UpdateSubresource(ref values, _constants);
                    _commands.VertexShader.Set(_vertex);
                    _commands.PixelShader.Set(_pixel);
                    _commands.VertexShader.SetConstantBuffer(0, _constants);
                    _commands.PixelShader.SetConstantBuffer(0, _constants);
                    _commands.VertexShader.SetShaderResource(0, input.View);
                    if (row)
                    {
                        _commands.PixelShader.SetShaderResource(0, input.View);
                        _commands.PixelShader.SetShaderResource(1, _palette.View);
                    }
                    else
                    {
                        _commands.ClearRenderTargetView(layer.View, new RawColor4(0, 0, 0, 0));
                        _commands.OutputMerger.SetBlendState(_blend);
                    }
                    _commands.DrawInstanced(4, count, 0, 0);
                    using (CommandList batch = _commands.FinishCommandList(false))
                        _device.ImmediateContext.ExecuteCommandList(batch, true);
                }

                private void paint(ref Parameters values, Input input, int count, float left, float top, float right, float bottom)
                {
                    float x = Math.Max(0, (float)Math.Floor((left + .5f) * _scale));
                    float y = Math.Max(0, (float)Math.Floor((top + .5f) * _scale));
                    int width = (int)(Math.Min(_owner.targetWidth, Math.Ceiling((right + .5f) * _scale)) - x);
                    int height = (int)(Math.Min(_owner.targetHeight, Math.Ceiling((bottom + .5f) * _scale)) - y);
                    if (width <= 0 || height <= 0) return;
                    SurfaceLayer target = acquire(width, height);
                    RectangleF dest = new RectangleF(x / _scale - .5f, y / _scale - .5f, width / _scale, height / _scale);
                    values.View = new Vector4(dest.X, dest.Y, dest.Width, dest.Height);
                    values.Options.W = 1f / _scale;
                    draw(target, ref values, input, count, width, height);
                    _owner._renderTarget.DrawBitmap(target.Bitmap, dest, 1, D2D.BitmapInterpolationMode.NearestNeighbor, new RectangleF(0, 0, width, height));
                }

                private Vector4 colour(D2D.Brush brush)
                {
                    if (_colours.TryGetValue(brush, out Vector4 cached)) return cached;
                    RawColor4 c = ((D2D.SolidColorBrush)brush).Color;
                    Vector4 value = new Vector4(c.R, c.G, c.B, c.A);
                    _colours[brush] = value;
                    return value;
                }

                private static Vector4 colour(Colour c) => new Vector4(c.R, c.G, c.B, c.A) / 255f;

                internal void Shape(Vector4 bounds, D2D.Brush brush, float shape, float width = 0, float angle = 0, float overlap = 0)
                {
                    if (_count == MaxShapes) Flush();
                    float pad = 2 + width / 2;
                    float x = Math.Min(bounds.X, bounds.Z) - pad;
                    float y = Math.Min(bounds.Y, bounds.W) - pad;
                    float r = Math.Max(bounds.X, bounds.Z) + pad;
                    float b = Math.Max(bounds.Y, bounds.W) + pad;
                    _left = _count == 0 ? x : Math.Min(_left, x);
                    _top = _count == 0 ? y : Math.Min(_top, y);
                    _right = _count == 0 ? r : Math.Max(_right, r);
                    _bottom = _count == 0 ? b : Math.Max(_bottom, b);
                    int index = 3 * _count++;
                    _shapes[index] = bounds;
                    _shapes[index + 1] = colour(brush);
                    _shapes[index + 2] = new Vector4(shape, width, angle, overlap);
                }

                internal void Flush()
                {
                    if (_count == 0) return;
                    _vertices.Ensure(_device, 3, MaxShapes, Format.R32G32B32A32_Float);
                    _device.ImmediateContext.UpdateSubresource(_shapes, _vertices.Texture, 0, 48, 0, new ResourceRegion(0, 0, 0, 3, _count, 1));
                    Parameters values = new Parameters { Options = new Vector4(0, 0, _owner._bAntiAlias ? 1 : 0, 0) };
                    paint(ref values, _vertices, _count, _left, _top, _right, _bottom);
                    _count = 0;
                }

                private void upload(clsFilterItem filter)
                {
                    float[] levels = filter.SpectrumData;
                    float[] attenuation = filter.GreyscaleData;
                    if (levels.Length != _bins.Length || attenuation.Length != levels.Length)
                        throw new NotSupportedException("Unexpected MiniSpec width.");
                    for (int i = 0; i < levels.Length; i++) _bins[i] = new Vector2(levels[i], attenuation[i]);
                    _levels.Ensure(_device, _bins.Length, 1, Format.R32G32_Float);
                    _device.ImmediateContext.UpdateSubresource(_bins, _levels.Texture, 0, _bins.Length * 8);
                }

                internal void Spectrum(clsFilterItem filter, RectangleF area, Colour trace, Colour fill)
                {
                    upload(filter);
                    Parameters values = new Parameters
                    {
                        Options = new Vector4(1, filter.Greyscale ? 1 : 0, filter.FillSpectrum ? 1 : 0, 0),
                        Grid = new Vector4(area.X, area.Y, area.Width / _bins.Length, area.Height),
                        Range = new Vector4(filter.SpectrumGridMax, area.Height / filter.SpectrumGridRange, 0, 0),
                        Trace = colour(trace), Fill = colour(fill)
                    };
                    paint(ref values, _levels, 2 * (_bins.Length - 1), area.Left, area.Top, area.Right, area.Bottom);
                }

                // MW0LGE(ai) Reuse the Classic palette definitions, including the Linrad byte order.
                private const int Width = MiniSpec.PIXELS;
                private readonly float[] _ramp = new float[Width];
                private readonly int[] _custom = new int[101];
                private (int scheme, int low_colour, float low, float high) _palette_key;

                internal bool Advance(clsFilterItem filter)
                {
                    bool tx = filter.MOX;
                    clsFilterItem.FIWaterfallPalette scheme = filter.WaterfallPal;
                    bool auto = scheme == clsFilterItem.FIWaterfallPalette.LINAUTO;
                    // MW0LGE(ai) Match Classic's single AGC step even for LinAuto and cached palettes.
                    float low = filter.WaterfallMin;
                    float high = filter.WaterfallMax;
                    if (auto)
                    {
                        low = filter.SpectrumDataMin - 5;
                        high = filter.SpectrumDataMax;
                    }
                    (int, int, float, float) key = ((int)scheme, filter.WaterfallLowColour.ToArgb(), auto ? 0 : low, auto ? 0 : high);
                    bool rebuild = _palette.View == null || key != _palette_key;
                    bool custom = scheme == clsFilterItem.FIWaterfallPalette.CUSTOM;
                    if (custom)
                    {
                        if (!(tx ? filter.WaterfallTXGradientOK : filter.WaterfallRXGradientOK)) return false;
                        Colour[] colours = tx ? filter.WaterfallTXGradient() : filter.WaterfallRXGradient();
                        for (int i = 0; i < _custom.Length; i++)
                        {
                            int argb = colours[i].ToArgb();
                            if (argb != _custom[i]) rebuild = true;
                            _custom[i] = argb;
                        }
                    }
                    if (rebuild && custom)
                    {
                        _palette.Ensure(_device, Width, 1, Format.B8G8R8A8_UNorm);
                        _device.ImmediateContext.UpdateSubresource(_custom, _palette.Texture, 0, _custom.Length * 4, 0,
                            new ResourceRegion(0, 0, 0, _custom.Length, 1, 1));
                        _palette_key = key;
                    }
                    else if (rebuild)
                    {
                        for (int i = 0; i < Width; i++) _ramp[i] = low + (high - low) * i / (Width - 1);
                        (byte[] rx, byte[] transmit, bool ok) = _owner.buildWaterfall(filter, low, high, _ramp);
                        if (!ok) return false;
                        _palette.Ensure(_device, Width, 1, Format.B8G8R8A8_UNorm);
                        _device.ImmediateContext.UpdateSubresource(tx ? transmit : rx, _palette.Texture, 0, Width * 4);
                        _palette_key = key;
                    }
                    if (!_history_ready)
                    {
                        for (int i = 0; i < 2; i++)
                        {
                            _history[i].Create(this, Width, Width);
                            _history[i].Bitmap.CopyFromBitmap(classicHistory(i));
                        }
                        _history_ready = true;
                    }
                    if (filter.DispMode != clsFilterItem.FIDisplayMode.PANAFALL) upload(filter);
                    int next = (_head + Width - 1) % Width;
                    Parameters values = new Parameters
                    {
                        View = new Vector4(0, 0, Width, 1),
                        Range = new Vector4(0, 0, low, 1f / Math.Max(.0001f, high - low))
                    };
                    for (int i = 0; i < 2; i++)
                    {
                        values.Options = new Vector4(2, filter.Greyscale ? 1 : 0, custom ? 1 : 0, (i == 1) == tx ? 1 : 0);
                        draw(_history[i], ref values, _levels, 1, Width, 1, next);
                    }
                    _head = next;
                    return true;
                }

                private D2D.Bitmap classicHistory(int i) =>
                    i == 0 ? _owner._filter_display_waterfall_bmp : _owner._filter_display_waterfall_bmp_tx;

                internal void Blit(int i, RectangleF dest, bool restore = false)
                {
                    if (!_history_ready)
                    {
                        if (!restore) _screen.DrawBitmap(classicHistory(i), dest, 1, D2D.BitmapInterpolationMode.Linear);
                        return;
                    }
                    for (int y = 0, top = _head; y < Width; top = 0)
                    {
                        int rows = Math.Min(Width - top, Width - y);
                        if (restore)
                            classicHistory(i).CopyFromBitmap(_history[i].Bitmap, new Point(0, y), new Rectangle(0, top, Width, rows));
                        else
                            _screen.DrawBitmap(_history[i].Bitmap,
                                new RectangleF(dest.X, dest.Y + dest.Height * y / Width, dest.Width, dest.Height * rows / Width),
                                1, D2D.BitmapInterpolationMode.Linear, new RectangleF(0, top, Width, rows));
                        y += rows;
                    }
                }

                internal void RestoreHistory()
                {
                    if (!_history_ready) return;
                    for (int i = 0; i < 2; i++) Blit(i, default(RectangleF), true);
                }

                public void Dispose()
                {
                    disposeLayers();
                    foreach (SurfaceLayer layer in _pool) layer.Dispose();
                    foreach (SurfaceLayer layer in _history) layer.Dispose();
                    _vertices.Dispose();
                    _levels.Dispose();
                    _palette.Dispose();
                    Utilities.Dispose(ref _commands);
                    Utilities.Dispose(ref _blend);
                    Utilities.Dispose(ref _raster);
                    Utilities.Dispose(ref _constants);
                    Utilities.Dispose(ref _pixel);
                    Utilities.Dispose(ref _vertex);
                }
            }

            // MW0LGE(ai) Share Classic's layout, hit testing, colours and draw order.
            private void meterLine(RawVector2 a, RawVector2 b, D2D.Brush brush, float width = 1)
            {
                if (_meter_gpu == null) _renderTarget.DrawLine(a, b, brush, width);
                else _meter_gpu.Shape(new Vector4(a.X, a.Y, b.X, b.Y), brush, 1, width);
            }

            private void meterFill(RawRectangleF box, D2D.Brush brush)
            {
                if (_meter_gpu == null) _renderTarget.FillRectangle(box, brush);
                else if (box.Right > box.Left && box.Bottom > box.Top)
                    _meter_gpu.Shape(new Vector4(box.Left, box.Top, box.Right, box.Bottom), brush, 0);
            }

            private void meterDisc(D2D.Ellipse circle, D2D.Brush brush, float width = 0)
            {
                if (_meter_gpu == null)
                {
                    if (width > 0) _renderTarget.DrawEllipse(circle, brush, width);
                    else _renderTarget.FillEllipse(circle, brush);
                    return;
                }
                _meter_gpu.Shape(new Vector4(circle.Point.X - circle.RadiusX, circle.Point.Y - circle.RadiusY,
                    circle.Point.X + circle.RadiusX, circle.Point.Y + circle.RadiusY), brush, 2, width);
            }
        }
    }
}

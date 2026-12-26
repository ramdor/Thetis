/*  DisplayD3DDensity.cs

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

// MW0LGE(ai) Density uses the existing calibrated panadapter samples. No second FFT or CPU image.
namespace Thetis
{
    using System;
    using System.Threading;
    using SharpDX;
    using SharpDX.Direct3D11;
    using SharpDX.DXGI;
    using SharpDX.Mathematics.Interop;

    partial class Display
    {
        // Eight equally spaced sRGB stops. Setup previews these same rows.
        internal static readonly int[][] DpxPalettes =
        {
            new[] { 0x323fbd, 0x147dff, 0x00e4ff, 0x00df91, 0x75ef36, 0xffed39, 0xff861b, 0xff2921 },
            new[] { 0x462480, 0x76239c, 0xbf2580, 0xe83b4d, 0xff7726, 0xffb22e, 0xffe477, 0xfffce9 },
            new[] { 0x273079, 0x354fc0, 0x1673ee, 0x009cff, 0x00caef, 0x3de5e5, 0x97f5f5, 0xffffff },
            new[] { 0x005034, 0x007443, 0x009b4c, 0x00c153, 0x20e45c, 0x5bf376, 0x9eff99, 0xe5ffcf },
            new[] { 0x682612, 0x983408, 0xc34500, 0xe76700, 0xff9512, 0xffbb31, 0xffdf69, 0xfff8c3 },
            new[] { 0x414141, 0x5e5e5e, 0x797979, 0x949494, 0xafafaf, 0xcacaca, 0xe5e5e5, 0xffffff }
        };

        internal sealed class DpxSettings
        {
            internal int Mode, Palette, Spread, Revision;
            internal float HalfLife, Exposure, Cutoff, Opacity;
            internal bool Glow, Hold;
        }

        private static readonly DpxSettings[] _dpx_settings = new DpxSettings[3];
        private static readonly int[] _dpx_spectra = new int[3];
        private static volatile string _dpx_error;
        internal static string DpxError => _dpx_error;
        internal static void RetryDpx() => _dpx_error = null;
        internal static int DpxSpectra(int index) => Volatile.Read(ref _dpx_spectra[index]);
        internal static DpxSettings GetDpx(int index) => Volatile.Read(ref _dpx_settings[index]);

        // Only the UI publishes new settings. The renderer keeps one consistent snapshot per pane.
        internal static void SetDpx(int index, int mode, int palette, float half_life, int exposure,
            float cutoff, int opacity, int spread, bool glow, bool hold, bool clear)
        {
            DpxSettings old = GetDpx(index);
            bool reset = clear || old == null || old.Mode == 0 || mode == 0; // MW0LGE(ai) Spread only resets the density map.
            Volatile.Write(ref _dpx_settings[index], new DpxSettings
            {
                Mode = Math.Max(0, Math.Min(2, mode)),
                Palette = Math.Max(0, Math.Min(DpxPalettes.Length - 1, palette)),
                HalfLife = Math.Max(0.1f, Math.Min(30, half_life)) * 1000f,
                Exposure = Math.Max(1, Math.Min(1000, exposure)) * 0.01f,
                Cutoff = Math.Max(0, Math.Min(50, cutoff)) * 0.01f,
                Opacity = Math.Max(1, Math.Min(100, opacity)) * 0.01f,
                Spread = Math.Max(0, Math.Min(6, spread)),
                Glow = glow,
                Hold = mode != 0 && hold,
                Revision = (old?.Revision ?? 0) + (reset ? 1 : 0)
            });
        }

        // MW0LGE(ai) The main Pause button displays a snapshot and skips drawing. Exclude
        // that time from every channel's decay, including a receiver hidden behind TX.
        private static double _dpx_pause_start, _dpx_paused_ms;
        private static void pauseDensity(bool paused, double now)
        {
            if (paused) _dpx_pause_start = now;
            else _dpx_paused_ms += now - _dpx_pause_start;
        }

        // MW0LGE(ai) The duplex TX display reads RX1's analyser. All other TX uses the TX analyser.
        internal static bool DpxOwnsPeak(int channel)
        {
            if (channel < 0 || !_use_shaders || _shader_error != null || _dpx_error != null) return false;
            if (channel == 0 && localMox(1) && isRxDuplex(1)) channel = 2;
            int rx = channel == 2 ? (_tx_on_vfob && _rx2_enabled ? 2 : 1) : channel + 1;
            DisplayMode view = rx == 1 ? current_display_mode : current_display_mode_bottom;
            return GetDpx(channel)?.Mode > 0 && (view == DisplayMode.PANADAPTER || view == DisplayMode.PANAFALL ||
                view == DisplayMode.PANASCOPE || view == DisplayMode.SPECTRUM || view == DisplayMode.SPECTRASCOPE);
        }

        private struct DpxFrame
        {
            internal DpxSettings Settings;
            internal bool Fresh, Peak;
            internal int PeakRevision; // MW0LGE(ai) Catch a rapid off/on even while this pane is hidden.
            internal int Channel;
            internal (int rx, int revision, long centre, long low, long high, int top, int bottom,
                float offset, int rate, int step, DSPMode mode, DisplayMode view, bool duplex) Axis;

            internal DpxFrame(int rx, bool tx, bool fresh, long low, long high, int top, int bottom, float offset, int step)
            {
                Channel = tx ? 2 : rx - 1;
                Settings = GetDpx(Channel);
                Fresh = fresh;
                Peak = false;
                PeakRevision = 0;
                Axis = default;
                if (Settings == null || Settings.Mode == 0 || _dpx_error != null)
                {
                    Settings = null;
                    return;
                }
                // MW0LGE(ai) The main Peak control also operates TX. RX2 has its own control.
                SpecHPSDR spec = console.specRX.GetSpecRX(Channel == 1 ? 1 : 0);
                Peak = spec.PeakOn;
                PeakRevision = spec.PeakRevision;
                bool duplex = isRxDuplex(rx);
                long centre = (long)Math.Round((rx == 1 ? m_dCentreFreqRX1 : m_dCentreFreqRX2) * 1e6);
                if (tx && !duplex) centre = (_tx_on_vfob ? vfob_hz : vfoa_hz) + xit_hz;
                int rate = tx && !duplex ? sample_rate_tx : rx == 1 ? sample_rate_rx1 : sample_rate_rx2;
                Axis = (rx, Settings.Revision, centre, low, high, top, bottom, offset, rate, step,
                    rx == 1 ? rx1_dsp_mode : rx2_dsp_mode, rx == 1 ? current_display_mode : current_display_mode_bottom, duplex);
            }
        }

        private sealed partial class ShaderRenderer
        {
            // A held receiver must survive a transmission on the same pane.
            private readonly Density[] _density = { new Density(), new Density(), new Density() };
            private VertexShader _dpx_vs;
            private PixelShader _dpx_ps, _dpx_colour, _dpx_fade;
            private PixelShader _dpx_peak, _dpx_line; // MW0LGE(ai)
            private BlendState _dpx_minimum;
            private SamplerState _dpx_sampler;
            private readonly Input _dpx_ramp = new Input();
            private Format _dpx_format;

            private sealed class Density : IDisposable
            {
                internal readonly Layer Map = new Layer();
                internal ShaderResourceView Read;
                internal readonly Layer Peak = new Layer(); // MW0LGE(ai) One height per sample, independent of density decay.
                internal ShaderResourceView PeakRead;
                internal bool PeakReady;

                internal void ReleasePeak()
                {
                    PeakReady = false;
                    Utilities.Dispose(ref PeakRead);
                    Peak.Dispose();
                }

                internal DpxFrame Previous;
                internal double LastFrame, LastHit, Scale, Total, Reference;

                internal void Create(int width, int height, Format format)
                {
                    Map.Texture = texture(width, height, format, BindFlags.ShaderResource | BindFlags.RenderTarget);
                    Map.View = new RenderTargetView(_device, Map.Texture);
                    Read = new ShaderResourceView(_device, Map.Texture);
                    Map.Width = width;
                    Map.Height = height;
                }

                public void Dispose()
                {
                    ReleasePeak(); // MW0LGE(ai)
                    Utilities.Dispose(ref Read);
                    Map.Dispose();
                    Previous = default;
                }
            }

            private void initDensity()
            {
                if (_dpx_sampler != null) return;
                _dpx_format = (_device.CheckFormatSupport(Format.R32_Float) & FormatSupport.Blendable) != 0
                    ? Format.R32_Float : Format.R16_Float;
                if ((_device.CheckFormatSupport(_dpx_format) & FormatSupport.Blendable) == 0)
                    throw new NotSupportedException("Floating-point blending is unavailable on this adapter.");

                _dpx_vs = new VertexShader(_device, readShader("dpxVS"));
                _dpx_ps = new PixelShader(_device, readShader("dpxPS"));
                _dpx_fade = new PixelShader(_device, readShader("dpxFadePS"));
                _dpx_colour = new PixelShader(_device, readShader("dpxColourPS"));
                int[] colours = new int[8 * DpxPalettes.Length];
                for (int i = 0; i < colours.Length; i++)
                    colours[i] = DpxPalettes[i / 8][i % 8] | unchecked((int)0xff000000);
                _dpx_ramp.Create(8, DpxPalettes.Length, Format.B8G8R8A8_UNorm);
                _device.ImmediateContext.UpdateSubresource(colours, _dpx_ramp.Texture, 0, 8 * 4);
                SamplerStateDescription sampler = SamplerStateDescription.Default();
                sampler.Filter = SharpDX.Direct3D11.Filter.MinMagLinearMipPoint;
                sampler.AddressU = sampler.AddressV = sampler.AddressW = TextureAddressMode.Clamp;
                _dpx_sampler = new SamplerState(_device, sampler);
            }

            private void releaseDensity()
            {
                foreach (Density density in _density) density.Dispose();
                Utilities.Dispose(ref _dpx_sampler);
                _dpx_ramp.Dispose();
                Utilities.Dispose(ref _dpx_vs);
                Utilities.Dispose(ref _dpx_ps);
                Utilities.Dispose(ref _dpx_fade);
                Utilities.Dispose(ref _dpx_colour);
                Utilities.Dispose(ref _dpx_peak); // MW0LGE(ai)
                Utilities.Dispose(ref _dpx_line);
                Utilities.Dispose(ref _dpx_minimum);
            }

            // Drop inactive panes, including when the user switches to a waterfall or scope alone.
            internal void CheckDensity()
            {
                if (_dpx_sampler == null) return;
                foreach (Density density in _density)
                {
                    if (density.Read == null) continue;
                    int rx = density.Previous.Axis.rx;
                    DisplayMode view = rx == 1 ? current_display_mode : current_display_mode_bottom;
                    if ((rx == 2 && !_rx2_enabled) || view != density.Previous.Axis.view ||
                        GetDpx(density.Previous.Channel)?.Mode == 0 || !console.PowerOn)
                        density.Dispose();
                }
            }

            // MW0LGE(ai) Smaller screen Y means stronger signal. The GPU keeps the minimum
            // across fresh spectra in a one-row target, without reading it back to the CPU.
            private void updateDpxPeak(Density density, Pane pane, DpxFrame frame, bool reset, bool add, ref Parameters values)
            {
                if (!frame.Peak)
                {
                    if (density.PeakRead != null) density.ReleasePeak();
                    return;
                }
                if (reset || frame.PeakRevision != density.Previous.PeakRevision) density.PeakReady = false;
                if (!add) return;
                if (_dpx_minimum == null)
                {
                    _dpx_peak = new PixelShader(_device, readShader("dpxPeakPS"));
                    _dpx_line = new PixelShader(_device, readShader("dpxLinePS"));
                    BlendStateDescription blend = BlendStateDescription.Default();
                    blend.RenderTarget[0].IsBlendEnabled = true;
                    blend.RenderTarget[0].SourceBlend = blend.RenderTarget[0].DestinationBlend = BlendOption.One;
                    blend.RenderTarget[0].BlendOperation = BlendOperation.Minimum;
                    _dpx_minimum = new BlendState(_device, blend);
                }
                if (density.PeakRead == null)
                {
                    density.Peak.Texture = texture(pane.Target.Width, 1, _dpx_format, BindFlags.RenderTarget | BindFlags.ShaderResource);
                    density.Peak.View = new RenderTargetView(_device, density.Peak.Texture);
                    density.PeakRead = new ShaderResourceView(_device, density.Peak.Texture);
                }
                beginLayer(density.Peak, _waterfall_vs, _dpx_peak, ref values);
                _commands.Rasterizer.SetViewport(0, 0, values.Size.Z, 1);
                _commands.OutputMerger.SetBlendState(density.PeakReady ? _dpx_minimum : null);
                _commands.PixelShader.SetShaderResource(0, pane.Levels.View);
                _commands.Draw(3, 0);
                density.PeakReady = true;
            }

            // MW0LGE(ai) Draw last, so the optional live trace cannot obscure the white peak line.
            private void drawDpxPeak(Pane pane, int channel, ref Parameters trace)
            {
                Density density = _density[channel];
                if (!density.PeakReady) return;
                Parameters line = new Parameters { Size = trace.Size, Style = new Vector4(1, trace.Style.Y, 0, 0) };
                beginLayer(pane.Target, _spectrum_vs, _dpx_line, ref line);
                _commands.Rasterizer.SetViewport(0, 0, pane.Target.Width, pane.Target.Height);
                _commands.VertexShader.SetShaderResource(0, density.PeakRead);
                _commands.OutputMerger.SetBlendState(_blend);
                _commands.DrawInstanced(4, (int)line.Size.Z * 3, 0, 0);
            }

            // Only touched columns receive new hits. A common scale decays the entire map in real time.
            // Fold it into the map once every four half-lives to keep additive blending well conditioned.
            private bool drawDensity(Pane pane, DpxFrame frame, ref Parameters trace)
            {
                Density density = _density[frame.Channel];
                DpxSettings options = frame.Settings;
                if (options == null || !console.PowerOn)
                {
                    if (density.Read != null) density.Dispose();
                    return false;
                }
                try
                {
                    initDensity();
                    int width = pane.Target.Width, height = pane.Target.Height;
                    if (density.Read != null && (density.Map.Width != width || density.Map.Height != height))
                        density.Dispose();
                    double now = (_paused_display ? _dpx_pause_start : m_dElapsedFrameStart) - _dpx_paused_ms;
                    bool new_axis = density.Read == null || density.Previous.Axis != frame.Axis || now < density.LastFrame;
                    bool reset = new_axis || density.Previous.Settings.Spread != options.Spread; // MW0LGE(ai)
                    if (density.Read == null) density.Create(width, height, _dpx_format);
                    bool held = options.Hold || (!reset && density.Previous.Settings.Hold);
                    double elapsed = reset || held ? 0 : now - density.LastFrame;
                    double decay = Math.Exp(-0.6931471805599453 * elapsed / options.HalfLife);
                    if (reset || decay < 0.000001)
                    {
                        _commands.ClearRenderTargetView(density.Map.View, new RawColor4(0, 0, 0, 0));
                        density.Scale = 1;
                        density.Total = 0;
                        density.Reference = 8;
                        density.LastHit = double.NaN;
                    }
                    density.Scale *= decay;
                    density.Total *= decay;
                    bool fold = density.Scale < 0.0625;
                    float factor = fold ? (float)density.Scale : 1;
                    if (fold) density.Scale = 1;
                    bool add = frame.Fresh && !_paused_display && !options.Hold && now != density.LastHit;
                    if (add)
                    {
                        density.LastHit = now;
                        density.Total += 1;
                        density.Reference = Math.Max(8, density.Total);
                        Interlocked.Increment(ref _dpx_spectra[frame.Channel]);
                    }
                    // MW0LGE(ai) Hold freezes just the density map. Main Pause freezes everything.
                    updateDpxPeak(density, pane, frame, new_axis, frame.Fresh && !_paused_display, ref trace);
                    density.Previous = frame;
                    density.LastFrame = now;

                    Parameters values = new Parameters
                    {
                        Size = trace.Size,
                        Style = new Vector4(options.Spread, (float)(1 / density.Scale), factor, options.Glow ? 1 : 0),
                        Colour = new Vector4((float)(options.Exposure * density.Scale / density.Reference),
                            options.Cutoff, options.Opacity, (options.Palette + 0.5f) / DpxPalettes.Length)
                    };
                    if (fold || add)
                    {
                        beginLayer(density.Map, _dpx_vs, _dpx_ps, ref values);
                        _commands.Rasterizer.SetViewport(0, 0, width, height);
                        _commands.OutputMerger.SetBlendState(_blend);
                        if (fold)
                        {
                            _commands.VertexShader.Set(_waterfall_vs);
                            _commands.PixelShader.Set(_dpx_fade);
                            _commands.Draw(3, 0);
                            _commands.VertexShader.Set(_dpx_vs);
                            _commands.PixelShader.Set(_dpx_ps);
                        }
                        if (add)
                        {
                            _commands.VertexShader.SetShaderResource(0, pane.Levels.View);
                            _commands.DrawInstanced(4, (int)trace.Size.Z, 0, 0);
                        }
                    }

                    // Overwrite the transparent spectrum layer, leaving the grid and waterfall alone.
                    beginLayer(pane.Target, _waterfall_vs, _dpx_colour, ref values);
                    _commands.Rasterizer.SetViewport(0, 0, width, height);
                    _commands.OutputMerger.SetBlendState(null);
                    _commands.PixelShader.SetShaderResource(1, density.Read);
                    _commands.PixelShader.SetShaderResource(2, _dpx_ramp.View);
                    _commands.PixelShader.SetSampler(0, _dpx_sampler);
                    _commands.Draw(3, 0);
                    return true;
                }
                catch (Exception ex)
                {
                    _dpx_error = ex.Message;
                    System.Diagnostics.Trace.WriteLine("DPX disabled. " + ex);
                    releaseDensity();
                    return false;
                }
            }
        }
    }
}

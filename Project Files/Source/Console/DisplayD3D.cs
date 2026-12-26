/*  DisplayD3D.cs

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

// MW0LGE(ai) Optional Direct3D 11 layers. Classic owns the device, overlays, pacing and Present.
namespace Thetis
{
    using System;
    using System.IO;
    using System.Windows.Forms;
    using SharpDX;
    using SharpDX.Direct3D;
    using SharpDX.Direct3D11;
    using SharpDX.DXGI;
    using D2D = SharpDX.Direct2D1;
    using DeviceContext = SharpDX.Direct3D11.DeviceContext;
    using Buffer = SharpDX.Direct3D11.Buffer;

    public partial class Setup
    {
        private void initRendererSelection()
        {
            initDensityControls(); // MW0LGE(ai)
            comboDisplayRenderer.SelectedIndex = 0;
            comboDisplayRenderer.SelectedIndexChanged += (s, e) => Display.UseShaders = comboDisplayRenderer.SelectedIndex == 1;
            toolTip1.SetToolTip(comboDisplayRenderer, "Classic uses the original display. Shaders use the graphics card to draw the panadapter, waterfall and meter containers. You can switch back at any time.");
            const string waterfall_help = "Sets the time between waterfall lines using the selected FPS. If new spectrum data arrives more slowly, the waterfall waits for it.";
            toolTip1.SetToolTip(udDisplayWaterfallUpdatePeriod, waterfall_help);
            toolTip1.SetToolTip(udRX2DisplayWaterfallUpdatePeriod, waterfall_help);
            void update()
            {
                string error = Display.ShaderError;
                string text = error != null ? "Using Classic instead" : Display.ShadersActive ? "Shaders active" :
                    Display.UseShaders ? "Waiting for display" : "Classic active";
                // MW0LGE(ai) A single meter can fall back while the main display continues using shaders.
                string warning = console == null ? null : MeterManager.RendererWarning;
                string help = error ?? "The renderer currently used by the main display.";
                if (warning != null)
                {
                    text += Environment.NewLine + "Meter warning";
                    help += Environment.NewLine + warning;
                }
                if (lblRendererStatus.Text != text) lblRendererStatus.Text = text;
                if (toolTip1.GetToolTip(lblRendererStatus) != help) toolTip1.SetToolTip(lblRendererStatus, help);
            }
            tmrDisplayRenderer.Tick += (s, e) => update();
            grpDisplayDriverEngine.VisibleChanged += (s, e) =>
            {
                tmrDisplayRenderer.Enabled = grpDisplayDriverEngine.Visible || tpDisplayDPX.Visible; // MW0LGE(ai)
                if (tmrDisplayRenderer.Enabled) update();
            };
            update();
        }
    }

    partial class Display
    {
        private static volatile bool _use_shaders;
        // MW0LGE(ai) Idle containers also observe an off/on toggle between frames.
        private static int _shader_generation;
        internal static int ShaderGeneration => System.Threading.Volatile.Read(ref _shader_generation);
        private static volatile string _shader_error;
        private static volatile ShaderRenderer _shaders;
        internal static bool UseShaders
        {
            get => _use_shaders;
            set
            {
                if (_use_shaders == value) return;
                _use_shaders = value;
                System.Threading.Interlocked.Increment(ref _shader_generation);
                _shader_error = null;
                _dpx_error = null; // MW0LGE(ai) Retry optional resources after switching engines.
            }
        }
        internal static bool ShadersActive => _shaders != null;
        internal static string ShaderError => _shader_error;

        private static void prepareRenderer()
        {
            // Switch only between frames while holding _objDX2Lock.
            if (!_use_shaders)
            {
                if (_shaders != null) releaseShaders(true);
                return;
            }
            if (_shaders != null)
            {
                _shaders.CheckDensity(); // MW0LGE(ai)
                return;
            }
            if (_shader_error != null) return;
            try
            {
                ShaderRenderer renderer = new ShaderRenderer();
                try { renderer.Initialize(); }
                catch { renderer.Dispose(); throw; }
                _shaders = renderer;
            }
            catch (Exception ex) { shaderFailure(ex); }
        }

        private static void shaderFailure(Exception ex)
        {
            _shader_error = ex.Message;
            System.Diagnostics.Trace.WriteLine("Direct3D renderer falling back to Classic. " + ex);
            releaseShaders(true);
        }

        private static void releaseShaders(bool preserve)
        {
            ShaderRenderer renderer = _shaders;
            _shaders = null;
            if (renderer == null) return;
            if (preserve)
            {
                renderer.ReleaseHistory(1);
                renderer.ReleaseHistory(2);
            }
            renderer.Dispose();
        }

        private sealed partial class ShaderRenderer : IDisposable
        {
            private DeviceContext _commands;
            private VertexShader _spectrum_vs, _waterfall_vs;
            private PixelShader _spectrum_ps, _waterfall_ps, _clear_ps;
            private Buffer _constants;
            private RasterizerState _raster;
            private BlendState _blend;
            private readonly Pane[] _panes = { new Pane(), new Pane() };
            private readonly History[] _history = { new History(), new History() };

            private struct Parameters
            {
                internal Vector4 Size, Style, Colour;
            }

            private static byte[] readShader(string name)
            {
                using (Stream stream = typeof(Display).Assembly.GetManifestResourceStream("Thetis.Shaders." + name + ".cso"))
                {
                    if (stream == null) throw new InvalidDataException("Missing display shader " + name);
                    using (BinaryReader reader = new BinaryReader(stream)) return reader.ReadBytes((int)stream.Length);
                }
            }

            internal void Initialize()
            {
                if (_device.FeatureLevel < FeatureLevel.Level_10_0)
                    throw new NotSupportedException("The graphics adapter needs Direct3D feature level 10.0 or higher.");
                // Isolate state from Direct2D, including when it flushes during BeginDraw.
                _commands = new DeviceContext(_device);
                _spectrum_vs = new VertexShader(_device, readShader("spectrumVS"));
                _spectrum_ps = new PixelShader(_device, readShader("spectrumPS"));
                _waterfall_vs = new VertexShader(_device, readShader("waterfallVS"));
                _waterfall_ps = new PixelShader(_device, readShader("waterfallPS"));
                _clear_ps = new PixelShader(_device, readShader("clearPS"));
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

            private void beginLayer(Layer target, VertexShader vs, PixelShader ps, ref Parameters values)
            {
                _commands.OutputMerger.SetTargets(target.View);
                _commands.Rasterizer.State = _raster;
                _commands.InputAssembler.PrimitiveTopology = PrimitiveTopology.TriangleStrip;
                _commands.UpdateSubresource(ref values, _constants);
                _commands.VertexShader.Set(vs);
                _commands.VertexShader.SetConstantBuffer(0, _constants);
                _commands.PixelShader.Set(ps);
                _commands.PixelShader.SetConstantBuffer(0, _constants);
            }

            private void submit()
            {
                using (CommandList batch = _commands.FinishCommandList(false))
                    _device.ImmediateContext.ExecuteCommandList(batch, true);
            }

            private static Texture2D texture(int width, int height, Format format, BindFlags flags)
            {
                return new Texture2D(_device, new Texture2DDescription
                {
                    Width = width, Height = height, Format = format, BindFlags = flags,
                    ArraySize = 1, MipLevels = 1, SampleDescription = new SampleDescription(1, 0)
                });
            }

            // The shared bitmap is a view of the same GPU surface. No staging texture or CPU readback.
            private sealed class Layer : IDisposable
            {
                internal Texture2D Texture;
                internal RenderTargetView View;
                internal D2D.Bitmap Bitmap;
                internal int Width, Height;

                internal void Create(int width, int height)
                {
                    Width = width;
                    Height = height;
                    const Format format = Format.B8G8R8A8_UNorm;
                    Texture = texture(width, height, format, BindFlags.RenderTarget | BindFlags.ShaderResource);
                    View = new RenderTargetView(_device, Texture);
                    using (Surface surface = Texture.QueryInterface<Surface>())
                        Bitmap = new D2D.Bitmap(_d2dRenderTarget, surface, new D2D.BitmapProperties(
                            new D2D.PixelFormat(format, ALPHA_MODE), _d2dRenderTarget.DotsPerInch.Width, _d2dRenderTarget.DotsPerInch.Height));
                }

                public void Dispose()
                {
                    Width = Height = 0; // MW0LGE(ai) Recreate the shared view even on a same-size target reset.
                    Utilities.Dispose(ref Bitmap);
                    Utilities.Dispose(ref View);
                    Utilities.Dispose(ref Texture);
                }
            }

            private sealed class Input : IDisposable
            {
                internal Texture2D Texture;
                internal ShaderResourceView View;
                internal void Create(int width, int height, Format format)
                {
                    Texture = texture(width, height, format, BindFlags.ShaderResource);
                    View = new ShaderResourceView(_device, Texture);
                }

                public void Dispose()
                {
                    Utilities.Dispose(ref View);
                    Utilities.Dispose(ref Texture);
                }
            }

            // MW0LGE(ai) Resize changes the Direct2D target, but keeps the D3D device and shaders.
            internal void ReleaseTargets(int width)
            {
                EndTiming();
                foreach (Density density in _density) density.Dispose(); // MW0LGE(ai)
                for (int i = 0; i < _panes.Length; i++)
                {
                    _panes[i].Dispose();
                    if (_history[i].Target.Width == width) ReleaseHistory(i + 1);
                    else _history[i].Dispose();
                }
            }

            public void Dispose()
            {
                EndTiming();
                releaseTiming();
                releaseDensity(); // MW0LGE(ai)
                Utilities.Dispose(ref _commands);
                foreach (Pane pane in _panes) pane.Dispose();
                foreach (History history in _history) history.Dispose();
                Utilities.Dispose(ref _constants);
                Utilities.Dispose(ref _blend);
                Utilities.Dispose(ref _raster);
                Utilities.Dispose(ref _spectrum_vs);
                Utilities.Dispose(ref _spectrum_ps);
                Utilities.Dispose(ref _waterfall_vs);
                Utilities.Dispose(ref _waterfall_ps);
                Utilities.Dispose(ref _clear_ps);
            }
        }
    }
}

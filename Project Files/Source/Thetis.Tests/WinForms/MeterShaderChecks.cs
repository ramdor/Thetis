/*  MeterShaderChecks.cs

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

// MW0LGE(ai) Compare complete containers on an off-screen device. No radio, window or user data.
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Diagnostics;
using System.Reflection;
using System.Threading;
using System.Windows.Forms;
using D2D = SharpDX.Direct2D1;
using D3D = SharpDX.Direct3D11;
using DX = SharpDX.DXGI;
using Radio = Thetis.Console;
using Bar = Thetis.PrettyTrackBar;
using MT = Thetis.MeterType;

internal static partial class SliderChecks
{
    private static void shaders(bool enabled)
    {
        typeof(Radio).Assembly.GetType("Thetis.Display").GetProperty("UseShaders", _flags).SetValue(null, enabled, null);
    }

    private static byte[] image(D3D.Device device, D3D.Texture2D target)
    {
        D3D.Texture2DDescription desc = target.Description;
        desc.Usage = D3D.ResourceUsage.Staging;
        desc.CpuAccessFlags = D3D.CpuAccessFlags.Read;
        desc.BindFlags = D3D.BindFlags.None;
        using (D3D.Texture2D read = new D3D.Texture2D(device, desc))
        {
            D3D.DeviceContext context = device.ImmediateContext;
            context.CopyResource(target, read);
            SharpDX.DataBox map = context.MapSubresource(read, 0, D3D.MapMode.Read, D3D.MapFlags.None);
            byte[] bytes = new byte[desc.Width * desc.Height * 4];
            for (int y = 0; y < desc.Height; y++)
                System.Runtime.InteropServices.Marshal.Copy(map.DataPointer + y * map.RowPitch, bytes, y * desc.Width * 4, desc.Width * 4);
            context.UnmapSubresource(read, 0);
            return bytes;
        }
    }

    private sealed class Scene : IDisposable
    {
        private readonly Panel _panel;
        private readonly D2D.Factory _factory;
        private readonly D3D.Texture2D _target;
        private readonly D2D.RenderTarget _screen;
        private readonly D3D.Device _device;
        internal readonly object Meter, Renderer;
        private readonly object[] _args = { 0 };

        private readonly System.Collections.Generic.List<object> _moving = new System.Collections.Generic.List<object>();
        private readonly object _history;

        internal void Animate(int frame)
        {
            float level = -84f + 32f * (float)Math.Sin(frame * .19);
            foreach (object item in _moving)
                item.GetType().GetProperty("Value").SetValue(item, item.GetType().Name == "clsRotatorItem" ? 120f + level : level, null);
            if (_history != null) call(_history, "addReading", 0, level);
        }

        internal Scene(D3D.Device device, Radio radio, int width, int height, params MT[] items)
        {
            _device = device;
            _panel = new Panel { Size = new Size(width, height) };
            Meter = create("clsMeter", 1, "shader", 1f, 1f);
            set(Meter, "_rx_spectrum_grid_min", -140);
            set(Meter, "_rx_spectrum_grid_max", -40);
            set(Meter, "_rx_waterfall_min", -140);
            set(Meter, "_rx_waterfall_max", -40);
            set(Meter, "_filter_max_width", 10000);
            set(Meter, "_filter_vfoa_low", 100);
            set(Meter, "_filter_vfoa_high", 2800);
            for (int index = 0; index < items.Length; index++)
            {
                object group = create("clsItemGroup");
                group.GetType().GetProperty("MeterType").SetValue(group, items[index], null);
                group.GetType().GetProperty("Order").SetValue(group, index, null);
                if (items[index] == MT.SLIDER) call(Meter, "addSlider", new object[] { null });
                else call(Meter, "AddMeter", items[index], group);
            }
            call(Meter, "Rebuild");
            foreach (object item in (System.Collections.IEnumerable)Meter.GetType().GetProperty("SortedMeterItemsForZOrder").GetValue(Meter, null))
            {
                switch (item.GetType().Name)
                {
                    case "clsBarItem":
                    case "clsNeedleItem":
                    case "clsMagicEyeItem":
                    case "clsRotatorItem":
                        _moving.Add(item);
                        break;
                    case "clsHistoryItem":
                        _history = item;
                        for (int n = 0; n < 512; n++) call(item, "addReading", 0, -84f + 30f * (float)Math.Sin(n * .11));
                        break;
                }
            }
            Animate(2);
            Renderer = create("DXRenderer", "shader", 1, _panel, radio, Meter, null);
            D3D.Texture2DDescription desc = new D3D.Texture2DDescription {
                Width = width, Height = height, ArraySize = 1, MipLevels = 1, Format = DX.Format.B8G8R8A8_UNorm,
                SampleDescription = new DX.SampleDescription(1, 0), BindFlags = D3D.BindFlags.RenderTarget
            };
            _factory = new D2D.Factory();
            _target = new D3D.Texture2D(device, desc);
            using (DX.Surface surface = _target.QueryInterface<DX.Surface>())
                _screen = new D2D.RenderTarget(_factory, surface,
                    new D2D.RenderTargetProperties(new D2D.PixelFormat(desc.Format, D2D.AlphaMode.Premultiplied)));
            set(Renderer, "_renderTarget", _screen);
            set(Renderer, "_device", device);
            set(Renderer, "_factory", _factory);
            set(Renderer, "_bDXSetup", true);
            set(Renderer, "_delta_time_ms", 20.0);
            set(Renderer, "_pixels_per_point_width", 96f / 72f);
            set(Renderer, "_pixels_per_point_height", 96f / 72f);
            call(Renderer, "buildDXFonts");
            call(Renderer, "setupAliasing");
            if (Array.IndexOf(items, MT.FILTER_DISPLAY) >= 0)
            {
                foreach (string field in new string[] { "_filter_display_waterfall_bmp", "_filter_display_waterfall_bmp_tx" })
                {
                    D2D.Bitmap bmp = new D2D.Bitmap(_screen, new SharpDX.Size2(1024, 1024),
                        new D2D.BitmapProperties(new D2D.PixelFormat(desc.Format, D2D.AlphaMode.Premultiplied)));
                    bmp.CopyFromMemory(new byte[1024 * 1024 * 4], 4096);
                    set(Renderer, field, bmp);
                }
                object filter = Item(MT.FILTER_DISPLAY, "FILTER_DISPLAY");
                float[] data = (float[])get(filter, "_spec_data");
                for (int i = 0; i < data.Length; i++) data[i] = -95 + (float)Math.Sin(i * .03) * 20 + (i % 57 == 0 ? 35 : 0);
                set(filter, "_waterfall_frame_interval", 1);
                _manager.GetField("_power", _flags).SetValue(null, true);
            }
        }

        internal object Item(MT type, string name)
        {
            Type item_type = _manager.GetNestedType("clsMeterItem", _flags).GetNestedType("MeterItemType", _flags);
            return call(Meter, "GetMeterItem", type, 0, Enum.Parse(item_type, name));
        }

        internal object Gpu { get { return get(Renderer, "_meter_gpu"); } }
        internal byte[] Image() { return image(_device, _target); }

        internal void Draw(bool enabled)
        {
            shaders(enabled);
            call(Renderer, "prepareMeterRenderer");
            check((Gpu != null) == enabled, "Renderer selection " + get(Renderer, "_meter_shader_error"));
            _screen.BeginDraw();
            _screen.Transform = SharpDX.Matrix3x2.Translation(.5f, .5f);
            _screen.Clear(new SharpDX.Mathematics.Interop.RawColor4(0, 0, 0, 1));
            call(Renderer, "drawMeters", _args);
            _screen.EndDraw();
            if (enabled) call(Gpu, "Presented", true);
        }

        public void Dispose()
        {
            call(Renderer, "releaseMeterShaders", false);
            foreach (string field in new string[] { "_filter_display_waterfall_bmp", "_filter_display_waterfall_bmp_tx" })
            {
                IDisposable bmp = get(Renderer, field) as IDisposable;
                if (bmp != null) bmp.Dispose();
            }
            call(Renderer, "RemoveAllDXImages"); // MW0LGE(ai) Release artwork uploaded by the skin tests.
            call(Renderer, "releaseDXFonts");
            call(Renderer, "releaseDXResources");
            set(Renderer, "_bDXSetup", false);
            _screen.Dispose();
            _target.Dispose();
            _factory.Dispose();
            _panel.Dispose();
            call(Meter, "RemoveAllMeterTypes", true);
            _manager.GetField("_power", _flags).SetValue(null, false);
            shaders(false);
        }
    }

    private static void compareScene(D3D.Device device, Radio radio, params MT[] items)
    {
        using (Scene scene = new Scene(device, radio, 400, 480, items))
        {
            if (items[0] == MT.CLOCK && DateTime.Now.Millisecond >= 800) System.Threading.Thread.Sleep(210);
            if (items[0] == MT.MIC || items[0] == MT.PWR) set(scene.Meter, "_mox", true);
            if (items[0] == MT.FILTER_DISPLAY) _manager.GetField("_power", _flags).SetValue(null, false);
            scene.Draw(false);
            byte[] expected = scene.Image();
            scene.Draw(true);
            scene.Draw(true);
            byte[] actual = scene.Image();
            long difference = 0, light = 0;
            for (int i = 0; i < actual.Length; i++) if (i % 4 != 3)
            {
                difference += Math.Abs(actual[i] - expected[i]);
                light += expected[i];
            }
            Console.WriteLine("{0} error {1:F3}%, light {2}, hits {3}", items[0], difference * 100.0 / Math.Max(1, light), light, get(scene.Gpu, "Hits"));
            // The integrated RGB difference includes the edges of antialiased lines.
            check(light > 0 && difference < light * .03, "Visual comparison " + items[0]);
            if (items[0] == MT.ROTATOR || items[0] == MT.SIGNAL_STRENGTH || items[0] == MT.MAGIC_EYE)
            {
                scene.Animate(18);
                scene.Draw(true);
                check(!System.Linq.Enumerable.SequenceEqual(actual, scene.Image()), "Stale reading " + items[0]);
            }
            scene.Draw(false);
        }
    }

    private static void historyCheck(Scene scene)
    {
        object filter = scene.Item(MT.FILTER_DISPLAY, "FILTER_DISPLAY");
        object renderer = scene.Renderer;
        object gpu = scene.Gpu;
        Type mode = get(filter, "_display_mode").GetType();
        set(filter, "_display_mode", Enum.Parse(mode, "WATERFALL"));
        set(filter, "_use_greyscale", false);
        Type palette = get(filter, "_waterfall_palette").GetType();
        Color[] colours = new Color[101];
        for (int i = 0; i < colours.Length; i++) colours[i] = Color.Red;
        filter.GetType().GetMethod("WaterfallRXGradient", new Type[] { typeof(Color[]) }).Invoke(filter, new object[] { colours });
        for (int i = 0; i < colours.Length; i++) colours[i] = Color.Blue;
        filter.GetType().GetMethod("WaterfallTXGradient", new Type[] { typeof(Color[]) }).Invoke(filter, new object[] { colours });
        foreach (object scheme in Enum.GetValues(palette))
        {
            if (scheme.ToString() == "NONE") continue;
            set(filter, "_waterfall_palette", scheme);
            check((bool)call(gpu, "Advance", filter), "Missing palette " + scheme);
        }
        set(filter, "_waterfall_palette", Enum.Parse(palette, "CUSTOM"));
        // MW0LGE(ai) Fill a complete ring so the last two rows straddle the real wrap.
        int rows = (int)get(gpu, "_head") - 1;
        if (rows < 0) rows += 1024;
        for (int i = 0; i < rows; i++)
        {
            set(filter, "_mox", i % 2 == 0);
            check((bool)call(gpu, "Advance", filter), "Filling the waterfall");
        }
        check((int)get(gpu, "_head") == 1, "Waterfall did not reach the wrap boundary");
        set(filter, "_mox", false);
        check((bool)call(gpu, "Advance", filter), "RX row");
        set(filter, "_mox", true);
        check((bool)call(gpu, "Advance", filter), "TX row");
        check((int)get(gpu, "_head") == 1023, "Circular row index");
        hiddenSwitch(scene, false); // MW0LGE(ai) Verify the restored pixels after a hidden switch.
        D2D.RenderTarget screen = (D2D.RenderTarget)get(renderer, "_renderTarget");
        screen.BeginDraw();
        screen.Transform = SharpDX.Matrix3x2.Identity;
        screen.Clear(new SharpDX.Mathematics.Interop.RawColor4(0, 0, 0, 1));
        foreach (string field in new string[] { "_filter_display_waterfall_bmp", "_filter_display_waterfall_bmp_tx" })
            screen.DrawBitmap((D2D.Bitmap)get(renderer, field), new SharpDX.RectangleF(0,0,64,2), 1,
                D2D.BitmapInterpolationMode.NearestNeighbor, new SharpDX.RectangleF(0,0,64,2));
        screen.EndDraw();
        byte[] data = scene.Image();
        check((BitConverter.ToInt32(data, 0) & 0xffffff) == 0x0000ff &&
            (BitConverter.ToInt32(data, 400 * 4) & 0xffffff) == 0xff0000, "Wrapped TX / RX history transfer");
        Console.WriteLine("Seven palettes, RX and TX row wrap, transparent opposite row and Classic restoration passed");
    }

    // MW0LGE(ai) A palette cache hit, a rebuild and a renderer change must each advance AGC once.
    private static void waterfallAgc(D3D.Device device, Radio radio)
    {
        Type display = typeof(Radio).Assembly.GetType("Thetis.Display");
        for (int rx = 1; rx <= 2; rx++)
        using (Scene scene = new Scene(device, radio, 320, 320, MT.FILTER_DISPLAY))
        {
            set(scene.Renderer, "_rx", rx);
            set(scene.Meter, "_rx", rx);
            object filter = scene.Item(MT.FILTER_DISPLAY, "FILTER_DISPLAY");
            set(filter, "_display_mode", Enum.Parse(get(filter, "_display_mode").GetType(), "WATERFALL"));
            set(filter, "_use_greyscale", false);
            set(filter, "_spec_raw_min", -130f);
            Color[] gradient = new Color[101];
            for (int i = 0; i < gradient.Length; i++) gradient[i] = Color.FromArgb(i, i, i);
            filter.GetType().GetMethod("WaterfallRXGradient", new Type[] { typeof(Color[]) }).Invoke(filter, new object[] { gradient });
            FieldInfo agc = display.GetField("rx" + rx + "_waterfall_agc", _flags);
            object old = agc.GetValue(null);
            agc.SetValue(null, true);
            try
            {
                foreach (object palette in Enum.GetValues(get(filter, "_waterfall_palette").GetType()))
                {
                    if (palette.ToString() == "NONE") continue;
                    set(filter, "_waterfall_palette", palette);
                    set(filter, "_waterfall_min_agc_rx", -80f);
                    float expected = -80f;
                    foreach (bool enabled in new bool[] { false, true, true, true, false })
                    {
                        scene.Draw(enabled);
                        expected = expected * .6f - 52f;
                        check(Math.Abs((float)get(filter, "_waterfall_min_agc_rx") - expected) < .001f,
                            "MiniSpec AGC on RX" + rx + " " + palette + " expected " + expected);
                    }
                }
            }
            finally { agc.SetValue(null, old); }
        }
        Console.WriteLine("RX1 and RX2 waterfall AGC matched on all palettes across Classic and Shaders");
    }

    private static void s9Change(D3D.Device device, Radio radio)
    {
        for (int rx = 1; rx <= 2; rx++)
        foreach (MT type in new MT[] { MT.MAGIC_EYE, MT.ANANMM, MT.SIGNAL_TEXT, MT.SIGNAL_STRENGTH })
        using (Scene scene = new Scene(device, radio, 300, 350, type))
        {
            FieldInfo above = _manager.GetField("_rx" + rx + "VHForAbove", _flags);
            object previous = above.GetValue(null);
            set(scene.Meter, "_rx", rx);
            set(scene.Renderer, "_rx", rx);
            foreach (object item in (System.Collections.IEnumerable)call(scene.Meter, "get_SortedMeterItemsForZOrder"))
            {
                string source = call(item, "get_ReadingSource").ToString();
                if (source == "SIGNAL_STRENGTH" || source == "AVG_SIGNAL_STRENGTH") call(item, "set_Value", -100f);
                if (item.GetType().Name == "clsNeedleItem")
                {
                    call(item, "set_ShowHistory", false);
                    call(item, "set_PeakHold", false);
                }
                if (item.GetType().Name == "clsSignalText") call(item, "set_UpdateInterval", 1000);
            }
            try
            {
                above.SetValue(null, false);
                scene.Draw(true);
                scene.Draw(true);
                byte[] before = scene.Image();
                above.SetValue(null, true);
                check(!(bool)call(scene.Gpu, "CanSleep"), "S9 did not wake " + type);
                scene.Draw(true);
                check(!System.Linq.Enumerable.SequenceEqual(before, scene.Image()), "Stale S9 at a constant level " + type);
                scene.Draw(true);
                byte[] after = scene.Image();
                scene.Draw(false);
                scene.Draw(true);
                check(System.Linq.Enumerable.SequenceEqual(after, scene.Image()), "S9 differs after switch " + type);
            }
            finally { above.SetValue(null, previous); }
        }
        Console.WriteLine("RX1 and RX2 S9 changes at constant input passed for eye, needle, text and bar");
    }

    // MW0LGE(ai) A fast bar keeps the slow text layer cached between samples.
    private static void clearSignalPeak(D3D.Device device, Radio radio)
    {
        using (Scene scene = new Scene(device, radio, 360, 480, MT.SIGNAL_TEXT, MT.SIGNAL_STRENGTH))
        {
            object item = scene.Item(MT.SIGNAL_TEXT, "SIGNAL_TEXT_DISPLAY");
            call(item, "set_UpdateInterval", 3000);
            call(item, "set_ShowPeakValue", true);
            call(item, "set_HistoryDuration", 9000);
            call(item, "set_AttackRatio", 1f);
            call(item, "set_DecayRatio", 1f);
            call(scene.Meter, "UpdateIntervals");
            List<Thetis.Reading> used = new List<Thetis.Reading>();
            foreach (float level in new float[] { -64f, -112f })
            {
                _manager.GetMethod("setReadingForced", _flags).Invoke(null, new object[] { 1, call(item, "get_ReadingSource"), level });
                call(item, "Update", 1, used, null);
            }
            check((float)call(item, "get_MaxHistory") == -64f && (float)call(item, "get_Value") == -112f, "Signal peak fixture");
            scene.Draw(true);
            scene.Draw(true);
            byte[] before = scene.Image();
            call(scene.Meter, "ZeroOut", true, false);
            scene.Draw(true);
            byte[] after = scene.Image();
            scene.Draw(false);
            scene.Draw(true);
            check(!System.Linq.Enumerable.SequenceEqual(before, after) && System.Linq.Enumerable.SequenceEqual(after, scene.Image()),
                "Signal Text peak still visible after clearing history");
        }
        Console.WriteLine("Signal Text peak cleared on first mixed-container frame");
    }

    private static void artwork(D3D.Device device, Radio radio)
    {
        System.Collections.IDictionary renderers = (System.Collections.IDictionary)_manager.GetField("_DXrenderers", _flags).GetValue(null);
        FieldInfo path = _manager.GetField("_openHPSDR_appdatapath", _flags);
        object old = path.GetValue(null);
        path.SetValue(null, System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "absent-skin"));
        try
        {
            foreach (MT type in new MT[] { MT.MAGIC_EYE, MT.ROTATOR, MT.VFO_DISPLAY })
            using (Scene scene = new Scene(device, radio, 320, 340, type))
            {
                renderers.Add("art", scene.Renderer);
                scene.Draw(true);
                scene.Draw(true);
                byte[] missing = scene.Image();
                foreach (string key in type == MT.MAGIC_EYE ? new string[] { "eye-bezel" } :
                    type == MT.ROTATOR ? new string[] { "rotator_map-bg", "rotator_both-bg" } : new string[] { "lock", "vfo_sync" })
                {
                    Bitmap bitmap = new Bitmap(64, 64);
                    using (Graphics g = Graphics.FromImage(bitmap)) g.Clear(Color.Lime);
                    bitmap.Tag = true;
                    check((bool)_manager.GetMethod("addBitmap", _flags).Invoke(null, new object[] { key, bitmap }), "Add " + key);
                }
                check(!(bool)call(scene.Gpu, "CanSleep"), "Late artwork did not wake " + type);
                scene.Draw(true);
                byte[] loaded = scene.Image();
                check(!System.Linq.Enumerable.SequenceEqual(missing, loaded), "Missing " + type + " artwork");
                call(scene.Renderer, "RemoveAllDXImages");
                check(!(bool)call(scene.Gpu, "CanSleep"), "Local images not invalidated");
                scene.Draw(true);
                check(System.Linq.Enumerable.SequenceEqual(loaded, scene.Image()), "Local image rebuild " + type);
                if (type == MT.VFO_DISPLAY)
                {
                    for (int i = 0; i < 2; i++)
                    {
                        _manager.GetMethod("RefreshAllImages", _flags).Invoke(null, null);
                        scene.Draw(true);
                        check(!System.Linq.Enumerable.SequenceEqual(missing, scene.Image()), "Refresh lost VFO icons");
                        check(!System.Linq.Enumerable.SequenceEqual(loaded, scene.Image()), "Stale VFO icons");
                    }
                }
                else
                {
                    _manager.GetMethod("loadDXSkinImages", _flags).Invoke(null, null);
                    scene.Draw(true);
                    check(System.Linq.Enumerable.SequenceEqual(missing, scene.Image()), "Removed skin persisted " + type);
                }
                renderers.Remove("art");
            }
        }
        finally
        {
            renderers.Remove("art");
            path.SetValue(null, old);
            _manager.GetMethod("DisposeImageData", _flags).Invoke(null, null);
        }
        Console.WriteLine("Late image arrival, skin removal and repeated VFO icon refresh passed");
    }

    private static void borderedPanel(D3D.Device device, Radio radio)
    {
        using (Thetis.ucMeter container = new Thetis.ucMeter())
        using (Scene scene = new Scene(device, radio, 320, 320, MT.SLIDER))
        {
            foreach (Size size in new Size[] { new Size(320, 24), new Size(24, 320), new Size(24, 24), new Size(128, 64) })
            {
                container.Size = size;
                container.PerformLayout();
                Panel panel = (Panel)get(scene, "_panel");
                panel.Size = container.DisplayContainer.Size;
                object renderer = scene.Renderer;
                int w = (int)get(renderer, "_newTargetWidth"), h = (int)get(renderer, "_newTargetHeight");
                check(w == Math.Max(panel.Width, Thetis.ucMeter.MIN_CONTAINER_WIDTH) &&
                    h == Math.Max(panel.Height, Thetis.ucMeter.MIN_CONTAINER_HEIGHT), "Pending size " + panel.Size);
                call(renderer, "set_targetWidth", w);
                call(renderer, "set_targetHeight", h);
                check(w == (int)call(renderer, "get_targetWidth") && h == (int)call(renderer, "get_targetHeight"),
                    "Repeated resize at " + panel.Size);
            }
        }
        Console.WriteLine("Minimum-width and minimum-height bordered meter targets settled in one resize");
    }

    // MW0LGE(ai) Exercise the actual hidden/disabled loop. It must release on Classic without
    // allocating another shader context until the panel is shown again.
    private static void hiddenSwitch(Scene scene, bool visible)
    {
        object renderer = scene.Renderer;
        object sync = get(renderer, "_DXlock");
        set(renderer, "_enabled", !visible);
        set(renderer, "_targetVisible", visible);
        set(renderer, "_dxDisplayThreadRunning", true);
        Thread thread = new Thread((ThreadStart)Delegate.CreateDelegate(typeof(ThreadStart), renderer,
            renderer.GetType().GetMethod("dxRender", _flags)));
        thread.IsBackground = true;
        thread.Start();
        try
        {
            Thread.Sleep(300);
            lock (sync) check(scene.Gpu != null, "Ordinary hide discarded the waterfall");
            shaders(false);
            check(SpinWait.SpinUntil(delegate { lock (sync) return scene.Gpu == null; }, 2000),
                "Hidden renderer retained its shader resources");
            shaders(true);
            int generation = (int)typeof(Radio).Assembly.GetType("Thetis.Display").GetProperty("ShaderGeneration", _flags).GetValue(null, null);
            check(SpinWait.SpinUntil(delegate { lock (sync) return (int)get(renderer, "_shader_generation") == generation; }, 2000),
                "Hidden renderer missed the mode switch");
            lock (sync) check(scene.Gpu == null, "Allocated shaders while inactive");
        }
        finally
        {
            set(renderer, "_dxDisplayThreadRunning", false);
            check(thread.Join(2000), "Hidden renderer did not exit");
        }
    }

    // MW0LGE(ai) Real off-screen DXGI buffers, including a deliberately outstanding back-buffer
    // reference to force ResizeBuffers to fail without disconnecting the user's display.
    private static void targetRecovery(D3D.Device device, Radio radio)
    {
        using (Scene scene = new Scene(device, radio, 320, 240, MT.SLIDER))
        using (DX.Factory1 factory = new DX.Factory1())
        {
            Panel panel = (Panel)get(scene, "_panel");
            DX.SwapChainDescription description = new DX.SwapChainDescription
            {
                OutputHandle = panel.Handle, IsWindowed = true, BufferCount = 2,
                SampleDescription = new DX.SampleDescription(1, 0),
                ModeDescription = new DX.ModeDescription(320, 240, new DX.Rational(60, 1), DX.Format.B8G8R8A8_UNorm),
                Usage = DX.Usage.RenderTargetOutput, SwapEffect = DX.SwapEffect.Discard
            };
            object renderer = scene.Renderer;
            using (DX.SwapChain chain = new DX.SwapChain(factory, device, description))
            using (DX.SwapChain1 chain1 = chain.QueryInterface<DX.SwapChain1>())
            {
                set(renderer, "_swapChain", chain);
                set(renderer, "_swapChain1", chain1);
                set(renderer, "_nBufferCount", 2);
                scene.Draw(true);
                call(renderer, "meterShaderFailure", new InvalidOperationException("memory pressure"));
                call(renderer, "prepareMeterRenderer");
                check(scene.Gpu == null, "Repeated retries without a target change");
                SharpDX.Result reason = SharpDX.Direct2D1.ResultCode.RecreateTarget;
                call(renderer, "recoverMeterTarget", reason);
                call(renderer, "prepareMeterRenderer");
                check(scene.Gpu != null && get(renderer, "_meter_shader_error") == null, "No retry on successful target change");
                set(renderer, "_dx_fail_retry", 10);
                expectTargetFailure(renderer, reason);
                check(get(renderer, "_renderTarget") != null, "Exhausted retries touched the target");
                set(renderer, "_dx_fail_retry", 0);
                using (DX.Surface held = chain1.GetBackBuffer<DX.Surface>(0))
                {
                    expectTargetFailure(renderer, reason);
                    check(get(renderer, "_renderTarget") == null && scene.Gpu == null, "Failed resize retained a bad target");
                }
            }
        }
        Console.WriteLine("DXGI target recreation, retry ceiling and failed resize passed");
    }

    private static void expectTargetFailure(object renderer, SharpDX.Result reason)
    {
        try { call(renderer, "recoverMeterTarget", reason); }
        catch (TargetInvocationException ex)
        {
            if (ex.InnerException is InvalidOperationException) return;
            throw;
        }
        throw new InvalidOperationException("Failed target recovery silently continued");
    }

    private static void transitions(D3D.Device device, Radio radio)
    {
        using (Scene left = new Scene(device, radio, 400, 480, MT.SLIDER, MT.SLIDER))
        using (Scene right = new Scene(device, radio, 400, 480, MT.FILTER_DISPLAY))
        {
            left.Draw(true);
            right.Draw(true);
            check((bool)call(left.Gpu, "CanSleep"), "Static slider panel should sleep");
            check(!(bool)call(right.Gpu, "CanSleep"), "Waterfall must not sleep");
            Bar bar = (Bar)get(radio, "ptbAF");
            bar.Value = bar.Value == 10 ? 30 : 10;
            check(!(bool)call(left.Gpu, "CanSleep"), "AF changed during sleep");
            left.Draw(true);
            byte[] first = left.Image();
            for (int i = 0; i < 50; i++)
            {
                bar.Value = 20 + i;
                left.Draw(true);
            }
            left.Draw(true);
            check((bool)call(left.Gpu, "CanSleep"), "Slider did not settle");
            check(!System.Linq.Enumerable.SequenceEqual(first, left.Image()), "Cached slider stuck");
            object old = left.Gpu;
            set(left.Renderer, "_newTargetWidth", 320);
            check(!(bool)call(left.Renderer, "meterIdle"), "Resize must wake idle panel");
            call(left.Renderer, "releaseMeterShaders", true);
            set(left.Renderer, "_targetWidth", 320);
            left.Draw(true);
            check(left.Gpu != old && (bool)call(left.Renderer, "meterIdle"), "Recreate on narrower target");
            call(left.Meter, "Rebuild");
            check(!(bool)call(left.Renderer, "meterIdle"), "Layout changes must wake idle panel");
            left.Draw(true);
            object other = right.Gpu;
            call(left.Renderer, "meterShaderFailure", new InvalidOperationException("injected"));
            call(left.Renderer, "prepareMeterRenderer");
            check(left.Gpu == null && right.Gpu == other, "One failure changed other containers");
            // MW0LGE(ai) The warning describes the affected meter, never the main renderer.
            System.Collections.IDictionary renderers = (System.Collections.IDictionary)_manager.GetField("_DXrenderers", _flags).GetValue(null);
            renderers.Add("fallback", left.Renderer);
            try
            {
                PropertyInfo status = _manager.GetProperty("RendererWarning", _flags);
                string message = (string)status.GetValue(null, null);
                check(message.Contains("RX1 shader") && message.Contains("Classic") && message.Contains("injected"), "Missing meter warning");
                using (Thetis.Setup setup = new Thetis.Setup(null))
                {
                    call(setup, "initRendererSelection");
                    set(setup, "console", radio);
                    object timer = get(setup, "tmrDisplayRenderer");
                    Control label = (Control)get(setup, "lblRendererStatus");
                    ToolTip tooltip = (ToolTip)get(setup, "toolTip1");
                    call(timer, "OnTick", EventArgs.Empty);
                    check(label.Text.Contains("Meter warning") && tooltip.GetToolTip(label).Contains(message), "Setup warning");
                    left.Draw(false);
                    call(timer, "OnTick", EventArgs.Empty);
                    check(status.GetValue(null, null) == null && !label.Text.Contains("Meter warning") &&
                        !tooltip.GetToolTip(label).Contains(message), "Stale meter warning");
                    set(setup, "console", null);
                }
            }
            finally { renderers.Remove("fallback"); }
            left.Draw(true);
            check(left.Gpu != null, "Renderer retry");
            hiddenSwitch(left, true);
            left.Draw(true);
            for (int frame = 0; frame < 12; frame++)
            {
                left.Draw(frame % 2 == 0);
                right.Draw(frame % 2 == 0);
            }
            right.Draw(true);
            historyCheck(right);
        }
        using (Scene web = new Scene(device, radio, 320, 240, MT.WEB_IMAGE))
        {
            web.Draw(true);
            check((bool)call(web.Gpu, "CanSleep"), "Static image should sleep");
            set(web.Item(MT.WEB_IMAGE, "WEB_IMAGE"), "_bitmap_guid", Guid.NewGuid());
            check(!(bool)call(web.Gpu, "CanSleep"), "Web image upload must wake panel");
        }
        Console.WriteLine("Container isolation, retry, repeated engine switches, idle wake and continuous changes passed");
    }

    // Hold the same two locks as a slow frame. The UI must return before the frame
    // completes, and the renderer must keep its resources until the worker exits.
    private static void delayedShutdown(D3D.Device device, Radio radio)
    {
        using (Scene scene = new Scene(device, radio, 320, 180, MT.SLIDER))
        using (ManualResetEvent ready = new ManualResetEvent(false))
        using (ManualResetEvent finish = new ManualResetEvent(false))
        {
            scene.Draw(true);
            object renderer = scene.Renderer;
            Thread worker = new Thread(delegate()
            {
                lock (get(renderer, "_DXlock"))
                lock (get(scene.Meter, "_meterItemsLock"))
                {
                    ready.Set();
                    finish.WaitOne(4000);
                }
            });
            worker.IsBackground = true;
            set(renderer, "_dxRenderThread", worker);
            set(renderer, "_dxDisplayThreadRunning", true);
            set(renderer, "_device", null); // The fixture owns the shared WARP device.
            worker.Start();
            try
            {
                check(ready.WaitOne(2000), "Slow frame did not start");
                Stopwatch elapsed = Stopwatch.StartNew();
                call(renderer, "ShutdownDX", false);
                check(elapsed.ElapsedMilliseconds < 1500 && scene.Gpu != null && worker.IsAlive,
                    "Shutdown blocked or released an active device");
            }
            finally { finish.Set(); }
            check(worker.Join(2000) && SpinWait.SpinUntil(delegate { return !(bool)get(renderer, "_bDXSetup"); }, 3000)
                && scene.Gpu == null, "Deferred meter cleanup");
        }
        Console.WriteLine("Bounded shutdown and deferred release during a blocked frame passed");
    }

    // MW0LGE(ai) Exercise the entire manager shutdown, including a renderer removed earlier.
    // The updater can be waiting for the meter list while an in-flight frame owns the item lock.
    // MW0LGE(ai) Use the real save and purge paths with an in-memory database.
    private static void saveWhileRendering(Scene first, Scene second)
    {
        Type db = typeof(Radio).Assembly.GetType("Thetis.DB");
        FieldInfo database = db.GetField("ds", _flags);
        object previous = database.GetValue(null);
        MethodInfo save = typeof(Thetis.Setup).GetMethod("saveMeterSettings", _flags);
        MethodInfo write = db.GetMethod("SaveVarsDictionary", _flags);
        System.Collections.IDictionary meters = (System.Collections.IDictionary)_manager.GetField("_meters", _flags).GetValue(null);
        System.Collections.IDictionary controls = (System.Collections.IDictionary)_manager.GetField("_lstUCMeters", _flags).GetValue(null);
        using (DataSet data = new DataSet())
        using (Thetis.ucMeter left = new Thetis.ucMeter { ID = (string)call(first.Meter, "get_ID") })
        using (Thetis.ucMeter right = new Thetis.ucMeter { ID = (string)call(second.Meter, "get_ID") })
        using (ManualResetEvent ready = new ManualResetEvent(false))
        using (ManualResetEvent finish = new ManualResetEvent(false))
        {
            Thread frame = new Thread(delegate()
            {
                lock (get(second.Meter, "_meterItemsLock"))
                {
                    ready.Set();
                    finish.WaitOne(5000);
                }
            });
            frame.IsBackground = true;
            database.SetValue(null, data);
            meters.Add(left.ID, first.Meter);
            meters.Add(right.ID, second.Meter);
            controls.Add(left.ID, left);
            controls.Add(right.ID, right);
            try
            {
                Dictionary<string, string> original = new Dictionary<string, string>();
                save.Invoke(null, new object[] { original });
                check(original.Count == 8, "Expected two containers with one slider each");
                write.Invoke(null, new object[] { "Options", original, true });
                data.Tables.Add("MeterDisplay_obsolete");
                data.AcceptChanges();
                left.Notes = "latest";
                frame.Start();
                check(ready.WaitOne(2000), "Save fixture failed to acquire the item lock");
                Dictionary<string, string> options = new Dictionary<string, string> { { "other", "saved" } };
                Stopwatch elapsed = Stopwatch.StartNew();
                save.Invoke(null, new object[] { options });
                check(elapsed.ElapsedMilliseconds < 1200 && frame.IsAlive && options.Count == 1, "Partial or stalled layout save");
                Console.WriteLine("Blocked item save returned in {0} ms", elapsed.ElapsedMilliseconds);
                write.Invoke(null, new object[] { "Options", options, true });
                DataTable rows = data.Tables["Options"];
                foreach (KeyValuePair<string, string> pair in original)
                    check((string)rows.Rows.Find(pair.Key)[1] == pair.Value, "Lost saved setting " + pair.Key);
                check(data.Tables.Contains("MeterDisplay_obsolete") && (string)rows.Rows.Find("other")[1] == "saved",
                    "Failed save purged a window or prevented unrelated settings from saving");
                finish.Set();
                check(frame.Join(2000), "Save fixture failed to release the item lock");
                controls.Remove(right.ID);
                save.Invoke(null, new object[] { options });
                write.Invoke(null, new object[] { "Options", options, true });
                check((string)rows.Rows.Find("meterContData_" + left.ID)[1] == left.ToString() &&
                    rows.Rows.Find("meterData_" + right.ID) == null && !data.Tables.Contains("MeterDisplay_obsolete"),
                    "Retry failed to save the latest layout or remove obsolete rows");
            }
            finally
            {
                finish.Set();
                if (frame.IsAlive) frame.Join(2000);
                controls.Remove(left.ID);
                controls.Remove(right.ID);
                meters.Remove(left.ID);
                meters.Remove(right.ID);
                database.SetValue(null, previous);
            }
        }
        Console.WriteLine("Meter layout fallback, unrelated options, retry and obsolete window removal passed");
    }

    private static void shutdownWhileRendering()
    {
        Radio radio = (Radio)_manager.GetField("_console", _flags).GetValue(null);
        System.Collections.IDictionary renderers = (System.Collections.IDictionary)_manager.GetField("_DXrenderers", _flags).GetValue(null);
        object meter_lock = _manager.GetField("_metersLock", _flags).GetValue(null);
        using (D3D.Device device = new D3D.Device(SharpDX.Direct3D.DriverType.Warp, D3D.DeviceCreationFlags.BgraSupport))
        using (Scene removed = new Scene(device, radio, 320, 180, MT.SLIDER))
        using (Scene active = new Scene(device, radio, 320, 180, MT.SLIDER))
        using (ManualResetEvent ready = new ManualResetEvent(false))
        using (ManualResetEvent finish = new ManualResetEvent(false))
        using (ManualResetEvent last_frame = new ManualResetEvent(false))
        using (System.IO.MemoryStream shared = new System.IO.MemoryStream())
        {
            _manager.GetMethod("AddStreamData", _flags).Invoke(null, new object[] { "shutdown", shared });
            removed.Draw(false);
            active.Draw(true);
            Thread retiring = new Thread(delegate()
            {
                lock (get(removed.Renderer, "_DXlock")) last_frame.WaitOne(8000);
            });
            Thread rendering = new Thread(delegate()
            {
                lock (meter_lock)
                lock (get(active.Renderer, "_DXlock"))
                lock (get(active.Meter, "_meterItemsLock"))
                {
                    ready.Set();
                    finish.WaitOne(6000);
                }
            });
            foreach (Scene scene in new Scene[] { removed, active })
            {
                Thread thread = scene == active ? rendering : retiring;
                thread.IsBackground = true;
                set(scene.Renderer, "_dxRenderThread", thread);
                set(scene.Renderer, "_dxDisplayThreadRunning", true);
                set(scene.Renderer, "_device", null);
                thread.Start();
            }
            renderers.Add("active", active.Renderer);
            try
            {
                check(ready.WaitOne(2000), "Shutdown fixture failed to acquire frame locks");
                call(removed.Renderer, "ShutdownDX", false);
                Stopwatch elapsed = Stopwatch.StartNew();
                // MW0LGE(ai) Power-down and Setup save happen before the final shutdown.
                _manager.GetMethod("BeginShutdown", _flags).Invoke(null, null);
                check((int)_manager.GetMethod("QuickestUpdateInterval", _flags).Invoke(null, new object[] { 1, false }) == 250,
                    "Power-down still needs a meter lock");
                object[] snapshot = new object[2];
                check(!(bool)_manager.GetMethod("TryGetSettings2", _flags).Invoke(null, snapshot) &&
                    snapshot[0] == null && snapshot[1] == null && elapsed.ElapsedMilliseconds < 1200 && rendering.IsAlive,
                    "Save waited for the manager lock or published partial settings");
                Console.WriteLine("Blocked manager save returned in {0} ms", elapsed.ElapsedMilliseconds);
                elapsed.Restart();
                _manager.GetMethod("Shutdown", _flags).Invoke(null, null);
                check(elapsed.ElapsedMilliseconds < 1500 && rendering.IsAlive && retiring.IsAlive,
                    "Global shutdown waited for a blocked frame");
                check(shared.CanRead && active.Gpu != null && (bool)get(removed.Renderer, "_bDXSetup"),
                    "Shared images or rendering device released before last frame");
                Console.WriteLine("Global shutdown returned in {0} ms with blocked Classic and Shader frames", elapsed.ElapsedMilliseconds);
                finish.Set();
                check(SpinWait.SpinUntil(delegate { return !(bool)get(active.Renderer, "_bDXSetup"); }, 2500) &&
                    shared.CanRead && retiring.IsAlive, "Images released while a removed renderer was still busy");
            }
            finally
            {
                renderers.Remove("active");
                finish.Set();
                last_frame.Set();
            }
            check(rendering.Join(2000) && retiring.Join(2000) &&
                SpinWait.SpinUntil(delegate { return !shared.CanRead; }, 4000) &&
                !(bool)get(active.Renderer, "_bDXSetup") && !(bool)get(removed.Renderer, "_bDXSetup"),
                "Global shutdown did not finish deferred cleanup");
            saveWhileRendering(removed, active); // MW0LGE(ai)
        }
    }

    private static void measure(D3D.Device device, Radio radio, int count, int width, int height, params MT[] items)
    {
        Scene[] scenes = new Scene[count];
        try
        {
            for (int i = 0; i < count; i++) scenes[i] = new Scene(device, radio, width, height, items);
            foreach (bool enabled in new bool[] {false,true})
            {
                double[] samples = new double[60];
                Stopwatch timer = new Stopwatch();
                for (int frame = -10; frame < samples.Length; frame++)
                {
                    foreach (Scene scene in scenes) scene.Animate(frame);
                    timer.Restart();
                    foreach (Scene scene in scenes) scene.Draw(enabled);
                    timer.Stop();
                    if (frame >= 0) samples[frame] = timer.Elapsed.TotalMilliseconds;
                }
                scenes[count-1].Image();
                Array.Sort(samples);
                Console.WriteLine("{0}x {1}x{2} {3} {4} draw median {5:F3} ms P95 {6:F3} ms", count,width,height,items.Length > 1 ? "mixed" : items[0].ToString(),
                    enabled ? "Shaders" : "Classic",samples[30],samples[56]);
            }
        }
        finally { foreach (Scene scene in scenes) if (scene != null) scene.Dispose(); }
    }

    private static void benchmarkMeters(Radio radio)
    {
        using (D3D.Device device = new D3D.Device(SharpDX.Direct3D.DriverType.Hardware, D3D.DeviceCreationFlags.BgraSupport))
        {
            foreach (int count in new int[] {1,4,8,16})
                measure(device,radio,count,400,480,MT.SLIDER,MT.MODE_BUTTONS,MT.SIGNAL_STRENGTH,MT.CLOCK,MT.SLIDER,MT.VFO_DISPLAY);
            measure(device,radio,1,400,180,MT.SIGNAL_STRENGTH);
            measure(device,radio,1,400,480,MT.ANANMM);
            measure(device,radio,1,400,480,MT.ROTATOR);
            measure(device,radio,1,400,480,MT.MAGIC_EYE);
            measure(device,radio,1,640,280,MT.HISTORY);
            measure(device,radio,1,400,180,MT.FILTER_DISPLAY);
            measure(device,radio,4,640,200,MT.FILTER_DISPLAY);
            measure(device,radio,1,1920,480,MT.FILTER_DISPLAY);
        }
    }

    private static void compareGroups(Radio radio)
    {
        using (D3D.Device device = new D3D.Device(SharpDX.Direct3D.DriverType.Warp, D3D.DeviceCreationFlags.BgraSupport))
        {
            compareScene(device, radio, MT.RIT_XIT, MT.FILTER_EDGES, MT.DIGITAL_VAC);
            compareScene(device, radio, MT.CW_CONTROLS, MT.FM_CONTROLS, MT.QUICK_MEMORY, MT.ATTENUATOR);
        }
    }

    private static void meterShaders(Radio radio, bool benchmark)
    {
        set(radio, "tune_step_list", new System.Collections.Generic.List<Thetis.TuneStep>());
        if (benchmark) benchmarkMeters(radio);
        using (D3D.Device device = new D3D.Device(SharpDX.Direct3D.DriverType.Warp, D3D.DeviceCreationFlags.BgraSupport))
        {
            transitions(device, radio);
            targetRecovery(device, radio);
            waterfallAgc(device, radio);
            s9Change(device, radio);
            clearSignalPeak(device, radio); // MW0LGE(ai)
            borderedPanel(device, radio);
            artwork(device, radio);
            delayedShutdown(device, radio);
            compareScene(device, radio, MT.SLIDER, MT.SLIDER, MT.SLIDER);
            compareScene(device, radio, MT.SIGNAL_STRENGTH);
            compareScene(device, radio, MT.MIC, MT.ALC_GROUP, MT.CFC);
            compareScene(device, radio, MT.PWR, MT.SWR);
            compareScene(device, radio, MT.MAGIC_EYE);
            compareScene(device, radio, MT.ANANMM);
            compareScene(device, radio, MT.CLOCK);
            compareScene(device, radio, MT.FILTER_DISPLAY);
            compareScene(device, radio, MT.ROTATOR);
            compareScene(device, radio, MT.DIAL_DISPLAY);
            compareScene(device, radio, MT.HISTORY);
            compareScene(device, radio, MT.MODE_BUTTONS);
            compareScene(device, radio, MT.FILTER_BUTTONS);
            compareScene(device, radio, MT.BAND_BUTTONS);
            compareScene(device, radio, MT.VOICE_RECORD_PLAY_BUTTONS);
            compareScene(device, radio, MT.ANTENNA_BUTTONS);
            compareScene(device, radio, MT.VFO_DISPLAY);
            compareScene(device, radio, MT.WAVE_RECORD);
            compareScene(device, radio, MT.SLIDER, MT.MODE_BUTTONS, MT.SIGNAL_STRENGTH, MT.SLIDER, MT.VFO_DISPLAY);
            compareScene(device, radio, MT.CROSS);
            compareScene(device, radio, MT.LED);
            compareScene(device, radio, MT.SIGNAL_TEXT);
            compareScene(device, radio, MT.TEXT_OVERLAY);
            compareScene(device, radio, MT.TX_PROFILE);
        }
    }
}

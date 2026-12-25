// MW0LGE(ai) Off-screen drawing and recovery checks. No main window, database or radio startup.
using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using SharpDX;
using SharpDX.Direct3D;
using D2D = SharpDX.Direct2D1;
using D3D = SharpDX.Direct3D11;
using DX = SharpDX.DXGI;

internal static class RendererChecks
{
    private const BindingFlags members = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Instance;
    private static readonly Type _display = Assembly.LoadFrom("Thetis.exe").GetType("Thetis.Display", true);

    private static FieldInfo field(string name) { return _display.GetField(name, members); }
    private static void set(string name, object value) { field(name).SetValue(null, value); }
    private static object get(string name) { return field(name).GetValue(null); }
    private static void call(string name, params object[] args) { _display.GetMethod(name, members).Invoke(null, args); }

    private static object stub(Type type)
    {
        object obj = FormatterServices.GetUninitializedObject(type);
        GC.SuppressFinalize(obj);
        return obj;
    }

    private static object attach(object parent, string name, bool create = false)
    {
        FieldInfo info = parent.GetType().GetField(name, members);
        object obj = create ? Activator.CreateInstance(info.FieldType) : stub(info.FieldType);
        info.SetValue(parent, obj);
        return obj;
    }

    private static void init(int width, int height, bool dual)
    {
        object console = stub(field("console").FieldType);
        set("console", console);
        FieldInfo region = console.GetType().GetField("current_region", members);
        region.SetValue(console, Enum.Parse(region.FieldType, "Europe"));
        object power = attach(console, "chkPower", true);
        power.GetType().GetProperty("Checked").SetValue(power, true);
        attach(console, "chkFWCATU", true);
        attach(console, "chkVFOSync", true);
        attach(console, "m_objSetupFormLocker", true);
        attach(console, "m_frmSetupForm");
        object spec = attach(console, "specRX");
        FieldInfo spec_field = spec.GetType().GetField("spec_rx", members);
        Type receiver_type = spec_field.FieldType.GetElementType();
        Array specs = Array.CreateInstance(receiver_type, 2);
        for (int i = 0; i < 2; i++) specs.SetValue(Activator.CreateInstance(receiver_type, i), i);
        spec_field.SetValue(spec, specs);
        set("displayTargetWidth", width);
        set("displayTargetHeight", height);
        // MW0LGE(ai) Match the simulated 8 ms between frames so benchmarks draw every row.
        console.GetType().GetField("_display_fps", members).SetValue(console, 125.0);
        set("m_nFps", 125);
        set("split_display", dual);
        set("_rx2_enabled", dual);
        set("m_eShowWaterfallTime", Enum.Parse(field("m_eShowWaterfallTime").FieldType, "NONE"));
        console.GetType().GetField("rx2_enabled", members).SetValue(console, dual);
        foreach (string field_name in new[] { "m_RX1agcMode", "m_RX2agcMode" })
        {
            FieldInfo agc = console.GetType().GetField(field_name, members);
            agc.SetValue(console, Enum.Parse(agc.FieldType, "SLOW"));
        }
        set("m_nRX1DisplayHeight", height / (dual ? 4 : 2));
        set("m_nRX2DisplayHeight", height / 4);
        set("vfoa_hz", 7100000L);
        set("vfob_hz", 14100000L);
        set("rx_display_low", -96000);
        set("rx_display_high", 96000);
        set("rx2_display_low", -96000);
        set("rx2_display_high", 96000);
        set("waterfall_update_period", 1);
        set("rx2_waterfall_update_period", 1);
        set("_allowWaterfallSmear", true);
        set("_grid_control_major", true);
        set("_grid_control_minor", true);
        set("pan_fill", true);
        set("m_bSpectralPeakHoldRX1", true);
        set("m_bSpectralPeakHoldRX2", true);
        set("current_display_mode_bottom", get("current_display_mode"));
        call("initDisplayArrays", width, height);
        call("buildDX2Resources");
        call("buildFontsDX2D");
        Random random = new Random(152);
        foreach (string name in new[] { "new_display_data", "new_display_data_bottom", "new_waterfall_data", "new_waterfall_data_bottom" })
        {
            float[] data = (float[])get(name);
            for (int i = 0; i < width; i++) data[i] = (float)(-125 + 11 * random.NextDouble() + (i % 103 < 4 ? 44 : 0));
        }
    }

    private static void selectRenderer(bool shaders, bool fallback)
    {
        _display.GetProperty("UseShaders", members).SetValue(null, shaders);
        call("prepareRenderer");
        if ((get("_shaders") != null) != (shaders && !fallback) || (get("_shader_error") != null) != fallback)
            throw new Exception("Unexpected display engine. " + get("_shader_error"));
    }

    private static void nextFrame(int n, int width, bool test)
    {
        set("m_dElapsedFrameStart", 10000.0 + n * 8);
        foreach (string name in new[] { "_bNoiseFloorAlreadyCalculatedRX1", "_bNoiseFloorAlreadyCalculatedRX2" })
            set(name, false);
        foreach (string name in new[] { "data_ready", "data_ready_bottom", "waterfall_data_ready", "waterfall_data_ready_bottom" })
            set(name, true);
        if (!test) return;

        // Exercise row wrap, tuning in both directions and palette changes without recolouring old rows.
        double delta = 0.000725 * Math.Sin(n / 2.0);
        set("_allowWaterfallSmear", false);
        set("m_dCentreFreqRX1", 7.1 + delta);
        set("m_dCentreFreqRX2", 14.1 - delta);
        double[] pending = (double[])get("_pendingWaterfallPixelRef");
        pending[0] = 7.1 + delta;
        pending[1] = 14.1 - delta;
        foreach (string key in new[] { "new_waterfall_data", "new_waterfall_data_bottom" })
        {
            float[] data = (float[])get(key);
            for (int i = 0; i < width; i++) data[i] = (float)(-180.1234 + ((i * 31 + 1000 + n * 7) % 167) * 1.031);
        }
        string[] schemes = { "enhanced", "SPECTRAN", "BLACKWHITE", "LinLog", "LinRad", "LinAuto" };
        foreach (string key in new[] { "_rx1_color_scheme", "_rx2_color_scheme" })
            set(key, Enum.Parse(field(key).FieldType, schemes[(n / 12) % schemes.Length]));
    }

    // MW0LGE(ai) Check the actual trace near each expected Y. A frame average hides missing bins.
    private static void require(bool condition, string message)
    {
        if (!condition) throw new Exception(message);
    }

    private static byte[] readFrame(D3D.Texture2D target)
    {
        D3D.Texture2DDescription desc = target.Description;
        desc.Usage = D3D.ResourceUsage.Staging;
        desc.BindFlags = D3D.BindFlags.None;
        desc.CpuAccessFlags = D3D.CpuAccessFlags.Read;
        D3D.Device device = (D3D.Device)get("_device");
        using (D3D.Texture2D read = new D3D.Texture2D(device, desc))
        {
            D3D.DeviceContext context = device.ImmediateContext;
            context.CopyResource(target, read);
            DataBox map = context.MapSubresource(read, 0, D3D.MapMode.Read, D3D.MapFlags.None);
            byte[] pixels = new byte[desc.Width * desc.Height * 4];
            for (int y = 0; y < desc.Height; y++)
                Marshal.Copy(map.DataPointer + y * map.RowPitch, pixels, y * desc.Width * 4, desc.Width * 4);
            context.UnmapSubresource(read, 0);
            return pixels;
        }
    }

    private static void drawTrace(D2D.RenderTarget rt, int width, int h)
    {
        set("data_ready", true);
        set("_bNoiseFloorAlreadyCalculatedRX1", false);
        rt.BeginDraw();
        rt.Transform = Matrix3x2.Translation(0.5f, 0.5f);
        rt.Clear(new SharpDX.Mathematics.Interop.RawColor4(0, 0, 0, 1));
        call("DrawPanadapterDX2D", 0, width, h, 1, false);
        rt.EndDraw();
    }

    private static void checkDetail(D2D.RenderTarget rt, D3D.Texture2D target, int width, int h)
    {
        set("m_bSpectralPeakHoldRX1", false);
        set("m_bPeakBlobMaximums", false);
        set("pan_fill", false);
        set("_grid_control_major", false);
        set("_grid_control_minor", false);
        set("spectrum_grid_max", 0);
        set("spectrum_grid_min", -160);
        float[] data = (float[])get("new_display_data");
        foreach (bool aa in new[] { false, true })
        foreach (float stroke in new[] { 0.2f, 1f, 2.2f })
        {
            if (!aa && stroke < 1) continue;
            set("m_bAntiAlias", aa);
            call("setupAliasing");
            set("_display_line_width", stroke);
            for (int i = 0; i < width; i++)
            {
                int x = i % 137;
                data[i] = x == 8 || x == 10 || x == 45 ? -50 : (float)(-110 + 12 * Math.Sin(i / 60.0));
            }

            int classic_gaps = 0;
            foreach (bool shaders in new[] { false, true })
            {
                selectRenderer(shaders, false);
                drawTrace(rt, width, h);
                require(get("_shader_error") == null, "Unexpected fallback in detail test");
                byte[] frame = readFrame(target);
                int gaps = 0, flat = 0, brightness = 0;
                for (int x = 20; x < width - 20; x++)
                {
                    int centre = (int)(-data[x] * h / 160 - 0.5f);
                    int level = 0;
                    for (int y = centre - 2; y <= centre + 2; y++)
                    {
                        int pos = 4 * (y * width + x);
                        level = Math.Max(level, Math.Min(frame[pos], Math.Min(frame[pos + 1], frame[pos + 2])));
                    }
                    if (level < (stroke < 1 ? 8 : 55))
                    {
                        if (data[x] == -50) throw new Exception("Missing peak at " + x + " AA=" + aa + " width=" + stroke + " shaders=" + shaders);
                        gaps++;
                    }
                    if ((int)(-data[x - 1] * h / 160 - 0.5f) == centre && (int)(-data[x + 1] * h / 160 - 0.5f) == centre)
                    {
                        flat++;
                        brightness += level;
                    }
                }
                if (!shaders) classic_gaps = gaps;
                else
                {
                    require(gaps <= classic_gaps && (stroke != 1 || gaps == 0), "Trace gaps " + gaps + " vs " + classic_gaps + " AA=" + aa + " width=" + stroke);
                    if (stroke < 1) require(flat > 0 && brightness / flat < 65, "Subpixel trace too bright");
                }
            }
        }
        Console.WriteLine("{0} columns, AA, line widths, single and paired peaks passed", width);
    }

    private static float peak(string name, int index)
    {
        object entry = ((Array)get(name)).GetValue(index);
        return (float)entry.GetType().GetField("max_dBm", members).GetValue(entry);
    }

    private static void checkTiming(D2D.RenderTarget rt, int width, int h)
    {
        object console = get("console");
        set("m_bDelayRX1SpectrumPeaks", false);
        set("m_bDelayRX1Blobs", false);
        set("m_bBlobPeakHold", true);
        set("m_bBlobPeakHoldDrop", true);
        set("m_fBlobPeakHoldMS", 100.0);
        set("m_dSpecralPeakHoldDelayRX1", 100.0);
        set("m_nNumberOfMaximums", 1);
        set("waterfall_update_period", 4);
        set("rx2_waterfall_update_period", 8);
        float[] data = (float[])get("new_display_data");
        for (int i = 0; i < width; i++) data[i] = -120;
        double start = 10000;
        foreach (int fps in new[] { 60, 137, 640 })
        foreach (int target in new[] { 60, 640 })
        {
            console.GetType().GetField("_display_fps", members).SetValue(console, (double)target);
            set("m_nFps", fps == 640 ? 137 : 640);
            call("ResetWaterfallTimers");
            int[] rows = { 0, 0 };
            int previous = -1;
            for (int n = 0; n <= fps; n++)
            {
                if (n == 0 || n == fps / 2) selectRenderer(n != 0, false);
                double now = start + n * 1000.0 / fps;
                set("m_dElapsedFrameStart", now);
                data[70] = n == 0 ? -60 : -120;
                drawTrace(rt, width, h);
                if (n == fps) break;
                int sample = n * 60 / fps;
                set("waterfall_data_ready", sample != previous);
                set("waterfall_data_ready_bottom", sample != previous);
                previous = sample;
                rt.BeginDraw();
                call("DrawWaterfallDX2D", h, width, h, 1, true);
                call("DrawWaterfallDX2D", 3 * h, width, h, 2, true);
                rt.EndDraw();
                double[] advances = (double[])get("_waterfallLastAdvanceFrameStart");
                for (int i = 0; i < 2; i++) if (advances[i] == now) rows[i]++;
                require(get("_shader_error") == null, "Timing test fallback");
            }

            float trace = peak("m_rx1_spectrumPeaks", 70);
            float blob = peak("m_nRX1Maximums", 0);
            require(Math.Abs(trace + 65.4) < 0.01 && Math.Abs(blob + 65.4) < 0.01, "Decay " + trace + " / " + blob + " at " + fps);
            require(rows[0] == (target == 60 ? 15 : 60) && rows[1] == (target == 60 ? 8 : 60),
                "Wrong row counts " + rows[0] + "/" + rows[1] + " at " + fps + " target " + target);
            start += 3000;
        }
        Console.WriteLine("Peak and blob decay, RX1/RX2 deadlines and fresh FFT gating passed");
    }

    // MW0LGE(ai) Recreate target-dependent objects at both matching and different widths.
    private static void checkSwitches(D2D.RenderTarget rt, D3D.Texture2D target, int width, int h)
    {
        Type type = _display.GetNestedType("FrameProfile", members);
        object profile = Activator.CreateInstance(type, true);
        System.Collections.IList rates = (System.Collections.IList)type.GetField("Rates", members).GetValue(profile);
        MethodInfo select = type.GetMethod("SelectRenderer", members);
        set("m_bDelayRX1SpectrumPeaks", false);
        set("m_dElapsedFrameStart", 10000.0);
        for (int n = 0; n < 20; n++)
        {
            bool shaders = n % 2 == 0;
            selectRenderer(shaders, false);
            rates.Add(100.0);
            select.Invoke(profile, new object[] { shaders });
            require(rates.Count == 0, "Mixed profile rates");
            int w = width - n % 3;
            drawTrace(rt, w, h);
            if (!shaders) continue;
            object renderer = get("_shaders");
            FieldInfo shader = renderer.GetType().GetField("_spectrum_vs", members);
            object original = shader.GetValue(renderer);
            renderer.GetType().GetMethod("ReleaseTargets", members).Invoke(renderer, new object[] { width });
            drawTrace(rt, width, h);
            require(get("_shader_error") == null && shader.GetValue(get("_shaders")) == original, "Lost device resources on resize");
        }

        // Exercise real history resizing. Growing preserves the top and clears the exposed rows.
        selectRenderer(true, false);
        set("displayTargetWidth", width);
        call("ResetWaterfallBmp");
        set("waterfall_data_ready", true);
        rt.BeginDraw();
        call("DrawWaterfallDX2D", h, width, h, 1, true);
        rt.EndDraw();
        byte[] history = readFrame(target);
        require(get("_shaders") != null, "Lost shader history before resize");
        D2D.Bitmap old = (D2D.Bitmap)get("_waterfall_bmp_dx2d");
        int original_height = old.PixelSize.Height;
        set("displayTargetHeight", 2 * h + 40);
        call("ResetWaterfallBmp");
        D2D.Bitmap larger = (D2D.Bitmap)get("_waterfall_bmp_dx2d");
        require(old.IsDisposed && larger.PixelSize.Height > original_height, "Waterfall resize failed");
        rt.BeginDraw();
        rt.Transform = Matrix3x2.Identity;
        rt.Clear(new SharpDX.Mathematics.Interop.RawColor4(1, 0, 1, 1));
        rt.DrawBitmap(larger, 1, D2D.BitmapInterpolationMode.NearestNeighbor);
        rt.EndDraw();
        byte[] grown = readFrame(target);
        bool signal = false;
        for (int x = 0; x < width * 4; x++)
        {
            require(grown[x] == history[4 * width * (h + 20) + x], "Lost the latest row on growth");
            if (x % 4 != 3 && grown[x] != 0) signal = true;
            require(grown[4 * width * original_height + x] == (x % 4 == 3 ? 255 : 0), "New row not black");
        }
        require(signal, "Missing input waterfall row");
        selectRenderer(false, false);
        set("displayTargetWidth", width - 1);
        call("ResetWaterfallBmp");
        require(larger.IsDisposed && ((D2D.Bitmap)get("_waterfall_bmp_dx2d")).PixelSize.Width == width - 1, "Waterfall width stale");
        set("displayTargetWidth", width);
        set("displayTargetHeight", 2 * h);
        call("ResetWaterfallBmp");

        // Break the deferred context after successful preparation. Classic must paint the same frame.
        drawTrace(rt, width, h);
        byte[] classic = readFrame(target);
        selectRenderer(true, false);
        object engine = get("_shaders");
        FieldInfo commands = engine.GetType().GetField("_commands", members);
        ((IDisposable)commands.GetValue(engine)).Dispose();
        commands.SetValue(engine, null);
        drawTrace(rt, width, h);
        require(get("_shaders") == null && get("_shader_error") != null, "Draw failure did not fall back");
        byte[] recovered = readFrame(target);
        for (int i = 0; i < classic.Length; i++)
            if (classic[i] != recovered[i]) throw new Exception("Recovery frame differs from Classic at byte " + i);
        selectRenderer(false, false);
        selectRenderer(true, false);
        drawTrace(rt, width, h);
        require(get("_shader_error") == null, "Shader retry failed");
        Console.WriteLine("Repeated switches, target resets, profile reset, same-frame recovery and retry passed");
    }

    [STAThread]
    private static int Main(string[] args)
    {
        try { run(args); return 0; }
        catch (Exception ex) { Console.Error.WriteLine(ex.GetBaseException()); return 1; }
    }

    private static void run(string[] args)
    {
        bool fallback = args[0] == "fallback";
        bool shaders = args[0] != "classic";
        bool test = args[1] == "check";
        int width = int.Parse(args[2]), height = int.Parse(args[3]), receivers = int.Parse(args[4]);
        int frames = test ? 180 : 360;
        int h = height / (2 * receivers);
        D3D.DeviceCreationFlags flags = D3D.DeviceCreationFlags.BgraSupport;
        D3D.Device device = fallback ? new D3D.Device(DriverType.Warp, flags, FeatureLevel.Level_9_3) :
            new D3D.Device(args[1] == "benchmark" ? DriverType.Hardware : DriverType.Warp, flags);
        D3D.Texture2DDescription desc = new D3D.Texture2DDescription
        {
            Width = width, Height = height, ArraySize = 1, MipLevels = 1, Format = DX.Format.B8G8R8A8_UNorm,
            SampleDescription = new DX.SampleDescription(1, 0), BindFlags = D3D.BindFlags.RenderTarget
        };
        D2D.PixelFormat format = new D2D.PixelFormat(desc.Format, D2D.AlphaMode.Premultiplied);
        D2D.Factory factory = new D2D.Factory();
        using (D3D.Query completed = new D3D.Query(device, new D3D.QueryDescription { Type = D3D.QueryType.Event }))
        using (D3D.Texture2D target = new D3D.Texture2D(device, desc))
        using (DX.Surface surface = target.QueryInterface<DX.Surface>())
        using (D2D.RenderTarget rt = new D2D.RenderTarget(factory, surface, new D2D.RenderTargetProperties(format)))
        {
            set("_device", device);
            set("_d2dFactory", factory);
            set("_d2dRenderTarget", rt);
            set("_bDX2Setup", true);
            init(width, height, receivers == 2);
            foreach (string name in new[] { "_waterfall_bmp_dx2d", "_waterfall_bmp2_dx2d" })
            {
                D2D.Bitmap bitmap = new D2D.Bitmap(rt, new Size2(width, h - 20), new D2D.BitmapProperties(format));
                bitmap.CopyFromMemory(new byte[width * (h - 20) * 4], width * 4);
                set(name, bitmap);
            }
            if (get("_shaders") != null || (bool)get("_use_shaders")) throw new Exception("Classic must be the default.");
            selectRenderer(shaders, fallback);
            if (!test && args[1] != "benchmark")
            {
                if (args[1] == "detail") checkDetail(rt, target, width, h);
                else if (args[1] == "switch") checkSwitches(rt, target, width, h);
                else if (args[1] == "timing") checkTiming(rt, width, h);
                else throw new ArgumentException(args[1]);
                selectRenderer(false, false);
                return;
            }
            double[] times = new double[frames];
            for (int n = 0; n < frames + 24; n++)
            {
                nextFrame(n, width, test);
                if (test && shaders && !fallback && (n == 96 || n == 136 || n == 188 || n == 195))
                    selectRenderer(n == 136 || n == 195, false);
                long start = Stopwatch.GetTimestamp();
                rt.BeginDraw();
                rt.Transform = Matrix3x2.Translation(0.5f, 0.5f);
                rt.Clear(new SharpDX.Mathematics.Interop.RawColor4(0, 0, 0, 1));
                for (int rx = 1; rx <= receivers; rx++)
                {
                    int y = (rx - 1) * 2 * h;
                    call("DrawPanadapterDX2D", y, width, h, rx, false);
                    call("DrawWaterfallDX2D", y + h, width, h, rx, true);
                }
                rt.EndDraw();
                if (!test)
                {
                    // MW0LGE(ai) Include GPU completion in hardware comparisons. No waits in the renderer.
                    D3D.DeviceContext context = device.ImmediateContext;
                    context.End(completed);
                    context.Flush();
                    while (!context.IsDataAvailable(completed, D3D.AsynchronousFlags.DoNotFlush))
                        System.Threading.Thread.SpinWait(40);
                }
                if (n >= 24) times[n - 24] = (Stopwatch.GetTimestamp() - start) * 1000.0 / Stopwatch.Frequency;
                if (!fallback && get("_shader_error") != null) throw new Exception((string)get("_shader_error"));
            }
            Array.Sort(times);
            Console.WriteLine("{0} {1}x{2} RX={3} drawing median {4:F3} ms, P95 {5:F3} ms",
                args[0], width, height, receivers, times[frames / 2], times[frames * 95 / 100]);
            if (test) File.WriteAllBytes(args[0] + ".raw", readFrame(target));
            selectRenderer(false, false);
        }
    }
}

// MW0LGE(ai) Run through the profile setters and compare the curves returned by WDSP
// against the original 1.29 band equations, independently of the fitter's sample grid.
using System;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Windows.Forms;
using Thetis;

internal static class CurveFitChecks
{
    private const BindingFlags _flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

    [DllImport("wdsp.dll", CallingConvention = CallingConvention.Cdecl)]
    private static extern int OpenChannel(int channel, int input, int dsp, int in_rate, int dsp_rate,
        int out_rate, int tx, int state, double delay_up, double slew_up, double delay_down, double slew_down, int block);

    [DllImport("wdsp.dll", CallingConvention = CallingConvention.Cdecl)]
    private static extern int CloseChannel(int channel);

    [DllImport("libfftw3-3.dll", CallingConvention = CallingConvention.Cdecl)]
    private static extern void fftw_set_timelimit(double limit);

    private static void check(bool ok, string message)
    {
        if (!ok) throw new InvalidOperationException(message);
    }

    private static object field(object obj, string name)
    {
        return obj.GetType().GetField(name, _flags).GetValue(obj);
    }

    private static void set(object obj, string name, object value)
    {
        obj.GetType().GetField(name, _flags).SetValue(obj, value);
    }

    // Initialise the actual controls without starting Thetis or its radio and UI timers.
    private static EQForm makeEQ()
    {
        var eq = (EQForm)FormatterServices.GetUninitializedObject(typeof(EQForm));
        typeof(Form).GetConstructor(Type.EmptyTypes).Invoke(eq, new object[0]);
        set(eq, "_initalising", true);
        set(eq, "_dspLock", new object());
        typeof(EQForm).GetMethod("InitializeComponent", _flags).Invoke(eq, null);
        var state = typeof(EQForm).GetNestedType("ParaEQState", BindingFlags.NonPublic);
        set(eq, "_state", Activator.CreateInstance(state, eq));
        set(eq, "_initalising", false);
        return eq;
    }

    private static void loadEQ(EQForm eq, bool rx, string data)
    {
        set(field(eq, "_state"), "RXselected", rx);
        if (rx) eq.ParaEQRXData = data;
        else eq.ParaEQTXData = data;
        var tick = typeof(EQForm).GetMethod("dspUpdateTimerTick", _flags);
        for (int i = 0; i < 2; i++) tick.Invoke(eq, new object[] { null });
        check((rx ? eq.ParaEQRXData : eq.ParaEQTXData) == data, "Original EQ changed");
    }

    private static string legacy(ucParametricEq graph, double[] f, double[] g, double[] q, bool enabled = true)
    {
        return graph.SaveToJsonFromPoints(f, g, q, 2, f[0], f.Last(), enabled).Replace("\"weight\"", "\"q\"");
    }

    private static double[] validate(ucParametricEq graph, double[] f)
    {
        double[] hz, gain, weight;
        graph.GetPointsData(out hz, out gain, out weight);
        check(graph.ParametricEQ && graph.GlobalGainDb == 2, "Lost curve mode or preamp");
        check(hz.Length >= f.Length && new[] { 5, 10, 18 }.Contains(hz.Length), "Invalid band count");
        check(hz[0] == f[0] && hz.Last() == f.Last(), "Frequency range changed");
        for (int i = 0; i < hz.Length; i++)
        {
            if (i > 0) check(hz[i] - hz[i - 1] >= 4.9999, "Frequency spacing");
            check(gain[i] >= graph.DbMin && gain[i] <= graph.DbMax, "Gain outside editor limits");
            check(weight[i] >= graph.QMin && weight[i] <= graph.QMax, "Weight outside editor limits");
        }
        return hz;
    }

    private static void compare(ucParametricEq graph, string name, double[] f, double[] g, double[] q, bool cfc)
    {
        var points = (PointF[])field(graph, "appliedCurve");
        check(points != null && points.Length == 1024, "Missing WDSP curve");
        double peak = 0, sum = 0;
        int j = 0;
        for (int m = 0; m <= 2000; m++)
        {
            double hz = f[0] + (f.Last() - f[0]) * m / 2000.0;
            double x = cfc ? hz : (hz - f[0]) / (f.Last() - f[0]);
            while (j < points.Length - 2 && points[j + 1].X < x) j++;
            double fraction = (x - points[j].X) / (points[j + 1].X - points[j].X);
            double actual = points[j].Y + (points[j + 1].Y - points[j].Y) * fraction;
            double expected = 0;
            for (int i = 0; i < f.Length; i++)
            {
                double width = Math.Max(cfc ? 93.75 : 46.875, 1000 / q[i]);
                double z = (hz - f[i]) * 2 * Math.Sqrt(2 * Math.Log(2)) / width;
                double mix = cfc ? 0.08 : 0.15;
                double tail = cfc ? mix / (1 + mix) : mix;
                expected += g[i] * (Math.Exp(-0.5 * z * z) + tail * Math.Exp(-0.5 * z * z / 6.25)) / (1 + mix);
            }
            peak = Math.Max(peak, Math.Abs(actual - expected));
            sum += (actual - expected) * (actual - expected);
        }
        double rms = Math.Sqrt(sum / 2001);
        System.Console.Write("{0} {1:F3}/{2:F3}  ", name, rms, peak);
        check(peak < 0.30 && rms < 0.06, name + " fit outside regression tolerance");
    }

    private static void edit(ucParametricEq graph)
    {
        double[] hz, gain, weight;
        graph.GetPointsData(out hz, out gain, out weight);
        check(graph.SetPointData(1, hz[1], gain[1] < 1 ? 2 : 0, weight[1]), "Edit failed");
    }

    private static void checkSaved(string data)
    {
        string json = Common.Decompress_gzip(data);
        check(json.Contains("\"weight\"") && !json.Contains("\"q\""), "Edited curve did not save as weights");
    }

    private static void exercise(EQForm eq, frmCFCConfig cfc)
    {
        var graph = (ucParametricEq)field(eq, "ucParametricEq1");
        var comp = (ucParametricEq)field(cfc, "ucCFC_comp");
        var post = (ucParametricEq)field(cfc, "ucCFC_eq");
        cfc.Active = true;
        System.Console.WriteLine("Curve error in dB (RMS/peak)");
        int[] counts = { 5, 5, 10, 10, 18, 18, 5, 10 };
        for (int test = 0; test < counts.Length; test++)
        {
            int n = counts[test];
            var f = Enumerable.Range(0, n).Select(i => Math.Round(i * 4000.0 / (n - 1), 3)).ToArray();
            var g = f.Select((v, i) => Math.Round(4 * Math.Sin(i * 0.8), 1)).ToArray();
            var q = Enumerable.Repeat(1.0, n).ToArray();
            if (test == 1 || test == 6)
            {
                g = new double[] { 0, 0, 9, 0, 0 };
                q[2] = test == 1 ? 10 : 20;
            }
            if (test == 2)
            {
                g = new double[] { 0, -3.5, 1, 4, 1, -2, 0, 3, 1, 0 };
                q = new double[] { 1, 2, 1.5, 1, 1, 3, 1, 2, 1, 1 };
            }
            if (test == 3 || test == 4)
                for (int i = 0; i < n; i++) q[i] = i % 2 == 0 ? 3 : 0.65;
            if (test == 7)
            {
                f = new double[] { 0, 100, 225, 360, 550, 900, 1450, 2100, 3000, 4000 };
                g = new double[] { 0, -2, 3, 1, -2, 0, 2, 4, 2, 0 };
                q = new double[] { 2, 2, 4, 3, 1, 3, 1, 1, 1, 1 };
            }

            string raw = Common.Compress_gzip(legacy(graph, f, g, q));
            foreach (bool rx in new[] { true, false })
            {
                loadEQ(eq, rx, raw);
                validate(graph, f);
                compare(graph, rx ? "RX" : "TX", f, g, q, false);
                edit(graph);
                string edited = rx ? eq.ParaEQRXData : eq.ParaEQTXData;
                checkSaved(edited);
                string expected = graph.SaveToJson();
                loadEQ(eq, rx, edited);
                check(graph.SaveToJson() == expected, "EQ fitted twice on reload");
            }

            var cg = g.Select(v => Math.Abs(v)).ToArray();
            var cq = q.Reverse().ToArray();
            string pair = Common.Compress_gzip(legacy(comp, f, cg, cq) + "<SEP>" + legacy(post, f, g, q));
            cfc.ConfigData = pair;
            check(cfc.ConfigData == pair, "Original CFC changed");
            check(validate(comp, f).SequenceEqual(validate(post, f)), "CFC grids differ");
            compare(comp, "CFC", f, cg, cq, true);
            compare(post, "Post", f, g, q, true);
            System.Console.WriteLine();
            edit(test % 2 == 0 ? comp : post);
            string changed = cfc.ConfigData;
            checkSaved(changed);
            string before = comp.SaveToJson() + "<SEP>" + post.SaveToJson();
            cfc.ConfigData = changed;
            check(comp.SaveToJson() + "<SEP>" + post.SaveToJson() == before, "CFC fitted twice on reload");
        }

        double[] hz = { 150, 500, 1300, 2700, 5000 };
        double[] gain = { 0, 3, 5, 6, 1 };
        double[] weights = { 2, 1, 3, 4, 1 };
        string linear = legacy(graph, hz, gain, weights, false);
        loadEQ(eq, true, Common.Compress_gzip(linear));
        cfc.ConfigData = Common.Compress_gzip(linear + "<SEP>" + linear);
        foreach (var curve in new[] { graph, comp, post })
        {
            double[] f, g, w;
            curve.GetPointsData(out f, out g, out w);
            check(!curve.ParametricEQ && f.SequenceEqual(hz) && g.SequenceEqual(gain), "Linear data was fitted");
        }
        string flat = legacy(graph, hz, new double[5], weights);
        loadEQ(eq, false, Common.Compress_gzip(flat));
        check(validate(graph, hz).SequenceEqual(hz), "Flat band positions changed");
        string high = legacy(comp, hz, Enumerable.Repeat(16.0, 5).ToArray(), weights);
        cfc.ConfigData = Common.Compress_gzip(high + "<SEP>" + flat);
        check(validate(comp, hz).SequenceEqual(validate(post, hz)), "Clipped CFC pair");
        System.Console.WriteLine("Curve fits, bounds, preservation and reload passed");
    }

    [STAThread]
    public static int Main()
    {
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.ThrowException);
        var opened = new System.Collections.Generic.List<int>();
        try
        {
            // Avoid planning a full set of FFTs in an empty test directory.
            fftw_set_timelimit(0.0005);
            foreach (int channel in new[] { 0, 1, 2, 10 })
            {
                bool tx = channel == 10;
                check(OpenChannel(channel, 64, 256, 48000, tx ? 96000 : 48000, tx ? 192000 : 48000,
                    tx ? 1 : 0, 0, 0, 0.01, 0, 0.01, 1) == 0, "Unable to open test channel");
                opened.Add(channel);
            }
            using (var eq = makeEQ())
            using (var cfc = new frmCFCConfig()) exercise(eq, cfc);
            return 0;
        }
        catch (Exception ex)
        {
            System.Console.Error.WriteLine(ex);
            return 1;
        }
        finally
        {
            foreach (int channel in opened) CloseChannel(channel);
        }
    }
}

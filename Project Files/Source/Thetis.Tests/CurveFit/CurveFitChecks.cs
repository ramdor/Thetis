/*  CurveFitChecks.cs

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

// MW0LGE(ai) Run through the profile setters and compare the curves returned by WDSP
// against the original 1.29 band equations, independently of the fitter's sample grid.
using System;
using System.Data;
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
        EQForm eq = (EQForm)FormatterServices.GetUninitializedObject(typeof(EQForm));
        typeof(Form).GetConstructor(Type.EmptyTypes).Invoke(eq, new object[0]);
        set(eq, "_initalising", true);
        set(eq, "_dspLock", new object());
        typeof(EQForm).GetMethod("InitializeComponent", _flags).Invoke(eq, null);
        Type state = typeof(EQForm).GetNestedType("ParaEQState", BindingFlags.NonPublic);
        set(eq, "_state", Activator.CreateInstance(state, eq));
        set(eq, "_initalising", false);
        return eq;
    }

    private static void loadEQ(EQForm eq, bool rx, string data)
    {
        set(field(eq, "_state"), "RXselected", rx);
        if (rx) eq.ParaEQRXData = data;
        else eq.ParaEQTXData = data;
        MethodInfo tick = typeof(EQForm).GetMethod("dspUpdateTimerTick", _flags);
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
        PointF[] points = (PointF[])field(graph, "appliedCurve");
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
        ucParametricEq graph = (ucParametricEq)field(eq, "ucParametricEq1");
        ucParametricEq comp = (ucParametricEq)field(cfc, "ucCFC_comp");
        ucParametricEq post = (ucParametricEq)field(cfc, "ucCFC_eq");
        cfc.Active = true;
        System.Console.WriteLine("Curve error in dB (RMS/peak)");
        int[] counts = { 5, 5, 10, 10, 18, 18, 5, 10 };
        for (int test = 0; test < counts.Length; test++)
        {
            int n = counts[test];
            double[] f = Enumerable.Range(0, n).Select(i => Math.Round(i * 4000.0 / (n - 1), 3)).ToArray();
            double[] g = f.Select((v, i) => Math.Round(4 * Math.Sin(i * 0.8), 1)).ToArray();
            double[] q = Enumerable.Repeat(1.0, n).ToArray();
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

            double[] cg = g.Select(v => Math.Abs(v)).ToArray();
            double[] cq = q.Reverse().ToArray();
            // MW0LGE(ai) Verify non-zero post-EQ gains and Q against the original compression frequencies.
            double[] post_f = test == 7 ? Enumerable.Range(0, n).Select(i => i * 4000.0 / (n - 1)).ToArray() : f;
            string pair = Common.Compress_gzip(legacy(comp, f, cg, cq) + "<SEP>" + legacy(post, post_f, g, q));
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
        foreach (ucParametricEq curve in new[] { graph, comp, post })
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
        checkLegacyCFC(cfc, comp, post);
        checkCFCMigration(cfc.ConfigData); // MW0LGE(ai)
        System.Console.WriteLine("Curve fits, bounds, preservation and reload passed");
    }

    // MW0LGE(ai) Recreate the two independent grids from a 2.10.3 export without storing the database.
    private static void checkLegacyCFC(frmCFCConfig cfc, ucParametricEq comp, ucParametricEq post)
    {
        double[] f = { 50, 150, 420, 500, 700, 1250, 1600, 2500, 3700, 4000 };
        double[] g = { 0, 4, 2, 1, 1, 0, 3, 0, 4, 0 };
        double[] q = { 4, 4, 4, 4, 4, 4, 4, 4, 1, 4 };
        double[] other = Enumerable.Range(0, 10).Select(i => Math.Round(50 + i * 3950.0 / 9, 3)).ToArray();
        double[] flat = new double[10];
        double[] post_q = Enumerable.Repeat(4.0, 10).ToArray();
        string first = legacy(comp, f, g, q);
        string second = legacy(post, other, flat, post_q);
        string raw = Common.Compress_gzip(first + "<SEP>" + second);
        cfc.Active = false;
        cfc.ConfigData = raw;
        check(!(bool)field(cfc, "_pending_profile_warning") && cfc.ConfigData == raw, "Legacy profile rejected or rewritten");
        cfc.Active = true;
        check(validate(comp, f).SequenceEqual(validate(post, f)), "Post-EQ did not follow compression");
        string fitted = comp.SaveToJson() + post.SaveToJson();
        cfc.ConfigData = Common.Compress_gzip(first + "<SEP>" + legacy(post, f, flat, post_q));
        check(comp.SaveToJson() + post.SaveToJson() == fitted, "Legacy frequencies were not reconciled before fitting");

        // Weighted pairs, mixed formats, missing Q, invalid order, modes and counts must never be repaired.
        string weighted = first.Replace("\"q\"", "\"weight\"");
        string bad = Common.Compress_gzip(weighted + "<SEP>" + second.Replace("\"q\"", "\"weight\""));
        // MW0LGE(ai) A weight field on its own must never bypass the original-profile backup.
        MethodInfo valid = typeof(frmCFCConfig).GetMethod("IsWeightedProfile", _flags);
        check(!(bool)valid.Invoke(cfc, new object[] { Common.Decompress_gzip(bad) }) &&
            !(bool)valid.Invoke(cfc, new object[] { Common.Decompress_gzip(raw) }) &&
            (bool)valid.Invoke(cfc, new object[] { weighted + "<SEP>" + weighted }), "CFC backup classification");
        string high = legacy(comp, f.Select(x => x + 5000).ToArray(), g, q, false);
        foreach (string fallback in new[] { "", bad })
        {
            cfc.ConfigData = Common.Compress_gzip(high + "<SEP>" + high);
            check(comp.FrequencyMinHz == 5050, "High range not loaded");
            cfc.ConfigData = fallback;
            check(cfc.ConfigData == fallback && new[] { comp, post }.All(curve =>
                curve.FrequencyMinHz == 0 && curve.FrequencyMaxHz == 4000 && curve.BandCount == 10),
                "CFC fallback inherited the previous range");
        }
        cfc.Active = false;
        foreach (string invalid in new[] {
            bad, "invalid", Common.Compress_gzip(first + "<SEP>" + weighted),
            Common.Compress_gzip(first + "<SEP>" + second.Replace("\"q\"", "\"missing\"")),
            Common.Compress_gzip(first + "<SEP>" + legacy(post, other, flat, post_q, false)),
            Common.Compress_gzip(first + "<SEP>" + legacy(post, other.Take(5).ToArray(), new double[5], post_q.Take(5).ToArray())),
            Common.Compress_gzip(first + "<SEP>" + legacy(post, other.Select((v, i) => i == 4 ? 100 : v).ToArray(), flat, post_q)) })
        {
            cfc.ConfigData = invalid;
            check((bool)field(cfc, "_pending_profile_warning") && !comp.ParametricEQ && !post.ParametricEQ, "Invalid pair was used");
            check(cfc.ConfigData == invalid, "Inactive original lost");
        }
        cfc.Active = true;
        check(!(bool)field(cfc, "_pending_profile_warning"), "Warning not consumed on activation");
        cfc.Active = false;
        cfc.ConfigData = bad;
        cfc.ConfigData = raw;
        check(!(bool)field(cfc, "_pending_profile_warning"), "Previous warning leaked into another profile");
        cfc.Active = true;
        check(cfc.ConfigData == raw, "Original changed on activation");
        edit(post);
        checkSaved(cfc.ConfigData);
        System.Console.WriteLine("Independent legacy grids, original data, activation and strict CFC validation passed");
    }

    // MW0LGE(ai) Exercise both schema repair and database import without opening a user database.
    private static void checkCFCMigration(string curve)
    {
        Type db = typeof(Setup).Assembly.GetType("Thetis.DB");
        const BindingFlags flags = BindingFlags.NonPublic | BindingFlags.Static;
        FieldInfo data = db.GetField("ds", BindingFlags.Public | BindingFlags.Static);
        object previous = data.GetValue(null);
        using (DataSet factory = new DataSet())
        using (DataSet source = new DataSet())
        {
            try
            {
                data.SetValue(null, factory);
                db.GetMethod("AddTXProfileTable", flags).Invoke(null, new object[] { "TXProfileDef", true });
                MethodInfo ensure = db.GetMethod("EnsureTXAudioOptions", flags);
                MethodInfo expand = db.GetMethod("expandOldTxProfileTable", flags);
                DataTable options = source.Tables.Add("Options");
                options.Columns.Add("Key");
                options.Columns.Add("Value");
                DataRow option = options.Rows.Add("chkCFC_legacy", "False");
                DataTable profiles = source.Tables.Add("TXProfile");
                profiles.Columns.Add("Name");
                profiles.Columns.Add("CFCParaEQData");
                profiles.Rows.Add("Default", curve);
                profiles.Rows.Add("Sliders", "");
                for (int pass = 0; pass < 3; pass++)
                {
                    bool expected = pass == 2;
                    DataTable imported = (DataTable)expand.Invoke(null, new object[] { profiles });
                    ensure.Invoke(null, new object[] { profiles });
                    foreach (DataTable table in new[] { imported, profiles })
                    {
                        check((bool)table.Rows[0]["CFCUseLegacy"] == expected && (bool)table.Rows[1]["CFCUseLegacy"] &&
                            (string)table.Rows[0]["CFCParaEQData"] == curve, "CFC mode or original lost");
                        check((bool)table.NewRow()["CFCUseLegacy"], "New profile inherited old mode");
                    }
                    // The saved profile wins when the Setup checkbox later changes.
                    option["Value"] = pass == 0 ? "True" : "False";
                    if (pass == 1) profiles.Rows[0]["CFCUseLegacy"] = true;
                }
                System.Console.WriteLine("CFC migration, per-profile modes, backups and fallback ranges passed");
            }
            finally { data.SetValue(null, previous); }
        }
    }

    [STAThread]
    public static int Main()
    {
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.ThrowException);
        System.Collections.Generic.List<int> opened = new System.Collections.Generic.List<int>();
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
            using (EQForm eq = makeEQ())
            using (frmCFCConfig cfc = new frmCFCConfig()) exercise(eq, cfc);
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

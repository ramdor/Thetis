/*  DesignerChecks.cs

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

// MW0LGE(ai) Check the actual designer controls and Setup's settings traversal without a radio.
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Data;
using System.IO;
using System.Reflection;
using System.Windows.Forms;

internal static class DesignerChecks
{
    private const BindingFlags _members = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

    private static void check(bool ok, string message)
    {
        if (!ok) throw new InvalidOperationException(message);
    }

    private static Control child(Control parent, string name)
    {
        Control[] found = parent.Controls.Find(name, true);
        check(found.Length == 1, parent.Name + " needs one " + name);
        return found[0];
    }

    private static Form dialog(string name, params object[] args)
    {
        Type type = typeof(Thetis.Setup).Assembly.GetType("Thetis." + name, true);
        return (Form)Activator.CreateInstance(type, _members, null, args, null);
    }

    private static void designHost()
    {
        using (DesignSurface surface = new DesignSurface(typeof(Form)))
        {
            IDesignerHost host = (IDesignerHost)surface.GetService(typeof(IDesignerHost));
            foreach (Type type in new[] { typeof(Thetis.VacPanel), typeof(Thetis.DisplayRateBox) })
            {
                Control control = (Control)host.CreateComponent(type);
                ((Form)host.RootComponent).Controls.Add(control);
                check(host.GetDesigner(control) != null, type.Name + " has no control designer");
            }
        }
        foreach (string name in new[] { "VacEditor", "VacStatistics", "VacOptimiser", "WebClientSettings", "DiversityDetails" })
        using (Form form = dialog(name))
        {
            check(form.Controls.Count > 0, name + " has no designer controls");
            form.PerformLayout();
            if (name == "VacEditor") check(((TabControl)child(form, "_tabs")).TabCount == 4, "Missing editor page");
            if (name == "WebClientSettings") check(form.AcceptButton != null && form.CancelButton != null, "Web dialog buttons");
        }
        Console.WriteLine("Designer host and standalone forms passed");
    }

    // MW0LGE(ai) Upgrade each missing setting independently and never replace a saved CW choice.
    private static void nnrOptions()
    {
        Type db = typeof(Thetis.Setup).Assembly.GetType("Thetis.DB", true);
        MethodInfo restore = db.GetMethod("restoreNNROptions", BindingFlags.Static | BindingFlags.NonPublic);
        DataTable options = new DataTable("Options");
        options.PrimaryKey = new[] { options.Columns.Add("Key") };
        options.Columns.Add("Value");
        restore.Invoke(null, new object[] { options, null });
        check(options.Rows.Count == 0, "NR3 fresh defaults");
        options.Rows.Add("chkNNRPremium1", "True");
        options.Rows.Add("udNNRFloor1", "-42");
        options.Rows.Add("chkNNRPremium2", "False");
        options.Rows.Add("udNNRFloor2", "-17");
        DataTable legacy = options.Copy();
        restore.Invoke(null, new object[] { options, null });
        check(options.Rows.Count == 8 && (string)options.Rows.Find("chkNNRCWPremium1")["Value"] == "True" &&
            (string)options.Rows.Find("udNNRCWFloor2")["Value"] == "-17", "Shared NR3 settings");
        options.Rows.Find("chkNNRCWPremium1")["Value"] = "False";
        options.Rows.Remove(options.Rows.Find("udNNRCWFloor1"));
        options.Rows.Remove(options.Rows.Find("chkNNRCWPremium2"));
        options.Rows.Find("udNNRCWFloor2")["Value"] = "-30";
        restore.Invoke(null, new object[] { options, null });
        restore.Invoke(null, new object[] { options, null });
        check(options.Rows.Count == 8 && (string)options.Rows.Find("chkNNRCWPremium1")["Value"] == "False" &&
            (string)options.Rows.Find("udNNRCWFloor1")["Value"] == "-42" && (string)options.Rows.Find("chkNNRCWPremium2")["Value"] == "False" &&
            (string)options.Rows.Find("udNNRCWFloor2")["Value"] == "-30" && (string)options.Rows.Find("chkNNRPremium1")["Value"] == "True" &&
            (string)options.Rows.Find("udNNRFloor2")["Value"] == "-17", "Independent NR3 settings");
        DataTable imported = legacy.Clone();
        restore.Invoke(null, new object[] { imported, options });
        check(imported.Rows.Count == 8 && (string)imported.Rows.Find("udNNRCWFloor2")["Value"] == "-30", "Import split NR3 settings");
        restore.Invoke(null, new object[] { imported, legacy });
        check((string)imported.Rows.Find("udNNRCWFloor2")["Value"] == "-17" &&
            (string)imported.Rows.Find("chkNNRCWPremium1")["Value"] == "True", "Import shared NR3 settings");
        Console.WriteLine("NR3 defaults, shared, partial, split and imported Voice/CW options passed");
    }

    // MW0LGE(ai) Exercise real radio and PC headers with a small, deliberately unaligned split limit.
    private static void recordingFiles()
    {
        Type type = typeof(Thetis.Setup).Assembly.GetType("Thetis.RecordingFile", true);
        ConstructorInfo constructor = type.GetConstructors(_members)[0];
        Type format_type = constructor.GetParameters()[1].ParameterType;
        object format = Activator.CreateInstance(format_type, 48000, 24, 2);
        foreach (bool pc in new[] { false, true })
        {
            string stem = pc ? "pc" : "slot_1";
            byte[] samples = new byte[60];
            for (int i = 0; i < samples.Length; i++) samples[i] = (byte)i;
            File.WriteAllText(stem + "-part002.wav", "keep");
            File.WriteAllText(stem + "-part003.json", "keep");
            List<string> files = new List<string>();
            using (IDisposable output = (IDisposable)constructor.Invoke(new object[] { stem + ".wav", format, pc, 26 }))
            {
                Action<string, double> completed = (path, seconds) =>
                {
                    check(seconds == files.Count * 4 / 48000.0, "Recording part timestamp");
                    files.Add(path);
                };
                type.GetProperty("PartCompleted", _members).SetValue(output, completed);
                MethodInfo write = type.GetMethod("Write", _members);
                write.Invoke(output, new object[] { samples, 0, 24 });
                check(files.Count == 0 && !File.Exists(stem + "-part004.wav"), "Empty recording part");
                write.Invoke(output, new object[] { samples, 24, 36 });
                files.Add((string)type.GetProperty("CurrentPath", _members).GetValue(output));
            }
            check(files.Count == 3 && files[0] == stem + ".wav" && files[1] == stem + "-part004.wav" &&
                files[2] == stem + "-part005.wav", "Recording names");
            check(File.ReadAllText(stem + "-part002.wav") == "keep" && File.ReadAllText(stem + "-part003.json") == "keep",
                "Overwritten recording");
            int index = 0;
            foreach (string file in files)
            {
                byte[] bytes = File.ReadAllBytes(file);
                check(BitConverter.ToInt32(bytes, 4) == bytes.Length - 8, "RIFF size");
                int offset = 12;
                while (BitConverter.ToInt32(bytes, offset) != 0x61746164)
                    offset += 8 + BitConverter.ToInt32(bytes, offset + 4);
                int length = BitConverter.ToInt32(bytes, offset + 4);
                check(length == Math.Min(24, samples.Length - index) && offset + 8 + length == bytes.Length, "WAV size");
                for (int i = 0; i < length; i++) check(bytes[offset + 8 + i] == samples[index++], "Lost recording frame");
            }
            check(index == samples.Length, "Recording length");
        }
        Console.WriteLine("Radio and PC WAV splitting, stereo frames, headers, timestamps and collisions passed");
    }

    private static void settings(Thetis.Setup setup)
    {
        Dictionary<string, Control> controls = new Dictionary<string, Control>();
        typeof(Thetis.Setup).GetMethod("getControlList", _members).Invoke(setup, new object[] { setup, controls });
        foreach (string key in new[] { "chkALCTruePeak", "chkPhaseAuto", "chkAuxDemand", "chkBroadcast1",
            "chkBroadcast2", "chkBroadcast384", "chkBroadcast50", "udBroadcastSQ", "chkNNRPremium1",
            "chkNNRPremium2", "udNNRFloor1", "udNNRFloor2", "chkFollowMonitor", "comboDisplayRenderer" })
            check(controls.ContainsKey(key) && controls[key] == child(setup, key), "Missing Setup setting " + key);
        // MW0LGE(ai) Preserve stop-on-MOX for new and existing users.
        CheckBox continuous = (CheckBox)controls["chkRecording_continueRXTX"];
        check(!continuous.Checked && continuous.Parent.ClientRectangle.Contains(continuous.Bounds), "Continuous recording default or bounds");
        foreach (Control item in continuous.Parent.Controls)
            check(continuous == item || !continuous.Bounds.IntersectsWith(item.Bounds), "Recording option overlaps " + item.Name);
        // MW0LGE(ai) All original and grouped switches must participate in normal Setup persistence.
        Control legacy_page = child(setup, "tpLegacyItems");
        foreach (Control left in legacy_page.Controls)
        {
            check(legacy_page.ClientRectangle.Contains(left.Bounds), "Clipped Legacy Items group " + left.Name);
            foreach (Control right in legacy_page.Controls)
                check(left == right || !left.Bounds.IntersectsWith(right.Bounds), "Legacy Items overlap " + left.Name + " / " + right.Name);
        }
        int switches = 0;
        foreach (Control group in legacy_page.Controls)
            foreach (Control item in group.Controls)
                if (item is CheckBox)
                {
                    check(controls.ContainsKey(item.Name) && controls[item.Name] == item, "Missing " + item.Name);
                    switches++;
                }
        check(switches == 33, "Legacy Items options"); // MW0LGE(ai) Includes PA profile visibility.
        check(!controls.ContainsKey("chkTCIWebRunning") && !controls.ContainsKey("txtTCIWebUrl") &&
            !controls.ContainsKey("_tx"), "Separate server or routing settings entered the Setup list");
        check(((CheckBox)controls["chkBroadcast384"]).Checked && ((NumericUpDown)controls["udBroadcastSQ"]).Value == 8,
            "Broadcast FM defaults");
        foreach (string rx in new[] { "1", "2" })
        {
            // MW0LGE(ai) Voice keeps the original keys. Both rows must participate in Setup save and Cancel.
            Control group = child(setup, "grpNNR" + rx);
            foreach (string mode in new[] { "", "CW" })
            {
                CheckBox premium = (CheckBox)controls["chkNNR" + mode + "Premium" + rx];
                NumericUpDown floor = (NumericUpDown)controls["udNNR" + mode + "Floor" + rx];
                check(premium.Parent == group && floor.Parent == group && !premium.Checked, "NR3 controls for RX" + rx);
                check(floor.Minimum == -50 && floor.Maximum == -10 && floor.Value == -25, "NR3 limits for RX" + rx);
            }
            foreach (Control item in group.Controls)
            {
                check(group.ClientRectangle.Contains(item.Bounds), "Clipped " + item.Name);
                foreach (Control other in group.Controls)
                    check(item == other || !item.Bounds.IntersectsWith(other.Bounds), item.Name + " overlaps " + other.Name);
            }
            child(child(setup, "grpVAC" + rx + "ResamplerAdvanced"), "btnVAC" + rx + "Optimise");
        }
        Control phase = child(setup, "grpPhRot");
        foreach (string name in new[] { "chkPhaseAuto", "lblPhaseState", "btnPhaseReset", "lblPhaseIn",
            "lblPhaseOut", "lblPhaseAsymmetry" })
            check(phase.ClientRectangle.Contains(child(phase, name).Bounds), "Clipped phase control " + name);
        Console.WriteLine("Setup settings, original VAC tabs and separate storage passed");
    }

    // MW0LGE(ai) Run the same live bindings and string/NumericUpDown restore paths used by Setup.
    private static void density(Thetis.Setup setup)
    {
        typeof(Thetis.Setup).GetMethod("initRendererSelection", _members).Invoke(setup, null);
        Dictionary<string, Control> controls = new Dictionary<string, Control>();
        typeof(Thetis.Setup).GetMethod("getControlList", _members).Invoke(setup, new object[] { setup, controls });
        Control page = child(setup, "tpDisplayDPX");
        check(((TabControl)page.Parent).TabPages.IndexOf((TabPage)page) == 4, "Changed existing display tabs");
        Type display = typeof(Thetis.Setup).Assembly.GetType("Thetis.Display", true);
        BindingFlags flags = BindingFlags.NonPublic | BindingFlags.Static;
        MethodInfo options = display.GetMethod("GetDpx", flags);
        MethodInfo click = typeof(Button).GetMethod("OnClick", _members);
        int channel = 0;
        foreach (string suffix in new[] { "RX1", "RX2", "TX" })
        {
            Control group = child(page, "grpDPX" + suffix);
            check(page.ClientRectangle.Contains(group.Bounds), "DPX group clipped");
            foreach (Control control in group.Controls)
            {
                check(group.ClientRectangle.Contains(control.Bounds), "Clipped " + control.Name);
                foreach (Control other in group.Controls)
                    check(control == other || !control.Bounds.IntersectsWith(other.Bounds), "Overlap " + control.Name + " / " + other.Name);
                if (control is NumericUpDown || control is ComboBox || control is CheckBox)
                    check(controls[control.Name] == control, "DPX setting omitted " + control.Name);
                if (control is Button) check(!controls.ContainsKey(control.Name), "Transient DPX setting saved");
            }
            ComboBox mode = (ComboBox)controls["comboDPXMode" + suffix];
            ComboBox palette = (ComboBox)controls["comboDPXPalette" + suffix];
            NumericUpDown half_life = (NumericUpDown)controls["udDPXHalfLife" + suffix];
            CheckBox glow = (CheckBox)controls["chkDPXGlow" + suffix];
            Button hold = (Button)child(group, "btnDPXHold" + suffix);
            check(mode.SelectedIndex == 0 && !hold.Enabled && half_life.Value == 1 &&
                palette.Items.Count == 6 && mode.Items.Count == 3 && glow.Checked, "DPX defaults");
            glow.Checked = false;
            mode.Text = "Density + live line";
            palette.Text = "Amber";
            half_life.Value = 2.5m;
            check(hold.Enabled, "DPX hold unavailable");
            click.Invoke(hold, new object[] { EventArgs.Empty });
            object state = options.Invoke(null, new object[] { channel });
            Type type = state.GetType();
            check((int)type.GetField("Mode", _members).GetValue(state) == 2 &&
                (int)type.GetField("Palette", _members).GetValue(state) == 4 &&
                (float)type.GetField("HalfLife", _members).GetValue(state) == 2500f &&
                !(bool)type.GetField("Glow", _members).GetValue(state) &&
                (bool)type.GetField("Hold", _members).GetValue(state), "DPX settings " + suffix);
            click.Invoke(child(group, "btnDPXClear" + suffix), new object[] { EventArgs.Empty });
            object cleared = options.Invoke(null, new object[] { channel++ });
            check((int)type.GetField("Revision", _members).GetValue(cleared) != (int)type.GetField("Revision", _members).GetValue(state),
                "Clear did not invalidate history");
            click.Invoke(child(group, "btnDPXDefaults" + suffix), new object[] { EventArgs.Empty });
            check(mode.SelectedIndex == 0 && palette.SelectedIndex == 0 && !hold.Enabled && half_life.Value == 1 && glow.Checked, "DPX reset");
        }
        ComboBox renderer = (ComboBox)controls["comboDisplayRenderer"];
        check(renderer.SelectedIndex == 0, "DPX enabled shaders without permission");
        // MW0LGE(ai) The off-screen Setup form hides all its children. Check their own visibility flags.
        check(page.Controls.Find("btnDPXRenderer", true).Length == 0, "Unexpected DPX renderer shortcut");
        Control message = child(page, "lblDPXUnavailable");
        MethodInfo update = typeof(Thetis.Setup).GetMethod("updateDensityStatus", _members);
        MethodInfo state_flag = typeof(Control).GetMethod("GetState", _members);
        Action<bool, string> verify = (active, text) =>
        {
            update.Invoke(setup, null);
            foreach (Control item in page.Controls)
            {
                bool visible = (bool)state_flag.Invoke(item, new object[] { 2 }); // Control.STATE_VISIBLE
                check(visible == (item == message ? !active : active), "DPX visibility " + item.Name);
            }
            if (!active) check(message.Text.Contains(text), "Missing shader instructions");
        };
        verify(false, "Setup > Display > General");
        ComboBox saved = (ComboBox)controls["comboDPXPaletteRX1"];
        saved.SelectedIndex = 4;
        renderer.SelectedIndex = 1;
        verify(false, "Waiting");
        FieldInfo shaders = display.GetField("_shaders", flags);
        FieldInfo failure = display.GetField("_dpx_error", flags);
        try
        {
            shaders.SetValue(null, Activator.CreateInstance(shaders.FieldType, true));
            verify(true, "");
            failure.SetValue(null, "Test failure");
            verify(false, "retry");
            failure.SetValue(null, null);
            verify(true, "");
            renderer.SelectedIndex = 0;
            verify(false, "Direct3D 11 (Shaders)");
            check(saved.SelectedIndex == 4, "Switching renderer changed the DPX palette");
        }
        finally
        {
            shaders.SetValue(null, null);
            failure.SetValue(null, null);
            renderer.SelectedIndex = 0;
        }
        Console.WriteLine("DPX layout, settings recovery, hold, clear, defaults and shader availability passed");
    }

    private static void routing(Thetis.Setup setup)
    {
        Control panel = child(child(setup, "tpVacRouting"), "vacPanel");
        DataGridView grid = (DataGridView)child(panel, "_grid");
        check(grid.Rows.Count == 2 && grid.Columns.Count == 11, "Initial routing table");
        for (int id = 0; id < 2; id++)
        {
            using (Form stats = dialog("VacStatistics", setup, id))
            using (Form optimiser = dialog("VacOptimiser", setup, id))
            {
                check(((DataGridView)child(stats, "table")).Columns.Count == 12, "Statistics columns");
                check(((DataGridView)child(optimiser, "_comparison")).Rows.Count > 0, "Empty preset comparison");
                check(stats.Icon == setup.Icon && optimiser.Icon == setup.Icon, "Setup icons");
            }
        }
        Console.WriteLine("Routing, statistics and optimiser passed");
    }

    [STAThread]
    public static int Main()
    {
        try
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            designHost();
            using (Thetis.Setup setup = new Thetis.Setup(null))
            {
                recordingFiles(); // MW0LGE(ai)
                nnrOptions(); // MW0LGE(ai)
                settings(setup);
                routing(setup);
                density(setup); // MW0LGE(ai)
            }
            return 0;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine(ex);
            return 1;
        }
    }
}

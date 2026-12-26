/*  VacChecks.cs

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

// MW0LGE(ai) Exercise the built application without starting Thetis, PortAudio or a radio.
using System;
using System.Data;
using System.Reflection;
using System.Windows.Forms;

internal static class VacChecks
{
    private const BindingFlags flags = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Instance;
    private static Assembly _app;

    private static Type type(string name) { return _app.GetType("Thetis." + name, true); }
    private static object call(object obj, string name, params object[] args)
    {
        return (obj as Type ?? obj.GetType()).GetMethod(name, flags).Invoke(obj is Type ? null : obj, args);
    }

    private static object get(object obj, string name) { return obj.GetType().GetProperty(name, flags).GetValue(obj, null); }
    private static void set(object obj, string name, object value)
    {
        PropertyInfo prop = obj.GetType().GetProperty(name, flags);
        if (prop.PropertyType.IsEnum) value = Enum.ToObject(prop.PropertyType, value);
        prop.SetValue(obj, value, null);
    }

    private static void check(bool result, string test)
    {
        if (!result) throw new Exception(test);
    }

    private static DataSet database(string layout)
    {
        DataSet data = new DataSet("Data");
        DataTable table = data.Tables.Add(layout == null ? "Other" : "VacRouting");
        table.Columns.Add("Key");
        table.Columns.Add("Value");
        table.Rows.Add("Layout", layout ?? "");
        return data;
    }

    private static void imports()
    {
        Type db = type("DB");
        FieldInfo ds = db.GetField("ds", flags);
        foreach (string incoming in new[] { "imported", "", null })
        {
            ds.SetValue(null, database("local"));
            database(incoming).WriteXml("input.xml", XmlWriteMode.WriteSchema);
            check((bool)call(db, "ImportAndMergeDatabase", "input.xml", null, true), "DB import");
            DataTable result = ((DataSet)ds.GetValue(null)).Tables["VacRouting"];
            check(result.Rows.Count == 1 && (string)result.Rows[0]["Value"] == (incoming ?? "local"), "DB layout");
        }
    }

    // MW0LGE(ai) Migrate customised, sparse profiles without sharing values or altering the factory preset.
    private static void profileMigration()
    {
        Type db = type("DB");
        FieldInfo ds = db.GetField("ds", flags);
        DataSet data = new DataSet("Data");
        ds.SetValue(null, data);
        call(db, "AddTXProfileTable", "TXProfile", false);
        call(db, "AddTXProfileTable", "TXProfileDef", true);
        DataSet old = new DataSet("Data");
        DataTable table = old.Tables.Add("TXProfile");
        table.Columns.Add("Name");
        table.Columns.Add("MicGain", typeof(int));
        table.Columns.Add("FMMicGain", typeof(int));
        table.Columns.Add("VAC_Routing");
        table.Columns.Add("TXParaEQData");
        table.Columns.Add("CFCParaEQData");
        table.Rows.Add("Default", 7, 9, "layout", "eq", "cfc");
        table.Rows.Add("Bob's SSB", DBNull.Value, DBNull.Value, DBNull.Value, DBNull.Value, DBNull.Value);
        old.WriteXml("profiles.xml", XmlWriteMode.WriteSchema);
        check((bool)call(db, "ImportAndMergeDatabase", "profiles.xml", null, true), "profile migration");
        data = (DataSet)ds.GetValue(null);
        DataRow first = data.Tables["TXProfile"].Select("Name = 'Default'")[0];
        DataRow next = data.Tables["TXProfile"].Select("Name = 'Bob''s SSB'")[0];
        DataRow preset = data.Tables["TXProfileDef"].Select("Name = 'Default'")[0];
        check((int)first["MicGain"] == 7 && (int)first["FMMicGain"] == 9, "custom Default");
        check((string)first["VAC_Routing"] == "layout" && (string)first["TXParaEQData"] == "eq" &&
              (string)first["CFCParaEQData"] == "cfc", "profile routing and curves");
        check((int)preset["MicGain"] != 7 && (bool)next["EQUseLegacy"] && (bool)next["CFCUseLegacy"], "factory defaults");
        foreach (DataColumn column in data.Tables["TXProfile"].Columns)
            if (column.ColumnName != "Name") check(Equals(next[column], preset[column.ColumnName]), "profile leak " + column.ColumnName);
        check(!(bool)call(db, "NeedsTXProfileUpgrade"), "current schema");
        data.Tables["TXProfileDef"].Columns.Remove("CFCUseLegacy");
        check((bool)call(db, "NeedsTXProfileUpgrade"), "early 2.10.4 schema");
    }

    private static void routing()
    {
        Type router = type("VacRouter");
        string[] status = (string[])router.GetField("_status", flags).GetValue(null);
        for (int id = 0; id < 2; ++id)
        {
            router.GetField("_legacy_tx", flags).SetValue(null, id);
            status[1 - id] = "Running";
            foreach (string state in new[] { "Running", "Disconnected", "Device error", null })
            {
                status[id] = state;
                check((bool)call(router, "AllowVox", true, true, true, false) == (state == "Running"), "automatic VOX");
                check(!(bool)call(router, "AllowVox", true, id != 0, id != 1, false), "inactive VOX");
                check(!(bool)call(router, "AllowVox", true, true, true, true), "mic bypass");
            }

            object source = call(type("VacCable"), "Create", id);
            set(((Array)get(source, "Paths")).GetValue(4), "When", 3);
            foreach (bool custom in new[] { false, true })
            {
                set(source, "Matrix", custom);
                object copy = call(source, "Duplicate", id, 3, 50);
                Array paths = (Array)get(copy, "Paths");
                check(!(bool)get(copy, "Enabled") && (bool)get(copy, "Matrix"), "duplicate state");
                check((int)get(paths.GetValue(4), "When") == (custom ? 3 : 0), "dormant microphone");
                check((int)get(paths.GetValue(id == 0 ? 0 : 2), "When") != 0, "receiver retained");
            }
        }
    }

    private static void profiles()
    {
        Type audio = type("Audio");
        Type router = type("VacRouter");
        DataTable table = new DataTable();
        DataRow row = table.Rows.Add();
        check(!(bool)call(router, "ChangesRouting", row), "pre-routing profile");
        table.Columns.Add("VAC_Routing");
        check(!(bool)call(router, "ChangesRouting", row), "empty routing");
        row[0] = "changed";
        check((bool)call(router, "ChangesRouting", row), "changed routing");
        audio.GetField("rx2_enabled", flags).SetValue(null, true);
        // MW0LGE(ai) The current RX volume must never set the copied TX monitor level.
        foreach (int tx_af in new[] { 0, 20, 80 })
        foreach (double rx_af in new[] { 0.0, .2, .8 })
        foreach (bool split in new[] { false, true })
        foreach (bool mon in new[] { false, true })
        {
            audio.GetField("monitor_volume", flags).SetValue(null, rx_af);
            audio.GetField("vfob_tx", flags).SetValue(null, split);
            audio.GetField("mon", flags).SetValue(null, mon);
            for (int id = 0; id < 2; ++id)
            {
                object copy = call(call(type("VacCable"), "Create", id), "Duplicate", id, 3, tx_af);
                Array paths = (Array)get(copy, "Paths");
                int expected = split == (id == 1) ? 1 : 3;
                check((int)get(paths.GetValue(id == 0 ? 0 : 2), "When") == expected, "split RX");
                if (id == 0) check((int)get(paths.GetValue(1), "When") == expected, "split sub");
                object monitor = paths.GetValue(3);
                bool audible = mon && id == 0 && tx_af != 0;
                check((int)get(monitor, "When") == (audible ? 3 : 0), "MON");
                if (audible) check((int)get(monitor, "Gain") == (tx_af == 20 ? -14 : -2), "TX MON level");
            }
        }
        foreach (bool tx in new[] { true, false })
        {
            audio.GetField("mox", flags).SetValue(null, tx);
            check((bool)call(router, "Transmitting", (object)null) == tx, "transmit guard");
        }
    }

    // MW0LGE(ai) Use the real Setup comparisons without constructing a console or opening any device.
    private static void profileControls()
    {
        Type setup = type("Setup"), db = type("DB");
        object form = System.Runtime.Serialization.FormatterServices.GetUninitializedObject(setup);
        GC.SuppressFinalize(form);
        const string controls =
            "chkVAC1_Force2 chkVAC1_Force chkVAC2_Force2 chkVAC2_Force chkSwapIQVac1 chkSwapIQVac2 " +
            "chkAudioEnableVAC chkAudioVACAutoEnable udAudioVACGainRX udAudioVACGainTX chkAudio2Stereo " +
            "comboAudioSampleRate2 comboAudioBuffer2 chkAudioIQtoVAC chkAudioCorrectIQ chkVACAllowBypass " +
            "chkVACCombine chkAudioLatencyManual2 udAudioLatency2 chkAudioLatencyManual2_Out " +
            "udAudioLatency2_Out chkAudioLatencyPAInManual udAudioLatencyPAIn chkAudioLatencyPAOutManual " +
            "udAudioLatencyPAOut comboAudioDriver2 comboAudioInput2 comboAudioOutput2 chkVAC1ExclusiveIn " +
            "chkVAC1ExclusiveOut chkVAC2Enable chkVAC2AutoEnable udVAC2GainRX udVAC2GainTX chkAudioStereo3 " +
            "comboAudioSampleRate3 comboAudioBuffer3 chkVAC2DirectIQ chkVAC2DirectIQCal chkVAC2Combine " +
            "chkVAC2LatencyManual udVAC2Latency chkVAC2LatencyOutManual udVAC2LatencyOut " +
            "chkVAC2LatencyPAInManual udVAC2LatencyPAIn chkVAC2LatencyPAOutManual udVAC2LatencyPAOut " +
            "comboAudioDriver3 comboAudioInput3 comboAudioOutput3 chkVAC2ExclusiveIn chkVAC2ExclusiveOut";
        foreach (string name in controls.Split(' '))
        {
            FieldInfo field = setup.GetField(name, flags);
            field.SetValue(form, Activator.CreateInstance(field.FieldType));
        }
        DataSet data = new DataSet();
        db.GetField("ds", flags).SetValue(null, data);
        call(db, "AddTXProfileTable", "TXProfile", false);
        DataRow row = data.Tables["TXProfile"].NewRow();
        foreach (DataColumn column in row.Table.Columns)
        {
            if (column.DataType == typeof(string)) row[column] = "";
            else if (column.DataType == typeof(bool)) row[column] = false;
            else if (column.DataType == typeof(int)) row[column] = 0;
        }
        check(!(bool)call(form, "vacProfileChanged", row), "unchanged profile");
        int tested = 0;
        foreach (DataColumn column in row.Table.Columns)
        {
            string name = column.ColumnName;
            if (!name.StartsWith("VAC1_") && !name.StartsWith("VAC2_") && name != "VAC_Routing") continue;
            object initial = row[column];
            if (initial is bool) row[column] = true;
            else if (initial is int) row[column] = 1;
            else row[column] = "changed";
            check((bool)call(form, "vacProfileChanged", row), name + " transmit/permission guard");
            row[column] = initial;
            ++tested;
        }
        deviceLists(form, row);
        foreach (string name in controls.Split(' ')) ((IDisposable)setup.GetField(name, flags).GetValue(form)).Dispose();
        check(tested == 54, "VAC profile coverage");
        Console.WriteLine(tested + " individual VAC profile checks passed");
    }

    // MW0LGE(ai) Use the real CAT handlers with sparse PortAudio IDs and duplicate display names.
    private static void deviceLists(object form, DataRow row)
    {
        object console = System.Runtime.Serialization.FormatterServices.GetUninitializedObject(type("Console"));
        GC.SuppressFinalize(console);
        type("Console").GetField("m_objSetupFormLocker", flags).SetValue(console, new object());
        type("Console").GetField("m_frmSetupForm", flags).SetValue(console, form);
        object parser = System.Runtime.Serialization.FormatterServices.GetUninitializedObject(type("CATParser"));
        type("CATParser").GetField("nSet", flags).SetValue(parser, 2);
        type("CATParser").GetField("nAns", flags).SetValue(parser, 2);
        object commands = Activator.CreateInstance(type("CATCommands"));
        type("CATCommands").GetField("console", flags).SetValue(commands, console);
        type("CATCommands").GetField("parser", flags).SetValue(commands, parser);

        // MW0LGE(ai) Exercise real CAT and TCI properties without powering a radio.
        Type optimiser = type("VacOptimiser");
        FieldInfo radio = type("Audio").GetField("console", flags);
        object saved = radio.GetValue(null);
        foreach (string key in new[] { "chkMOX", "chkTUN", "chk2TONE" })
        {
            FieldInfo field = type("Console").GetField(key, flags);
            field.SetValue(console, Activator.CreateInstance(field.FieldType));
        }
        int notifications = 0;
        type("Console").GetField("AudioProcessingChangedHandlers", flags).SetValue(console, new Action(() => ++notifications));
        try
        {
            radio.SetValue(null, console);
            call(commands, "TX", "");
            check(!(bool)get(console, "CanOptimiseVac"), "started over pending CAT");
            set(console, "CATPTT", false);
            notifications = 0;
            call(optimiser, "setActive", true);
            check((bool)get(console, "TCIReceiveOnly"), "TCI missed receive only");
            call(commands, "TX", "");
            type("CATParser").GetField("nSet", flags).SetValue(parser, 1);
            call(commands, "ZZTX", "1");
            type("CATParser").GetField("nSet", flags).SetValue(parser, 2);
            set(console, "TCIPTT", true);
            call(optimiser, "setActive", false);
            check(!(bool)get(console, "CATPTT") && !(bool)get(console, "TCIPTT"), "queued PTT");
            check(!(bool)get(console, "TCIReceiveOnly") && notifications == 2, "receive only notifications");
            check((bool)type("Console").GetField("_stop_all_tx", flags).GetValue(console), "held PTT after test");
        }
        finally { radio.SetValue(null, saved); }

        string[] names = new[] { "Line 12", "Line 2", "Line 1", "Line 2", "Line 10" };
        int[] order = { 2, 1, 3, 4, 0 };
        string[] codes = { "ZZVI", "ZZVO", "ZZVR", "ZZVT" };
        for (int i = 0; i < codes.Length; ++i)
        {
            string direction = i % 2 == 0 ? "Input" : "Output";
            string column = "VAC" + (1 + i / 2) + "_Audio" + direction;
            ComboBox box = (ComboBox)type("Setup").GetField("comboAudio" + direction + (2 + i / 2), flags).GetValue(form);
            box.DropDownStyle = ComboBoxStyle.DropDownList;
            if (direction == "Output") box.DisplayMember = "sdfg";
            System.Collections.ArrayList items = new System.Collections.ArrayList();
            call(type("Setup"), "fillVacDevices", box, items);
            call(type("Setup"), "selectVacDevice", box, 0);
            check(box.SelectedIndex == -1, "empty device list");
            for (int j = 0; j < names.Length; ++j)
                items.Add(Activator.CreateInstance(type("PADeviceInfo"), names[j], 3 * j + 2));
            call(type("Setup"), "fillVacDevices", box, items);
            call(type("Setup"), "selectVacDevice", box, 0);
            check(box.SelectedIndex == 4 && box.SelectedItem == items[0], "original default");
            for (int j = 0; j < order.Length; ++j)
            {
                check(box.Items[j] == items[order[j]], "stable natural order");
                string number = j.ToString("00");
                call(commands, codes[i], number);
                check(box.SelectedItem == items[j] && (int)get(box.SelectedItem, "Index") == 3 * j + 2, codes[i] + " set");
                check((string)call(commands, codes[i], "") == number, codes[i] + " read");
            }
            call(commands, codes[i], "99");
            check(box.SelectedItem == items[4], "invalid CAT device ignored");
            row[column] = "Line 2";
            box.Text = (string)row[column];
            check(box.SelectedItem == items[1], "first duplicate restored");
        }
        check(!(bool)call(form, "vacProfileChanged", row), "saved device names unchanged");
        // MW0LGE(ai) Exercise CAT on a worker with an actual control handle, without showing Setup.
        using (Form host = new Form())
        {
            ComboBox input = (ComboBox)type("Setup").GetField("comboAudioInput2", flags).GetValue(form);
            host.Controls.Add(input);
            check(input.Handle != IntPtr.Zero, "VAC device handle");
            bool previous = Control.CheckForIllegalCrossThreadCalls;
            Control.CheckForIllegalCrossThreadCalls = true;
            try
            {
                System.Threading.Tasks.Task worker = System.Threading.Tasks.Task.Factory.StartNew(() =>
                {
                    call(commands, "ZZVI", "03");
                    check((string)call(commands, "ZZVI", "") == "03", "CAT device on worker");
                });
                while (!worker.Wait(1)) Application.DoEvents();
            }
            finally
            {
                Control.CheckForIllegalCrossThreadCalls = previous;
                host.Controls.Remove(input);
            }
        }
        using (ComboBox box = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList })
        {
            System.Collections.Generic.List<string> list = new System.Collections.Generic.List<string>(names);
            call(type("VacEditor"), "choose", box, list, "Line 12", false);
            check(box.SelectedIndex == 0 && (string)box.Items[2] == "Line 1", "driver order");
            call(type("VacEditor"), "choose", box, list, "Line 10", true);
            check(box.SelectedIndex == 3 && box.Items.Count == 5, "routed device restore");
            call(type("VacEditor"), "choose", box, list, "Line 7", true);
            check(box.SelectedIndex == 3 && box.Text == "Line 7", "missing routed device retained");
            call(type("VacEditor"), "choose", box, list, "", true);
            check(box.SelectedIndex == -1, "driver change clears device");
        }
        Console.WriteLine("VAC natural sort, defaults, saved selections, duplicate order and four CAT commands passed");
    }

    private static void clocks()
    {
        Type router = type("VacRouter");
        object cable = call(type("VacCable"), "Create", 2);
        set(cable, "Direction", 2);
        foreach (int rate in (int[])router.GetField("Rates", flags).GetValue(null))
        foreach (int block in (int[])router.GetField("Blocks", flags).GetValue(null))
        {
            set(cable, "Rate", rate);
            set(cable, "Block", block);
            foreach (string field in new[] { "InClock", "OutClock" })
            {
                object clock = get(cable, field);
                set(clock, "FFMin", 256);
                set(clock, "FFMax", 256);
            }
            double ratio = 750.0 * block / rate;
            double limit = 1.05 * Math.Max(ratio, 1.0 / ratio);
            check((bool)call(cable, "CheckClocks", false) == (limit < 256), "editor guard");
            call(cable, "CheckClocks", true);
            check((bool)call(cable, "Valid", 2), "profile repair");
            foreach (string field in new[] { "InClock", "OutClock" })
            {
                object clock = get(cable, field);
                check((int)get(clock, "FFMin") > limit && (int)get(clock, "FFMax") > limit, "clock period");
            }
        }
    }

    // MW0LGE(ai) Exercise the real dropdown commit and formatting path without showing the dialog.
    private static void sourceEditor()
    {
        Type editor = type("VacEditor");
        object cable = call(type("VacCable"), "Create", 2);
        using (Panel host = new Panel())
        using (Form form = (Form)Activator.CreateInstance(editor, flags, null, new object[] { 2, cable, false }, null))
        {
            DataGridView grid = (DataGridView)editor.GetField("_paths", flags).GetValue(form);
            TabControl tabs = (TabControl)editor.GetField("_tabs", flags).GetValue(form);
            grid.DataError += (sender, e) => { e.ThrowException = true; };
            tabs.SelectedIndex = 1;
            form.TopLevel = false;
            host.Controls.Add(form);
            host.CreateControl();
            form.Visible = true;
            foreach (int col in new[] { 1, 4 })
            {
                Array values = Enum.GetValues(type(col == 1 ? "VacGate" : "VacChannels"));
                for (int i = 1; i <= values.Length; ++i)
                {
                    DataGridViewCell cell = grid.Rows[2].Cells[col];
                    grid.CurrentCell = cell;
                    check(grid.IsCurrentCellInEditMode || grid.BeginEdit(true), "start RX2 edit");
                    ComboBox combo = (ComboBox)grid.EditingControl;
                    object choice = values.GetValue(i % values.Length);
                    combo.SelectedItem = choice;
                    grid.NotifyCurrentCellDirty(true);
                    check(grid.EndEdit(), "commit RX2 " + choice);
                    grid.CurrentCell = grid.Rows[2].Cells[2];
                    check(choice.Equals(cell.Value) && choice.ToString() == (string)cell.FormattedValue, "RX2 " + choice);
                }
            }
            // MW0LGE(ai) Changing tabs must preview the last edit without applying it to the cable.
            grid.CurrentCell = grid.Rows[5].Cells[1];
            check(grid.IsCurrentCellInEditMode || grid.BeginEdit(true), "start TX input edit");
            ((ComboBox)grid.EditingControl).SelectedItem = Enum.Parse(type("VacGate"), "Both");
            grid.NotifyCurrentCellDirty(true);
            tabs.SelectedIndex = 2;
            check(tabs.SelectedTab.Text == "Signal flow" && (int)call(form, "flowGate", 0) == 1 &&
                (int)call(form, "flowGate", 5) == 3, "RX1 on receive plus selected input on both");
            check((int)get(((Array)get(cable, "Paths")).GetValue(5), "When") == 0, "preview left the cable unchanged");

            ((ComboBox)editor.GetField("_format", flags).GetValue(form)).SelectedIndex = 2;
            check((int)call(form, "flowGate", 9) == 3 && (int)call(form, "flowGate", 5) == 0, "IQ overrides the audio mix");
            ((ComboBox)editor.GetField("_direction", flags).GetValue(form)).SelectedIndex = 1;
            check((int)call(form, "flowGate", 9) == 0, "input only has no output");
        }
        Console.WriteLine("VAC3 source dropdown edits and signal flow previews passed");
    }

    // MW0LGE(ai) Round-trip old RX and Both monitor routes through the real editor without a live radio.
    private static void sourceSettings()
    {
        Type router = type("VacRouter");
        Type editor = type("VacEditor");
        foreach (int id in new[] { 0, 1, 2 })
        foreach (object gate in Enum.GetValues(type("VacGate")))
        {
            object cable = call(type("VacCable"), "Create", id);
            Array paths = (Array)get(cable, "Paths");
            object monitor = paths.GetValue(3);
            set(monitor, "When", (int)gate);
            set(monitor, "Gain", -7);
            set(monitor, "Pan", 25);
            set(monitor, "Channels", 4);
            if (id == 1) set(cable, "Matrix", true);
            string before = (string)call(router, "encode", cable);
            using (Form form = (Form)Activator.CreateInstance(editor, flags, null, new object[] { id, cable, false }, null))
            {
                DataGridView grid = (DataGridView)editor.GetField("_paths", flags).GetValue(form);
                grid.DataError += (sender, e) => { e.ThrowException = true; };
                ((TabControl)editor.GetField("_tabs", flags).GetValue(form)).SelectedIndex = id < 2 ? 0 : 1;
                grid.CreateControl();
                check(grid.Columns[1].HeaderText == "Active during" && grid.Columns[5].ReadOnly, "routing headings");
                foreach (DataGridViewRow row in grid.Rows)
                {
                    DataGridViewComboBoxCell cell = (DataGridViewComboBoxCell)row.Cells[1];
                    check(row.Cells[0].ToolTipText.Length > 0, "source help " + row.Index);
                    foreach (object choice in Enum.GetValues(type("VacGate")))
                    {
                        bool allowed = row.Index != 3 || choice.Equals(gate) || (int)choice == 0 || (int)choice == 2;
                        check((Array.IndexOf((Array)cell.DataSource, choice) >= 0) == allowed, "source choices " + row.Index + " " + choice);
                    }
                }
                DataGridViewCell saved = grid.Rows[3].Cells[1];
                check((string)saved.FormattedValue == gate.ToString(), "saved monitor choice");
                if (id != 0)
                {
                    grid.CurrentCell = saved;
                    check(grid.IsCurrentCellInEditMode || grid.BeginEdit(true), "edit monitor");
                    check(gate.Equals(((ComboBox)grid.EditingControl).SelectedItem), "monitor dropdown " + gate);
                    foreach (int value in new[] { 2, 0, (int)gate })
                    {
                        object choice = Enum.ToObject(type("VacGate"), value);
                        ((ComboBox)grid.EditingControl).SelectedItem = choice;
                        grid.NotifyCurrentCellDirty(true);
                        check(grid.CommitEdit(DataGridViewDataErrorContexts.Commit) && choice.Equals(saved.Value), "monitor " + choice);
                    }
                    check(grid.EndEdit(), "commit monitor");
                }
                call(form, "save");
                check(form.DialogResult == DialogResult.OK && before == (string)call(router, "encode", cable),
                    "unchanged cable " + id + " monitor " + gate);
            }
        }
        Console.WriteLine("VAC1/2/3 source choices, tooltips and all saved monitor settings passed");
    }

    // MW0LGE(ai) Verify detached candidates for every slot. No audio devices or saved profiles are touched.
    private static void optimisation()
    {
        Type optimiser = type("VacOptimiser");
        Type router = type("VacRouter");
        foreach (bool input in new[] { false, true })
        for (int id = 0; id < (int)router.GetField("Count", flags).GetRawConstantValue(); ++id)
        {
            object cable = call(type("VacCable"), "Create", id);
            set(cable, "Direction", 2);
            string field = input ? "InClock" : "OutClock";
            set(get(cable, field), "Slew", 7.0);
            set(get(cable, input ? "OutClock" : "InClock"), "Ratio", 0.999);
            set(cable, "OutLatency", 0);
            set(cable, "PAIn", 17);
            string before = (string)call(router, "encode", cable);
            for (int index = 0; index <= 4; ++index)
            {
                object trial = call(optimiser, "Preset", cable, input, index);
                check((bool)call(trial, "Valid", id) && (bool)call(trial, "CheckClocks", false), "valid preset");
                check((double)get(get(trial, field), "Slew") == 7.0, "preset changed recovery slew");
                set(trial, field, get(cable, field));
                check((string)call(router, "encode", trial) == before, "clock touched other settings");
            }
            foreach (bool driver in new[] { true, false })
            {
                string latency = driver ? (input ? "PAIn" : "PAOut") : (input ? "InLatency" : "OutLatency");
                object trial = call(optimiser, "WithLatency", cable, input, driver, 5);
                check((int)get(trial, latency) == 5, "latency direction");
                set(trial, latency, get(cable, latency));
                check((string)call(router, "encode", trial) == before, "latency touched other settings");
            }
            check(before == (string)call(router, "encode", cable), "changed original during trial");
            set(get(cable, field), "Ratio", 1.001);
            object forced = call(optimiser, "Preset", cable, input, 2);
            check((string)call(router, "encode", forced) == (string)call(router, "encode", cable), "forced ratio");
        }
        check(((int[])call(optimiser, "Requests", 0, 5.0, 240)).Length == 0, "already minimum latency");
        foreach (int request in (int[])call(optimiser, "Requests", 240, 240.0, 240))
            check(request >= 0 && request < 240, "legacy latency range");
        Type readings = type("VacReading");
        Type trial_type = type("VacTrial");
        object first = Activator.CreateInstance(readings, true);
        call(first, "Add", 0, 10, 20, 5, 1.0, 960, 480, 10.0);
        object stable = Activator.CreateInstance(trial_type, flags, null, new object[] { null, "stable", first }, null);
        call(stable, "Add", first);
        check((int)get(stable, "Errors") == 0, "counted historical errors");
        foreach (string counter in new[] { "Driver", "Routing", "Under", "Over", "Drops", "Late" })
        {
            object next = Activator.CreateInstance(readings, true);
            call(next, "Add", 0, 10, 20, 5, 1.00002, 960, 470, 9.79);
            FieldInfo value = readings.GetField(counter, flags);
            value.SetValue(next, (int)value.GetValue(next) + 1);
            object failed = Activator.CreateInstance(trial_type, flags, null, new object[] { null, "failed", first }, null);
            call(failed, "Add", next);
            check((int)get(failed, "Errors") == 1 && (double)get(failed, "Swing") > 0, "diagnostics " + counter);
            check(!(bool)call(failed, "Better", stable, true, false), "unsafe clock recommendation");
            check(!(bool)call(failed, "Better", stable, false, true), "unsafe latency recommendation");
            check(!((string)call(next, "Advice", first)).Contains("No new"), "missing advice " + counter);
        }
        // MW0LGE(ai) Reject a win on paper that adds real buffering or breaks duplex audio.
        Func<double, double, double, int, object> measure = (driver, ring, queue, opposite) =>
        {
            object sample = Activator.CreateInstance(readings, true);
            call(sample, "Add", 0, 0, 0, 0, 1.0, 960, 480, ring);
            call(sample, "Buffer", true, 0, ring, queue);
            readings.GetField("Delay", flags).SetValue(sample, driver);
            readings.GetField("OppositeMask", flags).SetValue(sample, 4);
            object trial = Activator.CreateInstance(trial_type, flags, null, new object[] { null, "test", sample }, null);
            object result = Activator.CreateInstance(readings, true);
            foreach (FieldInfo f in readings.GetFields(flags))
                if (!f.IsInitOnly && !f.IsStatic) f.SetValue(result, f.GetValue(sample));
            readings.GetField("Opposite", flags).SetValue(result, opposite);
            call(trial, "Add", result);
            return trial;
        };
        object baseline = measure(5, 5, 1, 0);
        object good = measure(4, 5, 1, 0);
        check((bool)call(good, "Better", baseline, false, true), "missed real driver improvement");
        foreach (object problem in new[] { measure(4, 7.5, 1, 0), measure(4, 5, 2, 0), measure(4, 5, -1, 0), measure(4, 5, 1, 1) })
            check(!(bool)call(problem, "Better", baseline, false, true), "accepted slower, incomplete or faulty duplex path");
        set(good, "Startup", 1);
        check(!(bool)call(good, "Better", baseline, false, true), "ignored startup errors");
        set(baseline, "Startup", 1);
        check(!(bool)call(measure(5, 10, 1, 0), "Better", baseline, false, false), "increased buffer after a fault");
        call(first, "Buffer", true, 0, 8.0, 1.0);
        call(first, "Buffer", true, 1, 2.0, 5.0);
        check((double)readings.GetField("Buffered", flags).GetValue(first) == 9, "mixed unrelated ring and queue maxima");
        object moving = Activator.CreateInstance(readings, true);
        readings.GetField("Mask", flags).SetValue(moving, 8);
        ((uint[])readings.GetField("Reads", flags).GetValue(moving))[3] = 4;
        try { call(moving, "CheckProgress", first); throw new Exception("accepted stalled writer"); }
        catch (TargetInvocationException ex) { check(ex.InnerException is InvalidOperationException, "wrong stall error"); }
        ((uint[])readings.GetField("Writes", flags).GetValue(moving))[3] = 3;
        call(moving, "CheckProgress", first);
        object custom = Activator.CreateInstance(type("VacClock"), true);
        check((int)call(optimiser, "LongSeconds", custom, null, 1500.0, true) == 300, "short long test");
        set(custom, "FFMax", 1048576);
        check((int)call(optimiser, "LongSeconds", custom, null, 750.0, true) >= 1402, "truncated clock window");
        Console.WriteLine("VAC optimisation, forced clocks, separate directions, error handling and original settings passed");
    }

    [STAThread]
    private static int Main(string[] args)
    {
        try
        {
            _app = Assembly.LoadFrom(args[0]);
            imports();
            profileMigration();
            routing();
            profiles();
            profileControls();
            clocks();
            optimisation();
            sourceEditor();
            sourceSettings();
            Console.WriteLine("DB merge, legacy VOX, profile guard, split, MON, dormant routes and all clock combinations passed");
            return 0;
        }
        catch (Exception ex) { Console.Error.WriteLine(ex); return 1; }
    }
}

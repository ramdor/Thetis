// MW0LGE(ai) Check the actual designer controls and Setup's settings traversal without a radio.
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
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

    private static void settings(Thetis.Setup setup)
    {
        Dictionary<string, Control> controls = new Dictionary<string, Control>();
        typeof(Thetis.Setup).GetMethod("getControlList", _members).Invoke(setup, new object[] { setup, controls });
        foreach (string key in new[] { "chkALCTruePeak", "chkPhaseAuto", "chkAuxDemand", "chkBroadcast1",
            "chkBroadcast2", "chkBroadcast384", "chkBroadcast50", "udBroadcastSQ", "chkNNRPremium1",
            "chkNNRPremium2", "udNNRFloor1", "udNNRFloor2", "chkFollowMonitor", "comboDisplayRenderer" })
            check(controls.ContainsKey(key) && controls[key] == child(setup, key), "Missing Setup setting " + key);
        check(!controls.ContainsKey("chkTCIWebRunning") && !controls.ContainsKey("txtTCIWebUrl") &&
            !controls.ContainsKey("_tx"), "Separate server or routing settings entered the Setup list");
        check(((CheckBox)controls["chkBroadcast384"]).Checked && ((NumericUpDown)controls["udBroadcastSQ"]).Value == 8,
            "Broadcast FM defaults");
        foreach (string rx in new[] { "1", "2" })
        {
            NumericUpDown floor = (NumericUpDown)controls["udNNRFloor" + rx];
            check(floor.Minimum == -50 && floor.Maximum == -10 && floor.Value == -25, "NR3 limits for RX" + rx);
            child(child(setup, "grpVAC" + rx + "ResamplerAdvanced"), "btnVAC" + rx + "Optimise");
        }
        Control phase = child(setup, "grpPhRot");
        foreach (string name in new[] { "chkPhaseAuto", "lblPhaseState", "btnPhaseReset", "lblPhaseIn",
            "lblPhaseOut", "lblPhaseAsymmetry" })
            check(phase.ClientRectangle.Contains(child(phase, name).Bounds), "Clipped phase control " + name);
        Console.WriteLine("Setup settings, original VAC tabs and separate storage passed");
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
                settings(setup);
                routing(setup);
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

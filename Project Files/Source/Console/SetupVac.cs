// MW0LGE(ai) VAC presets, temporary receive-only trials and diagnostics. No work on the audio threads.
using System;
using System.Windows.Forms;

namespace Thetis
{
    public partial class Setup
    {
        private void initVacOptimisers()
        {
            const string tip = "Choose a clock preset or test the clock and latency separately for this cable.";
            toolTip1.SetToolTip(btnVAC1Optimise, tip);
            toolTip1.SetToolTip(btnVAC2Optimise, tip);
            btnVAC1Optimise.Click += (s, e) => OptimiseVac(0);
            btnVAC2Optimise.Click += (s, e) => OptimiseVac(1);
        }

        internal void OptimiseVac(int id)
        {
            if (id < 0 || id >= VacRouter.Count || VacRouter.Layout.Cables[id] == null || VacOptimiser.Active) return;
            using (VacOptimiser dialog = new VacOptimiser(this, id)) dialog.ShowDialog(this);
        }

        // MW0LGE(ai) These legacy options are not part of the routing JSON.
        internal string VacIdentity(int id)
        {
            if (id >= 2) return _current_profile;
            return _current_profile + "|" + (id == 0 ? chkAudio2Stereo : chkAudioStereo3).Checked +
                "|" + (id == 0 ? chkVAC1OldVarIn : chkVAC2OldVarIn).Checked +
                "|" + (id == 0 ? chkVAC1OldVarOut : chkVAC2OldVarOut).Checked;
        }

        // Use the original controls and their update handlers only when the user accepts a preset.
        internal void ApplyVacClock(int id, bool input, VacClock clock)
        {
            bool first = id == 0;
            NumericUpDownTS gain = first ? (input ? udVAC1FeedbackGainIn : udVAC1FeedbackGainOut) : (input ? udVAC2FeedbackGainIn : udVAC2FeedbackGainOut);
            NumericUpDownTS prop_min = first ? (input ? udVAC1PropMinIn : udVAC1PropMinOut) : (input ? udVAC2PropMinIn : udVAC2PropMinOut);
            NumericUpDownTS prop_max = first ? (input ? udVAC1PropMaxIn : udVAC1PropMaxOut) : (input ? udVAC2PropMaxIn : udVAC2PropMaxOut);
            NumericUpDownTS ff_min = first ? (input ? udVAC1FFMinIn : udVAC1FFMinOut) : (input ? udVAC2FFMinIn : udVAC2FFMinOut);
            NumericUpDownTS ff_max = first ? (input ? udVAC1FFMaxIn : udVAC1FFMaxOut) : (input ? udVAC2FFMaxIn : udVAC2FFMaxOut);
            NumericUpDownTS alpha = first ? (input ? udVAC1FFAlphaIn : udVAC1FFAlphaOut) : (input ? udVAC2FFAlphaIn : udVAC2FFAlphaOut);
            gain.Value = (decimal)clock.Gain;
            prop_max.Value = (int)clock.PropMax;
            prop_min.Value = clock.PropMin;
            ff_max.Value = (int)clock.FFMax;
            ff_min.Value = clock.FFMin;
            alpha.Value = (decimal)clock.Alpha;
        }

        // MW0LGE(ai) The accepted stream is already open. Mirror only its selected setting, without reopening it.
        internal void ApplyVacLatency(int id, bool input, bool driver, int ms)
        {
            bool first = id == 0;
            CheckBoxTS manual = first
                ? (driver ? (input ? chkAudioLatencyPAInManual : chkAudioLatencyPAOutManual) : (input ? chkAudioLatencyManual2 : chkAudioLatencyManual2_Out))
                : (driver ? (input ? chkVAC2LatencyPAInManual : chkVAC2LatencyPAOutManual) : (input ? chkVAC2LatencyManual : chkVAC2LatencyOutManual));
            NumericUpDownTS value = first
                ? (driver ? (input ? udAudioLatencyPAIn : udAudioLatencyPAOut) : (input ? udAudioLatency2 : udAudioLatency2_Out))
                : (driver ? (input ? udVAC2LatencyPAIn : udVAC2LatencyPAOut) : (input ? udVAC2Latency : udVAC2LatencyOut));
            bool previous = initializing;
            try
            {
                initializing = true;
                value.Value = ms;
                manual.Checked = value.Enabled = true;
                if (first)
                {
                    if (driver && input) { Audio.LatencyPAIn = ms; Audio.VAC1LatencyPAInManual = true; }
                    else if (driver) { Audio.LatencyPAOut = ms; Audio.VAC1LatencyPAOutManual = true; }
                    else if (input) { Audio.Latency2 = ms; Audio.VAC1LatencyManual = true; }
                    else { Audio.Latency2_Out = ms; Audio.VAC1LatencyManualOut = true; }
                }
                else
                {
                    if (driver && input) { Audio.VAC2LatencyPAIn = ms; Audio.VAC2LatencyPAInManual = true; }
                    else if (driver) { Audio.VAC2LatencyPAOut = ms; Audio.VAC2LatencyPAOutManual = true; }
                    else if (input) { Audio.Latency3 = ms; Audio.VAC2LatencyManual = true; }
                    else { Audio.VAC2LatencyOut = ms; Audio.VAC2LatencyOutManual = true; }
                }
            }
            finally { initializing = previous; }
        }
    }
}

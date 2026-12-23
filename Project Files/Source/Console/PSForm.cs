/*  PSForm.cs

This file is part of a program that implements a Software-Defined Radio.

This code/file can be found on GitHub : https://github.com/ramdor/Thetis

Copyright (C) 2000-2025 Original authors
Copyright (C) 2020-2026 Richard Samphire MW0LGE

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

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Diagnostics;

// MW0LGE(ai) WDSP 2.2.0
namespace Thetis
{
    public partial class PSForm : Form
    {
        #region constructor

        private Console console;

        public PSForm(Console c)
        {
            Debug.Print(DateTime.UtcNow.Ticks.ToString() + " PSForm: Constructor Start");

            InitializeComponent();
            Common.DoubleBufferAll(this, true);

            txtPSpeak.Text = "";
            txtPSpeak.Leave += (sender, args) =>
            {
                PSpeak_TextChanged(this, args);
                if (txtPSpeak.BackColor == Color.LightCoral)
                {
                    console.DspWarning("Use a PureSignal hardware peak above zero and no greater than 1.", false);
                    txtPSpeak.Text = _PShwpeak.ToString();
                }
            };

            console = c;    // MW0LGE moved above restore, so that we actaully have console when control events fire because of restore form
            
            SetDelayLimits(48000); // MW0LGE(ai) Allow all supported delays until the radio rate is restored.
            Common.RestoreForm(this, "PureSignal", false); // will also restore txtPSpeak //MW0LGE_21k9rc5

            _advancedON = chkAdvancedViewHidden.Checked; //MW0LGE_[2.9.0.6]

            console.PowerChangeHanders += onPowerOn;
            console.ConsoleClosingHandlersAsync += onConsoleClosingAsync;

            _power = console.PowerOn;

            startPSThread(); // MW0LGE_21k8 removed the winform timers, now using dedicated thread
        }

        #endregion

        #region variables

        private int _gcolor = (0xFF << 24) | (0xFF << 8);
        private static bool _autoON = false;
        private static bool _singlecalON = false;
        private PSCorrectionFile correction;
        private string restoreResetReason;
        private bool restoreResetSent;
        private readonly Stopwatch fileTimer = new Stopwatch();
        private int pendingTick;
        private int tickCount;
        private int lastSolution;
        private bool singleAttempted;
        private readonly Stopwatch attenuationDelay = new Stopwatch();
        private static bool _OFF = true;
        //private int oldCalCount = 0;
        //private int red, green, blue;
        private eAAState _autoAttenuateState = eAAState.Monitor;
        private static double _PShwpeak;
        private static double _GetPSpeakval;

        public static AmpView ampv = null;
        public static Thread ampvThread = null;

        //private int oldCalCount2 = 0;
        private int _save_autoON = 0;
        private int _save_singlecalON = 0;
        private int _deltadB = 0;

        private volatile bool _power;

        private enum eCMDState
        {
            OFF = 0,
            TurnOnAutoCalibrate = 1,
            AutoCalibrate = 2,
            TurnOnSingleCalibrate = 3,
            SingleCalibrate = 4,
            StayON = 5,
            TurnOFF = 6,
            IntiateRestoredCorrection = 7
        }
        private enum eAAState
        {
            Monitor = 0,
            SetNewValues = 1,
            RestoreOperation = 2
        }

        private static eCMDState _cmdstate = eCMDState.OFF;
        private static bool _topmost = false;
        
        private Thread _ps_thread = null;
        #endregion

        #region properties

        private void startPSThread()
        {
            if (_ps_thread == null || !_ps_thread.IsAlive)
            {
                _ps_thread = new Thread(new ThreadStart(PSLoop))
                {
                    Name = "PureSignal Thread",
                    Priority = ThreadPriority.AboveNormal,
                    IsBackground = true
                };
                _ps_thread.Start();
            }
        }

        private bool m_bQuckAttenuate = false;
        public bool QuickAttenuate
        {
            get { return m_bQuckAttenuate; }
            set { m_bQuckAttenuate = value; }
        }
        public ToolTip ToolTip //[2.10.3.9]MW0LGE used by finder
        {
            get
            {
                return toolTip1;
            }
        }
        public void StopPSThread()
        {
            _ps_closing = true;
            _bPSRunning = false;
            correction?.Dispose();
            correction = null;
            Debug.Print(DateTime.UtcNow.Ticks.ToString() + " PSForm: Stopping PS Thread");
            if (_ps_thread != null && _ps_thread.IsAlive) _ps_thread.Join(1000);
            Debug.Print(DateTime.UtcNow.Ticks.ToString()  + " PSForm: PS Thread Stopped");

            if (console != null)
            {
                console.PowerChangeHanders -= onPowerOn;
                console.ConsoleClosingHandlersAsync -= onConsoleClosingAsync;
            }
        }
        private async Task onConsoleClosingAsync()
        {
            _ps_closing = true;
            await Task.Delay(100);
        }
        private void onPowerOn(bool oldPower, bool newPower)
        {
            _power = newPower;
        }
        private volatile bool _bPSRunning = false;
        private volatile bool _ps_closing = false;
        private void PSLoop()
        {
            _bPSRunning = true;
            // MW0LGE(ai) Queue at most one UI update, including during shutdown and modal dialogs.
            while (_bPSRunning && !_ps_closing)
            {
                if (_power && console.IsHandleCreated && !IsDisposed && Interlocked.Exchange(ref pendingTick, 1) == 0)
                {
                    try
                    {
                        console.BeginInvoke((Action)(() =>
                        {
                            try
                            {
                                if (!_ps_closing && _bPSRunning && _power && !IsDisposed) timer1code();
                            }
                            finally { Interlocked.Exchange(ref pendingTick, 0); }
                        }));
                    }
                    catch (InvalidOperationException) { Interlocked.Exchange(ref pendingTick, 0); }
                }
                Thread.Sleep(_power ? 10 : 100);
            }
            Debug.Print(DateTime.UtcNow.Ticks.ToString() + " PSForm: Exiting PS Thread");
        }

        //private volatile bool _dismissAmpv = false;
        //public bool DismissAmpv
        //{
        //    get { return _dismissAmpv; }
        //    set
        //    {
        //        _dismissAmpv = value;
        //    }
        //}

        private static bool _psenabled = false;
        public bool PSEnabled
        {
            get { return _psenabled; }
            set
            {
                _psenabled = value;

                if (_psenabled)
                {
                    // Set the system to supply feedback.
                    console.UpdateDDCs(console.RX2Enabled);
                    NetworkIO.SetPureSignal(1);
                    NetworkIO.SendHighPriority(1); // send the HP packet
                    //console.UpdateRXADCCtrl();
                    console.UpdateAAudioMixerStates();
                    unsafe { cmaster.LoadRouterControlBit((void*)0, 0, 0, 1); }
                    console.radio.GetDSPTX(0).PSRunCal = true;
                }
                else
                {
                    // Set the system to turn-off feedback.
                    console.UpdateDDCs(console.RX2Enabled);
                    NetworkIO.SetPureSignal(0);
                    NetworkIO.SendHighPriority(1); // send the HP packet
                    //console.UpdateRXADCCtrl();
                    console.UpdateAAudioMixerStates();
                    unsafe { cmaster.LoadRouterControlBit((void*)0, 0, 0, 0); }
                    console.radio.GetDSPTX(0).PSRunCal = false;
                }
                                               
                // console.EnableDup();
                if (console.path_Illustrator != null)
                    console.path_Illustrator.pi_Changed();                
            }
        }

        private static bool _autocal_enabled = false;
        public bool AutoCalEnabled
        {
            get { return _autocal_enabled; }
            set
            {
                _autocal_enabled = value;
                if (_autocal_enabled)
                {
                    _autoON = true;
                    console.PSState = true;
                }
                else
                {
                    _OFF = true;
                    console.PSState = false;
                }
            }
        }

        private static bool _autoattenuate = true;
        public bool AutoAttenuate
        {
            get { return _autoattenuate; }
            set
            {
                _autoattenuate = value;
                if (_autoattenuate)
                {
                    console.ATTOnTX = _autoattenuate;
                }
                else
                {
                    // restore setting direct from setupform
                    if (!console.IsSetupFormNull)
                    {
                        console.ATTOnTX = console.SetupForm.ATTOnTXChecked;
                    }
                    else
                    {
                        console.ATTOnTX = _autoattenuate;
                    }
                }
            }
        }

        private static bool _ttgenON = false;
        public bool TTgenON
        {
            get { return _ttgenON; }
            set
            {
                _ttgenON = value;
                if (_ttgenON)
                    btnPSTwoToneGen.BackColor = Color.FromArgb(_gcolor);
                else
                    btnPSTwoToneGen.BackColor = SystemColors.Control;
            }
        }

        private static int _txachannel = WDSP.id(1, 0);
        public int TXAchannel
        {
            get { return _txachannel; }
            set { _txachannel = value; }
        }

        private readonly Object _objLocker = new Object();

        private static volatile bool _mox = false;
        public bool Mox
        {
            get { return _mox; }
            set
            {
                _mox = value;
                puresignal.SetPSMox(_txachannel, value);
            }
        }

        private void psdefpeak(double value)
        {
            // note : PSpeak_TextChanged will fire if db recovers value into text box
            string sVal = value.ToString();
            bool applyDirectly = txtPSpeak.Focused || txtPSpeak.Text == sVal;
            txtPSpeak.Text = sVal;
            if (applyDirectly) PSpeak_TextChanged(this, EventArgs.Empty); // there would be no event as text the same, so fire it here

            UpdateWarningSetPk();
        }

        #endregion

        #region event handlers
        private void PSForm_Load(object sender, EventArgs e)
        {
            SetupForm();
        }

        public void SetupForm()//EventArgs e)  //MW0LGE_[2.9.0.7]
        {
            if (_ttgenON == true)
                btnPSTwoToneGen.BackColor = Color.FromArgb(_gcolor);

            unsafe
            {
                fixed (double* ptr = &_PShwpeak)
                    puresignal.GetPSHWPeak(_txachannel, ptr);
            }

            txtPSpeak.Text = _PShwpeak.ToString();

            setAdvancedView();  //MW0LGE_[2.9.0.7]
        }

        private void PSForm_Closing(object sender, FormClosingEventArgs e)
        {
            //[2.10.3.4]]MW0LGE leave it there until thetis closes
            //if (ampv != null)
            //{
            //    _dismissAmpv = true;
            //    ampvThread.Join();
            //    ampv.Close();
            //    ampv = null;
            //}
            //_advancedON = true;//MW0LGE_[2.9.0.7]
            //btnPSAdvanced_Click(this, e); //MW0LGE_[2.9.0.7]
            this.Hide();
            e.Cancel = true;
            Common.SaveForm(this, "PureSignal");
        }

        private readonly ManualResetEventSlim _ampViewDone = new ManualResetEventSlim(false);
        public void CloseAmpView()
        {
            if (ampv != null)
            {
                _ampViewDone.Reset();
                ampv.Invoke((Action)(() => ampv.CloseDown() ));

                _ampViewDone.Wait();

                if (ampvThread != null && ampvThread.IsAlive)
                {
                    if (!ampvThread.Join(1000))
                    {
                        ampvThread.Abort();
                    }
                }

                ampvThread = null;
                ampv = null;
            }
        }
        public void RunAmpv()
        {
            ampv = new AmpView(this);
            ampv.Opacity = 0f;
            Application.Run(ampv);
            _ampViewDone.Set();
        }

        private void btnPSAmpView_Click(object sender, EventArgs e)
        {
            if (ampv == null || (ampv != null && ampv.IsDisposed))
            {
                //_dismissAmpv = false;
                ampvThread = new Thread(RunAmpv);
                ampvThread.SetApartmentState(ApartmentState.STA);
                ampvThread.Name = "Ampv Thread";
                ampvThread.Start();
            }
        }

        private void btnPSCalibrate_Click(object sender, EventArgs e)
        {
            if (_singlecalON)
            {
                // need this incase single cal is unable to complete do to bad feedback level
                // state machine will drop out if this is the case
                _singlecalON = false;
                return;
            }
            console.ForcePureSignalAutoCalDisable();
            _singlecalON = true;
            console.PSState = false;
        }

        //-W2PA Adds capability for CAT control via console
        public void SingleCalrun()
        {
            // MW0LGE(ai) CAT can request a calibration before the PS window has been shown.
            if (_ps_closing || !console.IsHandleCreated) return;
            if (console.InvokeRequired)
            {
                try { console.BeginInvoke((Action)SingleCalrun); }
                catch (InvalidOperationException) { }
                return;
            }
            btnPSCalibrate_Click(this, EventArgs.Empty); 
        }

        private void btnPSReset_Click(object sender, EventArgs e)
        {
            console.ForcePureSignalAutoCalDisable();
            if (!_OFF) _OFF = true;
            console.PSState = false;
        }

        private void udPSMoxDelay_ValueChanged(object sender, EventArgs e)
        {
            puresignal.SetPSMoxDelay(_txachannel, (double)udPSMoxDelay.Value);
        }

        private void udPSCalWait_ValueChanged(object sender, EventArgs e)
        {
            puresignal.SetPSLoopDelay(_txachannel, (double)udPSCalWait.Value);
        }

        // MW0LGE(ai) WDSP allows 1024 samples plus one sample less a fractional delay step.
        private void SetDelayLimits(int rate)
        {
            int phases = (int)Math.Round(1.0 / (20e-9 * rate), MidpointRounding.AwayFromZero);
            decimal limit = (decimal)Math.Floor((1025.0 - 1.0 / phases) * 1e9 / rate);
            udPSPhnum.Minimum = -limit;
            udPSPhnum.Maximum = limit;
        }

        internal void UpdatePSDelay()
        {
            SetDelayLimits(cmaster.PSrate);
            udPSPhnum_ValueChanged(this, EventArgs.Empty);
        }

        private void udPSPhnum_ValueChanged(object sender, EventArgs e)
        {
            double applied = puresignal.SetPSTXDelay(_txachannel, (double)udPSPhnum.Value * 1e-9);
            lblPSAppliedDelay.Text = $"Applied {applied * 1e9:F2} ns";
        }

        private void btnPSTwoToneGen_Click(object sender, EventArgs e)
        {
            if (_ttgenON == false)
            {
                btnPSTwoToneGen.BackColor = Color.FromArgb(_gcolor);
                _ttgenON = true;
                console.SetupForm.TTgenrun = true;
            }
            else
            {
                btnPSTwoToneGen.BackColor = SystemColors.Control;
                _ttgenON = false;
                console.SetupForm.TTgenrun = false;
            }
        }

        // MW0LGE(ai) Validate before disturbing the current calibration. Confirm the
        // loaded curves by reading them back through the same serialized WDSP worker.
        private void btnPSSave_Click(object sender, EventArgs e) => SelectCorrection(false);
        private void btnPSRestore_Click(object sender, EventArgs e) => SelectCorrection(true);

        private void SelectCorrection(bool restore)
        {
            if (correction != null) return;
            try
            {
                using (FileDialog dialog = restore ? (FileDialog)new OpenFileDialog() : new SaveFileDialog())
                {
                    dialog.InitialDirectory = System.IO.Directory.CreateDirectory(
                        System.IO.Path.Combine(console.AppDataPath, "PureSignal", "WDSP2")).FullName;
                    dialog.RestoreDirectory = true;
                    if (dialog.ShowDialog(this) != DialogResult.OK) return;
                    if (!_power || (!restore && !puresignal.CorrectionsBeingApplied))
                        throw new InvalidOperationException("Power on and check the active correction first.");
                    correction = new PSCorrectionFile(dialog.FileName, restore);
                }
                btnPSSave.Enabled = btnPSRestore.Enabled = false;
                fileTimer.Restart();
                if (restore)
                {
                    console.ForcePureSignalAutoCalDisable();
                    _OFF = _autoON = _singlecalON = false;
                    _autoAttenuateState = eAAState.Monitor;
                    _cmdstate = eCMDState.IntiateRestoredCorrection;
                    puresignal.CorrectionPending = true;
                    puresignal.SetPSControl(_txachannel, 1, 0, 0, 0);
                    if (!PSEnabled) PSEnabled = true;
                    Text = "PureSignal - verifying correction";
                }
                else correction.Submit(_txachannel);
            }
            catch (Exception ex)
            {
                if (correction != null) FinishCorrection(ex.Message);
                else MessageBox.Show(this, ex.Message, "PureSignal");
            }
        }

        private void FinishCorrection(string error = null)
        {
            if (correction == null) return;
            bool restore = correction.Restoring;
            // MW0LGE(ai) The restore worker is asynchronous. Do not accept a pre-restore
            // LRESET or turn off feedback until WDSP has acknowledged the new reset.
            if (restore && correction.Submitted && error != null)
            {
                if (!restoreResetSent)
                {
                    restoreResetReason = error;
                    Text = "PureSignal - reset pending";
                    if (puresignal.State == puresignal.EngineState.LSTAYON)
                    {
                        puresignal.SetPSControl(_txachannel, 1, 0, 0, 0);
                        restoreResetSent = true;
                    }
                    return;
                }
                if (puresignal.State != puresignal.EngineState.LRESET || puresignal.Info[14] != 0) return;
            }
            restoreResetReason = null;
            restoreResetSent = false;
            correction.Dispose();
            correction = null;
            btnPSRestore.Enabled = true;
            Text = "PureSignal 3.0";
            if (restore)
            {
                if (error == null)
                {
                    puresignal.CorrectionPending = false;
                    _cmdstate = eCMDState.StayON;
                }
                else
                {
                    puresignal.SetPSControl(_txachannel, 1, 0, 0, 0);
                    _cmdstate = eCMDState.TurnOFF;
                }
            }
            if (error != null) console.DspWarning("PureSignal: " + error);
        }

        private void CheckCorrection()
        {
            try
            {
                if (correction.Restoring)
                {
                    if (restoreResetReason != null)
                    {
                        FinishCorrection(restoreResetReason);
                        return;
                    }
                    if (!correction.Submitted && (_OFF || _autoON || _singlecalON))
                    {
                        FinishCorrection("Restore cancelled.");
                        return;
                    }
                    // MW0LGE(ai) RX has no PS feedback to advance the native state machine.
                    if (!correction.Submitted && _mox && puresignal.State == puresignal.EngineState.LRESET &&
                        puresignal.Info[14] == 0)
                    {
                        correction.Submit(_txachannel);
                        fileTimer.Restart();
                    }
                    else if (correction.Submitted && puresignal.State == puresignal.EngineState.LSTAYON &&
                             puresignal.Info[14] == 1 && !correction.ReadingBack)
                    {
                        correction.ReadBack(_txachannel);
                        fileTimer.Restart();
                    }
                }
                if (correction.TryFinish())
                    FinishCorrection(correction.Restoring && (_OFF || _autoON || _singlecalON)
                        ? "Restore cancelled." : null);
                else if (correction.Restoring && !_mox)
                {
                    // The IQ correction worker can wait for a TX exchange.
                    fileTimer.Restart();
                    Text = !correction.Submitted ? "PureSignal - restore pending TX" :
                        (_OFF || _autoON || _singlecalON) ? "PureSignal - reset pending" :
                        "PureSignal - correction verification pending";
                }
                else if (fileTimer.ElapsedMilliseconds > 10000)
                    FinishCorrection(correction.Restoring ? "Restore could not be verified." : "Save failed.");
            }
            catch (Exception ex) { FinishCorrection(ex.Message); }
        }

        public void SetDefaultPeaks()
        {
            psdefpeak(HardwareSpecific.PSDefaultPeak);
        }
        #region PSLoops

        private int _performing_single_cal_retries = 0;
        private void timer1code()
        {
            if (!_bPSRunning) return;

            puresignal.GetInfo(_txachannel);
            bool pending = puresignal.CorrectionPending;
            if (correction != null) CheckCorrection();
            if (correction == null && puresignal.Info[14] == 0 && puresignal.State == puresignal.EngineState.LRESET)
                puresignal.CorrectionPending = false;

            int solution = puresignal.Info[6];
            bool attempt = puresignal.CalibrationAttemptsChanged;
            bool single = _cmdstate == eCMDState.SingleCalibrate;
            if (single && (attempt || puresignal.State == puresignal.EngineState.LCALC)) singleAttempted = true;
            if ((solution & 2) != 0 && ((lastSolution & 2) == 0 || attempt))
            {
                console.DspWarning("PureSignal: probable severe overdrive. Check drive level.");
                Text = "PureSignal - probable severe overdrive. Check drive level.";
                if (single || _cmdstate == eCMDState.AutoCalibrate)
                {
                    _singlecalON = _autoON = false;
                    console.ForcePureSignalAutoCalDisable();
                    _OFF = true;
                }
            }
            else if ((solution & 4) != 0 && (lastSolution & 4) == 0)
            {
                // MW0LGE(ai)
                console.DspWarning("PureSignal cannot recalibrate. Raise the TX signal level to reach the top bucket.", false);
                Text = "PureSignal - top bucket out of reach. Raise the TX signal level.";
            }
            else if (lastSolution != 0 && solution == 0 && correction == null) Text = "PureSignal 3.0";
            lastSolution = solution;

            // Consume the attempt on the same tick. Only the settling steps run at the slower cadence.
            if (_OFF || !(single || _cmdstate == eCMDState.AutoCalibrate))
                _autoAttenuateState = eAAState.Monitor;
            else if (attempt || tickCount == 0) timer2code();
            if (m_bQuckAttenuate || ++tickCount >= 10) tickCount = 0;

            btnPSSave.Enabled = correction == null && puresignal.CorrectionsBeingApplied;
            if (puresignal.HasInfoChanged || pending != puresignal.CorrectionPending)
            {
                lblPSInfo0.Text = puresignal.Info[0].ToString();
                lblPSInfo1.Text = puresignal.Info[1].ToString();
                lblPSInfo2.Text = puresignal.Info[2].ToString();
                lblPSInfo3.Text = puresignal.Info[3].ToString();
                lblPSfb2.Text = puresignal.FeedbackLevel.ToString();
                lblPSInfo5.Text = puresignal.CalibrationCount.ToString();
                lblPSInfo6.Text = puresignal.Info[6].ToString();
                lblPSInfo7.Text = puresignal.Info[7].ToString();
                int status = puresignal.Info[6];
                lblPSInfo6.BackColor = (status & 2) != 0 ? Color.Red :
                    (status & 4) != 0 ? Color.Orange : Color.Bisque;
                toolTip1.SetToolTip(lblPSInfo6, (status & 2) != 0 ? "Severe overdrive" :
                    (status & 4) != 0 ? "Top bucket out of reach. Raise the TX signal level to recalibrate." : "Calibration status");
                lblPSInfo15.Text = puresignal.Info[15].ToString();
            }

            if (puresignal.CorrectionsBeingApplied)
            {
                if (puresignal.Correcting)
                {
                    if (lblPSInfoCO.BackColor != Color.Lime)
                        lblPSInfoCO.BackColor = Color.Lime;
                }
                else
                {
                    if (lblPSInfoCO.BackColor != Color.Yellow)
                        lblPSInfoCO.BackColor = Color.Yellow;
                }
            }
            else
            {
                if (lblPSInfoCO.BackColor != Color.Black)
                    lblPSInfoCO.BackColor = Color.Black;
            }

            if (puresignal.CalibrationAttemptsChanged)
            {
                if (lblPSInfoFB.BackColor != puresignal.FeedbackColourLevel)
                    lblPSInfoFB.BackColor = puresignal.FeedbackColourLevel;
            }
            else
            {
                if (lblPSInfoFB.BackColor.R > 0 || lblPSInfoFB.BackColor.G > 0 || lblPSInfoFB.BackColor.B > 0) //MW0LGE_21k8
                {
                    //fade away
                    int r = Math.Max(0, lblPSInfoFB.BackColor.R - 5);
                    int g = Math.Max(0, lblPSInfoFB.BackColor.G - 5);
                    int b = Math.Max(0, lblPSInfoFB.BackColor.B - 5);
                    Color c = Color.FromArgb(r, g, b);
                    if (lblPSInfoFB.BackColor != c)
                        lblPSInfoFB.BackColor = c;
                }
            }

            // MW0LGE_21k9
            if (_autocal_enabled)
            {
                if (puresignal.HasInfoChanged)
                    console.InfoBarFeedbackLevel(puresignal.FeedbackLevel, puresignal.IsFeedbackLevelOK, puresignal.CorrectionsBeingApplied, puresignal.CalibrationAttemptsChanged, puresignal.FeedbackColourLevel);
            }
            //
            unsafe
            {
                fixed (double* ptr = &_GetPSpeakval)
                    puresignal.GetPSMaxTX(_txachannel, ptr);
            }
            string s = _GetPSpeakval.ToString();
            if (GetPSpeak.Text != s) GetPSpeak.Text = s;

            // Command State-Machine
            switch (_cmdstate)
            {
                case eCMDState.OFF://0:     // OFF
                    puresignal.SetPSControl(_txachannel, 1, 0, 0, 0);
                    if (PSEnabled) PSEnabled = false;
                    btnPSCalibrate.BackColor = SystemColors.Control;
                    if (_autoON)
                        _cmdstate = eCMDState.TurnOnAutoCalibrate;// 1;
                    else if (_singlecalON)
                        _cmdstate = eCMDState.TurnOnSingleCalibrate;// 3;
                    _OFF = false;
                    break;
                case eCMDState.TurnOnAutoCalibrate://1:     // Turn-ON Auto-Calibrate Mode
                    puresignal.SetPSControl(_txachannel, 1, 0, 1, 0);
                    if (!PSEnabled) PSEnabled = true;
                    btnPSCalibrate.BackColor = SystemColors.Control;
                    _cmdstate = eCMDState.AutoCalibrate;// 2;
                    break;
                case eCMDState.AutoCalibrate://2:     // Auto-Calibrate Mode
                    if (_OFF)
                        _cmdstate = eCMDState.TurnOFF;// 6;
                    else if (_singlecalON)
                        _cmdstate = eCMDState.TurnOnSingleCalibrate;// 3;
                    break;
                case eCMDState.TurnOnSingleCalibrate://3:     // Turn-ON Single-Calibrate Mode
                    _autoON = false;
                    singleAttempted = false;
                    _performing_single_cal_retries = 0;
                    puresignal.SetPSControl(_txachannel, 1, 1, 0, 0);
                    if (!PSEnabled) PSEnabled = true;
                    btnPSCalibrate.BackColor = Color.FromArgb(_gcolor);
                    _cmdstate = eCMDState.SingleCalibrate;// 4;
                    break;
                case eCMDState.SingleCalibrate://4:     // Single-Calibrate Mode
                    _singlecalON = false;
                    if (_OFF)
                        _cmdstate = eCMDState.TurnOFF;// 6;
                    else if (_autoON)
                        _cmdstate = eCMDState.TurnOnAutoCalibrate;// 1;
                    else if (_autoAttenuateState == eAAState.Monitor && singleAttempted)
                    {
                        if (puresignal.CorrectionsBeingApplied && puresignal.State == puresignal.EngineState.LSTAYON)
                            _cmdstate = eCMDState.StayON;
                        else if (puresignal.State == puresignal.EngineState.LRESET)
                        {
                            console.DspWarning("PureSignal: calibration failed.");
                            _cmdstate = eCMDState.TurnOFF;
                        }
                    }
                    break;
                case eCMDState.StayON://5:     // Stay-ON
                    if (PSEnabled) PSEnabled = false;
                    btnPSCalibrate.BackColor = SystemColors.Control;
                    if (_OFF)
                        _cmdstate = eCMDState.TurnOFF;// 6;
                    else if (_autoON)
                        _cmdstate = eCMDState.TurnOnAutoCalibrate;// 1;
                    else if (_singlecalON)
                        _cmdstate = eCMDState.TurnOnSingleCalibrate;// 3;
                    break;
                case eCMDState.TurnOFF://6:     // Turn-OFF
                    _performing_single_cal_retries = 0;
                    //_autoON = false;
                    if(!_autocal_enabled) _autoON = false; // only want to turn this off if autocal is off MW0LGE_21k9rc4
                    puresignal.SetPSControl(_txachannel, 1, 0, 0, 0);
                    if (!PSEnabled) PSEnabled = true;
                    btnPSCalibrate.BackColor = SystemColors.Control;
                    _OFF = false;
                    if (_autoON)
                        _cmdstate = eCMDState.TurnOnAutoCalibrate;// 1;
                    else if (_singlecalON)
                        _cmdstate = eCMDState.TurnOnSingleCalibrate;// 3;
                    else if (!puresignal.CorrectionsBeingApplied && puresignal.State == puresignal.EngineState.LRESET)
                        _cmdstate = eCMDState.OFF;// 0;
                    break;
                case eCMDState.IntiateRestoredCorrection:
                    // CheckCorrection handles the asynchronous result.
                    break;
            }
        }
        private void timer2code()
        {
            if (!_bPSRunning) return;

            switch (_autoAttenuateState)
            {
                case eAAState.Monitor:// 0: // monitor
                    if (_autoattenuate && puresignal.CalibrationAttemptsChanged && puresignal.Info[6] == 0
                        && puresignal.FeedbackLevel > 0
                        && (_cmdstate != eCMDState.SingleCalibrate || _performing_single_cal_retries < 5)
                        && puresignal.NeedToRecalibrate(console.SetupForm.ATTOnTX))
                    {
                        if (!console.ATTOnTX) AutoAttenuate = true; //MW0LGE

                        _autoAttenuateState = eAAState.SetNewValues;//1;

                        double ddB;
                        if (puresignal.IsFeedbackLevelOK)
                        {
                            ddB = 20.0 * Math.Log10((double)puresignal.FeedbackLevel / 152.293);
                            if (Double.IsNaN(ddB)) ddB = 31.1;
                            if (ddB < -100.0) ddB = -100.0;
                            if (ddB > +100.0) ddB = +100.0;
                        }
                        else
                            ddB = 31.1;

                        //_deltadB = Convert.ToInt32(ddB);
                        _deltadB = (int)Math.Round(ddB, MidpointRounding.AwayFromZero); //[2.10.3.12]MW0LGE use rounding, to fix Banker's rounding issue

                        _save_autoON = (_cmdstate == eCMDState.AutoCalibrate) ? 1 : 0; // (2)
                        _save_singlecalON = (_cmdstate == eCMDState.SingleCalibrate) ? 1 : 0; // (4)

                        // everything off and reset
                        puresignal.SetPSControl(_txachannel, 1, 0, 0, 0);
                    }
                    break;
                case eAAState.SetNewValues:// 1: // set new values
                    _autoAttenuateState = eAAState.RestoreOperation;//2;
                    int newAtten;
                    int oldAtten = console.SetupForm.ATTOnTX;
                    if ((oldAtten + _deltadB) > 0)
                        newAtten = oldAtten + _deltadB;
                    else
                        newAtten = 0;
                    if (oldAtten/*console.SetupForm.ATTOnTX*/ != newAtten)
                    {
                        console.SetupForm.ATTOnTX = newAtten;

                        // give some additional time for the network msg to get to the radio before switching back on MW0LGE_21k9d5
                        if (m_bQuckAttenuate) attenuationDelay.Restart();
                    }
                    break;
                case eAAState.RestoreOperation:// 2: // restore operation
                    if (attenuationDelay.IsRunning && attenuationDelay.ElapsedMilliseconds < 100) break;
                    attenuationDelay.Reset();
                    singleAttempted = false;
                    if (_save_singlecalON != 0) _performing_single_cal_retries++;
                    _autoAttenuateState = eAAState.Monitor;//0;
                    puresignal.SetPSControl(_txachannel, 0, _save_singlecalON, _save_autoON, 0);
                    break;
            }
        }
        #endregion

        private void PSpeak_TextChanged(object sender, EventArgs e)
        {
            bool bOk = double.TryParse(txtPSpeak.Text, System.Globalization.NumberStyles.Float,
                System.Globalization.CultureInfo.CurrentCulture, out double tmp) && tmp > 0 && tmp <= 1 &&
                !double.IsInfinity(1.0 / tmp);
            txtPSpeak.BackColor = bOk ? Color.Bisque : Color.LightCoral;

            if (bOk && (!txtPSpeak.Focused || sender == this))
            {
                _PShwpeak = tmp;
                puresignal.SetPSHWPeak(_txachannel, _PShwpeak);

                //double set_pk = GetDefaultPeak();
                UpdateWarningSetPk();
            }                       
        }
        public void UpdateWarningSetPk()
        {
            pbWarningSetPk.Visible = _PShwpeak != HardwareSpecific.PSDefaultPeak; //[2.10.3.7]MW0LGE show a warning if the setpk is different to what we expect for this hardware
        }

        private void chkPSAutoAttenuate_CheckedChanged(object sender, EventArgs e)
        {
            AutoAttenuate = chkPSAutoAttenuate.Checked; //MW0LGE use property
        }

        private void checkLoopback_CheckedChanged(object sender, EventArgs e)
        {
            if(checkLoopback.Checked && (console.SampleRateRX1 != 192000 || console.SampleRateRX2 != 192000))
            {
                DialogResult dr = MessageBox.Show("This feature can only be used with sample rates set to 192KHz.",
                    "Sample Rate Issue",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Stop, MessageBoxDefaultButton.Button1, Common.MB_TOPMOST);

                checkLoopback.Checked = false;
                return;
            }
            cmaster.PSLoopback = checkLoopback.Checked;
        }


        private bool _advancedON = false; //MW0LGE_[2.9.0.7]
        private void btnPSAdvanced_Click(object sender, EventArgs e)
        {
            _advancedON = !_advancedON;
            setAdvancedView();
        }
        private void setAdvancedView()
        {
            if (_advancedON)
                console.psform.ClientSize = new System.Drawing.Size(560, 60);
            else
                console.psform.ClientSize = new System.Drawing.Size(560, 300);

            chkAdvancedViewHidden.Checked = _advancedON;
        }
        private void chkPSOnTop_CheckedChanged(object sender, EventArgs e)
        {
            _topmost = chkPSOnTop.Checked;

            this.TopMost = _topmost; //MW0LGE
        }
        public void ShowAtStartup_LinearityForm()
        {
            this.Opacity = 0f;
            this.SetupForm();
            this.Show();
            Common.FadeIn(this);
        }
        public void ShowAtStartup_AmpViewForm()
        {
            btnPSAmpView_Click(this, EventArgs.Empty);
        }
        #endregion

        #region methods

        public void ForcePS()
        {
            EventArgs e = EventArgs.Empty;
            if (correction?.Restoring != true) // MW0LGE(ai) Preserve a pending native transition.
                puresignal.SetPSControl(_txachannel, _autoON ? 0 : 1, 0, _autoON ? 1 : 0, 0);
            if (!_ttgenON)
                WDSP.SetTXAPostGenRun(_txachannel, 0);
            else
            {
                WDSP.SetTXAPostGenMode(_txachannel, 1);
                WDSP.SetTXAPostGenRun(_txachannel, 1);
            }
            udPSCalWait_ValueChanged(this, e);
            UpdatePSDelay();
            udPSMoxDelay_ValueChanged(this, e);
            chkPSAutoAttenuate_CheckedChanged(this, e);
            chkPSOnTop_CheckedChanged(this, e);
            chkQuickAttenuate_CheckedChanged(this, e);
            chkShow2ToneMeasurements_CheckedChanged(this, e);
        }

        #endregion

        private void chkQuickAttenuate_CheckedChanged(object sender, EventArgs e)
        {
            QuickAttenuate = chkQuickAttenuate.Checked;
        }

        private void btnDefaultPeaks_Click(object sender, EventArgs e)
        {
            SetDefaultPeaks();
        }

        private void chkShow2ToneMeasurements_CheckedChanged(object sender, EventArgs e)
        {
            Display.ShowIMDMeasurments = chkShow2ToneMeasurements.Checked;
        }

        public void FixAmpViewOnTop()
        {
            if(ampv != null && !ampv.IsDisposed)
            {
                ampv.FixOnTop();
            }
        }
    }

    unsafe static class puresignal
    {
        #region DllImport - Main

        [DllImport("wdsp.dll", EntryPoint = "SetPSRunCal", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetPSRunCal(int channel, bool run);

        [DllImport("wdsp.dll", EntryPoint = "SetPSMox", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetPSMox(int channel, bool mox);

        [DllImport("wdsp.dll", EntryPoint = "GetPSInfo", CallingConvention = CallingConvention.Cdecl)]
        public static extern void GetPSInfo(int channel, int* info);

        [DllImport("wdsp.dll", EntryPoint = "SetPSReset", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetPSReset(int channel, int reset);

        [DllImport("wdsp.dll", EntryPoint = "SetPSMancal", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetPSMancal(int channel, int mancal);

        [DllImport("wdsp.dll", EntryPoint = "SetPSAutomode", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetPSAutomode(int channel, int automode);

        [DllImport("wdsp.dll", EntryPoint = "SetPSTurnon", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetPSTurnon(int channel, int turnon);

        [DllImport("wdsp.dll", EntryPoint = "SetPSControl", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetPSControl(int channel, int reset, int mancal, int automode, int turnon);

        [DllImport("wdsp.dll", EntryPoint = "SetPSLoopDelay", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetPSLoopDelay(int channel, double delay);

        [DllImport("wdsp.dll", EntryPoint = "SetPSMoxDelay", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetPSMoxDelay(int channel, double delay);

        [DllImport("wdsp.dll", EntryPoint = "SetPSTXDelay", CallingConvention = CallingConvention.Cdecl)]
        public static extern double SetPSTXDelay(int channel, double delay);


        [DllImport("wdsp.dll", EntryPoint = "PSSaveCorr", CallingConvention = CallingConvention.Cdecl)]
        public static extern void PSSaveCorr(int channel, string filename);

        [DllImport("wdsp.dll", EntryPoint = "PSRestoreCorr", CallingConvention = CallingConvention.Cdecl)]
        public static extern void PSRestoreCorr(int channel, string filename);

        [DllImport("wdsp.dll", EntryPoint = "SetPSHWPeak", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetPSHWPeak(int channel, double peak);

        [DllImport("wdsp.dll", EntryPoint = "GetPSHWPeak", CallingConvention = CallingConvention.Cdecl)]
        public static extern void GetPSHWPeak(int channel, double* peak);

        [DllImport("wdsp.dll", EntryPoint = "GetPSMaxTX", CallingConvention = CallingConvention.Cdecl)]
        public static extern void GetPSMaxTX(int channel, double* maxtx);


        [DllImport("wdsp.dll", EntryPoint = "GetPSDisp", CallingConvention = CallingConvention.Cdecl)]
        public static extern void GetPSDisp(int channel, [Out] double[] x, [Out] double[] ym, [Out] double[] yc, [Out] double[] ys,
            [Out] double[] xm, [Out] double[] mag, [Out] double[] xa, [Out] double[] angle, out int samples, out int points, out double phase);

        [DllImport("wdsp.dll", EntryPoint = "SetPSFeedbackRate", CallingConvention = CallingConvention.Cdecl)]
        public static extern void SetPSFeedbackRate(int channel, int rate);


        #endregion

        #region public methods
        private static int[] _info = new int[16];
        private static int[] _oldInfo = new int[16];
        private static bool _bInvertRedBlue = false;
        static puresignal()
        {
            for(int i = 0; i < 16; i++)
            {
                _info[i] = 0;
                _oldInfo[i] = _info[i];
            }
        }
        public static int[] Info
        {
            get { return _info; }
        }
        public static void GetInfo(int txachannel)
        {
            //make copy of old, used in HasInfoChanged & CalibrationAttemptsChanged MW0LGE
            fixed (void* dest = &_oldInfo[0])
            fixed (void* src = &_info[0])
                Win32.memcpy(dest, src, 16 * sizeof(int));

            fixed (int* ptr = &(_info[0]))
                GetPSInfo(txachannel, ptr);
        }       
        public static bool HasInfoChanged 
        {
            get {
                for (int n = 0; n < 16; n++)
                {
                    if (_info[n] != _oldInfo[n])
                        return true;
                }
                return false;
            }
        }
        public static bool CalibrationAttemptsChanged {
            get { return _info[7] != _oldInfo[7]; }
        }
        internal static bool CorrectionPending;
        public static bool CorrectionsBeingApplied {
            get { return !CorrectionPending && _info[14] == 1; }
        }
        public static int CalibrationCount {
            get { return _info[5]; }
        }
        public static bool Correcting {
            get { return FeedbackLevel > 90; }
        }
        public static bool NeedToRecalibrate(int nCurrentATTonTX) {
            //note: for reference (puresignal.Info[4] > 181 || (puresignal.Info[4] <= 128 && console.SetupForm.ATTOnTX > 0))
            return (FeedbackLevel > 181 || (FeedbackLevel <= 128 && nCurrentATTonTX > 0));            
        }
        public static bool IsFeedbackLevelOK {
            get { return FeedbackLevel <= 256; }
        }
        public static bool IsFeedbackLevelOKRange
        {
            get { return FeedbackLevel > 128 && FeedbackLevel <= 181; }
        }
        public static int FeedbackLevel {
            get { return _info[4]; }
        }
        public static Color FeedbackColourLevel {
            get {
                if (FeedbackLevel > 181)
                {
                    if (_bInvertRedBlue) return Color.Red;
                    return Color.DodgerBlue;
                }
                else if (FeedbackLevel > 128) return Color.Lime;
                else if (FeedbackLevel > 90) return Color.Yellow;
                else
                {
                    if (_bInvertRedBlue) return Color.DodgerBlue;
                    return Color.Red;
                }
            }
        }
        // info[15] is engine state (from calcc.c)
        public enum EngineState
        {
            LRESET = 0,
            LWAIT,
            LMOXDELAY,
            LSETUP,
            LCOLLECT,
            MOXCHECK,
            LCALC,
            LDELAY,
            LSTAYON,
            LTURNON
        };
        public static EngineState State {
            get { return (EngineState)_info[15]; }
        }

        public static bool InvertRedBlue
        {
            get { return _bInvertRedBlue; }
            set { _bInvertRedBlue = value; }
        }
        #endregion
    }
}

/*  VacEditor.Designer.cs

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

// MW0LGE(ai) WinForms layout.
namespace Thetis
{
    partial class VacEditor
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this._help = new System.Windows.Forms.ToolTip(this.components);
            this._timer = new System.Windows.Forms.Timer(this.components);
            this._tabs = new System.Windows.Forms.TabControl();
            this.top = new System.Windows.Forms.FlowLayoutPanel();
            this.lblName = new System.Windows.Forms.Label();
            this._name = new System.Windows.Forms.TextBox();
            this._matrix = new System.Windows.Forms.CheckBox();
            this._enabled = new System.Windows.Forms.CheckBox();
            this.footer = new System.Windows.Forms.FlowLayoutPanel();
            this.cancel = new System.Windows.Forms.Button();
            this.ok = new System.Windows.Forms.Button();
            this.devices = new System.Windows.Forms.TabPage();
            this.routing = new System.Windows.Forms.TabPage();
            this.flow = new System.Windows.Forms.TabPage();
            this.advanced = new System.Windows.Forms.TabPage();
            this.lblDirection = new System.Windows.Forms.Label();
            this._direction = new System.Windows.Forms.ComboBox();
            this.lblHost = new System.Windows.Forms.Label();
            this._host = new System.Windows.Forms.ComboBox();
            this.lblInput = new System.Windows.Forms.Label();
            this._input = new System.Windows.Forms.ComboBox();
            this.lblOutput = new System.Windows.Forms.Label();
            this._output = new System.Windows.Forms.ComboBox();
            this.lblFormat = new System.Windows.Forms.Label();
            this._format = new System.Windows.Forms.ComboBox();
            this.lblRate = new System.Windows.Forms.Label();
            this._rate = new System.Windows.Forms.ComboBox();
            this.lblBlock = new System.Windows.Forms.Label();
            this._block = new System.Windows.Forms.ComboBox();
            this.lblDevices = new System.Windows.Forms.Label();
            this._paths = new System.Windows.Forms.DataGridView();
            this.colSource = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colWhen = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.gain = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pan = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colChannels = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.colAvailability = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblSources = new System.Windows.Forms.Label();
            this._flow = new System.Windows.Forms.PictureBox();
            this._advanced = new System.Windows.Forms.PropertyGrid();
            this._tabs.SuspendLayout();
            this.top.SuspendLayout();
            this.footer.SuspendLayout();
            this.devices.SuspendLayout();
            this.routing.SuspendLayout();
            this.flow.SuspendLayout();
            this.advanced.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._paths)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._flow)).BeginInit();
            this.SuspendLayout();
            //
            // _help
            //
            this._help.AutoPopDelay = 15000;
            //
            // _timer
            //
            this._timer.Interval = 500;
            //
            // _tabs
            //
            this._tabs.Name = "_tabs";
            this._tabs.Dock = System.Windows.Forms.DockStyle.Fill;
            this._tabs.ShowToolTips = true;
            this._tabs.SelectedIndex = 0;
            this._tabs.TabIndex = 1;
            this._tabs.Controls.Add(this.devices);
            this._tabs.Controls.Add(this.routing);
            this._tabs.Controls.Add(this.flow);
            this._tabs.Controls.Add(this.advanced);
            //
            // top
            //
            this.top.Name = "top";
            this.top.Dock = System.Windows.Forms.DockStyle.Top;
            this.top.Size = new System.Drawing.Size(670, 36);
            this.top.TabIndex = 0;
            this.top.Controls.Add(this.lblName);
            this.top.Controls.Add(this._name);
            this.top.Controls.Add(this._matrix);
            this.top.Controls.Add(this._enabled);
            //
            // lblName
            //
            this.lblName.Name = "lblName";
            this.lblName.Text = "Name";
            this.lblName.AutoSize = true;
            this.lblName.Margin = new System.Windows.Forms.Padding(6, 7, 2, 0);
            //
            // _name
            //
            this._name.Name = "_name";
            this._name.MaxLength = 48;
            this._name.Size = new System.Drawing.Size(200, 20);
            this._name.TabIndex = 1;
            //
            // _matrix
            //
            this._matrix.Name = "_matrix";
            this._matrix.Text = "Use custom routing";
            this._matrix.AutoSize = true;
            this._matrix.TabIndex = 2;
            //
            // _enabled
            //
            this._enabled.Name = "_enabled";
            this._enabled.Text = "Enable";
            this._enabled.AutoSize = true;
            this._enabled.TabIndex = 3;
            //
            // footer
            //
            this.footer.Name = "footer";
            this.footer.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.footer.Size = new System.Drawing.Size(670, 37);
            this.footer.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.footer.TabIndex = 2;
            this.footer.Controls.Add(this.cancel);
            this.footer.Controls.Add(this.ok);
            //
            // cancel
            //
            this.cancel.Name = "cancel";
            this.cancel.AutoSize = true;
            this.cancel.Size = new System.Drawing.Size(75, 25);
            this.cancel.Text = "Cancel";
            this.cancel.UseVisualStyleBackColor = true;
            this.cancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            //
            // ok
            //
            this.ok.Name = "ok";
            this.ok.AutoSize = true;
            this.ok.Size = new System.Drawing.Size(75, 25);
            this.ok.Text = "OK";
            this.ok.UseVisualStyleBackColor = true;
            this.ok.TabIndex = 1;
            //
            // devices
            //
            this.devices.Name = "devices";
            this.devices.Text = "Devices";
            this.devices.ToolTipText = "Choose where this cable gets audio and where it sends it.";
            this.devices.TabIndex = 0;
            this.devices.Size = new System.Drawing.Size(662, 329);
            this.devices.Controls.Add(this.lblDirection);
            this.devices.Controls.Add(this._direction);
            this.devices.Controls.Add(this.lblHost);
            this.devices.Controls.Add(this._host);
            this.devices.Controls.Add(this.lblInput);
            this.devices.Controls.Add(this._input);
            this.devices.Controls.Add(this.lblOutput);
            this.devices.Controls.Add(this._output);
            this.devices.Controls.Add(this.lblFormat);
            this.devices.Controls.Add(this._format);
            this.devices.Controls.Add(this.lblRate);
            this.devices.Controls.Add(this._rate);
            this.devices.Controls.Add(this.lblBlock);
            this.devices.Controls.Add(this._block);
            this.devices.Controls.Add(this.lblDevices);
            //
            // routing
            //
            this.routing.Name = "routing";
            this.routing.Text = "Sources";
            this.routing.ToolTipText = "Choose what you want to hear during receive and transmit.";
            this.routing.TabIndex = 1;
            this.routing.Size = new System.Drawing.Size(662, 329);
            this.routing.Controls.Add(this._paths);
            this.routing.Controls.Add(this.lblSources);
            //
            // flow
            //
            this.flow.Name = "flow";
            this.flow.Text = "Signal flow";
            this.flow.ToolTipText = "Preview the routes before you save them.";
            this.flow.TabIndex = 2;
            this.flow.Size = new System.Drawing.Size(662, 329);
            this.flow.Controls.Add(this._flow);
            //
            // advanced
            //
            this.advanced.Name = "advanced";
            this.advanced.Text = "Levels, latency and clocks";
            this.advanced.ToolTipText = "Adjust the level, delay and clock matching. Select a setting to read its description below.";
            this.advanced.TabIndex = 3;
            this.advanced.Size = new System.Drawing.Size(662, 329);
            this.advanced.Controls.Add(this._advanced);
            //
            // lblDirection
            //
            this.lblDirection.Name = "lblDirection";
            this.lblDirection.Text = "Direction";
            this.lblDirection.Location = new System.Drawing.Point(16, 18);
            this.lblDirection.Size = new System.Drawing.Size(130, 23);
            //
            // _direction
            //
            this._direction.Name = "_direction";
            this._direction.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._direction.Size = new System.Drawing.Size(110, 21);
            this._direction.Location = new System.Drawing.Point(155, 14);
            this._direction.TabIndex = 0;
            //
            // lblHost
            //
            this.lblHost.Name = "lblHost";
            this.lblHost.Text = "Driver";
            this.lblHost.Location = new System.Drawing.Point(16, 53);
            this.lblHost.Size = new System.Drawing.Size(130, 23);
            //
            // _host
            //
            this._host.Name = "_host";
            this._host.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._host.Size = new System.Drawing.Size(410, 21);
            this._host.Location = new System.Drawing.Point(155, 49);
            this._host.TabIndex = 1;
            //
            // lblInput
            //
            this.lblInput.Name = "lblInput";
            this.lblInput.Text = "From device (TX)";
            this.lblInput.Location = new System.Drawing.Point(16, 88);
            this.lblInput.Size = new System.Drawing.Size(130, 23);
            //
            // _input
            //
            this._input.Name = "_input";
            this._input.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._input.Size = new System.Drawing.Size(410, 21);
            this._input.Location = new System.Drawing.Point(155, 84);
            this._input.TabIndex = 2;
            //
            // lblOutput
            //
            this.lblOutput.Name = "lblOutput";
            this.lblOutput.Text = "To device";
            this.lblOutput.Location = new System.Drawing.Point(16, 123);
            this.lblOutput.Size = new System.Drawing.Size(130, 23);
            //
            // _output
            //
            this._output.Name = "_output";
            this._output.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._output.Size = new System.Drawing.Size(410, 21);
            this._output.Location = new System.Drawing.Point(155, 119);
            this._output.TabIndex = 3;
            //
            // lblFormat
            //
            this.lblFormat.Name = "lblFormat";
            this.lblFormat.Text = "Output format";
            this.lblFormat.Location = new System.Drawing.Point(16, 158);
            this.lblFormat.Size = new System.Drawing.Size(130, 23);
            //
            // _format
            //
            this._format.Name = "_format";
            this._format.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._format.Size = new System.Drawing.Size(120, 21);
            this._format.Location = new System.Drawing.Point(155, 154);
            this._format.TabIndex = 4;
            //
            // lblRate
            //
            this.lblRate.Name = "lblRate";
            this.lblRate.Text = "Sample rate (Hz)";
            this.lblRate.Location = new System.Drawing.Point(16, 193);
            this.lblRate.Size = new System.Drawing.Size(130, 23);
            //
            // _rate
            //
            this._rate.Name = "_rate";
            this._rate.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._rate.Size = new System.Drawing.Size(110, 21);
            this._rate.Location = new System.Drawing.Point(155, 189);
            this._rate.TabIndex = 5;
            //
            // lblBlock
            //
            this.lblBlock.Name = "lblBlock";
            this.lblBlock.Text = "Buffer (frames)";
            this.lblBlock.Location = new System.Drawing.Point(16, 228);
            this.lblBlock.Size = new System.Drawing.Size(130, 23);
            //
            // _block
            //
            this._block.Name = "_block";
            this._block.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._block.Size = new System.Drawing.Size(110, 21);
            this._block.Location = new System.Drawing.Point(155, 224);
            this._block.TabIndex = 6;
            //
            // lblDevices
            //
            this.lblDevices.Name = "lblDevices";
            this.lblDevices.Location = new System.Drawing.Point(16, 265);
            this.lblDevices.Size = new System.Drawing.Size(545, 60);
            this.lblDevices.Text = "Output sends audio to a device. Input supplies the transmitter when selected. Duplex does both. IQ uses both channels and cannot be mixed with audio.";
            //
            // _paths
            //
            this._paths.Name = "_paths";
            this._paths.AllowUserToAddRows = false;
            this._paths.AllowUserToDeleteRows = false;
            this._paths.AllowUserToResizeRows = false;
            this._paths.BackgroundColor = System.Drawing.SystemColors.Window;
            this._paths.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this._paths.Dock = System.Windows.Forms.DockStyle.Fill;
            this._paths.RowHeadersVisible = false;
            this._paths.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this._paths.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter;
            this._paths.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colSource,
                this.colWhen,
                this.gain,
                this.pan,
                this.colChannels,
                this.colAvailability });
            //
            // colSource
            //
            this.colSource.HeaderText = "Source";
            this.colSource.Name = "colSource";
            this.colSource.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colSource.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colSource.ReadOnly = true;
            this.colSource.ToolTipText = "Audio to send out of this cable. Hover over a source for details.";
            //
            // colWhen
            //
            this.colWhen.HeaderText = "Active during";
            this.colWhen.Name = "colWhen";
            this.colWhen.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colWhen.FillWeight = 105F;
            this.colWhen.ToolTipText = "RX means receiving, TX means transmitting. Both allows either. This does not turn on a source or select the transmit input.";
            //
            // gain
            //
            this.gain.HeaderText = "Gain (dB)";
            this.gain.Name = "gain";
            this.gain.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.gain.FillWeight = 75F;
            this.gain.ToolTipText = "Adjust this source from -70 to +40 dB. Zero leaves its level unchanged.";
            //
            // pan
            //
            this.pan.HeaderText = "Pan";
            this.pan.Name = "pan";
            this.pan.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.pan.FillWeight = 50F;
            this.pan.ToolTipText = "Set -100 for left, 0 for centre or +100 for right. Choose Mono first to keep both channels on one side.";
            //
            // colChannels
            //
            this.colChannels.HeaderText = "Channels";
            this.colChannels.Name = "colChannels";
            this.colChannels.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colChannels.FillWeight = 85F;
            this.colChannels.ToolTipText = "Stereo keeps both channels. Mono mixes them. Left or Right copies one channel to both sides. Swap reverses them.";
            //
            // colAvailability
            //
            this.colAvailability.HeaderText = "Availability";
            this.colAvailability.Name = "colAvailability";
            this.colAvailability.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colAvailability.FillWeight = 210F;
            this.colAvailability.ReadOnly = true;
            this.colAvailability.ToolTipText = "What the radio settings allow when powered on, even if this route is off. This is not an audio level meter.";
            //
            // lblSources
            //
            this.lblSources.Name = "lblSources";
            this.lblSources.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblSources.Size = new System.Drawing.Size(662, 76);
            this.lblSources.Text = "RX means receiving and TX means transmitting. Availability shows what your radio settings allow when powered on. Hover over a source or heading for help.\r\nMic and TX Input can carry live speech during receive. Avoid routing back into the TX input.";
            //
            // _flow
            //
            this._flow.Name = "_flow";
            this._flow.Dock = System.Windows.Forms.DockStyle.Fill;
            this._flow.BackColor = System.Drawing.SystemColors.Window;
            this._flow.AccessibleName = "VAC signal flow";
            this._flow.TabStop = false;
            //
            // _advanced
            //
            this._advanced.Name = "_advanced";
            this._advanced.Dock = System.Windows.Forms.DockStyle.Fill;
            this._advanced.ToolbarVisible = false;
            //
            // VacEditor
            //
            this.Name = "VacEditor";
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.ClientSize = new System.Drawing.Size(670, 428);
            this.Text = "VAC routing";
            this.CancelButton = this.cancel;
            this.Controls.Add(this._tabs);
            this.Controls.Add(this.top);
            this.Controls.Add(this.footer);
            ((System.ComponentModel.ISupportInitialize)(this._flow)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._paths)).EndInit();
            this.advanced.ResumeLayout(false);
            this.flow.ResumeLayout(false);
            this.routing.ResumeLayout(false);
            this.devices.ResumeLayout(false);
            this.footer.ResumeLayout(false);
            this.footer.PerformLayout();
            this.top.ResumeLayout(false);
            this.top.PerformLayout();
            this._tabs.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.ToolTip _help;
        private System.Windows.Forms.Timer _timer;
        private System.Windows.Forms.TabControl _tabs;
        private System.Windows.Forms.FlowLayoutPanel top;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox _name;
        private System.Windows.Forms.CheckBox _matrix;
        private System.Windows.Forms.CheckBox _enabled;
        private System.Windows.Forms.FlowLayoutPanel footer;
        private System.Windows.Forms.Button cancel;
        private System.Windows.Forms.Button ok;
        private System.Windows.Forms.TabPage devices;
        private System.Windows.Forms.TabPage routing;
        private System.Windows.Forms.TabPage flow;
        private System.Windows.Forms.TabPage advanced;
        private System.Windows.Forms.Label lblDirection;
        private System.Windows.Forms.ComboBox _direction;
        private System.Windows.Forms.Label lblHost;
        private System.Windows.Forms.ComboBox _host;
        private System.Windows.Forms.Label lblInput;
        private System.Windows.Forms.ComboBox _input;
        private System.Windows.Forms.Label lblOutput;
        private System.Windows.Forms.ComboBox _output;
        private System.Windows.Forms.Label lblFormat;
        private System.Windows.Forms.ComboBox _format;
        private System.Windows.Forms.Label lblRate;
        private System.Windows.Forms.ComboBox _rate;
        private System.Windows.Forms.Label lblBlock;
        private System.Windows.Forms.ComboBox _block;
        private System.Windows.Forms.Label lblDevices;
        private System.Windows.Forms.DataGridView _paths;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSource;
        private System.Windows.Forms.DataGridViewComboBoxColumn colWhen;
        private System.Windows.Forms.DataGridViewTextBoxColumn gain;
        private System.Windows.Forms.DataGridViewTextBoxColumn pan;
        private System.Windows.Forms.DataGridViewComboBoxColumn colChannels;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAvailability;
        private System.Windows.Forms.Label lblSources;
        private System.Windows.Forms.PictureBox _flow;
        private System.Windows.Forms.PropertyGrid _advanced;
    }
}

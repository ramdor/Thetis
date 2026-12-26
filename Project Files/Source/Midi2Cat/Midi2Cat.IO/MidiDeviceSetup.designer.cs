/*  MidiDeviceSetup.designer.cs

Description: A subsystem that facilitates mapping Windows MIDI devices to CAT commands.

Copyright (C) 2016 Andrew Mansfield, M0YGG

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

The author can be reached by email at:  midi2cat@cametrix.com

*/
// MW0LGE(ai) Licence header

namespace Midi2Cat.IO
{

    partial class MidiDeviceSetup
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;
        /*
        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }
        */
        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MidiDeviceSetup));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.midiOutStatusLabel = new System.Windows.Forms.Label();
            this.midiInStatusLabel = new System.Windows.Forms.Label();
            this.errorListBox = new System.Windows.Forms.ListBox();
            this.tabControl = new System.Windows.Forms.TabControl();
            this.mappedControlsTab = new System.Windows.Forms.TabPage();
            this.promptPanel = new System.Windows.Forms.Panel();
            this.label5 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.mapControlToCommandGrid = new System.Windows.Forms.DataGridView();
            this.controllerMappingBindingSource1 = new System.Windows.Forms.BindingSource(this.components);
            this.commandsTabPage = new System.Windows.Forms.TabPage();
            this.mappedCommandsGridView = new System.Windows.Forms.DataGridView();
            this.cmdIdDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.descriptionDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.controlTypeDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.controllerDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.controlNameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.removeColumn = new System.Windows.Forms.DataGridViewLinkColumn();
            this.mappedCommandsBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.debugTab = new System.Windows.Forms.TabPage();
            this.midiDiagDataGrid = new System.Windows.Forms.DataGridView();
            this.SeqNumColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.deviceDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.statusDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.controlIdDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.channelDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.voiceDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.midiDiagListBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.mapInDialogTabPage = new System.Windows.Forms.TabPage();
            this.mapInCtrl2CmdPanel = new System.Windows.Forms.Panel();
            this.advancedMappingPanel = new System.Windows.Forms.Panel();
            this.newValueReceivedEventTB = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.eventMappingPrompt = new System.Windows.Forms.Label();
            this.buttonUpEventTB = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.buttonDownEventTB = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.mappingPromptPanel2 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.mappingPromptLabel2 = new System.Windows.Forms.Label();
            this.mappingControlTypeCB2 = new System.Windows.Forms.ComboBox();
            this.controlTypesBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.mappingAvailableCmdsLB = new System.Windows.Forms.ListBox();
            this.catCmdsFilteredBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.mappingMessageLabel2 = new System.Windows.Forms.Label();
            this.mappingValueLabel2 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.mappingBackButton2 = new System.Windows.Forms.Button();
            this.mappingDoneButton2 = new System.Windows.Forms.Button();
            this.mappingControlNameTB2 = new System.Windows.Forms.TextBox();
            this.label15 = new System.Windows.Forms.Label();
            this.label17 = new System.Windows.Forms.Label();
            this.mappingMinValueLabel2 = new System.Windows.Forms.Label();
            this.label19 = new System.Windows.Forms.Label();
            this.mappingMaxValueLabel2 = new System.Windows.Forms.Label();
            this.label21 = new System.Windows.Forms.Label();
            this.mappingControlIdLabel2 = new System.Windows.Forms.Label();
            this.label23 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.advancedLinkLabel = new System.Windows.Forms.LinkLabel();
            this.dataGridViewComboBoxColumn1 = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.dataGridViewComboBoxColumn2 = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.dataGridViewComboBoxColumn3 = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.dataGridViewComboBoxColumn4 = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.dataGridViewComboBoxColumn5 = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.dataGridViewComboBoxColumn6 = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.dataGridViewComboBoxColumn7 = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.catCmdsBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.toolStrip = new System.Windows.Forms.ToolStrip();
            this.fileButton = new System.Windows.Forms.ToolStripDropDownButton();
            this.loadMappingToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.saveMappingToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.organiseMappingsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripSeparator();
            this.importMappingsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exportMappingsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.LoadedMappingLabel = new System.Windows.Forms.ToolStripLabel();
            this.midiControlIdDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.midiControlNameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.midiControlTypeColumn = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.minValueDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.maxValueDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CatCmdIdColumn = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.EditColumn = new System.Windows.Forms.DataGridViewLinkColumn();
            this.deleteColumn = new System.Windows.Forms.DataGridViewLinkColumn();
            this.tabControl.SuspendLayout();
            this.mappedControlsTab.SuspendLayout();
            this.promptPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.mapControlToCommandGrid)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.controllerMappingBindingSource1)).BeginInit();
            this.commandsTabPage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.mappedCommandsGridView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.mappedCommandsBindingSource)).BeginInit();
            this.debugTab.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.midiDiagDataGrid)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.midiDiagListBindingSource)).BeginInit();
            this.mapInDialogTabPage.SuspendLayout();
            this.mapInCtrl2CmdPanel.SuspendLayout();
            this.advancedMappingPanel.SuspendLayout();
            this.mappingPromptPanel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.controlTypesBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.catCmdsFilteredBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.catCmdsBindingSource)).BeginInit();
            this.toolStrip.SuspendLayout();
            this.SuspendLayout();
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(3, 24);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(82, 13);
            this.label3.TabIndex = 3;
            this.label3.Text = "Midi Out Status:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(3, 7);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(74, 13);
            this.label4.TabIndex = 4;
            this.label4.Text = "Midi In Status:";
            // 
            // midiOutStatusLabel
            // 
            this.midiOutStatusLabel.AutoSize = true;
            this.midiOutStatusLabel.Location = new System.Drawing.Point(88, 24);
            this.midiOutStatusLabel.Name = "midiOutStatusLabel";
            this.midiOutStatusLabel.Size = new System.Drawing.Size(39, 13);
            this.midiOutStatusLabel.TabIndex = 5;
            this.midiOutStatusLabel.Text = "Closed";
            // 
            // midiInStatusLabel
            // 
            this.midiInStatusLabel.AutoSize = true;
            this.midiInStatusLabel.Location = new System.Drawing.Point(88, 7);
            this.midiInStatusLabel.Name = "midiInStatusLabel";
            this.midiInStatusLabel.Size = new System.Drawing.Size(39, 13);
            this.midiInStatusLabel.TabIndex = 6;
            this.midiInStatusLabel.Text = "Closed";
            // 
            // errorListBox
            // 
            this.errorListBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.errorListBox.FormattingEnabled = true;
            this.errorListBox.HorizontalScrollbar = true;
            this.errorListBox.Location = new System.Drawing.Point(6, 46);
            this.errorListBox.Name = "errorListBox";
            this.errorListBox.Size = new System.Drawing.Size(614, 56);
            this.errorListBox.TabIndex = 8;
            // 
            // tabControl
            // 
            this.tabControl.Controls.Add(this.mappedControlsTab);
            this.tabControl.Controls.Add(this.commandsTabPage);
            this.tabControl.Controls.Add(this.debugTab);
            this.tabControl.Controls.Add(this.mapInDialogTabPage);
            this.tabControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl.Location = new System.Drawing.Point(0, 25);
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedIndex = 0;
            this.tabControl.Size = new System.Drawing.Size(634, 666);
            this.tabControl.TabIndex = 12;
            this.tabControl.SelectedIndexChanged += new System.EventHandler(this.tabControl_SelectedIndexChanged);
            // 
            // mappedControlsTab
            // 
            this.mappedControlsTab.Controls.Add(this.promptPanel);
            this.mappedControlsTab.Controls.Add(this.mapControlToCommandGrid);
            this.mappedControlsTab.Location = new System.Drawing.Point(4, 22);
            this.mappedControlsTab.Name = "mappedControlsTab";
            this.mappedControlsTab.Padding = new System.Windows.Forms.Padding(3);
            this.mappedControlsTab.Size = new System.Drawing.Size(626, 640);
            this.mappedControlsTab.TabIndex = 4;
            this.mappedControlsTab.Text = "Mapped Controls";
            this.mappedControlsTab.UseVisualStyleBackColor = true;
            // 
            // promptPanel
            // 
            this.promptPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.promptPanel.Controls.Add(this.label5);
            this.promptPanel.Controls.Add(this.label2);
            this.promptPanel.Location = new System.Drawing.Point(6, 29);
            this.promptPanel.Name = "promptPanel";
            this.promptPanel.Size = new System.Drawing.Size(339, 235);
            this.promptPanel.TabIndex = 1;
            // 
            // label5
            // 
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(14, 57);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(314, 170);
            this.label5.TabIndex = 1;
            this.label5.Text = resources.GetString("label5.Text");
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(14, 19);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(314, 22);
            this.label2.TabIndex = 0;
            this.label2.Text = "Map Your Controller";
            this.label2.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // mapControlToCommandGrid
            // 
            this.mapControlToCommandGrid.AllowUserToAddRows = false;
            this.mapControlToCommandGrid.AllowUserToDeleteRows = false;
            this.mapControlToCommandGrid.AllowUserToResizeRows = false;
            this.mapControlToCommandGrid.AutoGenerateColumns = false;
            this.mapControlToCommandGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.mapControlToCommandGrid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.midiControlIdDataGridViewTextBoxColumn,
            this.midiControlNameDataGridViewTextBoxColumn,
            this.midiControlTypeColumn,
            this.minValueDataGridViewTextBoxColumn,
            this.maxValueDataGridViewTextBoxColumn,
            this.CatCmdIdColumn,
            this.EditColumn,
            this.deleteColumn});
            this.mapControlToCommandGrid.DataSource = this.controllerMappingBindingSource1;
            this.mapControlToCommandGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mapControlToCommandGrid.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter;
            this.mapControlToCommandGrid.Location = new System.Drawing.Point(3, 3);
            this.mapControlToCommandGrid.MultiSelect = false;
            this.mapControlToCommandGrid.Name = "mapControlToCommandGrid";
            this.mapControlToCommandGrid.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            this.mapControlToCommandGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.mapControlToCommandGrid.Size = new System.Drawing.Size(620, 634);
            this.mapControlToCommandGrid.TabIndex = 0;
            this.mapControlToCommandGrid.CellBeginEdit += new System.Windows.Forms.DataGridViewCellCancelEventHandler(this.mapControlToCommandGrid_CellBeginEdit);
            this.mapControlToCommandGrid.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.mapControlToCommandGrid_CellContentClick);
            this.mapControlToCommandGrid.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.mapControlToCommandGrid_CellEndEdit);
            this.mapControlToCommandGrid.CellMouseEnter += new System.Windows.Forms.DataGridViewCellEventHandler(this.mapControlToCommandGrid_CellMouseEnter);
            this.mapControlToCommandGrid.CellMouseLeave += new System.Windows.Forms.DataGridViewCellEventHandler(this.mapControlToCommandGrid_CellMouseLeave);
            this.mapControlToCommandGrid.DataError += new System.Windows.Forms.DataGridViewDataErrorEventHandler(this.mapControlToCommandGrid_DataError);
            this.mapControlToCommandGrid.RowHeaderMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.mapControlToCommandGrid_RowHeaderMouseClick);
            this.mapControlToCommandGrid.Click += new System.EventHandler(this.mapControlToCommandGrid_Click);
            this.mapControlToCommandGrid.Leave += new System.EventHandler(this.mapControlToCommandGrid_Leave);
            // 
            // controllerMappingBindingSource1
            // 
            this.controllerMappingBindingSource1.DataSource = typeof(Midi2Cat.Data.ControllerMapping);
            // 
            // commandsTabPage
            // 
            this.commandsTabPage.Controls.Add(this.mappedCommandsGridView);
            this.commandsTabPage.Location = new System.Drawing.Point(4, 22);
            this.commandsTabPage.Name = "commandsTabPage";
            this.commandsTabPage.Padding = new System.Windows.Forms.Padding(3);
            this.commandsTabPage.Size = new System.Drawing.Size(626, 640);
            this.commandsTabPage.TabIndex = 5;
            this.commandsTabPage.Text = "Commands";
            this.commandsTabPage.UseVisualStyleBackColor = true;
            // 
            // mappedCommandsGridView
            // 
            this.mappedCommandsGridView.AllowUserToAddRows = false;
            this.mappedCommandsGridView.AllowUserToDeleteRows = false;
            this.mappedCommandsGridView.AllowUserToResizeRows = false;
            this.mappedCommandsGridView.AutoGenerateColumns = false;
            this.mappedCommandsGridView.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.mappedCommandsGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.mappedCommandsGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.cmdIdDataGridViewTextBoxColumn,
            this.descriptionDataGridViewTextBoxColumn,
            this.controlTypeDataGridViewTextBoxColumn,
            this.controllerDataGridViewTextBoxColumn,
            this.controlNameDataGridViewTextBoxColumn,
            this.removeColumn});
            this.mappedCommandsGridView.DataSource = this.mappedCommandsBindingSource;
            this.mappedCommandsGridView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mappedCommandsGridView.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
            this.mappedCommandsGridView.Location = new System.Drawing.Point(3, 3);
            this.mappedCommandsGridView.MultiSelect = false;
            this.mappedCommandsGridView.Name = "mappedCommandsGridView";
            this.mappedCommandsGridView.ReadOnly = true;
            this.mappedCommandsGridView.RowHeadersVisible = false;
            this.mappedCommandsGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.mappedCommandsGridView.Size = new System.Drawing.Size(620, 634);
            this.mappedCommandsGridView.TabIndex = 0;
            this.mappedCommandsGridView.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.mappedCommandsGridView_CellClick);
            this.mappedCommandsGridView.DataError += new System.Windows.Forms.DataGridViewDataErrorEventHandler(this.mappedCommandsGridView_DataError);
            // 
            // cmdIdDataGridViewTextBoxColumn
            // 
            this.cmdIdDataGridViewTextBoxColumn.DataPropertyName = "CmdId";
            this.cmdIdDataGridViewTextBoxColumn.HeaderText = "Id";
            this.cmdIdDataGridViewTextBoxColumn.Name = "cmdIdDataGridViewTextBoxColumn";
            this.cmdIdDataGridViewTextBoxColumn.ReadOnly = true;
            this.cmdIdDataGridViewTextBoxColumn.Width = 50;
            // 
            // descriptionDataGridViewTextBoxColumn
            // 
            this.descriptionDataGridViewTextBoxColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.descriptionDataGridViewTextBoxColumn.DataPropertyName = "Description";
            this.descriptionDataGridViewTextBoxColumn.HeaderText = "Description";
            this.descriptionDataGridViewTextBoxColumn.Name = "descriptionDataGridViewTextBoxColumn";
            this.descriptionDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // controlTypeDataGridViewTextBoxColumn
            // 
            this.controlTypeDataGridViewTextBoxColumn.DataPropertyName = "ControlType";
            this.controlTypeDataGridViewTextBoxColumn.HeaderText = "Control Type";
            this.controlTypeDataGridViewTextBoxColumn.Name = "controlTypeDataGridViewTextBoxColumn";
            this.controlTypeDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // controllerDataGridViewTextBoxColumn
            // 
            this.controllerDataGridViewTextBoxColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.controllerDataGridViewTextBoxColumn.DataPropertyName = "Controller";
            this.controllerDataGridViewTextBoxColumn.FillWeight = 90F;
            this.controllerDataGridViewTextBoxColumn.HeaderText = "Controller";
            this.controllerDataGridViewTextBoxColumn.Name = "controllerDataGridViewTextBoxColumn";
            this.controllerDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // controlNameDataGridViewTextBoxColumn
            // 
            this.controlNameDataGridViewTextBoxColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.controlNameDataGridViewTextBoxColumn.DataPropertyName = "ControlName";
            this.controlNameDataGridViewTextBoxColumn.HeaderText = "Control Name";
            this.controlNameDataGridViewTextBoxColumn.Name = "controlNameDataGridViewTextBoxColumn";
            this.controlNameDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // removeColumn
            // 
            this.removeColumn.DataPropertyName = "Remove";
            this.removeColumn.HeaderText = "Unmap";
            this.removeColumn.Name = "removeColumn";
            this.removeColumn.ReadOnly = true;
            this.removeColumn.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.removeColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.removeColumn.Width = 60;
            // 
            // mappedCommandsBindingSource
            // 
            this.mappedCommandsBindingSource.DataSource = typeof(Midi2Cat.Data.MappedCommands);
            // 
            // debugTab
            // 
            this.debugTab.Controls.Add(this.midiDiagDataGrid);
            this.debugTab.Controls.Add(this.errorListBox);
            this.debugTab.Controls.Add(this.label3);
            this.debugTab.Controls.Add(this.label4);
            this.debugTab.Controls.Add(this.midiInStatusLabel);
            this.debugTab.Controls.Add(this.midiOutStatusLabel);
            this.debugTab.Location = new System.Drawing.Point(4, 22);
            this.debugTab.Name = "debugTab";
            this.debugTab.Padding = new System.Windows.Forms.Padding(3);
            this.debugTab.Size = new System.Drawing.Size(626, 640);
            this.debugTab.TabIndex = 2;
            this.debugTab.Text = "Diagnostics";
            this.debugTab.UseVisualStyleBackColor = true;
            // 
            // midiDiagDataGrid
            // 
            this.midiDiagDataGrid.AllowUserToAddRows = false;
            this.midiDiagDataGrid.AllowUserToDeleteRows = false;
            this.midiDiagDataGrid.AllowUserToResizeColumns = false;
            this.midiDiagDataGrid.AllowUserToResizeRows = false;
            this.midiDiagDataGrid.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.midiDiagDataGrid.AutoGenerateColumns = false;
            this.midiDiagDataGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.midiDiagDataGrid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.SeqNumColumn,
            this.deviceDataGridViewTextBoxColumn,
            this.statusDataGridViewTextBoxColumn,
            this.controlIdDataGridViewTextBoxColumn,
            this.dataDataGridViewTextBoxColumn,
            this.channelDataGridViewTextBoxColumn,
            this.voiceDataGridViewTextBoxColumn});
            this.midiDiagDataGrid.DataSource = this.midiDiagListBindingSource;
            this.midiDiagDataGrid.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
            this.midiDiagDataGrid.Location = new System.Drawing.Point(6, 108);
            this.midiDiagDataGrid.MultiSelect = false;
            this.midiDiagDataGrid.Name = "midiDiagDataGrid";
            this.midiDiagDataGrid.ReadOnly = true;
            this.midiDiagDataGrid.RowHeadersVisible = false;
            this.midiDiagDataGrid.RowTemplate.ReadOnly = true;
            this.midiDiagDataGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.midiDiagDataGrid.Size = new System.Drawing.Size(614, 544);
            this.midiDiagDataGrid.TabIndex = 12;
            // 
            // SeqNumColumn
            // 
            this.SeqNumColumn.DataPropertyName = "SeqNum";
            this.SeqNumColumn.HeaderText = "#";
            this.SeqNumColumn.Name = "SeqNumColumn";
            this.SeqNumColumn.ReadOnly = true;
            this.SeqNumColumn.Width = 50;
            // 
            // deviceDataGridViewTextBoxColumn
            // 
            this.deviceDataGridViewTextBoxColumn.DataPropertyName = "Device";
            dataGridViewCellStyle1.NullValue = null;
            this.deviceDataGridViewTextBoxColumn.DefaultCellStyle = dataGridViewCellStyle1;
            this.deviceDataGridViewTextBoxColumn.HeaderText = "Controller #";
            this.deviceDataGridViewTextBoxColumn.Name = "deviceDataGridViewTextBoxColumn";
            this.deviceDataGridViewTextBoxColumn.ReadOnly = true;
            this.deviceDataGridViewTextBoxColumn.Width = 75;
            // 
            // statusDataGridViewTextBoxColumn
            // 
            this.statusDataGridViewTextBoxColumn.DataPropertyName = "Status";
            this.statusDataGridViewTextBoxColumn.HeaderText = "Status";
            this.statusDataGridViewTextBoxColumn.Name = "statusDataGridViewTextBoxColumn";
            this.statusDataGridViewTextBoxColumn.ReadOnly = true;
            this.statusDataGridViewTextBoxColumn.Width = 75;
            // 
            // controlIdDataGridViewTextBoxColumn
            // 
            this.controlIdDataGridViewTextBoxColumn.DataPropertyName = "ControlId";
            this.controlIdDataGridViewTextBoxColumn.HeaderText = "Control #";
            this.controlIdDataGridViewTextBoxColumn.Name = "controlIdDataGridViewTextBoxColumn";
            this.controlIdDataGridViewTextBoxColumn.ReadOnly = true;
            this.controlIdDataGridViewTextBoxColumn.Width = 75;
            // 
            // dataDataGridViewTextBoxColumn
            // 
            this.dataDataGridViewTextBoxColumn.DataPropertyName = "Data";
            this.dataDataGridViewTextBoxColumn.HeaderText = "Data";
            this.dataDataGridViewTextBoxColumn.Name = "dataDataGridViewTextBoxColumn";
            this.dataDataGridViewTextBoxColumn.ReadOnly = true;
            this.dataDataGridViewTextBoxColumn.Width = 75;
            // 
            // channelDataGridViewTextBoxColumn
            // 
            this.channelDataGridViewTextBoxColumn.DataPropertyName = "Channel";
            this.channelDataGridViewTextBoxColumn.HeaderText = "Channel";
            this.channelDataGridViewTextBoxColumn.Name = "channelDataGridViewTextBoxColumn";
            this.channelDataGridViewTextBoxColumn.ReadOnly = true;
            this.channelDataGridViewTextBoxColumn.Width = 75;
            // 
            // voiceDataGridViewTextBoxColumn
            // 
            this.voiceDataGridViewTextBoxColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.voiceDataGridViewTextBoxColumn.DataPropertyName = "Voice";
            this.voiceDataGridViewTextBoxColumn.HeaderText = "Event";
            this.voiceDataGridViewTextBoxColumn.Name = "voiceDataGridViewTextBoxColumn";
            this.voiceDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // midiDiagListBindingSource
            // 
            this.midiDiagListBindingSource.DataSource = typeof(Midi2Cat.Data.MidiDiagList);
            // 
            // mapInDialogTabPage
            // 
            this.mapInDialogTabPage.Controls.Add(this.mapInCtrl2CmdPanel);
            this.mapInDialogTabPage.Location = new System.Drawing.Point(4, 22);
            this.mapInDialogTabPage.Name = "mapInDialogTabPage";
            this.mapInDialogTabPage.Padding = new System.Windows.Forms.Padding(3);
            this.mapInDialogTabPage.Size = new System.Drawing.Size(626, 640);
            this.mapInDialogTabPage.TabIndex = 3;
            this.mapInDialogTabPage.Text = "Maping Dialogs";
            this.mapInDialogTabPage.UseVisualStyleBackColor = true;
            // 
            // mapInCtrl2CmdPanel
            // 
            this.mapInCtrl2CmdPanel.BackColor = System.Drawing.SystemColors.Control;
            this.mapInCtrl2CmdPanel.Controls.Add(this.advancedMappingPanel);
            this.mapInCtrl2CmdPanel.Controls.Add(this.mappingPromptPanel2);
            this.mapInCtrl2CmdPanel.Controls.Add(this.mappingControlTypeCB2);
            this.mapInCtrl2CmdPanel.Controls.Add(this.mappingAvailableCmdsLB);
            this.mapInCtrl2CmdPanel.Controls.Add(this.mappingMessageLabel2);
            this.mapInCtrl2CmdPanel.Controls.Add(this.mappingValueLabel2);
            this.mapInCtrl2CmdPanel.Controls.Add(this.label14);
            this.mapInCtrl2CmdPanel.Controls.Add(this.mappingBackButton2);
            this.mapInCtrl2CmdPanel.Controls.Add(this.mappingDoneButton2);
            this.mapInCtrl2CmdPanel.Controls.Add(this.mappingControlNameTB2);
            this.mapInCtrl2CmdPanel.Controls.Add(this.label15);
            this.mapInCtrl2CmdPanel.Controls.Add(this.label17);
            this.mapInCtrl2CmdPanel.Controls.Add(this.mappingMinValueLabel2);
            this.mapInCtrl2CmdPanel.Controls.Add(this.label19);
            this.mapInCtrl2CmdPanel.Controls.Add(this.mappingMaxValueLabel2);
            this.mapInCtrl2CmdPanel.Controls.Add(this.label21);
            this.mapInCtrl2CmdPanel.Controls.Add(this.mappingControlIdLabel2);
            this.mapInCtrl2CmdPanel.Controls.Add(this.label23);
            this.mapInCtrl2CmdPanel.Controls.Add(this.label12);
            this.mapInCtrl2CmdPanel.Controls.Add(this.advancedLinkLabel);
            this.mapInCtrl2CmdPanel.Location = new System.Drawing.Point(6, 16);
            this.mapInCtrl2CmdPanel.MinimumSize = new System.Drawing.Size(404, 306);
            this.mapInCtrl2CmdPanel.Name = "mapInCtrl2CmdPanel";
            this.mapInCtrl2CmdPanel.Size = new System.Drawing.Size(615, 565);
            this.mapInCtrl2CmdPanel.TabIndex = 1;
            // 
            // advancedMappingPanel
            // 
            this.advancedMappingPanel.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.advancedMappingPanel.BackColor = System.Drawing.Color.White;
            this.advancedMappingPanel.Controls.Add(this.newValueReceivedEventTB);
            this.advancedMappingPanel.Controls.Add(this.label10);
            this.advancedMappingPanel.Controls.Add(this.eventMappingPrompt);
            this.advancedMappingPanel.Controls.Add(this.buttonUpEventTB);
            this.advancedMappingPanel.Controls.Add(this.label9);
            this.advancedMappingPanel.Controls.Add(this.buttonDownEventTB);
            this.advancedMappingPanel.Controls.Add(this.label8);
            this.advancedMappingPanel.Controls.Add(this.label6);
            this.advancedMappingPanel.Controls.Add(this.label7);
            this.advancedMappingPanel.Location = new System.Drawing.Point(396, 7);
            this.advancedMappingPanel.Name = "advancedMappingPanel";
            this.advancedMappingPanel.Size = new System.Drawing.Size(216, 510);
            this.advancedMappingPanel.TabIndex = 24;
            // 
            // newValueReceivedEventTB
            // 
            this.newValueReceivedEventTB.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.newValueReceivedEventTB.Location = new System.Drawing.Point(2, 340);
            this.newValueReceivedEventTB.Name = "newValueReceivedEventTB";
            this.newValueReceivedEventTB.Size = new System.Drawing.Size(207, 20);
            this.newValueReceivedEventTB.TabIndex = 31;
            this.newValueReceivedEventTB.TextChanged += new System.EventHandler(this.validateDialogInput);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(3, 324);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(142, 13);
            this.label10.TabIndex = 30;
            this.label10.Text = "New Value Received Event:";
            // 
            // eventMappingPrompt
            // 
            this.eventMappingPrompt.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.eventMappingPrompt.Location = new System.Drawing.Point(0, 446);
            this.eventMappingPrompt.Name = "eventMappingPrompt";
            this.eventMappingPrompt.Size = new System.Drawing.Size(210, 64);
            this.eventMappingPrompt.TabIndex = 29;
            this.eventMappingPrompt.Text = "Your mappings are formatted correctly.";
            // 
            // buttonUpEventTB
            // 
            this.buttonUpEventTB.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonUpEventTB.Location = new System.Drawing.Point(2, 420);
            this.buttonUpEventTB.Name = "buttonUpEventTB";
            this.buttonUpEventTB.Size = new System.Drawing.Size(207, 20);
            this.buttonUpEventTB.TabIndex = 28;
            this.buttonUpEventTB.TextChanged += new System.EventHandler(this.validateDialogInput);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(3, 404);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(89, 13);
            this.label9.TabIndex = 27;
            this.label9.Text = "Button Up Event:";
            // 
            // buttonDownEventTB
            // 
            this.buttonDownEventTB.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonDownEventTB.Location = new System.Drawing.Point(2, 379);
            this.buttonDownEventTB.Name = "buttonDownEventTB";
            this.buttonDownEventTB.Size = new System.Drawing.Size(207, 20);
            this.buttonDownEventTB.TabIndex = 26;
            this.buttonDownEventTB.TextChanged += new System.EventHandler(this.validateDialogInput);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(3, 363);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(103, 13);
            this.label8.TabIndex = 25;
            this.label8.Text = "Button Down Event:";
            // 
            // label6
            // 
            this.label6.Location = new System.Drawing.Point(3, 7);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(209, 13);
            this.label6.TabIndex = 23;
            this.label6.Text = "Advanced Options";
            this.label6.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // label7
            // 
            this.label7.Location = new System.Drawing.Point(3, 34);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(209, 290);
            this.label7.TabIndex = 24;
            this.label7.Text = resources.GetString("label7.Text");
            // 
            // mappingPromptPanel2
            // 
            this.mappingPromptPanel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.mappingPromptPanel2.Controls.Add(this.label1);
            this.mappingPromptPanel2.Controls.Add(this.mappingPromptLabel2);
            this.mappingPromptPanel2.Location = new System.Drawing.Point(30, 124);
            this.mappingPromptPanel2.Name = "mappingPromptPanel2";
            this.mappingPromptPanel2.Size = new System.Drawing.Size(333, 165);
            this.mappingPromptPanel2.TabIndex = 20;
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.White;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(13, 6);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(308, 41);
            this.label1.TabIndex = 5;
            this.label1.Text = "You operated one of the controls on your controller.";
            this.label1.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // mappingPromptLabel2
            // 
            this.mappingPromptLabel2.BackColor = System.Drawing.Color.White;
            this.mappingPromptLabel2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mappingPromptLabel2.Location = new System.Drawing.Point(13, 47);
            this.mappingPromptLabel2.Name = "mappingPromptLabel2";
            this.mappingPromptLabel2.Size = new System.Drawing.Size(308, 109);
            this.mappingPromptLabel2.TabIndex = 4;
            this.mappingPromptLabel2.Text = "You operated one of the controls on your controller.";
            // 
            // mappingControlTypeCB2
            // 
            this.mappingControlTypeCB2.DataSource = this.controlTypesBindingSource;
            this.mappingControlTypeCB2.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.mappingControlTypeCB2.Location = new System.Drawing.Point(99, 66);
            this.mappingControlTypeCB2.Name = "mappingControlTypeCB2";
            this.mappingControlTypeCB2.Size = new System.Drawing.Size(110, 21);
            this.mappingControlTypeCB2.TabIndex = 2;
            this.mappingControlTypeCB2.SelectedIndexChanged += new System.EventHandler(this.mappingControlTypeCB2_SelectedIndexChanged);
            this.mappingControlTypeCB2.Leave += new System.EventHandler(this.validateDialogInput);
            this.mappingControlTypeCB2.Validating += new System.ComponentModel.CancelEventHandler(this.validateDialogInput);
            // 
            // controlTypesBindingSource
            // 
            this.controlTypesBindingSource.DataSource = typeof(Midi2Cat.Data.EnumsDB);
            // 
            // mappingAvailableCmdsLB
            // 
            this.mappingAvailableCmdsLB.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.mappingAvailableCmdsLB.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.mappingAvailableCmdsLB.DataSource = this.catCmdsFilteredBindingSource;
            this.mappingAvailableCmdsLB.DisplayMember = "ds";
            this.mappingAvailableCmdsLB.FormattingEnabled = true;
            this.mappingAvailableCmdsLB.Location = new System.Drawing.Point(21, 112);
            this.mappingAvailableCmdsLB.Name = "mappingAvailableCmdsLB";
            this.mappingAvailableCmdsLB.Size = new System.Drawing.Size(369, 405);
            this.mappingAvailableCmdsLB.TabIndex = 3;
            this.mappingAvailableCmdsLB.SelectedIndexChanged += new System.EventHandler(this.mappingAvailableCmdsLB_SelectedIndexChanged);
            this.mappingAvailableCmdsLB.Validating += new System.ComponentModel.CancelEventHandler(this.validateDialogInput);
            // 
            // catCmdsFilteredBindingSource
            // 
            this.catCmdsFilteredBindingSource.DataSource = typeof(Midi2Cat.Data.EnumsDB);
            this.catCmdsFilteredBindingSource.Filter = "";
            // 
            // mappingMessageLabel2
            // 
            this.mappingMessageLabel2.AutoSize = true;
            this.mappingMessageLabel2.Location = new System.Drawing.Point(214, 70);
            this.mappingMessageLabel2.Name = "mappingMessageLabel2";
            this.mappingMessageLabel2.Size = new System.Drawing.Size(36, 13);
            this.mappingMessageLabel2.TabIndex = 17;
            this.mappingMessageLabel2.Text = "Msg...";
            // 
            // mappingValueLabel2
            // 
            this.mappingValueLabel2.AutoSize = true;
            this.mappingValueLabel2.Location = new System.Drawing.Point(175, 14);
            this.mappingValueLabel2.Name = "mappingValueLabel2";
            this.mappingValueLabel2.Size = new System.Drawing.Size(34, 13);
            this.mappingValueLabel2.TabIndex = 16;
            this.mappingValueLabel2.Text = "Value";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(140, 14);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(37, 13);
            this.label14.TabIndex = 15;
            this.label14.Text = "Value:";
            // 
            // mappingBackButton2
            // 
            this.mappingBackButton2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.mappingBackButton2.Location = new System.Drawing.Point(519, 534);
            this.mappingBackButton2.Name = "mappingBackButton2";
            this.mappingBackButton2.Size = new System.Drawing.Size(75, 23);
            this.mappingBackButton2.TabIndex = 14;
            this.mappingBackButton2.Text = "Back";
            this.mappingBackButton2.UseVisualStyleBackColor = true;
            this.mappingBackButton2.Click += new System.EventHandler(this.mappingBackButton2_Click);
            // 
            // mappingDoneButton2
            // 
            this.mappingDoneButton2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.mappingDoneButton2.Location = new System.Drawing.Point(17, 534);
            this.mappingDoneButton2.Name = "mappingDoneButton2";
            this.mappingDoneButton2.Size = new System.Drawing.Size(75, 23);
            this.mappingDoneButton2.TabIndex = 13;
            this.mappingDoneButton2.Text = "Done";
            this.mappingDoneButton2.UseVisualStyleBackColor = true;
            this.mappingDoneButton2.Click += new System.EventHandler(this.mappingDoneButton2_Click);
            // 
            // mappingControlNameTB2
            // 
            this.mappingControlNameTB2.Location = new System.Drawing.Point(99, 38);
            this.mappingControlNameTB2.Name = "mappingControlNameTB2";
            this.mappingControlNameTB2.Size = new System.Drawing.Size(291, 20);
            this.mappingControlNameTB2.TabIndex = 1;
            this.mappingControlNameTB2.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.mappingControlNameTB2_KeyPress);
            this.mappingControlNameTB2.Leave += new System.EventHandler(this.validateDialogInput);
            this.mappingControlNameTB2.Validating += new System.ComponentModel.CancelEventHandler(this.validateDialogInput);
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(18, 42);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(74, 13);
            this.label15.TabIndex = 11;
            this.label15.Text = "Control Name:";
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Location = new System.Drawing.Point(18, 69);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(73, 13);
            this.label17.TabIndex = 9;
            this.label17.Text = "Control Type: ";
            // 
            // mappingMinValueLabel2
            // 
            this.mappingMinValueLabel2.AutoSize = true;
            this.mappingMinValueLabel2.Location = new System.Drawing.Point(360, 14);
            this.mappingMinValueLabel2.Name = "mappingMinValueLabel2";
            this.mappingMinValueLabel2.Size = new System.Drawing.Size(34, 13);
            this.mappingMinValueLabel2.TabIndex = 8;
            this.mappingMinValueLabel2.Text = "Value";
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Location = new System.Drawing.Point(306, 14);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(57, 13);
            this.label19.TabIndex = 7;
            this.label19.Text = "Min Value:";
            // 
            // mappingMaxValueLabel2
            // 
            this.mappingMaxValueLabel2.AutoSize = true;
            this.mappingMaxValueLabel2.Location = new System.Drawing.Point(271, 14);
            this.mappingMaxValueLabel2.Name = "mappingMaxValueLabel2";
            this.mappingMaxValueLabel2.Size = new System.Drawing.Size(34, 13);
            this.mappingMaxValueLabel2.TabIndex = 6;
            this.mappingMaxValueLabel2.Text = "Value";
            // 
            // label21
            // 
            this.label21.AutoSize = true;
            this.label21.Location = new System.Drawing.Point(214, 14);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(60, 13);
            this.label21.TabIndex = 5;
            this.label21.Text = "Max Value:";
            // 
            // mappingControlIdLabel2
            // 
            this.mappingControlIdLabel2.AutoSize = true;
            this.mappingControlIdLabel2.Location = new System.Drawing.Point(74, 14);
            this.mappingControlIdLabel2.Name = "mappingControlIdLabel2";
            this.mappingControlIdLabel2.Size = new System.Drawing.Size(57, 13);
            this.mappingControlIdLabel2.TabIndex = 4;
            this.mappingControlIdLabel2.Text = "Control ID:";
            // 
            // label23
            // 
            this.label23.AutoSize = true;
            this.label23.Location = new System.Drawing.Point(18, 14);
            this.label23.Name = "label23";
            this.label23.Size = new System.Drawing.Size(60, 13);
            this.label23.TabIndex = 3;
            this.label23.Text = "Control ID: ";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(20, 99);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(105, 13);
            this.label12.TabIndex = 22;
            this.label12.Text = "Available Commands";
            // 
            // advancedLinkLabel
            // 
            this.advancedLinkLabel.AutoSize = true;
            this.advancedLinkLabel.Location = new System.Drawing.Point(268, 98);
            this.advancedLinkLabel.Name = "advancedLinkLabel";
            this.advancedLinkLabel.Size = new System.Drawing.Size(120, 13);
            this.advancedLinkLabel.TabIndex = 26;
            this.advancedLinkLabel.TabStop = true;
            this.advancedLinkLabel.Text = "Hide Advanced Options";
            this.advancedLinkLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
            this.advancedLinkLabel.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.advancedLinkLabel_LinkClicked);
            // 
            // dataGridViewComboBoxColumn1
            // 
            this.dataGridViewComboBoxColumn1.DataPropertyName = "CatCmdId";
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.dataGridViewComboBoxColumn1.DefaultCellStyle = dataGridViewCellStyle2;
            this.dataGridViewComboBoxColumn1.HeaderText = "Cat Cmd";
            this.dataGridViewComboBoxColumn1.Name = "dataGridViewComboBoxColumn1";
            this.dataGridViewComboBoxColumn1.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridViewComboBoxColumn1.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // dataGridViewComboBoxColumn2
            // 
            this.dataGridViewComboBoxColumn2.DataPropertyName = "CatCmdId";
            this.dataGridViewComboBoxColumn2.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.dataGridViewComboBoxColumn2.HeaderText = "Cat Cmd";
            this.dataGridViewComboBoxColumn2.Name = "dataGridViewComboBoxColumn2";
            this.dataGridViewComboBoxColumn2.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridViewComboBoxColumn2.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // dataGridViewComboBoxColumn3
            // 
            this.dataGridViewComboBoxColumn3.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dataGridViewComboBoxColumn3.DataPropertyName = "CatCmdId";
            this.dataGridViewComboBoxColumn3.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.dataGridViewComboBoxColumn3.HeaderText = "Cat Cmd";
            this.dataGridViewComboBoxColumn3.Name = "dataGridViewComboBoxColumn3";
            this.dataGridViewComboBoxColumn3.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridViewComboBoxColumn3.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // dataGridViewComboBoxColumn4
            // 
            this.dataGridViewComboBoxColumn4.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dataGridViewComboBoxColumn4.DataPropertyName = "CatCmdId";
            this.dataGridViewComboBoxColumn4.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.dataGridViewComboBoxColumn4.HeaderText = "Cat Cmd";
            this.dataGridViewComboBoxColumn4.Name = "dataGridViewComboBoxColumn4";
            this.dataGridViewComboBoxColumn4.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridViewComboBoxColumn4.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // dataGridViewComboBoxColumn5
            // 
            this.dataGridViewComboBoxColumn5.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dataGridViewComboBoxColumn5.DataPropertyName = "CatCmdId";
            this.dataGridViewComboBoxColumn5.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox;
            this.dataGridViewComboBoxColumn5.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.dataGridViewComboBoxColumn5.HeaderText = "Cat Cmd";
            this.dataGridViewComboBoxColumn5.Name = "dataGridViewComboBoxColumn5";
            this.dataGridViewComboBoxColumn5.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridViewComboBoxColumn5.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // dataGridViewComboBoxColumn6
            // 
            this.dataGridViewComboBoxColumn6.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dataGridViewComboBoxColumn6.DataPropertyName = "CatCmdId";
            this.dataGridViewComboBoxColumn6.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox;
            this.dataGridViewComboBoxColumn6.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.dataGridViewComboBoxColumn6.HeaderText = "Cat Cmd";
            this.dataGridViewComboBoxColumn6.Name = "dataGridViewComboBoxColumn6";
            this.dataGridViewComboBoxColumn6.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridViewComboBoxColumn6.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // dataGridViewComboBoxColumn7
            // 
            this.dataGridViewComboBoxColumn7.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dataGridViewComboBoxColumn7.DataPropertyName = "CatCmdId";
            this.dataGridViewComboBoxColumn7.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox;
            this.dataGridViewComboBoxColumn7.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.dataGridViewComboBoxColumn7.HeaderText = "Cat Cmd";
            this.dataGridViewComboBoxColumn7.Name = "dataGridViewComboBoxColumn7";
            this.dataGridViewComboBoxColumn7.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridViewComboBoxColumn7.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // catCmdsBindingSource
            // 
            this.catCmdsBindingSource.DataSource = typeof(Midi2Cat.Data.EnumsDB);
            this.catCmdsBindingSource.Filter = "";
            // 
            // toolStrip
            // 
            this.toolStrip.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.toolStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fileButton,
            this.LoadedMappingLabel});
            this.toolStrip.Location = new System.Drawing.Point(0, 0);
            this.toolStrip.Name = "toolStrip";
            this.toolStrip.RenderMode = System.Windows.Forms.ToolStripRenderMode.System;
            this.toolStrip.Size = new System.Drawing.Size(634, 25);
            this.toolStrip.TabIndex = 13;
            this.toolStrip.Text = "toolStrip1";
            // 
            // fileButton
            // 
            this.fileButton.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.loadMappingToolStripMenuItem,
            this.saveMappingToolStripMenuItem,
            this.organiseMappingsToolStripMenuItem,
            this.toolStripMenuItem1,
            this.importMappingsToolStripMenuItem,
            this.exportMappingsToolStripMenuItem});
            this.fileButton.ImageTransparentColor = System.Drawing.Color.Lime;
            this.fileButton.Name = "fileButton";
            this.fileButton.Size = new System.Drawing.Size(119, 22);
            this.fileButton.Text = "Manage Mappings";
            // 
            // loadMappingToolStripMenuItem
            // 
            this.loadMappingToolStripMenuItem.Name = "loadMappingToolStripMenuItem";
            this.loadMappingToolStripMenuItem.Size = new System.Drawing.Size(177, 22);
            this.loadMappingToolStripMenuItem.Text = "Load Mapping";
            this.loadMappingToolStripMenuItem.Click += new System.EventHandler(this.loadMappingToolStripMenuItem_Click);
            // 
            // saveMappingToolStripMenuItem
            // 
            this.saveMappingToolStripMenuItem.Name = "saveMappingToolStripMenuItem";
            this.saveMappingToolStripMenuItem.Size = new System.Drawing.Size(177, 22);
            this.saveMappingToolStripMenuItem.Text = "Save Mapping As";
            this.saveMappingToolStripMenuItem.Click += new System.EventHandler(this.saveMappingToolStripMenuItem_Click);
            // 
            // organiseMappingsToolStripMenuItem
            // 
            this.organiseMappingsToolStripMenuItem.Name = "organiseMappingsToolStripMenuItem";
            this.organiseMappingsToolStripMenuItem.Size = new System.Drawing.Size(177, 22);
            this.organiseMappingsToolStripMenuItem.Text = "Organise Mappings";
            this.organiseMappingsToolStripMenuItem.Click += new System.EventHandler(this.organiseMappingsToolStripMenuItem_Click);
            // 
            // toolStripMenuItem1
            // 
            this.toolStripMenuItem1.Name = "toolStripMenuItem1";
            this.toolStripMenuItem1.Size = new System.Drawing.Size(174, 6);
            // 
            // importMappingsToolStripMenuItem
            // 
            this.importMappingsToolStripMenuItem.Name = "importMappingsToolStripMenuItem";
            this.importMappingsToolStripMenuItem.Size = new System.Drawing.Size(177, 22);
            this.importMappingsToolStripMenuItem.Text = "Import Mappings";
            this.importMappingsToolStripMenuItem.Click += new System.EventHandler(this.importMappingsToolStripMenuItem_Click);
            // 
            // exportMappingsToolStripMenuItem
            // 
            this.exportMappingsToolStripMenuItem.Name = "exportMappingsToolStripMenuItem";
            this.exportMappingsToolStripMenuItem.Size = new System.Drawing.Size(177, 22);
            this.exportMappingsToolStripMenuItem.Text = "Export Mappings";
            this.exportMappingsToolStripMenuItem.Click += new System.EventHandler(this.exportMappingsToolStripMenuItem_Click);
            // 
            // LoadedMappingLabel
            // 
            this.LoadedMappingLabel.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.LoadedMappingLabel.Name = "LoadedMappingLabel";
            this.LoadedMappingLabel.Size = new System.Drawing.Size(94, 22);
            this.LoadedMappingLabel.Text = "LoadedMapping";
            // 
            // midiControlIdDataGridViewTextBoxColumn
            // 
            this.midiControlIdDataGridViewTextBoxColumn.DataPropertyName = "MidiControlId";
            this.midiControlIdDataGridViewTextBoxColumn.HeaderText = "Id";
            this.midiControlIdDataGridViewTextBoxColumn.Name = "midiControlIdDataGridViewTextBoxColumn";
            this.midiControlIdDataGridViewTextBoxColumn.Width = 30;
            // 
            // midiControlNameDataGridViewTextBoxColumn
            // 
            this.midiControlNameDataGridViewTextBoxColumn.DataPropertyName = "MidiControlName";
            this.midiControlNameDataGridViewTextBoxColumn.HeaderText = "Control Name";
            this.midiControlNameDataGridViewTextBoxColumn.Name = "midiControlNameDataGridViewTextBoxColumn";
            // 
            // midiControlTypeColumn
            // 
            this.midiControlTypeColumn.DataPropertyName = "MidiControlType";
            this.midiControlTypeColumn.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox;
            this.midiControlTypeColumn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.midiControlTypeColumn.HeaderText = "Control Type";
            this.midiControlTypeColumn.Name = "midiControlTypeColumn";
            this.midiControlTypeColumn.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.midiControlTypeColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // minValueDataGridViewTextBoxColumn
            // 
            this.minValueDataGridViewTextBoxColumn.DataPropertyName = "MinValue";
            this.minValueDataGridViewTextBoxColumn.HeaderText = "Min";
            this.minValueDataGridViewTextBoxColumn.Name = "minValueDataGridViewTextBoxColumn";
            this.minValueDataGridViewTextBoxColumn.ReadOnly = true;
            this.minValueDataGridViewTextBoxColumn.Width = 30;
            // 
            // maxValueDataGridViewTextBoxColumn
            // 
            this.maxValueDataGridViewTextBoxColumn.DataPropertyName = "MaxValue";
            this.maxValueDataGridViewTextBoxColumn.HeaderText = "Max";
            this.maxValueDataGridViewTextBoxColumn.Name = "maxValueDataGridViewTextBoxColumn";
            this.maxValueDataGridViewTextBoxColumn.ReadOnly = true;
            this.maxValueDataGridViewTextBoxColumn.Width = 30;
            // 
            // CatCmdIdColumn
            // 
            this.CatCmdIdColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.CatCmdIdColumn.DataPropertyName = "CatCmdId";
            this.CatCmdIdColumn.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox;
            this.CatCmdIdColumn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.CatCmdIdColumn.HeaderText = "Cat Cmd";
            this.CatCmdIdColumn.Name = "CatCmdIdColumn";
            this.CatCmdIdColumn.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.CatCmdIdColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // EditColumn
            // 
            this.EditColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.EditColumn.HeaderText = "Edit";
            this.EditColumn.Name = "EditColumn";
            this.EditColumn.ReadOnly = true;
            this.EditColumn.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.EditColumn.Text = "Edit";
            this.EditColumn.TrackVisitedState = false;
            this.EditColumn.UseColumnTextForLinkValue = true;
            this.EditColumn.Width = 30;
            // 
            // deleteColumn
            // 
            this.deleteColumn.HeaderText = "Delete";
            this.deleteColumn.Name = "deleteColumn";
            this.deleteColumn.Text = "Delete";
            this.deleteColumn.UseColumnTextForLinkValue = true;
            this.deleteColumn.Width = 45;
            // 
            // MidiDeviceSetup
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.Controls.Add(this.tabControl);
            this.Controls.Add(this.toolStrip);
            this.Name = "MidiDeviceSetup";
            this.Size = new System.Drawing.Size(634, 691);
            this.Load += new System.EventHandler(this.MidiDeviceSetup_Load);
            this.Resize += new System.EventHandler(this.MidiDeviceSetup_Resize);
            this.tabControl.ResumeLayout(false);
            this.mappedControlsTab.ResumeLayout(false);
            this.promptPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.mapControlToCommandGrid)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.controllerMappingBindingSource1)).EndInit();
            this.commandsTabPage.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.mappedCommandsGridView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.mappedCommandsBindingSource)).EndInit();
            this.debugTab.ResumeLayout(false);
            this.debugTab.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.midiDiagDataGrid)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.midiDiagListBindingSource)).EndInit();
            this.mapInDialogTabPage.ResumeLayout(false);
            this.mapInCtrl2CmdPanel.ResumeLayout(false);
            this.mapInCtrl2CmdPanel.PerformLayout();
            this.advancedMappingPanel.ResumeLayout(false);
            this.advancedMappingPanel.PerformLayout();
            this.mappingPromptPanel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.controlTypesBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.catCmdsFilteredBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.catCmdsBindingSource)).EndInit();
            this.toolStrip.ResumeLayout(false);
            this.toolStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label midiOutStatusLabel;
        private System.Windows.Forms.Label midiInStatusLabel;
        private System.Windows.Forms.ListBox errorListBox;
        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.TabPage debugTab;
        private System.Windows.Forms.TabPage mapInDialogTabPage;
        private System.Windows.Forms.Panel mapInCtrl2CmdPanel;
        private System.Windows.Forms.ListBox mappingAvailableCmdsLB;
        private System.Windows.Forms.Label mappingMessageLabel2;
        private System.Windows.Forms.Label mappingValueLabel2;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Button mappingBackButton2;
        private System.Windows.Forms.Button mappingDoneButton2;
        private System.Windows.Forms.TextBox mappingControlNameTB2;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Label mappingMinValueLabel2;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.Label mappingMaxValueLabel2;
        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.Label mappingControlIdLabel2;
        private System.Windows.Forms.Label label23;
        private System.Windows.Forms.ComboBox mappingControlTypeCB2;
        private System.Windows.Forms.Panel mappingPromptPanel2;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label mappingPromptLabel2;
        private System.Windows.Forms.TabPage mappedControlsTab;
        private System.Windows.Forms.DataGridView mapControlToCommandGrid;
        private System.Windows.Forms.BindingSource controllerMappingBindingSource1;
        private System.Windows.Forms.BindingSource controlTypesBindingSource;
        private System.Windows.Forms.BindingSource catCmdsBindingSource;
        private System.Windows.Forms.DataGridViewComboBoxColumn dataGridViewComboBoxColumn1;
        private System.Windows.Forms.DataGridViewComboBoxColumn dataGridViewComboBoxColumn2;
        private System.Windows.Forms.DataGridViewComboBoxColumn dataGridViewComboBoxColumn3;
        private System.Windows.Forms.DataGridViewComboBoxColumn dataGridViewComboBoxColumn4;
        private System.Windows.Forms.BindingSource catCmdsFilteredBindingSource;
        private System.Windows.Forms.DataGridViewComboBoxColumn dataGridViewComboBoxColumn5;
        private System.Windows.Forms.DataGridViewComboBoxColumn dataGridViewComboBoxColumn6;
        private System.Windows.Forms.DataGridViewComboBoxColumn dataGridViewComboBoxColumn7;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel promptPanel;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TabPage commandsTabPage;
        private System.Windows.Forms.DataGridView mappedCommandsGridView;
        private System.Windows.Forms.BindingSource mappedCommandsBindingSource;
        private System.Windows.Forms.DataGridViewTextBoxColumn cmdIdDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn descriptionDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn controlTypeDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn controllerDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn controlNameDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewLinkColumn removeColumn;
        private System.Windows.Forms.DataGridView midiDiagDataGrid;
        private System.Windows.Forms.BindingSource midiDiagListBindingSource;
        private System.Windows.Forms.DataGridViewTextBoxColumn SeqNumColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn deviceDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn statusDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn controlIdDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn channelDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn voiceDataGridViewTextBoxColumn;
        private System.Windows.Forms.LinkLabel advancedLinkLabel;
        private System.Windows.Forms.Panel advancedMappingPanel;
        private System.Windows.Forms.TextBox buttonUpEventTB;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox buttonDownEventTB;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label eventMappingPrompt;
        private System.Windows.Forms.TextBox newValueReceivedEventTB;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.ToolStrip toolStrip;
        private System.Windows.Forms.ToolStripDropDownButton fileButton;
        private System.Windows.Forms.ToolStripMenuItem loadMappingToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem saveMappingToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem importMappingsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem exportMappingsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem organiseMappingsToolStripMenuItem;
        private System.Windows.Forms.ToolStripLabel LoadedMappingLabel;
        private System.Windows.Forms.DataGridViewTextBoxColumn midiControlIdDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn midiControlNameDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewComboBoxColumn midiControlTypeColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn minValueDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn maxValueDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewComboBoxColumn CatCmdIdColumn;
        private System.Windows.Forms.DataGridViewLinkColumn EditColumn;
        private System.Windows.Forms.DataGridViewLinkColumn deleteColumn;
    }
}

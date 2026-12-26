/*  frmTCIAuthPerms.Designer.cs

This file is part of a program that implements a Software-Defined Radio.

This code/file can be found on GitHub : https://github.com/ramdor/Thetis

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
// MW0LGE(ai) Licence header

namespace Thetis
{
    partial class frmTCIAuthPerms
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.tabAuth = new System.Windows.Forms.TabControl();
            this.tpPins = new System.Windows.Forms.TabPage();
            this.pnlUserDetails = new System.Windows.Forms.PanelTS();
            this.clbUserPermissions = new System.Windows.Forms.CheckedListBox();
            this.lblUserPermissions = new System.Windows.Forms.LabelTS();
            this.txtUserNotes = new System.Windows.Forms.TextBoxTS();
            this.lblUserNotes = new System.Windows.Forms.LabelTS();
            this.txtUserPinConfirm = new System.Windows.Forms.TextBoxTS();
            this.lblUserPinConfirm = new System.Windows.Forms.LabelTS();
            this.txtUserPin = new System.Windows.Forms.TextBoxTS();
            this.lblUserPin = new System.Windows.Forms.LabelTS();
            this.cmbUserRole = new System.Windows.Forms.ComboBoxTS();
            this.lblUserRole = new System.Windows.Forms.LabelTS();
            this.chkUserEnabled = new System.Windows.Forms.CheckBoxTS();
            this.txtUserDisplayName = new System.Windows.Forms.TextBoxTS();
            this.lblUserDisplayName = new System.Windows.Forms.LabelTS();
            this.txtUserId = new System.Windows.Forms.TextBoxTS();
            this.lblUserId = new System.Windows.Forms.LabelTS();
            this.btnRemoveUser = new System.Windows.Forms.ButtonTS();
            this.btnAddUser = new System.Windows.Forms.ButtonTS();
            this.lstUsers = new System.Windows.Forms.ListBox();
            this.tpRoles = new System.Windows.Forms.TabPage();
            this.pnlRoleDetails = new System.Windows.Forms.PanelTS();
            this.clbRolePermissions = new System.Windows.Forms.CheckedListBox();
            this.lblRolePermissions = new System.Windows.Forms.LabelTS();
            this.txtRoleDisplayName = new System.Windows.Forms.TextBoxTS();
            this.lblRoleDisplayName = new System.Windows.Forms.LabelTS();
            this.txtRoleId = new System.Windows.Forms.TextBoxTS();
            this.lblRoleId = new System.Windows.Forms.LabelTS();
            this.btnRemoveRole = new System.Windows.Forms.ButtonTS();
            this.btnAddRole = new System.Windows.Forms.ButtonTS();
            this.lstRoles = new System.Windows.Forms.ListBox();
            this.tpPermissions = new System.Windows.Forms.TabPage();
            this.pnlPermissionDetails = new System.Windows.Forms.PanelTS();
            this.txtPermissionDescription = new System.Windows.Forms.TextBoxTS();
            this.lblPermissionDescription = new System.Windows.Forms.LabelTS();
            this.txtPermissionDisplayName = new System.Windows.Forms.TextBoxTS();
            this.lblPermissionDisplayName = new System.Windows.Forms.LabelTS();
            this.txtPermissionId = new System.Windows.Forms.TextBoxTS();
            this.lblPermissionId = new System.Windows.Forms.LabelTS();
            this.btnRemovePermission = new System.Windows.Forms.ButtonTS();
            this.btnAddPermission = new System.Windows.Forms.ButtonTS();
            this.lstPermissions = new System.Windows.Forms.ListBox();
            this.btnOK = new System.Windows.Forms.ButtonTS();
            this.btnCancel = new System.Windows.Forms.ButtonTS();
            this.tabAuth.SuspendLayout();
            this.tpPins.SuspendLayout();
            this.pnlUserDetails.SuspendLayout();
            this.tpRoles.SuspendLayout();
            this.pnlRoleDetails.SuspendLayout();
            this.tpPermissions.SuspendLayout();
            this.pnlPermissionDetails.SuspendLayout();
            this.SuspendLayout();
            this.tabAuth.Controls.Add(this.tpPins);
            this.tabAuth.Controls.Add(this.tpRoles);
            this.tabAuth.Controls.Add(this.tpPermissions);
            this.tabAuth.Location = new System.Drawing.Point(12, 12);
            this.tabAuth.Name = "tabAuth";
            this.tabAuth.SelectedIndex = 0;
            this.tabAuth.Size = new System.Drawing.Size(760, 481);
            this.tabAuth.TabIndex = 0;
            this.tpPins.Controls.Add(this.pnlUserDetails);
            this.tpPins.Controls.Add(this.btnRemoveUser);
            this.tpPins.Controls.Add(this.btnAddUser);
            this.tpPins.Controls.Add(this.lstUsers);
            this.tpPins.Location = new System.Drawing.Point(4, 22);
            this.tpPins.Name = "tpPins";
            this.tpPins.Padding = new System.Windows.Forms.Padding(3);
            this.tpPins.Size = new System.Drawing.Size(752, 455);
            this.tpPins.TabIndex = 0;
            this.tpPins.Text = "PINs";
            this.tpPins.UseVisualStyleBackColor = true;
            this.pnlUserDetails.Controls.Add(this.clbUserPermissions);
            this.pnlUserDetails.Controls.Add(this.lblUserPermissions);
            this.pnlUserDetails.Controls.Add(this.txtUserNotes);
            this.pnlUserDetails.Controls.Add(this.lblUserNotes);
            this.pnlUserDetails.Controls.Add(this.txtUserPinConfirm);
            this.pnlUserDetails.Controls.Add(this.lblUserPinConfirm);
            this.pnlUserDetails.Controls.Add(this.txtUserPin);
            this.pnlUserDetails.Controls.Add(this.lblUserPin);
            this.pnlUserDetails.Controls.Add(this.cmbUserRole);
            this.pnlUserDetails.Controls.Add(this.lblUserRole);
            this.pnlUserDetails.Controls.Add(this.chkUserEnabled);
            this.pnlUserDetails.Controls.Add(this.txtUserDisplayName);
            this.pnlUserDetails.Controls.Add(this.lblUserDisplayName);
            this.pnlUserDetails.Controls.Add(this.txtUserId);
            this.pnlUserDetails.Controls.Add(this.lblUserId);
            this.pnlUserDetails.Location = new System.Drawing.Point(220, 6);
            this.pnlUserDetails.Name = "pnlUserDetails";
            this.pnlUserDetails.Size = new System.Drawing.Size(526, 443);
            this.pnlUserDetails.TabIndex = 3;
            this.clbUserPermissions.CheckOnClick = true;
            this.clbUserPermissions.FormattingEnabled = true;
            this.clbUserPermissions.Location = new System.Drawing.Point(9, 200);
            this.clbUserPermissions.Name = "clbUserPermissions";
            this.clbUserPermissions.Size = new System.Drawing.Size(508, 229);
            this.clbUserPermissions.TabIndex = 14;
            this.clbUserPermissions.ItemCheck += new System.Windows.Forms.ItemCheckEventHandler(this.clbUserPermissions_ItemCheck);
            this.lblUserPermissions.AutoSize = true;
            this.lblUserPermissions.Image = null;
            this.lblUserPermissions.Location = new System.Drawing.Point(6, 184);
            this.lblUserPermissions.Name = "lblUserPermissions";
            this.lblUserPermissions.Size = new System.Drawing.Size(86, 13);
            this.lblUserPermissions.TabIndex = 13;
            this.lblUserPermissions.Text = "Extra permissions";
            this.txtUserNotes.Location = new System.Drawing.Point(297, 68);
            this.txtUserNotes.Multiline = true;
            this.txtUserNotes.Name = "txtUserNotes";
            this.txtUserNotes.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtUserNotes.Size = new System.Drawing.Size(220, 102);
            this.txtUserNotes.TabIndex = 12;
            this.txtUserNotes.TextChanged += new System.EventHandler(this.txtUserNotes_TextChanged);
            this.lblUserNotes.AutoSize = true;
            this.lblUserNotes.Image = null;
            this.lblUserNotes.Location = new System.Drawing.Point(294, 52);
            this.lblUserNotes.Name = "lblUserNotes";
            this.lblUserNotes.Size = new System.Drawing.Size(35, 13);
            this.lblUserNotes.TabIndex = 11;
            this.lblUserNotes.Text = "Notes";
            this.txtUserPinConfirm.Location = new System.Drawing.Point(91, 148);
            this.txtUserPinConfirm.Name = "txtUserPinConfirm";
            this.txtUserPinConfirm.Size = new System.Drawing.Size(180, 20);
            this.txtUserPinConfirm.TabIndex = 10;
            this.txtUserPinConfirm.TextChanged += new System.EventHandler(this.txtUserPinConfirm_TextChanged);
            this.txtUserPinConfirm.Enter += new System.EventHandler(this.txtUserPin_Enter);
            this.txtUserPinConfirm.Leave += new System.EventHandler(this.txtUserPin_Leave);
            this.lblUserPinConfirm.AutoSize = true;
            this.lblUserPinConfirm.Image = null;
            this.lblUserPinConfirm.Location = new System.Drawing.Point(6, 151);
            this.lblUserPinConfirm.Name = "lblUserPinConfirm";
            this.lblUserPinConfirm.Size = new System.Drawing.Size(62, 13);
            this.lblUserPinConfirm.TabIndex = 9;
            this.lblUserPinConfirm.Text = "Confirm PIN";
            this.txtUserPin.Location = new System.Drawing.Point(91, 122);
            this.txtUserPin.Name = "txtUserPin";
            this.txtUserPin.Size = new System.Drawing.Size(180, 20);
            this.txtUserPin.TabIndex = 8;
            this.txtUserPin.TextChanged += new System.EventHandler(this.txtUserPin_TextChanged);
            this.txtUserPin.Enter += new System.EventHandler(this.txtUserPin_Enter);
            this.txtUserPin.Leave += new System.EventHandler(this.txtUserPin_Leave);
            this.lblUserPin.AutoSize = true;
            this.lblUserPin.Image = null;
            this.lblUserPin.Location = new System.Drawing.Point(6, 125);
            this.lblUserPin.Name = "lblUserPin";
            this.lblUserPin.Size = new System.Drawing.Size(76, 13);
            this.lblUserPin.TabIndex = 7;
            this.lblUserPin.Text = "PIN number";
            this.cmbUserRole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbUserRole.FormattingEnabled = true;
            this.cmbUserRole.Location = new System.Drawing.Point(91, 95);
            this.cmbUserRole.Name = "cmbUserRole";
            this.cmbUserRole.Size = new System.Drawing.Size(180, 21);
            this.cmbUserRole.TabIndex = 6;
            this.cmbUserRole.SelectedIndexChanged += new System.EventHandler(this.cmbUserRole_SelectedIndexChanged);
            this.cmbUserRole.TextChanged += new System.EventHandler(this.cmbUserRole_TextChanged);
            this.lblUserRole.AutoSize = true;
            this.lblUserRole.Image = null;
            this.lblUserRole.Location = new System.Drawing.Point(6, 98);
            this.lblUserRole.Name = "lblUserRole";
            this.lblUserRole.Size = new System.Drawing.Size(29, 13);
            this.lblUserRole.TabIndex = 5;
            this.lblUserRole.Text = "Role";
            this.chkUserEnabled.AutoSize = true;
            this.chkUserEnabled.Image = null;
            this.chkUserEnabled.Location = new System.Drawing.Point(91, 72);
            this.chkUserEnabled.Name = "chkUserEnabled";
            this.chkUserEnabled.Size = new System.Drawing.Size(65, 17);
            this.chkUserEnabled.TabIndex = 4;
            this.chkUserEnabled.Text = "Enabled";
            this.chkUserEnabled.UseVisualStyleBackColor = true;
            this.chkUserEnabled.CheckedChanged += new System.EventHandler(this.chkUserEnabled_CheckedChanged);
            this.txtUserDisplayName.Location = new System.Drawing.Point(91, 16);
            this.txtUserDisplayName.Name = "txtUserDisplayName";
            this.txtUserDisplayName.Size = new System.Drawing.Size(426, 20);
            this.txtUserDisplayName.TabIndex = 3;
            this.txtUserDisplayName.TextChanged += new System.EventHandler(this.txtUserDisplayName_TextChanged);
            this.lblUserDisplayName.AutoSize = true;
            this.lblUserDisplayName.Image = null;
            this.lblUserDisplayName.Location = new System.Drawing.Point(6, 19);
            this.lblUserDisplayName.Name = "lblUserDisplayName";
            this.lblUserDisplayName.Size = new System.Drawing.Size(72, 13);
            this.lblUserDisplayName.TabIndex = 2;
            this.lblUserDisplayName.Text = "Display name";
            this.txtUserId.Location = new System.Drawing.Point(91, 16);
            this.txtUserId.Name = "txtUserId";
            this.txtUserId.Visible = false;
            this.txtUserId.Size = new System.Drawing.Size(180, 20);
            this.txtUserId.TabIndex = 1;
            this.lblUserId.AutoSize = true;
            this.lblUserId.Image = null;
            this.lblUserId.Location = new System.Drawing.Point(6, 19);
            this.lblUserId.Name = "lblUserId";
            this.lblUserId.Visible = false;
            this.lblUserId.Size = new System.Drawing.Size(18, 13);
            this.lblUserId.TabIndex = 0;
            this.lblUserId.Text = "ID";
            this.btnRemoveUser.Image = null;
            this.btnRemoveUser.Location = new System.Drawing.Point(113, 419);
            this.btnRemoveUser.Name = "btnRemoveUser";
            this.btnRemoveUser.Selectable = true;
            this.btnRemoveUser.Size = new System.Drawing.Size(101, 30);
            this.btnRemoveUser.TabIndex = 2;
            this.btnRemoveUser.Text = "Remove";
            this.btnRemoveUser.UseVisualStyleBackColor = true;
            this.btnRemoveUser.Click += new System.EventHandler(this.btnRemoveUser_Click);
            this.btnAddUser.Image = null;
            this.btnAddUser.Location = new System.Drawing.Point(6, 419);
            this.btnAddUser.Name = "btnAddUser";
            this.btnAddUser.Selectable = true;
            this.btnAddUser.Size = new System.Drawing.Size(101, 30);
            this.btnAddUser.TabIndex = 1;
            this.btnAddUser.Text = "Add";
            this.btnAddUser.UseVisualStyleBackColor = true;
            this.btnAddUser.Click += new System.EventHandler(this.btnAddUser_Click);
            this.lstUsers.FormattingEnabled = true;
            this.lstUsers.Location = new System.Drawing.Point(6, 6);
            this.lstUsers.Name = "lstUsers";
            this.lstUsers.Size = new System.Drawing.Size(208, 407);
            this.lstUsers.TabIndex = 0;
            this.lstUsers.SelectedIndexChanged += new System.EventHandler(this.lstUsers_SelectedIndexChanged);
            this.tpRoles.Controls.Add(this.pnlRoleDetails);
            this.tpRoles.Controls.Add(this.btnRemoveRole);
            this.tpRoles.Controls.Add(this.btnAddRole);
            this.tpRoles.Controls.Add(this.lstRoles);
            this.tpRoles.Location = new System.Drawing.Point(4, 22);
            this.tpRoles.Name = "tpRoles";
            this.tpRoles.Padding = new System.Windows.Forms.Padding(3);
            this.tpRoles.Size = new System.Drawing.Size(752, 455);
            this.tpRoles.TabIndex = 1;
            this.tpRoles.Text = "Roles";
            this.tpRoles.UseVisualStyleBackColor = true;
            this.pnlRoleDetails.Controls.Add(this.clbRolePermissions);
            this.pnlRoleDetails.Controls.Add(this.lblRolePermissions);
            this.pnlRoleDetails.Controls.Add(this.txtRoleDisplayName);
            this.pnlRoleDetails.Controls.Add(this.lblRoleDisplayName);
            this.pnlRoleDetails.Controls.Add(this.txtRoleId);
            this.pnlRoleDetails.Controls.Add(this.lblRoleId);
            this.pnlRoleDetails.Location = new System.Drawing.Point(220, 6);
            this.pnlRoleDetails.Name = "pnlRoleDetails";
            this.pnlRoleDetails.Size = new System.Drawing.Size(526, 443);
            this.pnlRoleDetails.TabIndex = 7;
            this.clbRolePermissions.CheckOnClick = true;
            this.clbRolePermissions.Enabled = false;
            this.clbRolePermissions.FormattingEnabled = true;
            this.clbRolePermissions.Location = new System.Drawing.Point(9, 95);
            this.clbRolePermissions.Name = "clbRolePermissions";
            this.clbRolePermissions.Size = new System.Drawing.Size(508, 334);
            this.clbRolePermissions.TabIndex = 6;
            this.lblRolePermissions.AutoSize = true;
            this.lblRolePermissions.Image = null;
            this.lblRolePermissions.Location = new System.Drawing.Point(6, 79);
            this.lblRolePermissions.Name = "lblRolePermissions";
            this.lblRolePermissions.Size = new System.Drawing.Size(62, 13);
            this.lblRolePermissions.TabIndex = 5;
            this.lblRolePermissions.Text = "Permissions";
            this.txtRoleDisplayName.Location = new System.Drawing.Point(91, 16);
            this.txtRoleDisplayName.Name = "txtRoleDisplayName";
            this.txtRoleDisplayName.ReadOnly = true;
            this.txtRoleDisplayName.Size = new System.Drawing.Size(426, 20);
            this.txtRoleDisplayName.TabIndex = 4;
            this.lblRoleDisplayName.AutoSize = true;
            this.lblRoleDisplayName.Image = null;
            this.lblRoleDisplayName.Location = new System.Drawing.Point(6, 19);
            this.lblRoleDisplayName.Name = "lblRoleDisplayName";
            this.lblRoleDisplayName.Size = new System.Drawing.Size(72, 13);
            this.lblRoleDisplayName.TabIndex = 3;
            this.lblRoleDisplayName.Text = "Display name";
            this.txtRoleId.Location = new System.Drawing.Point(91, 16);
            this.txtRoleId.Name = "txtRoleId";
            this.txtRoleId.Visible = false;
            this.txtRoleId.Size = new System.Drawing.Size(180, 20);
            this.txtRoleId.TabIndex = 2;
            this.lblRoleId.AutoSize = true;
            this.lblRoleId.Image = null;
            this.lblRoleId.Location = new System.Drawing.Point(6, 19);
            this.lblRoleId.Name = "lblRoleId";
            this.lblRoleId.Visible = false;
            this.lblRoleId.Size = new System.Drawing.Size(18, 13);
            this.lblRoleId.TabIndex = 1;
            this.lblRoleId.Text = "ID";
            this.btnRemoveRole.Image = null;
            this.btnRemoveRole.Location = new System.Drawing.Point(113, 419);
            this.btnRemoveRole.Name = "btnRemoveRole";
            this.btnRemoveRole.Visible = false;
            this.btnRemoveRole.Selectable = true;
            this.btnRemoveRole.Size = new System.Drawing.Size(101, 30);
            this.btnRemoveRole.TabIndex = 6;
            this.btnRemoveRole.Text = "Remove";
            this.btnRemoveRole.UseVisualStyleBackColor = true;
            this.btnAddRole.Image = null;
            this.btnAddRole.Location = new System.Drawing.Point(6, 419);
            this.btnAddRole.Name = "btnAddRole";
            this.btnAddRole.Visible = false;
            this.btnAddRole.Selectable = true;
            this.btnAddRole.Size = new System.Drawing.Size(101, 30);
            this.btnAddRole.TabIndex = 5;
            this.btnAddRole.Text = "Add";
            this.btnAddRole.UseVisualStyleBackColor = true;
            this.lstRoles.FormattingEnabled = true;
            this.lstRoles.Location = new System.Drawing.Point(6, 6);
            this.lstRoles.Name = "lstRoles";
            this.lstRoles.Size = new System.Drawing.Size(208, 407);
            this.lstRoles.TabIndex = 4;
            this.lstRoles.SelectedIndexChanged += new System.EventHandler(this.lstRoles_SelectedIndexChanged);
            this.tpPermissions.Controls.Add(this.pnlPermissionDetails);
            this.tpPermissions.Controls.Add(this.btnRemovePermission);
            this.tpPermissions.Controls.Add(this.btnAddPermission);
            this.tpPermissions.Controls.Add(this.lstPermissions);
            this.tpPermissions.Location = new System.Drawing.Point(4, 22);
            this.tpPermissions.Name = "tpPermissions";
            this.tpPermissions.Padding = new System.Windows.Forms.Padding(3);
            this.tpPermissions.Size = new System.Drawing.Size(752, 455);
            this.tpPermissions.TabIndex = 2;
            this.tpPermissions.Text = "Permissions";
            this.tpPermissions.UseVisualStyleBackColor = true;
            this.pnlPermissionDetails.Controls.Add(this.txtPermissionDescription);
            this.pnlPermissionDetails.Controls.Add(this.lblPermissionDescription);
            this.pnlPermissionDetails.Controls.Add(this.txtPermissionDisplayName);
            this.pnlPermissionDetails.Controls.Add(this.lblPermissionDisplayName);
            this.pnlPermissionDetails.Controls.Add(this.txtPermissionId);
            this.pnlPermissionDetails.Controls.Add(this.lblPermissionId);
            this.pnlPermissionDetails.Location = new System.Drawing.Point(220, 6);
            this.pnlPermissionDetails.Name = "pnlPermissionDetails";
            this.pnlPermissionDetails.Size = new System.Drawing.Size(526, 443);
            this.pnlPermissionDetails.TabIndex = 11;
            this.txtPermissionDescription.Location = new System.Drawing.Point(91, 68);
            this.txtPermissionDescription.Multiline = true;
            this.txtPermissionDescription.Name = "txtPermissionDescription";
            this.txtPermissionDescription.ReadOnly = true;
            this.txtPermissionDescription.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtPermissionDescription.Size = new System.Drawing.Size(426, 361);
            this.txtPermissionDescription.TabIndex = 6;
            this.lblPermissionDescription.AutoSize = true;
            this.lblPermissionDescription.Image = null;
            this.lblPermissionDescription.Location = new System.Drawing.Point(6, 71);
            this.lblPermissionDescription.Name = "lblPermissionDescription";
            this.lblPermissionDescription.Size = new System.Drawing.Size(60, 13);
            this.lblPermissionDescription.TabIndex = 5;
            this.lblPermissionDescription.Text = "Description";
            this.txtPermissionDisplayName.Location = new System.Drawing.Point(91, 16);
            this.txtPermissionDisplayName.Name = "txtPermissionDisplayName";
            this.txtPermissionDisplayName.ReadOnly = true;
            this.txtPermissionDisplayName.Size = new System.Drawing.Size(426, 20);
            this.txtPermissionDisplayName.TabIndex = 4;
            this.lblPermissionDisplayName.AutoSize = true;
            this.lblPermissionDisplayName.Image = null;
            this.lblPermissionDisplayName.Location = new System.Drawing.Point(6, 19);
            this.lblPermissionDisplayName.Name = "lblPermissionDisplayName";
            this.lblPermissionDisplayName.Size = new System.Drawing.Size(72, 13);
            this.lblPermissionDisplayName.TabIndex = 3;
            this.lblPermissionDisplayName.Text = "Display name";
            this.txtPermissionId.Location = new System.Drawing.Point(91, 16);
            this.txtPermissionId.Name = "txtPermissionId";
            this.txtPermissionId.Visible = false;
            this.txtPermissionId.Size = new System.Drawing.Size(180, 20);
            this.txtPermissionId.TabIndex = 2;
            this.lblPermissionId.AutoSize = true;
            this.lblPermissionId.Image = null;
            this.lblPermissionId.Location = new System.Drawing.Point(6, 19);
            this.lblPermissionId.Name = "lblPermissionId";
            this.lblPermissionId.Visible = false;
            this.lblPermissionId.Size = new System.Drawing.Size(18, 13);
            this.lblPermissionId.TabIndex = 1;
            this.lblPermissionId.Text = "ID";
            this.btnRemovePermission.Image = null;
            this.btnRemovePermission.Location = new System.Drawing.Point(113, 419);
            this.btnRemovePermission.Name = "btnRemovePermission";
            this.btnRemovePermission.Visible = false;
            this.btnRemovePermission.Selectable = true;
            this.btnRemovePermission.Size = new System.Drawing.Size(101, 30);
            this.btnRemovePermission.TabIndex = 10;
            this.btnRemovePermission.Text = "Remove";
            this.btnRemovePermission.UseVisualStyleBackColor = true;
            this.btnAddPermission.Image = null;
            this.btnAddPermission.Location = new System.Drawing.Point(6, 419);
            this.btnAddPermission.Name = "btnAddPermission";
            this.btnAddPermission.Visible = false;
            this.btnAddPermission.Selectable = true;
            this.btnAddPermission.Size = new System.Drawing.Size(101, 30);
            this.btnAddPermission.TabIndex = 9;
            this.btnAddPermission.Text = "Add";
            this.btnAddPermission.UseVisualStyleBackColor = true;
            this.lstPermissions.FormattingEnabled = true;
            this.lstPermissions.Location = new System.Drawing.Point(6, 6);
            this.lstPermissions.Name = "lstPermissions";
            this.lstPermissions.Size = new System.Drawing.Size(208, 407);
            this.lstPermissions.TabIndex = 8;
            this.lstPermissions.SelectedIndexChanged += new System.EventHandler(this.lstPermissions_SelectedIndexChanged);
            this.btnOK.Image = null;
            this.btnOK.Location = new System.Drawing.Point(616, 499);
            this.btnOK.Name = "btnOK";
            this.btnOK.Selectable = true;
            this.btnOK.Size = new System.Drawing.Size(75, 30);
            this.btnOK.TabIndex = 1;
            this.btnOK.Text = "OK";
            this.btnOK.UseVisualStyleBackColor = true;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Image = null;
            this.btnCancel.Location = new System.Drawing.Point(697, 499);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Selectable = true;
            this.btnCancel.Size = new System.Drawing.Size(75, 30);
            this.btnCancel.TabIndex = 2;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            this.AcceptButton = this.btnOK;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(784, 541);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnOK);
            this.Controls.Add(this.tabAuth);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmTCIAuthPerms";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "TCI Authentication Permissions";
            this.tabAuth.ResumeLayout(false);
            this.tpPins.ResumeLayout(false);
            this.pnlUserDetails.ResumeLayout(false);
            this.pnlUserDetails.PerformLayout();
            this.tpRoles.ResumeLayout(false);
            this.pnlRoleDetails.ResumeLayout(false);
            this.pnlRoleDetails.PerformLayout();
            this.tpPermissions.ResumeLayout(false);
            this.pnlPermissionDetails.ResumeLayout(false);
            this.pnlPermissionDetails.PerformLayout();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.TabControl tabAuth;
        private System.Windows.Forms.TabPage tpPins;
        private System.Windows.Forms.TabPage tpRoles;
        private System.Windows.Forms.TabPage tpPermissions;
        private System.Windows.Forms.ListBox lstUsers;
        private System.Windows.Forms.ButtonTS btnRemoveUser;
        private System.Windows.Forms.ButtonTS btnAddUser;
        private System.Windows.Forms.PanelTS pnlUserDetails;
        private System.Windows.Forms.CheckedListBox clbUserPermissions;
        private System.Windows.Forms.LabelTS lblUserPermissions;
        private System.Windows.Forms.TextBoxTS txtUserNotes;
        private System.Windows.Forms.LabelTS lblUserNotes;
        private System.Windows.Forms.TextBoxTS txtUserPinConfirm;
        private System.Windows.Forms.LabelTS lblUserPinConfirm;
        private System.Windows.Forms.TextBoxTS txtUserPin;
        private System.Windows.Forms.LabelTS lblUserPin;
        private System.Windows.Forms.ComboBoxTS cmbUserRole;
        private System.Windows.Forms.LabelTS lblUserRole;
        private System.Windows.Forms.CheckBoxTS chkUserEnabled;
        private System.Windows.Forms.TextBoxTS txtUserDisplayName;
        private System.Windows.Forms.LabelTS lblUserDisplayName;
        private System.Windows.Forms.TextBoxTS txtUserId;
        private System.Windows.Forms.LabelTS lblUserId;
        private System.Windows.Forms.PanelTS pnlRoleDetails;
        private System.Windows.Forms.CheckedListBox clbRolePermissions;
        private System.Windows.Forms.LabelTS lblRolePermissions;
        private System.Windows.Forms.TextBoxTS txtRoleDisplayName;
        private System.Windows.Forms.LabelTS lblRoleDisplayName;
        private System.Windows.Forms.TextBoxTS txtRoleId;
        private System.Windows.Forms.LabelTS lblRoleId;
        private System.Windows.Forms.ButtonTS btnRemoveRole;
        private System.Windows.Forms.ButtonTS btnAddRole;
        private System.Windows.Forms.ListBox lstRoles;
        private System.Windows.Forms.PanelTS pnlPermissionDetails;
        private System.Windows.Forms.TextBoxTS txtPermissionDescription;
        private System.Windows.Forms.LabelTS lblPermissionDescription;
        private System.Windows.Forms.TextBoxTS txtPermissionDisplayName;
        private System.Windows.Forms.LabelTS lblPermissionDisplayName;
        private System.Windows.Forms.TextBoxTS txtPermissionId;
        private System.Windows.Forms.LabelTS lblPermissionId;
        private System.Windows.Forms.ButtonTS btnRemovePermission;
        private System.Windows.Forms.ButtonTS btnAddPermission;
        private System.Windows.Forms.ListBox lstPermissions;
        private System.Windows.Forms.ButtonTS btnOK;
        private System.Windows.Forms.ButtonTS btnCancel;
    }
}

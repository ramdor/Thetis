// MW0LGE(ai) WinForms layout.
namespace Thetis
{
    partial class DiversityDetails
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
            this.detailState = new System.Windows.Forms.Label();
            this.detailNames = new System.Windows.Forms.Label();
            this.detailValues = new System.Windows.Forms.Label();
            this.detailHint = new System.Windows.Forms.Label();
            this.SuspendLayout();
            //
            // detailState
            //
            this.detailState.Name = "detailState";
            this.detailState.Location = new System.Drawing.Point(0, 0);
            this.detailState.Size = new System.Drawing.Size(278, 26);
            this.detailState.Text = "Status";
            this.detailState.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.detailState.UseMnemonic = false;
            //
            // detailNames
            //
            this.detailNames.Name = "detailNames";
            this.detailNames.Location = new System.Drawing.Point(10, 34);
            this.detailNames.Size = new System.Drawing.Size(160, 96);
            this.detailNames.Text = "Measurements";
            this.detailNames.TextAlign = System.Drawing.ContentAlignment.TopLeft;
            this.detailNames.UseMnemonic = false;
            //
            // detailValues
            //
            this.detailValues.Name = "detailValues";
            this.detailValues.Location = new System.Drawing.Point(170, 34);
            this.detailValues.Size = new System.Drawing.Size(98, 96);
            this.detailValues.Text = "Values";
            this.detailValues.TextAlign = System.Drawing.ContentAlignment.TopRight;
            this.detailValues.UseMnemonic = false;
            //
            // detailHint
            //
            this.detailHint.Name = "detailHint";
            this.detailHint.Location = new System.Drawing.Point(10, 130);
            this.detailHint.Size = new System.Drawing.Size(258, 44);
            this.detailHint.Text = "Guidance";
            this.detailHint.TextAlign = System.Drawing.ContentAlignment.TopLeft;
            this.detailHint.UseMnemonic = false;
            //
            // DiversityDetails
            //
            this.Name = "DiversityDetails";
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(278, 176);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "Diversity details";
            this.Controls.Add(this.detailState);
            this.Controls.Add(this.detailNames);
            this.Controls.Add(this.detailValues);
            this.Controls.Add(this.detailHint);
            this.ResumeLayout(false);
        }

        #endregion

        internal System.Windows.Forms.Label detailState;
        internal System.Windows.Forms.Label detailNames;
        internal System.Windows.Forms.Label detailValues;
        internal System.Windows.Forms.Label detailHint;
    }
}

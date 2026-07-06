
namespace Missile.Forms
{
    partial class Formlogin
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.hslMoveText1 = new HslControls.HslMoveText();
            this.hslPanel1 = new HslControls.HslPanel();
            this.hslPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // hslMoveText1
            // 
            this.hslMoveText1.Cursor = System.Windows.Forms.Cursors.AppStarting;
            this.hslMoveText1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.hslMoveText1.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.hslMoveText1.Location = new System.Drawing.Point(0, 0);
            this.hslMoveText1.MoveSpeed = 2F;
            this.hslMoveText1.Name = "hslMoveText1";
            this.hslMoveText1.Size = new System.Drawing.Size(400, 17);
            this.hslMoveText1.TabIndex = 0;
            this.hslMoveText1.Text = "Load···";
            // 
            // hslPanel1
            // 
            this.hslPanel1.BorderColor = System.Drawing.Color.DeepSkyBlue;
            this.hslPanel1.CenterColor = System.Drawing.SystemColors.HotTrack;
            this.hslPanel1.Controls.Add(this.hslMoveText1);
            this.hslPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.hslPanel1.EdgeColor = System.Drawing.Color.MediumPurple;
            this.hslPanel1.Location = new System.Drawing.Point(0, 0);
            this.hslPanel1.Name = "hslPanel1";
            this.hslPanel1.Size = new System.Drawing.Size(400, 17);
            this.hslPanel1.TabIndex = 1;
            this.hslPanel1.Text = "hslPanel1";
            // 
            // Formlogin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(400, 17);
            this.Controls.Add(this.hslPanel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Formlogin";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.TopMost = true;
            this.hslPanel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private HslControls.HslMoveText hslMoveText1;
        private HslControls.HslPanel hslPanel1;
    }
}
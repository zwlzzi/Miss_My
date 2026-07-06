
namespace Missile.Forms
{
    partial class ShowImage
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ShowImage));
            this.panel_Picture = new System.Windows.Forms.Panel();
            this.PanelShowPly = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.process1 = new System.Diagnostics.Process();
            this.hslCurveHistory1 = new HslControls.HslCurveHistory();
            this.panel_Picture.SuspendLayout();
            this.PanelShowPly.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // panel_Picture
            // 
            this.panel_Picture.Controls.Add(this.PanelShowPly);
            this.panel_Picture.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel_Picture.Location = new System.Drawing.Point(0, 0);
            this.panel_Picture.Name = "panel_Picture";
            this.panel_Picture.Size = new System.Drawing.Size(1398, 997);
            this.panel_Picture.TabIndex = 0;
            // 
            // PanelShowPly
            // 
            this.PanelShowPly.Controls.Add(this.hslCurveHistory1);
            this.PanelShowPly.Controls.Add(this.pictureBox1);
            this.PanelShowPly.Dock = System.Windows.Forms.DockStyle.Fill;
            this.PanelShowPly.Location = new System.Drawing.Point(0, 0);
            this.PanelShowPly.Name = "PanelShowPly";
            this.PanelShowPly.Size = new System.Drawing.Size(1398, 997);
            this.PanelShowPly.TabIndex = 2;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pictureBox1.Location = new System.Drawing.Point(0, 12);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(1398, 985);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.pictureBox1.TabIndex = 1;
            this.pictureBox1.TabStop = false;
            // 
            // process1
            // 
            this.process1.StartInfo.Domain = "";
            this.process1.StartInfo.LoadUserProfile = false;
            this.process1.StartInfo.Password = null;
            this.process1.StartInfo.StandardErrorEncoding = null;
            this.process1.StartInfo.StandardOutputEncoding = null;
            this.process1.StartInfo.UserName = "";
            this.process1.SynchronizingObject = this;
            // 
            // hslCurveHistory1
            // 
            this.hslCurveHistory1.BackColor = System.Drawing.Color.Transparent;
            this.hslCurveHistory1.CurveRanges = null;
            this.hslCurveHistory1.DashCoordinateColor = System.Drawing.Color.FromArgb(((int)(((byte)(72)))), ((int)(((byte)(72)))), ((int)(((byte)(72)))));
            this.hslCurveHistory1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.hslCurveHistory1.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.hslCurveHistory1.HoverDateTimeWidth = 50;
            this.hslCurveHistory1.IntervalAbscissaText = 50;
            this.hslCurveHistory1.Location = new System.Drawing.Point(0, 0);
            this.hslCurveHistory1.MarkTextColor = System.Drawing.Color.Yellow;
            this.hslCurveHistory1.Name = "hslCurveHistory1";
            this.hslCurveHistory1.ReferenceAxisLeft.Max = 10000F;
            this.hslCurveHistory1.ReferenceAxisLeft.Min = -10000F;
            this.hslCurveHistory1.ReferenceAxisLeft.Unit = "μs";
            this.hslCurveHistory1.ReferenceAxisRight.Max = 0F;
            this.hslCurveHistory1.RenderRightCoordinate = false;
            this.hslCurveHistory1.RightWidth = 20;
            this.hslCurveHistory1.ScrollHeight = 20;
            this.hslCurveHistory1.Size = new System.Drawing.Size(1398, 12);
            this.hslCurveHistory1.TabIndex = 154;
            this.hslCurveHistory1.Text = "超声波 ";
            this.hslCurveHistory1.ValueSegment = 20;
            // 
            // ShowImage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DarkGray;
            this.ClientSize = new System.Drawing.Size(1398, 997);
            this.Controls.Add(this.panel_Picture);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "ShowImage";
            this.Text = "当前图片";
            this.TransparencyKey = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.ShowImage_FormClosed);
            this.Load += new System.EventHandler(this.ShowImage_Load);
            this.panel_Picture.ResumeLayout(false);
            this.PanelShowPly.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel_Picture;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Diagnostics.Process process1;
        private System.Windows.Forms.Panel PanelShowPly;
        private HslControls.HslCurveHistory hslCurveHistory1;
    }
}
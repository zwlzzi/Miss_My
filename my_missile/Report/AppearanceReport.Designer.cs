
namespace Missile.Forms
{
    partial class AppearanceReport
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lab_Index = new System.Windows.Forms.Label();
            this.lab_Y = new System.Windows.Forms.Label();
            this.lab_X = new System.Windows.Forms.Label();
            this.hctl_defect_img_show = new HalconDotNet.HWindowControl();
            this.hWindowControl2 = new HalconDotNet.HWindowControl();
            this.lab_Defect_result = new System.Windows.Forms.Label();
            this.btn_Recheck = new System.Windows.Forms.Button();
            this.hWindow = new HalconDotNet.HWindowControl();
            this.SuspendLayout();
            // 
            // lab_Index
            // 
            this.lab_Index.AutoSize = true;
            this.lab_Index.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lab_Index.Location = new System.Drawing.Point(15, 70);
            this.lab_Index.Name = "lab_Index";
            this.lab_Index.Size = new System.Drawing.Size(17, 16);
            this.lab_Index.TabIndex = 1;
            this.lab_Index.Text = "0";
            // 
            // lab_Y
            // 
            this.lab_Y.AutoSize = true;
            this.lab_Y.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lab_Y.Location = new System.Drawing.Point(418, 70);
            this.lab_Y.Name = "lab_Y";
            this.lab_Y.Size = new System.Drawing.Size(17, 16);
            this.lab_Y.TabIndex = 2;
            this.lab_Y.Text = "0";
            // 
            // lab_X
            // 
            this.lab_X.AutoSize = true;
            this.lab_X.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lab_X.Location = new System.Drawing.Point(115, 69);
            this.lab_X.Name = "lab_X";
            this.lab_X.Size = new System.Drawing.Size(17, 16);
            this.lab_X.TabIndex = 3;
            this.lab_X.Text = "0";
            // 
            // hctl_defect_img_show
            // 
            this.hctl_defect_img_show.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(41)))), ((int)(((byte)(54)))));
            this.hctl_defect_img_show.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(41)))), ((int)(((byte)(54)))));
            this.hctl_defect_img_show.ImagePart = new System.Drawing.Rectangle(0, 0, 640, 480);
            this.hctl_defect_img_show.Location = new System.Drawing.Point(688, 5);
            this.hctl_defect_img_show.Name = "hctl_defect_img_show";
            this.hctl_defect_img_show.Size = new System.Drawing.Size(251, 142);
            this.hctl_defect_img_show.TabIndex = 159;
            this.hctl_defect_img_show.WindowSize = new System.Drawing.Size(251, 142);
            // 
            // hWindowControl2
            // 
            this.hWindowControl2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(41)))), ((int)(((byte)(54)))));
            this.hWindowControl2.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(41)))), ((int)(((byte)(54)))));
            this.hWindowControl2.ImagePart = new System.Drawing.Rectangle(0, 0, 640, 480);
            this.hWindowControl2.Location = new System.Drawing.Point(962, 3);
            this.hWindowControl2.Name = "hWindowControl2";
            this.hWindowControl2.Size = new System.Drawing.Size(251, 142);
            this.hWindowControl2.TabIndex = 159;
            this.hWindowControl2.WindowSize = new System.Drawing.Size(251, 142);
            // 
            // lab_Defect_result
            // 
            this.lab_Defect_result.AutoSize = true;
            this.lab_Defect_result.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lab_Defect_result.Location = new System.Drawing.Point(2078, 69);
            this.lab_Defect_result.Name = "lab_Defect_result";
            this.lab_Defect_result.Size = new System.Drawing.Size(17, 16);
            this.lab_Defect_result.TabIndex = 161;
            this.lab_Defect_result.Text = " ";
            // 
            // btn_Recheck
            // 
            this.btn_Recheck.Location = new System.Drawing.Point(2248, 63);
            this.btn_Recheck.Name = "btn_Recheck";
            this.btn_Recheck.Size = new System.Drawing.Size(75, 23);
            this.btn_Recheck.TabIndex = 162;
            this.btn_Recheck.Text = "复检";
            this.btn_Recheck.UseVisualStyleBackColor = true;
            this.btn_Recheck.Click += new System.EventHandler(this.btn_Recheck_Click);
            // 
            // hWindow
            // 
            this.hWindow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(41)))), ((int)(((byte)(54)))));
            this.hWindow.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(41)))), ((int)(((byte)(54)))));
            this.hWindow.ImagePart = new System.Drawing.Rectangle(0, 0, 640, 480);
            this.hWindow.Location = new System.Drawing.Point(1377, 8);
            this.hWindow.Name = "hWindow";
            this.hWindow.Size = new System.Drawing.Size(251, 142);
            this.hWindow.TabIndex = 159;
            this.hWindow.WindowSize = new System.Drawing.Size(251, 142);
            // 
            // AppearanceReport
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.btn_Recheck);
            this.Controls.Add(this.lab_Defect_result);
            this.Controls.Add(this.hWindow);
            this.Controls.Add(this.hWindowControl2);
            this.Controls.Add(this.hctl_defect_img_show);
            this.Controls.Add(this.lab_X);
            this.Controls.Add(this.lab_Y);
            this.Controls.Add(this.lab_Index);
            this.Name = "AppearanceReport";
            this.Size = new System.Drawing.Size(2326, 150);
            this.Load += new System.EventHandler(this.AppearanceReport_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lab_Index;
        private System.Windows.Forms.Label lab_Y;
        private System.Windows.Forms.Label lab_X;
        private HalconDotNet.HWindowControl hWindowControl2;
        private System.Windows.Forms.Label lab_Defect_result;
        private System.Windows.Forms.Button btn_Recheck;
        public HalconDotNet.HWindowControl hctl_defect_img_show;
        public HalconDotNet.HWindowControl hWindow;
    }
}

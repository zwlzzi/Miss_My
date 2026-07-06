
namespace Missile.Forms
{
    partial class frmTopMost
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
            this.button1 = new System.Windows.Forms.Button();
            this.btn_hemo = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.AutoEllipsis = true;
            this.button1.BackColor = System.Drawing.Color.Transparent;
            this.button1.BackgroundImage = global::Missile.Properties.Resources.Maximize_4;
            this.button1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.button1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button1.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.button1.FlatAppearance.BorderSize = 0;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button1.Font = new System.Drawing.Font("宋体", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.button1.ForeColor = System.Drawing.Color.White;
            this.button1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.button1.Location = new System.Drawing.Point(-2, 0);
            this.button1.Margin = new System.Windows.Forms.Padding(0);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(55, 50);
            this.button1.TabIndex = 202;
            this.button1.Tag = "";
            this.button1.UseVisualStyleBackColor = true;
            // 
            // btn_hemo
            // 
            this.btn_hemo.AutoEllipsis = true;
            this.btn_hemo.BackColor = System.Drawing.Color.Transparent;
            this.btn_hemo.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.btn_hemo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_hemo.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btn_hemo.FlatAppearance.BorderSize = 0;
            this.btn_hemo.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_hemo.Font = new System.Drawing.Font("宋体", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btn_hemo.ForeColor = System.Drawing.Color.White;
            this.btn_hemo.Image = global::Missile.Properties.Resources.关闭;
            this.btn_hemo.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btn_hemo.Location = new System.Drawing.Point(59, 0);
            this.btn_hemo.Margin = new System.Windows.Forms.Padding(4, 4, 150, 4);
            this.btn_hemo.Name = "btn_hemo";
            this.btn_hemo.Size = new System.Drawing.Size(55, 50);
            this.btn_hemo.TabIndex = 201;
            this.btn_hemo.Tag = "";
            this.btn_hemo.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btn_hemo.UseVisualStyleBackColor = true;
            this.btn_hemo.Click += new System.EventHandler(this.btn_hemo_Click);
            // 
            // frmTopMost
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Highlight;
            this.ClientSize = new System.Drawing.Size(120, 50);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.btn_hemo);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MinimizeBox = false;
            this.Name = "frmTopMost";
            this.ShowIcon = false;
            this.TopMost = true;
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btn_hemo;
        private System.Windows.Forms.Button button1;
    }
}
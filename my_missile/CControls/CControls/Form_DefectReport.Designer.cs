
namespace Missile.Forms
{
    partial class Form_DefectReport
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
            this.lab_Defect_result = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lab_Index
            // 
            this.lab_Index.AutoSize = true;
            this.lab_Index.Font = new System.Drawing.Font("SimSun", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lab_Index.Location = new System.Drawing.Point(7, 11);
            this.lab_Index.Name = "lab_Index";
            this.lab_Index.Size = new System.Drawing.Size(42, 16);
            this.lab_Index.TabIndex = 1;
            this.lab_Index.Text = "序号";
            // 
            // lab_Y
            // 
            this.lab_Y.AutoSize = true;
            this.lab_Y.Font = new System.Drawing.Font("SimSun", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lab_Y.Location = new System.Drawing.Point(475, 11);
            this.lab_Y.Name = "lab_Y";
            this.lab_Y.Size = new System.Drawing.Size(17, 16);
            this.lab_Y.TabIndex = 2;
            this.lab_Y.Text = "Y";
            // 
            // lab_X
            // 
            this.lab_X.AutoSize = true;
            this.lab_X.Font = new System.Drawing.Font("SimSun", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lab_X.Location = new System.Drawing.Point(146, 11);
            this.lab_X.Name = "lab_X";
            this.lab_X.Size = new System.Drawing.Size(17, 16);
            this.lab_X.TabIndex = 3;
            this.lab_X.Text = "X";
            // 
            // lab_Defect_result
            // 
            this.lab_Defect_result.AutoSize = true;
            this.lab_Defect_result.Font = new System.Drawing.Font("SimSun", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lab_Defect_result.Location = new System.Drawing.Point(2050, 11);
            this.lab_Defect_result.Name = "lab_Defect_result";
            this.lab_Defect_result.Size = new System.Drawing.Size(76, 16);
            this.lab_Defect_result.TabIndex = 161;
            this.lab_Defect_result.Text = "缺陷判定";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("SimSun", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label1.Location = new System.Drawing.Point(776, 11);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(60, 16);
            this.label1.TabIndex = 2;
            this.label1.Text = "2D图像";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("SimSun", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label2.Location = new System.Drawing.Point(1041, 11);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(60, 16);
            this.label2.TabIndex = 2;
            this.label2.Text = "3D图像";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("SimSun", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label3.Location = new System.Drawing.Point(1419, 11);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(93, 16);
            this.label3.TabIndex = 2;
            this.label3.Text = "超声波形图";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("SimSun", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label4.Location = new System.Drawing.Point(1801, 11);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(110, 16);
            this.label4.TabIndex = 2;
            this.label4.Text = "超声波色谱图";
            this.label4.Visible = false;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("SimSun", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label5.Location = new System.Drawing.Point(2261, 11);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(42, 16);
            this.label5.TabIndex = 2;
            this.label5.Text = "复检";
            // 
            // Form_DefectReport
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.lab_Defect_result);
            this.Controls.Add(this.lab_X);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lab_Y);
            this.Controls.Add(this.lab_Index);
            this.Name = "Form_DefectReport";
            this.Size = new System.Drawing.Size(2326, 43);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lab_Index;
        private System.Windows.Forms.Label lab_Y;
        private System.Windows.Forms.Label lab_X;
        private System.Windows.Forms.Label lab_Defect_result;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
    }
}

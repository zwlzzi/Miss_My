
namespace Missile.Forms
{
    partial class Form_Data_query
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            this.dgv1 = new HKING.MyDataGridView();
            this.panel1 = new System.Windows.Forms.Panel();
            this.butRegister = new System.Windows.Forms.Button();
            this.txtss = new System.Windows.Forms.TextBox();
            this.panel2 = new System.Windows.Forms.Panel();
            this.butss = new System.Windows.Forms.Button();
            this.panel6 = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)(this.dgv1)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgv1
            // 
            this.dgv1.AllowUserToAddRows = false;
            this.dgv1.AllowUserToDeleteRows = false;
            this.dgv1.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(41)))), ((int)(((byte)(57)))));
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgv1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgv1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv1.Dock = System.Windows.Forms.DockStyle.Top;
            this.dgv1.Location = new System.Drawing.Point(0, 0);
            this.dgv1.Name = "dgv1";
            this.dgv1.ReadOnly = true;
            this.dgv1.RowTemplate.Height = 23;
            this.dgv1.Size = new System.Drawing.Size(1920, 859);
            this.dgv1.TabIndex = 0;
            this.dgv1.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv1_CellDoubleClick);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.butRegister);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 859);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1920, 35);
            this.panel1.TabIndex = 1;
            // 
            // butRegister
            // 
            this.butRegister.AutoEllipsis = true;
            this.butRegister.BackColor = System.Drawing.Color.Transparent;
            this.butRegister.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.butRegister.Dock = System.Windows.Forms.DockStyle.Right;
            this.butRegister.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.butRegister.FlatAppearance.BorderSize = 0;
            this.butRegister.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.butRegister.Font = new System.Drawing.Font("楷体", 7.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.butRegister.ForeColor = System.Drawing.Color.White;
            this.butRegister.Location = new System.Drawing.Point(1821, 0);
            this.butRegister.Name = "butRegister";
            this.butRegister.Size = new System.Drawing.Size(99, 35);
            this.butRegister.TabIndex = 53;
            this.butRegister.Tag = "";
            this.butRegister.Text = "查看更多∇";
            this.butRegister.UseVisualStyleBackColor = false;
            this.butRegister.Click += new System.EventHandler(this.butRegister_Click);
            // 
            // txtss
            // 
            this.txtss.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(63)))), ((int)(((byte)(63)))), ((int)(((byte)(63)))));
            this.txtss.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.txtss.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.txtss.ForeColor = System.Drawing.Color.White;
            this.txtss.Location = new System.Drawing.Point(0, 901);
            this.txtss.Name = "txtss";
            this.txtss.Size = new System.Drawing.Size(1920, 26);
            this.txtss.TabIndex = 10;
            this.txtss.Text = "123";
            // 
            // panel2
            // 
            this.panel2.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel2.Location = new System.Drawing.Point(0, 927);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1920, 31);
            this.panel2.TabIndex = 12;
            // 
            // butss
            // 
            this.butss.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(63)))), ((int)(((byte)(63)))), ((int)(((byte)(63)))));
            this.butss.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.butss.Font = new System.Drawing.Font("宋体", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.butss.ForeColor = System.Drawing.Color.White;
            this.butss.Location = new System.Drawing.Point(0, 958);
            this.butss.Name = "butss";
            this.butss.Size = new System.Drawing.Size(1920, 46);
            this.butss.TabIndex = 9;
            this.butss.Text = "搜   索";
            this.butss.UseVisualStyleBackColor = false;
            this.butss.Click += new System.EventHandler(this.butss_Click);
            // 
            // panel6
            // 
            this.panel6.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel6.Location = new System.Drawing.Point(0, 1004);
            this.panel6.Name = "panel6";
            this.panel6.Size = new System.Drawing.Size(1920, 21);
            this.panel6.TabIndex = 11;
            // 
            // Form_Data_query
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(41)))), ((int)(((byte)(57)))));
            this.ClientSize = new System.Drawing.Size(1920, 1025);
            this.Controls.Add(this.txtss);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.butss);
            this.Controls.Add(this.panel6);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.dgv1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Form_Data_query";
            this.Text = "检测结果";
            this.Load += new System.EventHandler(this.Form_Data_Duery_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgv1)).EndInit();
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private HKING.MyDataGridView dgv1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button butRegister;
        private System.Windows.Forms.TextBox txtss;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button butss;
        private System.Windows.Forms.Panel panel6;
    }
}
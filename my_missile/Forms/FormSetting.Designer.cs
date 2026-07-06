
namespace Missile.Forms
{
    partial class FormSetting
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.label12 = new System.Windows.Forms.Label();
            this.cob_EquipmentFormula = new System.Windows.Forms.ComboBox();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.myDataGridView2 = new HKING.MyDataGridView();
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.num_thickness_makeup = new System.Windows.Forms.NumericUpDown();
            this.button1 = new System.Windows.Forms.Button();
            this.text_PLC_IP = new System.Windows.Forms.TextBox();
            this.txtPlc_prot = new System.Windows.Forms.TextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.cam_ex2 = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.cam_ex = new System.Windows.Forms.TextBox();
            this.cam3D_IP内壁 = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.txtpath = new System.Windows.Forms.TextBox();
            this.cam_sn2 = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.cam_sn = new System.Windows.Forms.TextBox();
            this.cam3D_IP外壁 = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.dgv = new HKING.MyDataGridView();
            this.btn_Save_Set = new System.Windows.Forms.Button();
            this.colorDialog1 = new System.Windows.Forms.ColorDialog();
            this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.groupBox5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.myDataGridView2)).BeginInit();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.num_thickness_makeup)).BeginInit();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).BeginInit();
            this.SuspendLayout();
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("SimSun", 10.5F, System.Drawing.FontStyle.Bold);
            this.label12.ForeColor = System.Drawing.Color.White;
            this.label12.Location = new System.Drawing.Point(1648, 105);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(75, 14);
            this.label12.TabIndex = 28;
            this.label12.Text = "产品型号:";
            // 
            // cob_EquipmentFormula
            // 
            this.cob_EquipmentFormula.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cob_EquipmentFormula.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.cob_EquipmentFormula.Font = new System.Drawing.Font("SimSun", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.cob_EquipmentFormula.FormattingEnabled = true;
            this.cob_EquipmentFormula.Location = new System.Drawing.Point(1748, 102);
            this.cob_EquipmentFormula.Name = "cob_EquipmentFormula";
            this.cob_EquipmentFormula.Size = new System.Drawing.Size(165, 22);
            this.cob_EquipmentFormula.TabIndex = 27;
            this.cob_EquipmentFormula.SelectedIndexChanged += new System.EventHandler(this.cob_EquipmentFormula_SelectedIndexChanged);
            // 
            // groupBox5
            // 
            this.groupBox5.Controls.Add(this.myDataGridView2);
            this.groupBox5.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.groupBox5.Location = new System.Drawing.Point(1650, 195);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new System.Drawing.Size(688, 817);
            this.groupBox5.TabIndex = 26;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "配方设定";
            // 
            // myDataGridView2
            // 
            this.myDataGridView2.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(41)))), ((int)(((byte)(57)))));
            this.myDataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.myDataGridView2.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn1,
            this.dataGridViewTextBoxColumn2});
            this.myDataGridView2.GridColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.myDataGridView2.Location = new System.Drawing.Point(17, 31);
            this.myDataGridView2.Name = "myDataGridView2";
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(66)))), ((int)(((byte)(66)))), ((int)(((byte)(66)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("SimSun", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.myDataGridView2.RowHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.myDataGridView2.RowHeadersWidth = 51;
            this.myDataGridView2.RowTemplate.Height = 23;
            this.myDataGridView2.Size = new System.Drawing.Size(658, 780);
            this.myDataGridView2.TabIndex = 0;
            // 
            // dataGridViewTextBoxColumn1
            // 
            this.dataGridViewTextBoxColumn1.HeaderText = "参数名称";
            this.dataGridViewTextBoxColumn1.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            this.dataGridViewTextBoxColumn1.Width = 150;
            // 
            // dataGridViewTextBoxColumn2
            // 
            this.dataGridViewTextBoxColumn2.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dataGridViewTextBoxColumn2.HeaderText = "值";
            this.dataGridViewTextBoxColumn2.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.num_thickness_makeup);
            this.groupBox2.Controls.Add(this.button1);
            this.groupBox2.Controls.Add(this.text_PLC_IP);
            this.groupBox2.Controls.Add(this.txtPlc_prot);
            this.groupBox2.Controls.Add(this.label13);
            this.groupBox2.Controls.Add(this.cam_ex2);
            this.groupBox2.Controls.Add(this.label4);
            this.groupBox2.Controls.Add(this.cam_ex);
            this.groupBox2.Controls.Add(this.cam3D_IP内壁);
            this.groupBox2.Controls.Add(this.label6);
            this.groupBox2.Controls.Add(this.label11);
            this.groupBox2.Controls.Add(this.label8);
            this.groupBox2.Controls.Add(this.label7);
            this.groupBox2.Controls.Add(this.txtpath);
            this.groupBox2.Controls.Add(this.cam_sn2);
            this.groupBox2.Controls.Add(this.label3);
            this.groupBox2.Controls.Add(this.cam_sn);
            this.groupBox2.Controls.Add(this.cam3D_IP外壁);
            this.groupBox2.Controls.Add(this.label9);
            this.groupBox2.Controls.Add(this.label2);
            this.groupBox2.Controls.Add(this.label10);
            this.groupBox2.Controls.Add(this.label1);
            this.groupBox2.Controls.Add(this.label5);
            this.groupBox2.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.groupBox2.Location = new System.Drawing.Point(108, 195);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(606, 817);
            this.groupBox2.TabIndex = 22;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "基本设定";
            // 
            // num_thickness_makeup
            // 
            this.num_thickness_makeup.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.num_thickness_makeup.Location = new System.Drawing.Point(215, 34);
            this.num_thickness_makeup.Margin = new System.Windows.Forms.Padding(2);
            this.num_thickness_makeup.Maximum = new decimal(new int[] {
            9999,
            0,
            0,
            0});
            this.num_thickness_makeup.Minimum = new decimal(new int[] {
            9999,
            0,
            0,
            -2147483648});
            this.num_thickness_makeup.Name = "num_thickness_makeup";
            this.num_thickness_makeup.Size = new System.Drawing.Size(90, 21);
            this.num_thickness_makeup.TabIndex = 22;
            this.num_thickness_makeup.ValueChanged += new System.EventHandler(this.num_thickness_makeup_ValueChanged);
            // 
            // button1
            // 
            this.button1.ForeColor = System.Drawing.Color.Black;
            this.button1.Location = new System.Drawing.Point(423, 741);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 21;
            this.button1.Text = "颜色选择";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // text_PLC_IP
            // 
            this.text_PLC_IP.Font = new System.Drawing.Font("SimSun", 10.5F, System.Drawing.FontStyle.Bold);
            this.text_PLC_IP.Location = new System.Drawing.Point(215, 102);
            this.text_PLC_IP.Name = "text_PLC_IP";
            this.text_PLC_IP.Size = new System.Drawing.Size(282, 23);
            this.text_PLC_IP.TabIndex = 15;
            this.text_PLC_IP.Tag = "IP";
            this.text_PLC_IP.TextChanged += new System.EventHandler(this.text_PLC_IP_TextChanged);
            // 
            // txtPlc_prot
            // 
            this.txtPlc_prot.Font = new System.Drawing.Font("SimSun", 10.5F, System.Drawing.FontStyle.Bold);
            this.txtPlc_prot.Location = new System.Drawing.Point(215, 174);
            this.txtPlc_prot.Name = "txtPlc_prot";
            this.txtPlc_prot.Size = new System.Drawing.Size(282, 23);
            this.txtPlc_prot.TabIndex = 16;
            this.txtPlc_prot.Tag = "Prot";
            this.txtPlc_prot.TextChanged += new System.EventHandler(this.text_PLC_IP_TextChanged);
            this.txtPlc_prot.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.LenQuantity_KeyPress);
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("SimSun", 10.5F, System.Drawing.FontStyle.Bold);
            this.label13.Location = new System.Drawing.Point(81, 460);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(115, 14);
            this.label13.TabIndex = 20;
            this.label13.Text = "外壁2D相机-SN:";
            // 
            // cam_ex2
            // 
            this.cam_ex2.Font = new System.Drawing.Font("SimSun", 10.5F, System.Drawing.FontStyle.Bold);
            this.cam_ex2.Location = new System.Drawing.Point(215, 529);
            this.cam_ex2.Name = "cam_ex2";
            this.cam_ex2.Size = new System.Drawing.Size(286, 23);
            this.cam_ex2.TabIndex = 18;
            this.cam_ex2.Tag = "EX2";
            this.cam_ex2.TextChanged += new System.EventHandler(this.cam_sn_TextChanged);
            this.cam_ex2.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.LenQuantity_KeyPress);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("SimSun", 10.5F, System.Drawing.FontStyle.Bold);
            this.label4.Location = new System.Drawing.Point(81, 318);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(115, 14);
            this.label4.TabIndex = 20;
            this.label4.Text = "内壁2D相机-SN:";
            // 
            // cam_ex
            // 
            this.cam_ex.Font = new System.Drawing.Font("SimSun", 10.5F, System.Drawing.FontStyle.Bold);
            this.cam_ex.Location = new System.Drawing.Point(215, 387);
            this.cam_ex.Name = "cam_ex";
            this.cam_ex.Size = new System.Drawing.Size(286, 23);
            this.cam_ex.TabIndex = 18;
            this.cam_ex.Tag = "EX";
            this.cam_ex.TextChanged += new System.EventHandler(this.cam_sn_TextChanged);
            this.cam_ex.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.LenQuantity_KeyPress);
            // 
            // cam3D_IP内壁
            // 
            this.cam3D_IP内壁.Font = new System.Drawing.Font("SimSun", 10.5F, System.Drawing.FontStyle.Bold);
            this.cam3D_IP内壁.Location = new System.Drawing.Point(215, 600);
            this.cam3D_IP内壁.Name = "cam3D_IP内壁";
            this.cam3D_IP内壁.Size = new System.Drawing.Size(286, 23);
            this.cam3D_IP内壁.TabIndex = 17;
            this.cam3D_IP内壁.Tag = "IP";
            this.cam3D_IP内壁.TextChanged += new System.EventHandler(this.cam3D_IP_TextChanged);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("SimSun", 10.5F, System.Drawing.FontStyle.Bold);
            this.label6.Location = new System.Drawing.Point(81, 602);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(115, 14);
            this.label6.TabIndex = 20;
            this.label6.Text = "内壁3D相机-IP:";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("SimSun", 10.5F, System.Drawing.FontStyle.Bold);
            this.label11.Location = new System.Drawing.Point(215, 742);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(172, 14);
            this.label11.TabIndex = 20;
            this.label11.Text = "■■■■■■■■■■■";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("SimSun", 10.5F, System.Drawing.FontStyle.Bold);
            this.label8.Location = new System.Drawing.Point(121, 744);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(75, 14);
            this.label8.TabIndex = 20;
            this.label8.Text = "点云颜色:";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("SimSun", 10.5F, System.Drawing.FontStyle.Bold);
            this.label7.Location = new System.Drawing.Point(81, 673);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(115, 14);
            this.label7.TabIndex = 20;
            this.label7.Text = "外壁3D相机-IP:";
            // 
            // txtpath
            // 
            this.txtpath.Font = new System.Drawing.Font("SimSun", 10.5F, System.Drawing.FontStyle.Bold);
            this.txtpath.Location = new System.Drawing.Point(215, 245);
            this.txtpath.Name = "txtpath";
            this.txtpath.Size = new System.Drawing.Size(286, 23);
            this.txtpath.TabIndex = 19;
            this.txtpath.TextChanged += new System.EventHandler(this.txtpath_TextChanged);
            this.txtpath.DoubleClick += new System.EventHandler(this.txtpath_DoubleClick);
            // 
            // cam_sn2
            // 
            this.cam_sn2.Font = new System.Drawing.Font("SimSun", 10.5F, System.Drawing.FontStyle.Bold);
            this.cam_sn2.Location = new System.Drawing.Point(215, 458);
            this.cam_sn2.Name = "cam_sn2";
            this.cam_sn2.Size = new System.Drawing.Size(286, 23);
            this.cam_sn2.TabIndex = 17;
            this.cam_sn2.Tag = "SN2";
            this.cam_sn2.TextChanged += new System.EventHandler(this.cam_sn_TextChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("SimSun", 10.5F, System.Drawing.FontStyle.Bold);
            this.label3.Location = new System.Drawing.Point(84, 247);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(112, 14);
            this.label3.TabIndex = 20;
            this.label3.Text = "图片保存路径：";
            // 
            // cam_sn
            // 
            this.cam_sn.Font = new System.Drawing.Font("SimSun", 10.5F, System.Drawing.FontStyle.Bold);
            this.cam_sn.Location = new System.Drawing.Point(215, 316);
            this.cam_sn.Name = "cam_sn";
            this.cam_sn.Size = new System.Drawing.Size(286, 23);
            this.cam_sn.TabIndex = 17;
            this.cam_sn.Tag = "SN";
            this.cam_sn.TextChanged += new System.EventHandler(this.cam_sn_TextChanged);
            // 
            // cam3D_IP外壁
            // 
            this.cam3D_IP外壁.Font = new System.Drawing.Font("SimSun", 10.5F, System.Drawing.FontStyle.Bold);
            this.cam3D_IP外壁.Location = new System.Drawing.Point(215, 671);
            this.cam3D_IP外壁.Name = "cam3D_IP外壁";
            this.cam3D_IP外壁.Size = new System.Drawing.Size(286, 23);
            this.cam3D_IP外壁.TabIndex = 18;
            this.cam3D_IP外壁.Tag = "IP2";
            this.cam3D_IP外壁.TextChanged += new System.EventHandler(this.cam3D_IP_TextChanged);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("SimSun", 10.5F, System.Drawing.FontStyle.Bold);
            this.label9.Location = new System.Drawing.Point(106, 34);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(90, 14);
            this.label9.TabIndex = 20;
            this.label9.Text = "壁厚补偿值:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("SimSun", 10.5F, System.Drawing.FontStyle.Bold);
            this.label2.Location = new System.Drawing.Point(117, 176);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(79, 14);
            this.label2.TabIndex = 20;
            this.label2.Text = "PLC-Port:";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("SimSun", 10.5F, System.Drawing.FontStyle.Bold);
            this.label10.Location = new System.Drawing.Point(75, 531);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(121, 14);
            this.label10.TabIndex = 20;
            this.label10.Text = "外壁2D相机曝光:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("SimSun", 10.5F, System.Drawing.FontStyle.Bold);
            this.label1.Location = new System.Drawing.Point(133, 105);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(63, 14);
            this.label1.TabIndex = 20;
            this.label1.Text = "PLC-IP:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("SimSun", 10.5F, System.Drawing.FontStyle.Bold);
            this.label5.Location = new System.Drawing.Point(75, 389);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(121, 14);
            this.label5.TabIndex = 20;
            this.label5.Text = "内壁2D相机曝光:";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.dgv);
            this.groupBox1.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.groupBox1.Location = new System.Drawing.Point(838, 195);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(688, 817);
            this.groupBox1.TabIndex = 21;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "标准值设定";
            // 
            // dgv
            // 
            this.dgv.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(41)))), ((int)(((byte)(57)))));
            this.dgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn3,
            this.dataGridViewTextBoxColumn4,
            this.dataGridViewTextBoxColumn5});
            this.dgv.GridColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.dgv.Location = new System.Drawing.Point(17, 31);
            this.dgv.Name = "dgv";
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(66)))), ((int)(((byte)(66)))), ((int)(((byte)(66)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("SimSun", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv.RowHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgv.RowHeadersWidth = 51;
            this.dgv.RowTemplate.Height = 23;
            this.dgv.Size = new System.Drawing.Size(658, 780);
            this.dgv.TabIndex = 0;
            // 
            // btn_Save_Set
            // 
            this.btn_Save_Set.Font = new System.Drawing.Font("SimSun", 10.5F, System.Drawing.FontStyle.Bold);
            this.btn_Save_Set.Location = new System.Drawing.Point(1526, 1032);
            this.btn_Save_Set.Name = "btn_Save_Set";
            this.btn_Save_Set.Size = new System.Drawing.Size(137, 50);
            this.btn_Save_Set.TabIndex = 2;
            this.btn_Save_Set.Text = "保  存";
            this.btn_Save_Set.UseVisualStyleBackColor = true;
            this.btn_Save_Set.Click += new System.EventHandler(this.btn_Save_Set_Click);
            // 
            // Column3
            // 
            this.Column3.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Column3.HeaderText = "检测项";
            this.Column3.MinimumWidth = 6;
            this.Column3.Name = "Column3";
            // 
            // Column1
            // 
            this.Column1.HeaderText = "最小值";
            this.Column1.MinimumWidth = 6;
            this.Column1.Name = "Column1";
            this.Column1.Width = 125;
            // 
            // Column2
            // 
            this.Column2.HeaderText = "最大值";
            this.Column2.MinimumWidth = 6;
            this.Column2.Name = "Column2";
            this.Column2.Width = 125;
            // 
            // dataGridViewTextBoxColumn3
            // 
            this.dataGridViewTextBoxColumn3.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dataGridViewTextBoxColumn3.HeaderText = "检测项";
            this.dataGridViewTextBoxColumn3.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            // 
            // dataGridViewTextBoxColumn4
            // 
            this.dataGridViewTextBoxColumn4.HeaderText = "公差最小值";
            this.dataGridViewTextBoxColumn4.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            this.dataGridViewTextBoxColumn4.Width = 125;
            // 
            // dataGridViewTextBoxColumn5
            // 
            this.dataGridViewTextBoxColumn5.HeaderText = "公差最大值";
            this.dataGridViewTextBoxColumn5.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            this.dataGridViewTextBoxColumn5.Width = 125;
            // 
            // FormSetting
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(41)))), ((int)(((byte)(57)))));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(2560, 1400);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.cob_EquipmentFormula);
            this.Controls.Add(this.btn_Save_Set);
            this.Controls.Add(this.groupBox5);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FormSetting";
            this.Text = "FormSetting";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.FormSetting_Load);
            this.groupBox5.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.myDataGridView2)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.num_thickness_makeup)).EndInit();
            this.groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private HKING.MyDataGridView dgv;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox text_PLC_IP;
        private System.Windows.Forms.TextBox txtpath;
        private System.Windows.Forms.TextBox txtPlc_prot;
        private System.Windows.Forms.TextBox cam3D_IP内壁;
        private System.Windows.Forms.TextBox cam_sn;
        private System.Windows.Forms.TextBox cam3D_IP外壁;
        private System.Windows.Forms.TextBox cam_ex;
        private System.Windows.Forms.Button btn_Save_Set;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column3;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.ColorDialog colorDialog1;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.ComboBox cob_EquipmentFormula;
        private System.Windows.Forms.GroupBox groupBox5;
        private HKING.MyDataGridView myDataGridView2;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.NumericUpDown num_thickness_makeup;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.TextBox cam_ex2;
        private System.Windows.Forms.TextBox cam_sn2;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
    }
}
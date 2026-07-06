
namespace Missile.Forms
{
    partial class Form_admin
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
            this.components = new System.ComponentModel.Container();
            PCHMI.InterLock interLock1 = new PCHMI.InterLock();
            PCHMI.DrawStyle drawStyle1 = new PCHMI.DrawStyle();
            PCHMI.GLINT glint1 = new PCHMI.GLINT();
            PCHMI.InterLock interLock2 = new PCHMI.InterLock();
            PCHMI.DrawStyle drawStyle2 = new PCHMI.DrawStyle();
            PCHMI.GLINT glint2 = new PCHMI.GLINT();
            PCHMI.InterLock interLock3 = new PCHMI.InterLock();
            PCHMI.DrawStyle drawStyle3 = new PCHMI.DrawStyle();
            PCHMI.GLINT glint3 = new PCHMI.GLINT();
            PCHMI.InterLock interLock4 = new PCHMI.InterLock();
            PCHMI.DrawStyle drawStyle4 = new PCHMI.DrawStyle();
            PCHMI.GLINT glint4 = new PCHMI.GLINT();
            PCHMI.InterLock interLock5 = new PCHMI.InterLock();
            PCHMI.DrawStyle drawStyle5 = new PCHMI.DrawStyle();
            PCHMI.GLINT glint5 = new PCHMI.GLINT();
            this.标签1 = new PCHMI.标签(this.components);
            this.标签2 = new PCHMI.标签(this.components);
            this.txtname = new System.Windows.Forms.TextBox();
            this.txtpwd = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.button9 = new System.Windows.Forms.Button();
            this.cob_Super = new System.Windows.Forms.ComboBox();
            this.txt_job = new System.Windows.Forms.TextBox();
            this.标签3 = new PCHMI.标签(this.components);
            this.标签4 = new PCHMI.标签(this.components);
            this.cob_gender = new System.Windows.Forms.ComboBox();
            this.标签5 = new PCHMI.标签(this.components);
            this.SuspendLayout();
            // 
            // 标签1
            // 
            this.标签1.AutoSize = true;
            this.标签1.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.标签1.HDADDR = "";
            this.标签1.Image = null;
            this.标签1.Location = new System.Drawing.Point(58, 35);
            this.标签1.Name = "标签1";
            this.标签1.PLC = ((uint)(0u));
            this.标签1.Size = new System.Drawing.Size(68, 16);
            this.标签1.TabIndex = 1;
            this.标签1.Text = "用户名:";
            this.标签1.Value = ((ulong)(0ul));
            interLock1.HDADDR = "";
            interLock1.PLC = ((uint)(0u));
            interLock1.互锁启用值 = ((uint)(1u));
            interLock1.互锁地址 = "";
            interLock1.互锁显示图标 = null;
            interLock1.互锁显示文本 = "LOCK";
            interLock1.互锁类型 = PCHMI.InterLock.DatType.BIT;
            this.标签1.互锁 = interLock1;
            this.标签1.值限制 = false;
            this.标签1.允许输入 = false;
            this.标签1.前缀 = "";
            this.标签1.功能 = PCHMI.标签.TypeEnum.标签;
            this.标签1.后缀 = "";
            this.标签1.图片显示偏移量 = new System.Drawing.Point(0, 0);
            drawStyle1.圆角半径 = 15;
            drawStyle1.填充颜色 = System.Drawing.Color.Empty;
            drawStyle1.按下颜色 = System.Drawing.Color.Empty;
            drawStyle1.样式 = PCHMI.DrawStyle.STYPE.常规;
            drawStyle1.边框颜色 = System.Drawing.Color.LightGray;
            this.标签1.外观样式 = drawStyle1;
            this.标签1.字符串长度 = ((uint)(10u));
            this.标签1.安全级别 = ((uint)(0u));
            this.标签1.小数位数 = ((uint)(0u));
            this.标签1.开关功能.PLC = null;
            this.标签1.开关功能.地址 = null;
            this.标签1.开关功能.开关 = null;
            this.标签1.开关功能.扩展 = null;
            this.标签1.快捷键 = "";
            this.标签1.总显示位数 = ((uint)(8u));
            this.标签1.操作确认 = false;
            this.标签1.操作确认提示 = new string[] {
        null,
        null,
        null,
        null,
        null,
        null,
        null,
        null};
            this.标签1.数据类型 = PCHMI.标签.DatType.BIT;
            this.标签1.日期时间格式化 = "yyyy-MM-dd";
            this.标签1.显示内容.BkImg = null;
            this.标签1.显示内容.状态切换条件 = PCHMI.Employee.STSW.按序号值切换状态;
            this.标签1.显示内容.状态文本 = null;
            this.标签1.显示内容.默认状态文本ID = ((uint)(0u));
            this.标签1.最大值 = "100";
            this.标签1.最小值 = "0";
            this.标签1.权限提示文本 = "";
            this.标签1.空字符显示 = "null";
            this.标签1.语言 = ((uint)(0u));
            glint1.HDADDR = "";
            glint1.PLC = ((uint)(0u));
            glint1.位地址 = "";
            glint1.字体颜色 = System.Drawing.Color.Red;
            glint1.间隔时间 = ((ushort)(1000));
            this.标签1.闪烁 = glint1;
            this.标签1.默认字体颜色 = System.Drawing.Color.Black;
            // 
            // 标签2
            // 
            this.标签2.AutoSize = true;
            this.标签2.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.标签2.HDADDR = "";
            this.标签2.Image = null;
            this.标签2.Location = new System.Drawing.Point(57, 161);
            this.标签2.Name = "标签2";
            this.标签2.PLC = ((uint)(0u));
            this.标签2.Size = new System.Drawing.Size(69, 16);
            this.标签2.TabIndex = 1;
            this.标签2.Text = "密  码:";
            this.标签2.Value = ((ulong)(0ul));
            interLock2.HDADDR = "";
            interLock2.PLC = ((uint)(0u));
            interLock2.互锁启用值 = ((uint)(1u));
            interLock2.互锁地址 = "";
            interLock2.互锁显示图标 = null;
            interLock2.互锁显示文本 = "LOCK";
            interLock2.互锁类型 = PCHMI.InterLock.DatType.BIT;
            this.标签2.互锁 = interLock2;
            this.标签2.值限制 = false;
            this.标签2.允许输入 = false;
            this.标签2.前缀 = "";
            this.标签2.功能 = PCHMI.标签.TypeEnum.标签;
            this.标签2.后缀 = "";
            this.标签2.图片显示偏移量 = new System.Drawing.Point(0, 0);
            drawStyle2.圆角半径 = 15;
            drawStyle2.填充颜色 = System.Drawing.Color.Empty;
            drawStyle2.按下颜色 = System.Drawing.Color.Empty;
            drawStyle2.样式 = PCHMI.DrawStyle.STYPE.常规;
            drawStyle2.边框颜色 = System.Drawing.Color.LightGray;
            this.标签2.外观样式 = drawStyle2;
            this.标签2.字符串长度 = ((uint)(10u));
            this.标签2.安全级别 = ((uint)(0u));
            this.标签2.小数位数 = ((uint)(0u));
            this.标签2.开关功能.PLC = null;
            this.标签2.开关功能.地址 = null;
            this.标签2.开关功能.开关 = null;
            this.标签2.开关功能.扩展 = null;
            this.标签2.快捷键 = "";
            this.标签2.总显示位数 = ((uint)(8u));
            this.标签2.操作确认 = false;
            this.标签2.操作确认提示 = new string[] {
        null,
        null,
        null,
        null,
        null,
        null,
        null,
        null};
            this.标签2.数据类型 = PCHMI.标签.DatType.BIT;
            this.标签2.日期时间格式化 = "yyyy-MM-dd";
            this.标签2.显示内容.BkImg = null;
            this.标签2.显示内容.状态切换条件 = PCHMI.Employee.STSW.按序号值切换状态;
            this.标签2.显示内容.状态文本 = null;
            this.标签2.显示内容.默认状态文本ID = ((uint)(0u));
            this.标签2.最大值 = "100";
            this.标签2.最小值 = "0";
            this.标签2.权限提示文本 = "";
            this.标签2.空字符显示 = "null";
            this.标签2.语言 = ((uint)(0u));
            glint2.HDADDR = "";
            glint2.PLC = ((uint)(0u));
            glint2.位地址 = "";
            glint2.字体颜色 = System.Drawing.Color.Red;
            glint2.间隔时间 = ((ushort)(1000));
            this.标签2.闪烁 = glint2;
            this.标签2.默认字体颜色 = System.Drawing.Color.Black;
            // 
            // txtname
            // 
            this.txtname.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.txtname.Location = new System.Drawing.Point(140, 25);
            this.txtname.Name = "txtname";
            this.txtname.Size = new System.Drawing.Size(138, 26);
            this.txtname.TabIndex = 2;
            this.txtname.Text = "js123";
            this.txtname.MouseDown += new System.Windows.Forms.MouseEventHandler(this.txtname_MouseDown);
            // 
            // txtpwd
            // 
            this.txtpwd.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.txtpwd.Location = new System.Drawing.Point(140, 155);
            this.txtpwd.Name = "txtpwd";
            this.txtpwd.Size = new System.Drawing.Size(138, 26);
            this.txtpwd.TabIndex = 2;
            this.txtpwd.Text = "123";
            this.txtpwd.UseSystemPasswordChar = true;
            this.txtpwd.MouseDown += new System.Windows.Forms.MouseEventHandler(this.txtpwd_MouseDown);
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.button1.Location = new System.Drawing.Point(185, 250);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(53, 37);
            this.button1.TabIndex = 70;
            this.button1.TabStop = false;
            this.button1.Text = "注 册";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button2_Click);
            // 
            // button9
            // 
            this.button9.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.button9.Location = new System.Drawing.Point(86, 250);
            this.button9.Name = "button9";
            this.button9.Size = new System.Drawing.Size(53, 37);
            this.button9.TabIndex = 69;
            this.button9.TabStop = false;
            this.button9.Text = "登  入";
            this.button9.UseVisualStyleBackColor = true;
            this.button9.Click += new System.EventHandler(this.but_login_Click);
            // 
            // cob_Super
            // 
            this.cob_Super.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.cob_Super.Font = new System.Drawing.Font("宋体", 12F);
            this.cob_Super.FormattingEnabled = true;
            this.cob_Super.Items.AddRange(new object[] {
            "管理员",
            "超级管理员"});
            this.cob_Super.Location = new System.Drawing.Point(140, 199);
            this.cob_Super.Name = "cob_Super";
            this.cob_Super.Size = new System.Drawing.Size(138, 24);
            this.cob_Super.TabIndex = 71;
            // 
            // txt_job
            // 
            this.txt_job.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.txt_job.Location = new System.Drawing.Point(140, 111);
            this.txt_job.Name = "txt_job";
            this.txt_job.Size = new System.Drawing.Size(138, 26);
            this.txt_job.TabIndex = 72;
            this.txt_job.Text = "20230301";
            // 
            // 标签3
            // 
            this.标签3.AutoSize = true;
            this.标签3.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.标签3.HDADDR = "";
            this.标签3.Image = null;
            this.标签3.Location = new System.Drawing.Point(57, 119);
            this.标签3.Name = "标签3";
            this.标签3.PLC = ((uint)(0u));
            this.标签3.Size = new System.Drawing.Size(69, 16);
            this.标签3.TabIndex = 1;
            this.标签3.Text = "工  号:";
            this.标签3.Value = ((ulong)(0ul));
            interLock3.HDADDR = "";
            interLock3.PLC = ((uint)(0u));
            interLock3.互锁启用值 = ((uint)(1u));
            interLock3.互锁地址 = "";
            interLock3.互锁显示图标 = null;
            interLock3.互锁显示文本 = "LOCK";
            interLock3.互锁类型 = PCHMI.InterLock.DatType.BIT;
            this.标签3.互锁 = interLock3;
            this.标签3.值限制 = false;
            this.标签3.允许输入 = false;
            this.标签3.前缀 = "";
            this.标签3.功能 = PCHMI.标签.TypeEnum.标签;
            this.标签3.后缀 = "";
            this.标签3.图片显示偏移量 = new System.Drawing.Point(0, 0);
            drawStyle3.圆角半径 = 15;
            drawStyle3.填充颜色 = System.Drawing.Color.Empty;
            drawStyle3.按下颜色 = System.Drawing.Color.Empty;
            drawStyle3.样式 = PCHMI.DrawStyle.STYPE.常规;
            drawStyle3.边框颜色 = System.Drawing.Color.LightGray;
            this.标签3.外观样式 = drawStyle3;
            this.标签3.字符串长度 = ((uint)(10u));
            this.标签3.安全级别 = ((uint)(0u));
            this.标签3.小数位数 = ((uint)(0u));
            this.标签3.开关功能.PLC = null;
            this.标签3.开关功能.地址 = null;
            this.标签3.开关功能.开关 = null;
            this.标签3.开关功能.扩展 = null;
            this.标签3.快捷键 = "";
            this.标签3.总显示位数 = ((uint)(8u));
            this.标签3.操作确认 = false;
            this.标签3.操作确认提示 = new string[] {
        null,
        null,
        null,
        null,
        null,
        null,
        null,
        null};
            this.标签3.数据类型 = PCHMI.标签.DatType.BIT;
            this.标签3.日期时间格式化 = "yyyy-MM-dd";
            this.标签3.显示内容.BkImg = null;
            this.标签3.显示内容.状态切换条件 = PCHMI.Employee.STSW.按序号值切换状态;
            this.标签3.显示内容.状态文本 = null;
            this.标签3.显示内容.默认状态文本ID = ((uint)(0u));
            this.标签3.最大值 = "100";
            this.标签3.最小值 = "0";
            this.标签3.权限提示文本 = "";
            this.标签3.空字符显示 = "null";
            this.标签3.语言 = ((uint)(0u));
            glint3.HDADDR = "";
            glint3.PLC = ((uint)(0u));
            glint3.位地址 = "";
            glint3.字体颜色 = System.Drawing.Color.Red;
            glint3.间隔时间 = ((ushort)(1000));
            this.标签3.闪烁 = glint3;
            this.标签3.默认字体颜色 = System.Drawing.Color.Black;
            // 
            // 标签4
            // 
            this.标签4.AutoSize = true;
            this.标签4.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.标签4.HDADDR = "";
            this.标签4.Image = null;
            this.标签4.Location = new System.Drawing.Point(57, 77);
            this.标签4.Name = "标签4";
            this.标签4.PLC = ((uint)(0u));
            this.标签4.Size = new System.Drawing.Size(69, 16);
            this.标签4.TabIndex = 1;
            this.标签4.Text = "性  别:";
            this.标签4.Value = ((ulong)(0ul));
            interLock4.HDADDR = "";
            interLock4.PLC = ((uint)(0u));
            interLock4.互锁启用值 = ((uint)(1u));
            interLock4.互锁地址 = "";
            interLock4.互锁显示图标 = null;
            interLock4.互锁显示文本 = "LOCK";
            interLock4.互锁类型 = PCHMI.InterLock.DatType.BIT;
            this.标签4.互锁 = interLock4;
            this.标签4.值限制 = false;
            this.标签4.允许输入 = false;
            this.标签4.前缀 = "";
            this.标签4.功能 = PCHMI.标签.TypeEnum.标签;
            this.标签4.后缀 = "";
            this.标签4.图片显示偏移量 = new System.Drawing.Point(0, 0);
            drawStyle4.圆角半径 = 15;
            drawStyle4.填充颜色 = System.Drawing.Color.Empty;
            drawStyle4.按下颜色 = System.Drawing.Color.Empty;
            drawStyle4.样式 = PCHMI.DrawStyle.STYPE.常规;
            drawStyle4.边框颜色 = System.Drawing.Color.LightGray;
            this.标签4.外观样式 = drawStyle4;
            this.标签4.字符串长度 = ((uint)(10u));
            this.标签4.安全级别 = ((uint)(0u));
            this.标签4.小数位数 = ((uint)(0u));
            this.标签4.开关功能.PLC = null;
            this.标签4.开关功能.地址 = null;
            this.标签4.开关功能.开关 = null;
            this.标签4.开关功能.扩展 = null;
            this.标签4.快捷键 = "";
            this.标签4.总显示位数 = ((uint)(8u));
            this.标签4.操作确认 = false;
            this.标签4.操作确认提示 = new string[] {
        null,
        null,
        null,
        null,
        null,
        null,
        null,
        null};
            this.标签4.数据类型 = PCHMI.标签.DatType.BIT;
            this.标签4.日期时间格式化 = "yyyy-MM-dd";
            this.标签4.显示内容.BkImg = null;
            this.标签4.显示内容.状态切换条件 = PCHMI.Employee.STSW.按序号值切换状态;
            this.标签4.显示内容.状态文本 = null;
            this.标签4.显示内容.默认状态文本ID = ((uint)(0u));
            this.标签4.最大值 = "100";
            this.标签4.最小值 = "0";
            this.标签4.权限提示文本 = "";
            this.标签4.空字符显示 = "null";
            this.标签4.语言 = ((uint)(0u));
            glint4.HDADDR = "";
            glint4.PLC = ((uint)(0u));
            glint4.位地址 = "";
            glint4.字体颜色 = System.Drawing.Color.Red;
            glint4.间隔时间 = ((ushort)(1000));
            this.标签4.闪烁 = glint4;
            this.标签4.默认字体颜色 = System.Drawing.Color.Black;
            // 
            // cob_gender
            // 
            this.cob_gender.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.cob_gender.Font = new System.Drawing.Font("宋体", 12F);
            this.cob_gender.FormattingEnabled = true;
            this.cob_gender.Items.AddRange(new object[] {
            "男",
            "女"});
            this.cob_gender.Location = new System.Drawing.Point(140, 69);
            this.cob_gender.Name = "cob_gender";
            this.cob_gender.Size = new System.Drawing.Size(138, 24);
            this.cob_gender.TabIndex = 71;
            // 
            // 标签5
            // 
            this.标签5.AutoSize = true;
            this.标签5.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.标签5.HDADDR = "";
            this.标签5.Image = null;
            this.标签5.Location = new System.Drawing.Point(24, 203);
            this.标签5.Name = "标签5";
            this.标签5.PLC = ((uint)(0u));
            this.标签5.Size = new System.Drawing.Size(102, 16);
            this.标签5.TabIndex = 1;
            this.标签5.Text = "管理员等级:";
            this.标签5.Value = ((ulong)(0ul));
            interLock5.HDADDR = "";
            interLock5.PLC = ((uint)(0u));
            interLock5.互锁启用值 = ((uint)(1u));
            interLock5.互锁地址 = "";
            interLock5.互锁显示图标 = null;
            interLock5.互锁显示文本 = "LOCK";
            interLock5.互锁类型 = PCHMI.InterLock.DatType.BIT;
            this.标签5.互锁 = interLock5;
            this.标签5.值限制 = false;
            this.标签5.允许输入 = false;
            this.标签5.前缀 = "";
            this.标签5.功能 = PCHMI.标签.TypeEnum.标签;
            this.标签5.后缀 = "";
            this.标签5.图片显示偏移量 = new System.Drawing.Point(0, 0);
            drawStyle5.圆角半径 = 15;
            drawStyle5.填充颜色 = System.Drawing.Color.Empty;
            drawStyle5.按下颜色 = System.Drawing.Color.Empty;
            drawStyle5.样式 = PCHMI.DrawStyle.STYPE.常规;
            drawStyle5.边框颜色 = System.Drawing.Color.LightGray;
            this.标签5.外观样式 = drawStyle5;
            this.标签5.字符串长度 = ((uint)(10u));
            this.标签5.安全级别 = ((uint)(0u));
            this.标签5.小数位数 = ((uint)(0u));
            this.标签5.开关功能.PLC = null;
            this.标签5.开关功能.地址 = null;
            this.标签5.开关功能.开关 = null;
            this.标签5.开关功能.扩展 = null;
            this.标签5.快捷键 = "";
            this.标签5.总显示位数 = ((uint)(8u));
            this.标签5.操作确认 = false;
            this.标签5.操作确认提示 = new string[] {
        null,
        null,
        null,
        null,
        null,
        null,
        null,
        null};
            this.标签5.数据类型 = PCHMI.标签.DatType.BIT;
            this.标签5.日期时间格式化 = "yyyy-MM-dd";
            this.标签5.显示内容.BkImg = null;
            this.标签5.显示内容.状态切换条件 = PCHMI.Employee.STSW.按序号值切换状态;
            this.标签5.显示内容.状态文本 = null;
            this.标签5.显示内容.默认状态文本ID = ((uint)(0u));
            this.标签5.最大值 = "100";
            this.标签5.最小值 = "0";
            this.标签5.权限提示文本 = "";
            this.标签5.空字符显示 = "null";
            this.标签5.语言 = ((uint)(0u));
            glint5.HDADDR = "";
            glint5.PLC = ((uint)(0u));
            glint5.位地址 = "";
            glint5.字体颜色 = System.Drawing.Color.Red;
            glint5.间隔时间 = ((ushort)(1000));
            this.标签5.闪烁 = glint5;
            this.标签5.默认字体颜色 = System.Drawing.Color.Black;
            // 
            // Form_admin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(342, 313);
            this.Controls.Add(this.txt_job);
            this.Controls.Add(this.cob_gender);
            this.Controls.Add(this.cob_Super);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.button9);
            this.Controls.Add(this.txtpwd);
            this.Controls.Add(this.txtname);
            this.Controls.Add(this.标签4);
            this.Controls.Add(this.标签5);
            this.Controls.Add(this.标签2);
            this.Controls.Add(this.标签3);
            this.Controls.Add(this.标签1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "Form_admin";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Admin";
            this.Load += new System.EventHandler(this.Form_admin_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private PCHMI.标签 标签1;
        private PCHMI.标签 标签2;
        private System.Windows.Forms.TextBox txtname;
        private System.Windows.Forms.TextBox txtpwd;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button9;
        private System.Windows.Forms.ComboBox cob_Super;
        private System.Windows.Forms.TextBox txt_job;
        private PCHMI.标签 标签3;
        private PCHMI.标签 标签4;
        private System.Windows.Forms.ComboBox cob_gender;
        private PCHMI.标签 标签5;
    }
}
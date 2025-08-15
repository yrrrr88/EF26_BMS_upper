
namespace BMS_E_UpperComputer
{
    partial class CAN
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
            this.components = new System.ComponentModel.Container();
            this.timer_rec = new System.Windows.Forms.Timer(this.components);
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.listBox_Info = new System.Windows.Forms.ListBox();
            this.button_Clear = new System.Windows.Forms.Button();
            this.button_StopCAN = new System.Windows.Forms.Button();
            this.button_StartCAN = new System.Windows.Forms.Button();
            this.buttonConnect = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.checkbox_Clear = new DevExpress.XtraEditors.CheckEdit();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.textBox_Senddata = new System.Windows.Forms.TextBox();
            this.textBox_SendID = new System.Windows.Forms.TextBox();
            this.comboBox_Sendtype = new System.Windows.Forms.ComboBox();
            this.label11 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.checkBox_Filteren = new System.Windows.Forms.CheckBox();
            this.textBox_Endaddr = new System.Windows.Forms.TextBox();
            this.textBox_Startaddr = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.comboBox_Filtermode = new System.Windows.Forms.ComboBox();
            this.comboBox_Baudrate = new System.Windows.Forms.ComboBox();
            this.comboBox_Mode = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.comboBox_DevIndex = new System.Windows.Forms.ComboBox();
            this.comboBox_CANIndex = new System.Windows.Forms.ComboBox();
            this.comboBox_devtype = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.groupBox5.SuspendLayout();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.checkbox_Clear.Properties)).BeginInit();
            this.groupBox4.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // timer_rec
            // 
            this.timer_rec.Tick += new System.EventHandler(this.timer_rec_Tick);
            // 
            // groupBox5
            // 
            this.groupBox5.Controls.Add(this.listBox_Info);
            this.groupBox5.ForeColor = System.Drawing.Color.White;
            this.groupBox5.Location = new System.Drawing.Point(4, 107);
            this.groupBox5.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Padding = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.groupBox5.Size = new System.Drawing.Size(1034, 838);
            this.groupBox5.TabIndex = 20;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "信息";
            // 
            // listBox_Info
            // 
            this.listBox_Info.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(33)))), ((int)(((byte)(33)))));
            this.listBox_Info.Font = new System.Drawing.Font("Adobe Hebrew", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.listBox_Info.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.listBox_Info.FormattingEnabled = true;
            this.listBox_Info.HorizontalScrollbar = true;
            this.listBox_Info.ItemHeight = 35;
            this.listBox_Info.Location = new System.Drawing.Point(8, 33);
            this.listBox_Info.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.listBox_Info.Name = "listBox_Info";
            this.listBox_Info.Size = new System.Drawing.Size(1016, 739);
            this.listBox_Info.TabIndex = 0;
            // 
            // button_Clear
            // 
            this.button_Clear.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(33)))), ((int)(((byte)(33)))));
            this.button_Clear.Font = new System.Drawing.Font("新宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.button_Clear.ForeColor = System.Drawing.Color.White;
            this.button_Clear.Location = new System.Drawing.Point(634, 15);
            this.button_Clear.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.button_Clear.Name = "button_Clear";
            this.button_Clear.Size = new System.Drawing.Size(150, 83);
            this.button_Clear.TabIndex = 18;
            this.button_Clear.Text = "清空数据";
            this.button_Clear.UseVisualStyleBackColor = false;
            this.button_Clear.Click += new System.EventHandler(this.button_Clear_Click);
            // 
            // button_StopCAN
            // 
            this.button_StopCAN.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(33)))), ((int)(((byte)(33)))));
            this.button_StopCAN.Font = new System.Drawing.Font("新宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.button_StopCAN.ForeColor = System.Drawing.Color.White;
            this.button_StopCAN.Location = new System.Drawing.Point(424, 15);
            this.button_StopCAN.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.button_StopCAN.Name = "button_StopCAN";
            this.button_StopCAN.Size = new System.Drawing.Size(150, 83);
            this.button_StopCAN.TabIndex = 17;
            this.button_StopCAN.Text = "复位can";
            this.button_StopCAN.UseVisualStyleBackColor = false;
            this.button_StopCAN.Click += new System.EventHandler(this.button_StopCAN_Click);
            // 
            // button_StartCAN
            // 
            this.button_StartCAN.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(33)))), ((int)(((byte)(33)))));
            this.button_StartCAN.Font = new System.Drawing.Font("新宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.button_StartCAN.ForeColor = System.Drawing.Color.White;
            this.button_StartCAN.Location = new System.Drawing.Point(214, 15);
            this.button_StartCAN.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.button_StartCAN.Name = "button_StartCAN";
            this.button_StartCAN.Size = new System.Drawing.Size(150, 83);
            this.button_StartCAN.TabIndex = 16;
            this.button_StartCAN.Text = "启动can";
            this.button_StartCAN.UseVisualStyleBackColor = false;
            this.button_StartCAN.Click += new System.EventHandler(this.button_StartCAN_Click);
            // 
            // buttonConnect
            // 
            this.buttonConnect.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(33)))), ((int)(((byte)(33)))));
            this.buttonConnect.Font = new System.Drawing.Font("新宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.buttonConnect.ForeColor = System.Drawing.Color.White;
            this.buttonConnect.Location = new System.Drawing.Point(4, 15);
            this.buttonConnect.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.buttonConnect.Name = "buttonConnect";
            this.buttonConnect.Size = new System.Drawing.Size(150, 83);
            this.buttonConnect.TabIndex = 15;
            this.buttonConnect.Text = "连接";
            this.buttonConnect.UseVisualStyleBackColor = false;
            this.buttonConnect.Click += new System.EventHandler(this.buttonConnect_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.checkbox_Clear);
            this.groupBox1.Controls.Add(this.groupBox4);
            this.groupBox1.Controls.Add(this.groupBox3);
            this.groupBox1.Controls.Add(this.groupBox2);
            this.groupBox1.Controls.Add(this.comboBox_DevIndex);
            this.groupBox1.Controls.Add(this.comboBox_CANIndex);
            this.groupBox1.Controls.Add(this.comboBox_devtype);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.ForeColor = System.Drawing.Color.White;
            this.groupBox1.Location = new System.Drawing.Point(1048, 15);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.groupBox1.Size = new System.Drawing.Size(418, 930);
            this.groupBox1.TabIndex = 14;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "设备参数";
            // 
            // checkbox_Clear
            // 
            this.checkbox_Clear.EditValue = true;
            this.checkbox_Clear.Location = new System.Drawing.Point(38, 101);
            this.checkbox_Clear.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.checkbox_Clear.Name = "checkbox_Clear";
            this.checkbox_Clear.Properties.Appearance.Font = new System.Drawing.Font("楷体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.checkbox_Clear.Properties.Appearance.Options.UseFont = true;
            this.checkbox_Clear.Properties.Caption = "定量清除";
            this.checkbox_Clear.Size = new System.Drawing.Size(178, 35);
            this.checkbox_Clear.TabIndex = 9;
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.textBox_Senddata);
            this.groupBox4.Controls.Add(this.textBox_SendID);
            this.groupBox4.Controls.Add(this.comboBox_Sendtype);
            this.groupBox4.Controls.Add(this.label11);
            this.groupBox4.Controls.Add(this.label10);
            this.groupBox4.Controls.Add(this.label9);
            this.groupBox4.Font = new System.Drawing.Font("楷体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.groupBox4.ForeColor = System.Drawing.Color.White;
            this.groupBox4.Location = new System.Drawing.Point(20, 732);
            this.groupBox4.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Padding = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.groupBox4.Size = new System.Drawing.Size(374, 175);
            this.groupBox4.TabIndex = 8;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "发送设置";
            // 
            // textBox_Senddata
            // 
            this.textBox_Senddata.Location = new System.Drawing.Point(204, 75);
            this.textBox_Senddata.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.textBox_Senddata.Name = "textBox_Senddata";
            this.textBox_Senddata.Size = new System.Drawing.Size(148, 35);
            this.textBox_Senddata.TabIndex = 5;
//            this.textBox_Senddata.TextChanged += new System.EventHandler(this.textBox_Senddata_TextChanged);
            // 
            // textBox_SendID
            // 
            this.textBox_SendID.Location = new System.Drawing.Point(204, 30);
            this.textBox_SendID.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.textBox_SendID.Name = "textBox_SendID";
            this.textBox_SendID.Size = new System.Drawing.Size(148, 35);
            this.textBox_SendID.TabIndex = 4;
            // 
            // comboBox_Sendtype
            // 
            this.comboBox_Sendtype.FormattingEnabled = true;
            this.comboBox_Sendtype.Items.AddRange(new object[] {
            "标准帧",
            "拓展帧"});
            this.comboBox_Sendtype.Location = new System.Drawing.Point(204, 123);
            this.comboBox_Sendtype.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.comboBox_Sendtype.Name = "comboBox_Sendtype";
            this.comboBox_Sendtype.Size = new System.Drawing.Size(148, 32);
            this.comboBox_Sendtype.TabIndex = 3;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(8, 122);
            this.label11.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(194, 25);
            this.label11.TabIndex = 2;
            this.label11.Text = "发送数据类型：";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(8, 78);
            this.label10.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(142, 25);
            this.label10.TabIndex = 1;
            this.label10.Text = "发送数据：";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(8, 33);
            this.label9.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(168, 25);
            this.label9.TabIndex = 0;
            this.label9.Text = "发送地址ox：";
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.checkBox_Filteren);
            this.groupBox3.Controls.Add(this.textBox_Endaddr);
            this.groupBox3.Controls.Add(this.textBox_Startaddr);
            this.groupBox3.Controls.Add(this.label8);
            this.groupBox3.Controls.Add(this.label7);
            this.groupBox3.Font = new System.Drawing.Font("楷体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.groupBox3.ForeColor = System.Drawing.Color.White;
            this.groupBox3.Location = new System.Drawing.Point(20, 526);
            this.groupBox3.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Padding = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.groupBox3.Size = new System.Drawing.Size(372, 168);
            this.groupBox3.TabIndex = 7;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "滤波参数";
            // 
            // checkBox_Filteren
            // 
            this.checkBox_Filteren.AutoSize = true;
            this.checkBox_Filteren.Location = new System.Drawing.Point(19, 117);
            this.checkBox_Filteren.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.checkBox_Filteren.Name = "checkBox_Filteren";
            this.checkBox_Filteren.Size = new System.Drawing.Size(142, 29);
            this.checkBox_Filteren.TabIndex = 9;
            this.checkBox_Filteren.Text = "启动滤波";
            this.checkBox_Filteren.UseVisualStyleBackColor = true;
            // 
            // textBox_Endaddr
            // 
            this.textBox_Endaddr.Location = new System.Drawing.Point(204, 76);
            this.textBox_Endaddr.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.textBox_Endaddr.Name = "textBox_Endaddr";
            this.textBox_Endaddr.Size = new System.Drawing.Size(148, 35);
            this.textBox_Endaddr.TabIndex = 3;
            // 
            // textBox_Startaddr
            // 
            this.textBox_Startaddr.Location = new System.Drawing.Point(204, 35);
            this.textBox_Startaddr.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.textBox_Startaddr.Name = "textBox_Startaddr";
            this.textBox_Startaddr.Size = new System.Drawing.Size(148, 35);
            this.textBox_Startaddr.TabIndex = 2;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(13, 76);
            this.label8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(168, 25);
            this.label8.TabIndex = 1;
            this.label8.Text = "结束地址ox：";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(13, 35);
            this.label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(168, 25);
            this.label7.TabIndex = 0;
            this.label7.Text = "起始地址ox：";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.comboBox_Filtermode);
            this.groupBox2.Controls.Add(this.comboBox_Baudrate);
            this.groupBox2.Controls.Add(this.comboBox_Mode);
            this.groupBox2.Controls.Add(this.label6);
            this.groupBox2.Controls.Add(this.label5);
            this.groupBox2.Controls.Add(this.label4);
            this.groupBox2.Font = new System.Drawing.Font("楷体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.groupBox2.ForeColor = System.Drawing.Color.White;
            this.groupBox2.Location = new System.Drawing.Point(20, 315);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.groupBox2.Size = new System.Drawing.Size(374, 157);
            this.groupBox2.TabIndex = 6;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "can参数";
            // 
            // comboBox_Filtermode
            // 
            this.comboBox_Filtermode.FormattingEnabled = true;
            this.comboBox_Filtermode.Items.AddRange(new object[] {
            "所有帧",
            "标准帧",
            "拓展帧"});
            this.comboBox_Filtermode.Location = new System.Drawing.Point(172, 116);
            this.comboBox_Filtermode.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.comboBox_Filtermode.Name = "comboBox_Filtermode";
            this.comboBox_Filtermode.Size = new System.Drawing.Size(180, 32);
            this.comboBox_Filtermode.TabIndex = 5;
            // 
            // comboBox_Baudrate
            // 
            this.comboBox_Baudrate.FormattingEnabled = true;
            this.comboBox_Baudrate.Items.AddRange(new object[] {
            "250k",
            "500k"});
            this.comboBox_Baudrate.Location = new System.Drawing.Point(172, 72);
            this.comboBox_Baudrate.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.comboBox_Baudrate.Name = "comboBox_Baudrate";
            this.comboBox_Baudrate.Size = new System.Drawing.Size(180, 32);
            this.comboBox_Baudrate.TabIndex = 4;
            // 
            // comboBox_Mode
            // 
            this.comboBox_Mode.FormattingEnabled = true;
            this.comboBox_Mode.Items.AddRange(new object[] {
            "正常",
            "只听",
            "自测"});
            this.comboBox_Mode.Location = new System.Drawing.Point(172, 26);
            this.comboBox_Mode.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.comboBox_Mode.Name = "comboBox_Mode";
            this.comboBox_Mode.Size = new System.Drawing.Size(180, 32);
            this.comboBox_Mode.TabIndex = 3;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(14, 119);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(142, 25);
            this.label6.TabIndex = 2;
            this.label6.Text = "滤波模式：";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(14, 78);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(116, 25);
            this.label5.TabIndex = 1;
            this.label5.Text = "波特率：";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(14, 33);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(90, 25);
            this.label4.TabIndex = 0;
            this.label4.Text = "模式：";
            // 
            // comboBox_DevIndex
            // 
            this.comboBox_DevIndex.FormattingEnabled = true;
            this.comboBox_DevIndex.Items.AddRange(new object[] {
            "0",
            "1",
            "2",
            "3"});
            this.comboBox_DevIndex.Location = new System.Drawing.Point(192, 207);
            this.comboBox_DevIndex.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.comboBox_DevIndex.Name = "comboBox_DevIndex";
            this.comboBox_DevIndex.Size = new System.Drawing.Size(180, 33);
            this.comboBox_DevIndex.TabIndex = 5;
            // 
            // comboBox_CANIndex
            // 
            this.comboBox_CANIndex.FormattingEnabled = true;
            this.comboBox_CANIndex.Items.AddRange(new object[] {
            "0",
            "1"});
            this.comboBox_CANIndex.Location = new System.Drawing.Point(192, 257);
            this.comboBox_CANIndex.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.comboBox_CANIndex.Name = "comboBox_CANIndex";
            this.comboBox_CANIndex.Size = new System.Drawing.Size(180, 33);
            this.comboBox_CANIndex.TabIndex = 4;
            // 
            // comboBox_devtype
            // 
            this.comboBox_devtype.FormattingEnabled = true;
            this.comboBox_devtype.Items.AddRange(new object[] {
            "3",
            "4"});
            this.comboBox_devtype.Location = new System.Drawing.Point(192, 153);
            this.comboBox_devtype.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.comboBox_devtype.Name = "comboBox_devtype";
            this.comboBox_devtype.Size = new System.Drawing.Size(180, 33);
            this.comboBox_devtype.TabIndex = 3;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("楷体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label3.Location = new System.Drawing.Point(29, 257);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(129, 25);
            this.label3.TabIndex = 2;
            this.label3.Text = "can通道：";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("楷体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label2.Location = new System.Drawing.Point(29, 210);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(116, 25);
            this.label2.TabIndex = 1;
            this.label2.Text = "索引号：";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("楷体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label1.Location = new System.Drawing.Point(28, 164);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(90, 25);
            this.label1.TabIndex = 0;
            this.label1.Text = "类型：";
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(33)))), ((int)(((byte)(33)))));
            this.button1.Font = new System.Drawing.Font("新宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.button1.ForeColor = System.Drawing.Color.White;
            this.button1.Location = new System.Drawing.Point(844, 15);
            this.button1.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(150, 83);
            this.button1.TabIndex = 6;
            this.button1.Text = "发送";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // CAN
            // 
            this.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(33)))), ((int)(((byte)(33)))));
            this.Appearance.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(33)))), ((int)(((byte)(33)))));
            this.Appearance.Options.UseBackColor = true;
            this.Appearance.Options.UseForeColor = true;
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.button1);
            this.Controls.Add(this.groupBox5);
            this.Controls.Add(this.button_Clear);
            this.Controls.Add(this.button_StopCAN);
            this.Controls.Add(this.button_StartCAN);
            this.Controls.Add(this.buttonConnect);
            this.Controls.Add(this.groupBox1);
            this.DoubleBuffered = true;
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "CAN";
            this.Size = new System.Drawing.Size(1470, 960);
            this.Load += new System.EventHandler(this.CAN_Load);
            this.groupBox5.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.checkbox_Clear.Properties)).EndInit();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Timer timer_rec;
        private System.Windows.Forms.GroupBox groupBox5;
        private System.Windows.Forms.ListBox listBox_Info;
        private System.Windows.Forms.Button button_Clear;
        private System.Windows.Forms.Button button_StopCAN;
        private System.Windows.Forms.Button button_StartCAN;
        private System.Windows.Forms.Button buttonConnect;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.CheckBox checkBox_Filteren;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.TextBox textBox_Senddata;
        private System.Windows.Forms.TextBox textBox_SendID;
        private System.Windows.Forms.ComboBox comboBox_Sendtype;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.TextBox textBox_Endaddr;
        private System.Windows.Forms.TextBox textBox_Startaddr;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.ComboBox comboBox_Filtermode;
        private System.Windows.Forms.ComboBox comboBox_Baudrate;
        private System.Windows.Forms.ComboBox comboBox_Mode;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox comboBox_DevIndex;
        private System.Windows.Forms.ComboBox comboBox_CANIndex;
        private System.Windows.Forms.ComboBox comboBox_devtype;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private DevExpress.XtraEditors.CheckEdit checkbox_Clear;
    }
}

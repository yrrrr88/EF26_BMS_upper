namespace BMS_E_UpperComputer
{
    partial class Test_Control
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
            this.Model_Select = new DevExpress.XtraEditors.SimpleButton();
            this.Balance = new DevExpress.XtraEditors.SimpleButton();
            this.Socket = new DevExpress.XtraEditors.SimpleButton();
            this.SuspendLayout();
            // 
            // Model_Select
            // 
            this.Model_Select.Location = new System.Drawing.Point(3, 3);
            this.Model_Select.Name = "Model_Select";
            this.Model_Select.Size = new System.Drawing.Size(204, 59);
            this.Model_Select.TabIndex = 0;
            this.Model_Select.Text = "模式选择：未连接CAN";
            this.Model_Select.Click += new System.EventHandler(this.Model_Select_Click);
            // 
            // Balance
            // 
            this.Balance.Appearance.ForeColor = System.Drawing.Color.Red;
            this.Balance.Appearance.Options.UseForeColor = true;
            this.Balance.Location = new System.Drawing.Point(3, 68);
            this.Balance.Name = "Balance";
            this.Balance.Size = new System.Drawing.Size(204, 60);
            this.Balance.TabIndex = 0;
            this.Balance.Text = "均衡控制";
            this.Balance.Click += new System.EventHandler(this.balance);
            // 
            // Socket
            // 
            this.Socket.Location = new System.Drawing.Point(3, 134);
            this.Socket.Name = "Socket";
            this.Socket.Size = new System.Drawing.Size(204, 59);
            this.Socket.TabIndex = 0;
            this.Socket.Text = "监听控制";
            this.Socket.Click += new System.EventHandler(this.Socket_Control);
            // 
            // Test_Control
            // 
            this.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.Appearance.Options.UseBackColor = true;
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 22F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.Balance);
            this.Controls.Add(this.Socket);
            this.Controls.Add(this.Model_Select);
            this.Name = "Test_Control";
            this.Size = new System.Drawing.Size(1225, 845);
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraEditors.SimpleButton Model_Select;
        private DevExpress.XtraEditors.SimpleButton Balance;
        private DevExpress.XtraEditors.SimpleButton Socket;
    }
}

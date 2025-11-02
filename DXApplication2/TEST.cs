using DevExpress.DashboardWin.Bars;
using DevExpress.XtraEditors;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
using System.Windows.Forms;

namespace BMS_E_UpperComputer
{
    public partial class TEST : DevExpress.XtraEditors.XtraForm
    {
        public static Test_Control win2 = new Test_Control();
        public static Test_Socket win3 = new Test_Socket();

        public int select = 1;
        public Home HomeForm;
        public TEST(Home home)
        {
            InitializeComponent();
            HomeForm = home;
        }

        private void Test_Load(object sender, EventArgs e)
        {
            buttton_color_sselect();
            groupControl1.Controls.Clear();     //清除区域
            Home.win1.BackColor = Color.FromArgb(255, 192, 255);
            groupControl1.Controls.Add(Home.win1);   //显示串口配置窗体
        }
        public void buttton_color_sselect()
        {
            if (select == 1)
            {
                simpleButton1.BackColor = Color.FromArgb(192, 0, 0);
                simpleButton2.BackColor = Color.FromArgb(64, 64, 64);
                simpleButton3.BackColor = Color.FromArgb(64, 64, 64);
            }
            if (select == 2)
            {
                simpleButton2.BackColor = Color.FromArgb(192, 0, 0);
                simpleButton1.BackColor = Color.FromArgb(64, 64, 64);
                simpleButton3.BackColor = Color.FromArgb(64, 64, 64);

            }
            if (select == 3)
            {
                simpleButton3.BackColor = Color.FromArgb(192, 0, 0);
                simpleButton2.BackColor = Color.FromArgb(64, 64, 64);
                simpleButton1.BackColor = Color.FromArgb(64, 64, 64);
            }
            if (select == 4)
            {
                simpleButton2.BackColor = Color.FromArgb(64, 64, 64);
                simpleButton3.BackColor = Color.FromArgb(64, 64, 64);
                simpleButton1.BackColor = Color.FromArgb(64, 64, 64);
            }
            if (select == 5)
            {
                simpleButton2.BackColor = Color.FromArgb(64, 64, 64);
                simpleButton3.BackColor = Color.FromArgb(64, 64, 64);
                simpleButton1.BackColor = Color.FromArgb(64, 64, 64);
            }
            if (select == 6)
            {
                simpleButton2.BackColor = Color.FromArgb(64, 64, 64);
                simpleButton3.BackColor = Color.FromArgb(64, 64, 64);
                simpleButton1.BackColor = Color.FromArgb(64, 64, 64);
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.Invoke(new Action(() =>
            {
                this.timer_test.Stop();
                this.Hide();
                Home.win1.BackColor = Color.FromArgb(33, 33, 33);
                HomeForm.timer_home.Start();
                Home.win4.timer_vol.Start();
                Home.win5.timer_vol.Start();
                Home.win6.timer_tem.Start();
                Home.win7.timer_tem.Start();
                Home.win3.timer_refresh.Start();
                HomeForm.Show();
            }));
        }

        private void TEST_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }
        private void timer_test_Tick(object sender, EventArgs e)
        {
            if (DATA.Model == 1)
            {
                pictureBox1.Image = Properties.Resources.SCUTAF;
                Text = "电池管理系统上位机-AF版";
            }
            else if (DATA.Model == 2)
            {
                pictureBox1.Image = Properties.Resources.SCUTEF;
                Text = "电池管理系统上位机-EF版";
            }
            else
            {
                pictureBox1.Image = Properties.Resources.SCUTRACING;
            }
        }

        private void simpleButton1_Click(object sender, EventArgs e)
        {
            select = 1;
            groupControl1.Controls.Clear();     //清除区域
            groupControl1.Controls.Add(Home.win1);   //显示串口配置窗体
            buttton_color_sselect();
        }

        private void simpleButton2_Click(object sender, EventArgs e)
        {
            select = 2;
            groupControl1.Controls.Clear();     //清除区域
            groupControl1.Controls.Add(win2);   //显示串口配置窗体
            buttton_color_sselect();
        }

        private void simpleButton3_Click(object sender, EventArgs e)
        {
            select = 3;
            groupControl1.Controls.Clear();     //清除区域
            groupControl1.Controls.Add(win3);   //显示串口配置窗体
            buttton_color_sselect();
        }
    }
}
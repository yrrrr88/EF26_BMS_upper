using DevExpress.XtraEditors;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BMS_E_UpperComputer
{
    public partial class Test_Control : DevExpress.XtraEditors.XtraUserControl
    {
        public Test_Control()
        {
            InitializeComponent();
        }

        private void Model_Select_Click(object sender, EventArgs e)
        {
            if (Model_Select.Text.ToString() == "模式选择：未连接CAN")
            {
                DATA.Model = 1;//当前执行，没有can进来也能转模式
                Home.test_model_select = 1;//强制执行
                Model_Select.Text = "模式选择：AF";
            }
            else if (Model_Select.Text.ToString() == "模式选择：AF")
            {
                DATA.Model = 2;
                Home.test_model_select = 2;
                Model_Select.Text = "模式选择：EF";
            }
            else if (Model_Select.Text.ToString() == "模式选择：EF")
            {
                DATA.Model = 0;
                Home.test_model_select = 0;
                Model_Select.Text = "模式选择：未连接CAN";
            }
            else
            {
                DATA.Model = 1;
                Home.test_model_select = 1;
                Model_Select.Text = "模式选择：AF";
            }



        }
        private void balance(object sender, EventArgs e)
        {
            if (Balance.Text.ToString() == "均衡控制")
            {
                Balance.Text = "均衡已经控制打开";
                byte[] Null_Signal = new byte[8] { 0, 0, 0, 0, 0, 0, 0, 0 };
                CAN.Can_Send(0x155, Null_Signal);
                Thread.Sleep(100);
            }
            else if(Balance.Text.ToString() == "均衡已经控制打开")
            {
                Balance.Text = "均衡已经控制关闭";
                byte[] Null_Signal = new byte[8] { 0, 0, 0, 0, 0, 0, 0, 0 };
                CAN.Can_Send(0x156, Null_Signal);
                Thread.Sleep(100);
            }
            else if (Balance.Text.ToString() == "均衡已经控制关闭")
            {
                Balance.Text = "均衡已经控制打开";
                byte[] Null_Signal = new byte[8] { 0, 0, 0, 0, 0, 0, 0, 0 };
                CAN.Can_Send(0x155, Null_Signal);
                Thread.Sleep(100);
            }
        }

        private void Socket_Control(object sender, EventArgs e)
        {
            if (Balance.Text.ToString() == "监听控制")
            {
                Balance.Text = "监听已经控制打开";
                byte[] Null_Signal = new byte[8] { 0, 0, 0, 0, 0, 0, 0, 0 };
                CAN.Can_Send(0x157, Null_Signal);
                Thread.Sleep(100);
            }
            else if (Balance.Text.ToString() == "监听已经控制打开")
            {
                Balance.Text = "监听已经控制关闭";
                byte[] Null_Signal = new byte[8] { 0, 0, 0, 0, 0, 0, 0, 0 };
                CAN.Can_Send(0x158, Null_Signal);
                Thread.Sleep(100);
            }
            else if (Balance.Text.ToString() == "监听已经控制关闭")
            {
                Balance.Text = "监听已经控制打开";
                byte[] Null_Signal = new byte[8] { 0, 0, 0, 0, 0, 0, 0, 0 };
                CAN.Can_Send(0x157, Null_Signal);
                Thread.Sleep(100);
            }
        }
    }
}

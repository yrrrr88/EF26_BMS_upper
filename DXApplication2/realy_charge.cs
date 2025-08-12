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
    public partial class realy_charge : DevExpress.XtraEditors.XtraUserControl
    {
        public bool SW_AIRP, SW_AIRN, SW_AIRPRE, SW_Fans, SW_Error, button_charge_state;//判断继电器状态的一些布尔变量
        public byte[] manual_mode_conf = new byte[8] { 0, 0, 0, 0, 0, 0, 0, 0 };//先定义一个初始指令
        public realy_charge()
        {
            InitializeComponent();
        }
        /******************************///充电参数///*****************************************/

        System.Windows.Forms.TextBox[,] textbox_charging_data = new System.Windows.Forms.TextBox[2, 1];

        private void Charging_Value_Load(object sender, EventArgs e)
        {

        }
        public void Charging_Value_setting()
        {
            //第一列
            textbox_charging_data[0, 0] = this.textbox_charging_data00;
            textbox_charging_data[1, 0] = textbox_charging_data01;
        }
        unsafe public void Charging_Value_Refresh()
        {

            //for (int row = 0; row < 2; row++)   
            //{
            //    for (int column = 0; column < 2; column++)
            //    {
            //        //阈值设置文本
            //        if (row <= 1)
            //        {
                        fixed (UInt16* pt = &DATA.Charging_value.CV_1)
                        {
                            textbox_charging_data[0, 0].Text = (*pt).ToString();
                            textbox_charging_data[1, 0].Text = (*(pt+1)).ToString();
                        }
                //    }
                    

                //}
            //}
        }//更新所有的阈值信息



        private void button_restore_initial_value_Click(object sender, EventArgs e)
        {
            byte[] charge_sign = new byte[8] { 0, 0, 0, 0, 0, 0, 0, 0 };
            CAN.Can_Send(0x151, charge_sign);
            Thread.Sleep(100);
            Charging_Value_Refresh();
        }//重置阈值
        unsafe private void button_set_charging_threshold_Click(object sender, EventArgs e)
        {
            Charging_Value_setting();
            DialogResult mess = MessageBox.Show("请确认操作", "危！！！", MessageBoxButtons.YesNo);
            if (mess == DialogResult.No)
                return;
            if (button_charge_state == false)
            {
                button_set_charging_threshold.Text = "写入阈值";
                //更改开关判断变量
                button_charge_state = true;
                //使能阈值文本框
                for (int row = 0; row < 1; row++)
                {
                    for (int column = 0; column < 2; column++)
                    {
                        textbox_charging_data[column, row].Enabled = true;
                    }
                }
            }
            else
            {
                button_set_charging_threshold.Text = "设置使能";
                //更改开关判断变量
                button_charge_state = false;
                //失能阈值文本框
                for (int row = 0; row < 1; row++)
                {
                    for (int column = 0; column < 2; column++)
                    {
                        textbox_charging_data[column, row].Enabled = false;
                    }
                }
                //向ECU写入参数
                for (int row = 0; row < 1; row++)
                {
                    for (int column = 0; column < 2; column++)
                    {
                        //阈值设置文本
                        if (row <= 1)
                        {
                            fixed (UInt16* pt = &DATA.Charging_value.CV_1)
                            {
                                try
                                {
                                    //(*(pt + 4 * row + column)) = Convert.ToUInt16(textbox_charging_data[column, row].Text);
                                    *(pt+column) = Convert.ToUInt16(textbox_charging_data[column, row].Text);
            }
                                catch (System.FormatException ex)
                                {
                                    ;
                                }

                            }
                        }
                        


                    }
                   
                }
                fixed (ushort* pt = &DATA.Charging_value.CV_1)
                {

                    //0x152
                    byte[] charging_data = new byte[8];
                    for (UInt16 charging_id = 0x152; charging_id <= 0x152; charging_id++)
                    {
                        for (int count = 0; count < 8; count++)
                        {
                            charging_data[count] = *((byte*)pt + count);

                        }
                        CAN.Can_Send(charging_id, charging_data);
                    }


                }
            }
        }//设置阈值

        private void button_refresh_charging_threshold_Click(object sender, EventArgs e)
        {
            Charging_Value_setting();
            //失能阈值文本框
            for (int row = 0; row < 1; row++)
            {
                for (int column = 0; column < 2; column++)
                {
                    textbox_charging_data[column, row].Enabled = false;
                }
            }
            //将使能按钮恢复默认状态
            button_set_charging_threshold.Text = "设置使能";
            button_charge_state = false;
            //发送阈值请求指令至BMS
            byte[] charging_conf = new byte[8] { 0, 0, 0, 0, 0, 0, 0, 0 };
            CAN.Can_Send(0x153, charging_conf);
            //更新阈值
            Charging_Value_Refresh();
        }//刷新阈值




        /******************************///充电参数///*****************************************/



        private void timer_refresh_Tick(object sender, EventArgs e)
        {

            this.Refresh_Realy_State();
            this.Refresh_Charge_State();
        }
        //开关继电器的指令是根据主控代码得出，1为打开，2为关闭
        private void pictureBox_AIRP_Click_1(object sender, EventArgs e)
        {
            if (SW_AIRP == false)
            {
                SW_AIRP = true;
                pictureBox_AIRP.Image = Properties.Resources.按钮开32;
                pictureBox_AIRPRE.Image = Properties.Resources.按钮关32;
                //发送can函数
                //发送打开AIR+指令
                manual_mode_conf[0] = 1;//这里是因为主正和预充不能同时开
                manual_mode_conf[2] = 2;
                CAN.Can_Send(0x150, manual_mode_conf);
            }
            else
            {
                SW_AIRP = false;
                pictureBox_AIRP.Image = Properties.Resources.按钮关32;
                //发送can函数
                //发送关闭AIR+指令
                manual_mode_conf[0] = 2;
                CAN.Can_Send(0x150, manual_mode_conf);
            }
        }

        private void pictureBox_AIRN_Click(object sender, EventArgs e)
        {
            if (SW_AIRN == false)
            {
                SW_AIRN = true;
                pictureBox_AIRN.Image = Properties.Resources.按钮开32;
                //发送can函数
                //发送打开AIR-指令
                manual_mode_conf[1] = 1;
                CAN.Can_Send(0x150, manual_mode_conf);
            }
            else
            {
                SW_AIRN = false;
                pictureBox_AIRN.Image = Properties.Resources.按钮关32;
                //发送can函数
                //发送关闭AIR-指令
                manual_mode_conf[1] = 2;
                CAN.Can_Send(0x150, manual_mode_conf);
            }
        }

        private void pictureBox_AIRPRE_Click(object sender, EventArgs e)
        {
            if (SW_AIRPRE == false)
            {
                SW_AIRPRE = true;
                pictureBox_AIRPRE.Image = Properties.Resources.按钮开32;
                pictureBox_AIRP.Image = Properties.Resources.按钮关32;
                //发送can函数
                //发送打开AIRPRE指令
                manual_mode_conf[2] = 1;//这里也是因为主正和预充不能同时开
                manual_mode_conf[0] = 2;
                CAN.Can_Send(0x150, manual_mode_conf);
            }
            else
            {
                SW_AIRPRE = false;
                pictureBox_AIRPRE.Image = Properties.Resources.按钮关32;
                
                //发送can函数
                //发送关闭AIRPRE指令
                manual_mode_conf[2] = 2;
                CAN.Can_Send(0x150, manual_mode_conf);
            }
        }

        private void pictureBox_Fans_Click(object sender, EventArgs e)
        {
            if (SW_Fans == false)
            {
                SW_Fans = true;
                pictureBox_Fans.Image = Properties.Resources.按钮开32;
                //发送can函数
                //发送打开FANS指令
                manual_mode_conf[4] = 1;
                CAN.Can_Send(0x150, manual_mode_conf);
            }
            else
            {
                SW_Fans = false;
                pictureBox_Fans.Image = Properties.Resources.按钮关32;
                //发送can函数
                //发送关闭FANS指令
                manual_mode_conf[4] = 2;
                CAN.Can_Send(0x150, manual_mode_conf);
            }
        }

        private void label_ChargeCur_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox_Error_Click(object sender, EventArgs e)
        {
            if (SW_Error == false)
            {
                SW_Error = true;
                pictureBox_Error.Image = Properties.Resources.按钮开32;
                //发送can函数
                //发送打开故障控制指令
                manual_mode_conf[3] = 1;
                CAN.Can_Send(0x150, manual_mode_conf);
            }
            else
            {
                SW_Error = false;
                pictureBox_Error.Image = Properties.Resources.按钮关32;
                //发送can函数
                //发送关闭故障控制指令
                manual_mode_conf[3] = 2;
                CAN.Can_Send(0x150, manual_mode_conf);
            }
        }

        

        private void Refresh_Realy_State()
       {
           string[] state = new string[3] { "断开", "闭合", "--" };
           label_AIRP_State.Text = state[DATA.Relay_state.AIRP_State];
           label_AIRN_State.Text = state[DATA.Relay_state.AIRN_State];
           label_AIRPRE_State.Text = state[DATA.Relay_state.AIRPRE_State];
           label_Fans_State.Text = state[DATA.Relay_state.Fans_State];
       }

        private void Refresh_Charge_State()
        {
            string[] status = new string[5] { "正常", "正常", "正常", "正常", "正常" };
            for (int count = 0; count < 5; count++)
            {
                if ((DATA.Charge_state.ChargeStatus & (1 << count)) != 0)
                {
                    status[count] = "异常";
                }
            }
            label_ChargeVol.Text = (DATA.Charge_state.ChargeVol / 10).ToString() + "." + (DATA.Charge_state.ChargeVol % 10).ToString() + "V";
            label_ChargeCur.Text = (DATA.Charge_state.ChargeCur / 10).ToString() + "." + (DATA.Charge_state.ChargeCur % 10).ToString() + "A";
            label_ChargeStatus.Text = "充电机状态\n\n" + "硬件故障:" + status[0] + "\n\n" + "充电机温度:" + status[1] + "\n\n" +
                                    "输入电压:" + status[2] + "\n\n" + "启动状态:" + status[3] + "\n\n" + "通信状态:" + status[4];
        }
        private void button_manul_made_onHV_Click(object sender, EventArgs e)
        {
            
            DialogResult mess = MessageBox.Show("确认操作", "危！！！", MessageBoxButtons.YesNo);
            if (mess == DialogResult.No)
                return;
            if (button_manul_made_onHV.Text == "使能工装上高压")
            {
                button_manual_mode_state.Enabled = false;
                button_manul_made_onHV.Text = "退出使能工装上高压";
                pictureBox_AIRP.Enabled = true;//显示开关按钮
                pictureBox_AIRN.Enabled = true;
                pictureBox_AIRPRE.Enabled = true;
                pictureBox_Fans.Enabled = true;
                pictureBox_Error.Enabled = true;
                //发送使能工装指令，同时关闭所有的继电器
                // byte[] manual_mode_conf = new byte[8] { 2, 2, 2, 2, 2, 0, 2, 0 };
                manual_mode_conf[0] = 2;
                manual_mode_conf[1] = 2;
                manual_mode_conf[2] = 2;
                manual_mode_conf[3] = 2;
                manual_mode_conf[4] = 2;
                manual_mode_conf[5] = 0;
                manual_mode_conf[6] = 2;
                manual_mode_conf[7] = 0;
                CAN.Can_Send(0x150, manual_mode_conf);

            }
            else
            {
                button_manual_mode_state.Enabled = true;
                button_manul_made_onHV.Text = "使能工装上高压";
                pictureBox_AIRP.Enabled = false;
                pictureBox_AIRN.Enabled = false;
                pictureBox_AIRPRE.Enabled = false;
                pictureBox_Fans.Enabled = false;
                pictureBox_Error.Enabled = false;
                //恢复页面至初始化
                SW_AIRP = false;
                pictureBox_AIRP.Image = Properties.Resources.按钮关32;
                SW_AIRN = false;
                pictureBox_AIRN.Image = Properties.Resources.按钮关32;
                SW_AIRPRE = false;
                pictureBox_AIRPRE.Image = Properties.Resources.按钮关32;
                SW_Error = false;
                pictureBox_Error.Image = Properties.Resources.按钮关32;
                SW_Fans = false;
                pictureBox_Fans.Image = Properties.Resources.按钮关32;
                //退出工装时关闭所有继电器
                //发送退出工装指令
                manual_mode_conf[5] = 0;
                manual_mode_conf[6] = 1;
                manual_mode_conf[7] = 0;
                CAN.Can_Send(0x150, manual_mode_conf);
                manual_mode_conf[6] = 2;
            }
        }
        private void button_manual_mode_state_Click(object sender, EventArgs e)
        {
           
            

            DialogResult mess = MessageBox.Show("确认操作", "危！！！", MessageBoxButtons.YesNo);
            if (mess == DialogResult.No)
                return;
            if (button_manual_mode_state.Text == "工装调试")
            {
                button_manul_made_onHV.Enabled = false;
                button_manual_mode_state.Text = "退出工装调试";
                pictureBox_AIRP.Enabled = true;//显示开关按钮
                pictureBox_AIRN.Enabled = true;
                pictureBox_AIRPRE.Enabled = true;
                pictureBox_Fans.Enabled = true;
                pictureBox_Error.Enabled = true;
                //发送使能工装指令，同时关闭所有的继电器
                //byte[] manual_mode_conf = new byte[8] { 2, 2, 2, 2, 2, 1, 2, 0 };
                manual_mode_conf[0] = 2;
                manual_mode_conf[1] = 2;
                manual_mode_conf[2] = 2;
                manual_mode_conf[3] = 2;
                manual_mode_conf[4] = 2;
                manual_mode_conf[5] = 1;
                manual_mode_conf[6] = 2;
                manual_mode_conf[7] = 0;
                CAN.Can_Send(0x150, manual_mode_conf);

            }
            else
            {
                button_manul_made_onHV.Enabled = true;
                button_manual_mode_state.Text = "工装调试";
                pictureBox_AIRP.Enabled = false;
                pictureBox_AIRN.Enabled = false;
                pictureBox_AIRPRE.Enabled = false;
                pictureBox_Fans.Enabled = false;
                pictureBox_Error.Enabled = false;
                //恢复页面至初始化
                SW_AIRP = false;
                pictureBox_AIRP.Image = Properties.Resources.按钮关32;
                SW_AIRN = false;
                pictureBox_AIRN.Image = Properties.Resources.按钮关32;
                SW_AIRPRE = false;
                pictureBox_AIRPRE.Image = Properties.Resources.按钮关32;
                SW_Error = false;
                pictureBox_Error.Image = Properties.Resources.按钮关32;
                SW_Fans = false;
                pictureBox_Fans.Image = Properties.Resources.按钮关32;
                //退出工装时关闭所有继电器
                //发送退出工装指令
                manual_mode_conf[0] = 2;
                manual_mode_conf[1] = 2;
                manual_mode_conf[2] = 2;
                manual_mode_conf[3] = 2;
                manual_mode_conf[4] = 2;
                manual_mode_conf[5] = 2;
                manual_mode_conf[6] = 2;
                manual_mode_conf[7] = 0;
                CAN.Can_Send(0x150, manual_mode_conf);
            }
        }
        
    }
}

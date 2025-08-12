using DevExpress.XtraEditors;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Threading;

namespace BMS_E_UpperComputer
{
    public partial class Threshold_Value1 : DevExpress.XtraEditors.XtraUserControl
    {
        
        
        private bool button_set_state;
        public Threshold_Value1()
        {
            InitializeComponent();
        }
        System.Windows.Forms.TextBox[,] textbox_setting_data = new System.Windows.Forms.TextBox[4, 26];//二维数组
        private void Threshold_Value_Load(object sender, EventArgs e)
        {
            
        }
        public void Threshold_Value_setting()
        {
            //第一列
            textbox_setting_data[0, 0] = this.textbox_setting_data00;
            textbox_setting_data[0, 1] = textbox_setting_data01;
            textbox_setting_data[0, 2] = textbox_setting_data02;
            textbox_setting_data[0, 3] = textbox_setting_data03;
            textbox_setting_data[0, 4] = textbox_setting_data04;
            textbox_setting_data[0, 5] = textbox_setting_data05;
            textbox_setting_data[0, 6] = textbox_setting_data06;
            textbox_setting_data[0, 7] = textbox_setting_data07;
            textbox_setting_data[0, 8] = textbox_setting_data08;
            textbox_setting_data[0, 9] = textbox_setting_data09;
            textbox_setting_data[0, 10] = textbox_setting_data010;
            textbox_setting_data[0, 11] = textbox_setting_data011;
            textbox_setting_data[0, 12] = textbox_setting_data012;
            textbox_setting_data[0, 13] = textbox_setting_data013;
            textbox_setting_data[0, 14] = textbox_setting_data014;
            textbox_setting_data[0, 15] = textbox_setting_data015;
            textbox_setting_data[0, 16] = textbox_setting_data016;
            textbox_setting_data[0, 17] = textbox_setting_data017;
            textbox_setting_data[0, 18] = textbox_setting_data018;
            textbox_setting_data[0, 19] = textbox_setting_data019;
            textbox_setting_data[0, 20] = textbox_setting_data020;
            textbox_setting_data[0, 21] = textbox_setting_data021;
            textbox_setting_data[0, 22] = textbox_setting_data022;
            textbox_setting_data[0, 23] = textbox_setting_data023;
            textbox_setting_data[0, 24] = textbox_setting_data024;
            textbox_setting_data[0, 25] = textbox_setting_data025;
            //第二列
            textbox_setting_data[1, 0] = textbox_setting_data10;
            textbox_setting_data[1, 1] = textbox_setting_data11;
            textbox_setting_data[1, 2] = textbox_setting_data12;
            textbox_setting_data[1, 3] = textbox_setting_data13;
            textbox_setting_data[1, 4] = textbox_setting_data14;
            textbox_setting_data[1, 5] = textbox_setting_data15;
            textbox_setting_data[1, 6] = textbox_setting_data16;
            textbox_setting_data[1, 7] = textbox_setting_data17;
            textbox_setting_data[1, 8] = textbox_setting_data18;
            textbox_setting_data[1, 9] = textbox_setting_data19;
            textbox_setting_data[1, 10] = textbox_setting_data110;
            textbox_setting_data[1, 11] = textbox_setting_data111;
            textbox_setting_data[1, 12] = textbox_setting_data112;
            textbox_setting_data[1, 13] = textbox_setting_data113;
            textbox_setting_data[1, 14] = textbox_setting_data114;
            textbox_setting_data[1, 15] = textbox_setting_data115;
            textbox_setting_data[1, 16] = textbox_setting_data116;
            textbox_setting_data[1, 17] = textbox_setting_data117;
            textbox_setting_data[1, 18] = textbox_setting_data118;
            textbox_setting_data[1, 19] = textbox_setting_data119;
            textbox_setting_data[1, 20] = textbox_setting_data120;
            textbox_setting_data[1, 21] = textbox_setting_data121;
            textbox_setting_data[1, 22] = textbox_setting_data122;
            textbox_setting_data[1, 23] = textbox_setting_data123;
            textbox_setting_data[1, 24] = textbox_setting_data124;
            textbox_setting_data[1, 25] = textbox_setting_data125;
            //第三列
            textbox_setting_data[2, 0] = textbox_setting_data20;
            textbox_setting_data[2, 1] = textbox_setting_data21;
            textbox_setting_data[2, 2] = textbox_setting_data22;
            textbox_setting_data[2, 3] = textbox_setting_data23;
            textbox_setting_data[2, 4] = textbox_setting_data24;
            textbox_setting_data[2, 5] = textbox_setting_data25;
            textbox_setting_data[2, 6] = textbox_setting_data26;
            textbox_setting_data[2, 7] = textbox_setting_data27;
            textbox_setting_data[2, 8] = textbox_setting_data28;
            textbox_setting_data[2, 9] = textbox_setting_data29;
            textbox_setting_data[2, 10] = textbox_setting_data210;
            textbox_setting_data[2, 11] = textbox_setting_data211;
            textbox_setting_data[2, 12] = textbox_setting_data212;
            textbox_setting_data[2, 13] = textbox_setting_data213;
            textbox_setting_data[2, 14] = textbox_setting_data214;
            textbox_setting_data[2, 15] = textbox_setting_data215;
            textbox_setting_data[2, 16] = textbox_setting_data216;
            textbox_setting_data[2, 17] = textbox_setting_data217;
            textbox_setting_data[2, 18] = textbox_setting_data218;
            textbox_setting_data[2, 19] = textbox_setting_data219;
            textbox_setting_data[2, 20] = textbox_setting_data220;
            textbox_setting_data[2, 21] = textbox_setting_data221;
            textbox_setting_data[2, 22] = textbox_setting_data222;
            textbox_setting_data[2, 23] = textbox_setting_data223;
            textbox_setting_data[2, 24] = textbox_setting_data224;
            textbox_setting_data[2, 25] = textbox_setting_data225;
            //第四列
            textbox_setting_data[3, 0] = textbox_setting_data30;
            textbox_setting_data[3, 1] = textbox_setting_data31;
            textbox_setting_data[3, 2] = textbox_setting_data32;
            textbox_setting_data[3, 3] = textbox_setting_data33;
            textbox_setting_data[3, 4] = textbox_setting_data34;
            textbox_setting_data[3, 5] = textbox_setting_data35;
            textbox_setting_data[3, 6] = textbox_setting_data36;
            textbox_setting_data[3, 7] = textbox_setting_data37;
            textbox_setting_data[3, 8] = textbox_setting_data38;
            textbox_setting_data[3, 9] = textbox_setting_data39;
            textbox_setting_data[3, 10] = textbox_setting_data310;
            textbox_setting_data[3, 11] = textbox_setting_data311;
            textbox_setting_data[3, 12] = textbox_setting_data312;
            textbox_setting_data[3, 13] = textbox_setting_data313;
            textbox_setting_data[3, 14] = textbox_setting_data314;
            textbox_setting_data[3, 15] = textbox_setting_data315;
            textbox_setting_data[3, 16] = textbox_setting_data316;
            textbox_setting_data[3, 17] = textbox_setting_data317;
            textbox_setting_data[3, 18] = textbox_setting_data318;
            textbox_setting_data[3, 19] = textbox_setting_data319;
            textbox_setting_data[3, 20] = textbox_setting_data320;
            textbox_setting_data[3, 21] = textbox_setting_data321;
            textbox_setting_data[3, 22] = textbox_setting_data322;
            textbox_setting_data[3, 23] = textbox_setting_data323;
            textbox_setting_data[3, 24] = textbox_setting_data324;
            textbox_setting_data[3, 25] = textbox_setting_data325;


        }//把所有的阈值框写入控件数组
        unsafe public void Threshold_Value_Refresh()
        {
            
            for (int row = 0; row < 26; row++)
            {
                for (int column = 0; column < 4; column++)
                {
                    //阈值设置文本
                    if (row <= 8)
                    {
                        fixed (UInt16* pt = &DATA.Threshold_value.OTV_LV1)
                        {
                            textbox_setting_data[column, row].Text = (*(pt + 4 * row + column)).ToString();
                        }
                    }
                    else if (row <= 16)
                    {
                        fixed (byte* pt = &DATA.Threshold_value.Cell_OT_LV1)
                        {
                            textbox_setting_data[column, row].Text = (*(pt + 4 * (row - 9) + column)).ToString();
                        }
                    }
                    else if (row <= 24)
                    {
                        fixed (byte* pt = &DATA.Threshold_value.Fans_Start_OT)
                        {
                            textbox_setting_data[column, row].Text = (*(pt + row - 17)).ToString();
                        }
                    }

                }
            }
        }//更新所有的阈值信息

        unsafe private void button_setting_reset_Click(object sender, EventArgs e)
        {
            Threshold_Value_setting();
            //失能阈值文本框
            for (int row = 0; row < 26; row++)
            {
                for (int column = 0; column < 4; column++)
                {
                    textbox_setting_data[column, row].Enabled = false;
                }
            }
            //将使能按钮恢复默认状态
            button_setting_set.Text = "设置使能";
            button_set_state = false;
            //发送阈值请求指令至BMS
            byte[] threshold_conf = new byte[8] { 0, 0, 0, 0, 0, 0, 0, 0 };
            CAN.Can_Send(0x14e, threshold_conf);
            //更新阈值
            Threshold_Value_Refresh();
        }

        unsafe private void button_setting_set_Click(object sender, EventArgs e)
        {
            Threshold_Value_setting();
            DialogResult mess = MessageBox.Show("请确认操作", "危！！！", MessageBoxButtons.YesNo);
            if (mess == DialogResult.No)
                return;
            if (button_set_state == false)
            {
                button_setting_set.Text = "写入阈值";
                //更改开关判断变量
                button_set_state = true;
                //使能阈值文本框
                for (int row = 0; row < 26; row++)
                {
                    for (int column = 0; column < 4; column++)
                    {
                        textbox_setting_data[column, row].Enabled = true;
                    }
                }
            }
            else
            {
                button_setting_set.Text = "设置使能";
                //更改开关判断变量
                button_set_state = false;
                //失能阈值文本框
                for (int row = 0; row < 26; row++)
                {
                    for (int column = 0; column < 4; column++)
                    {
                        textbox_setting_data[column, row].Enabled = false;
                    }
                }
                //向ECU写入参数
                for (int row = 0; row < 26; row++)
                {
                    for (int column = 0; column < 4; column++)
                    {
                        //阈值设置文本
                        if (row <= 8)
                        {
                            fixed (UInt16* pt = &DATA.Threshold_value.OTV_LV1)
                            {
                                try
                                {
                                    (*(pt + 4 * row + column)) = Convert.ToUInt16(textbox_setting_data[column, row].Text);
                                }
                                catch (System.FormatException ex)
                                {
                                    ;
                                }

                            }
                        }
                        else if (row <= 16)
                        {
                            fixed (byte* pt = &DATA.Threshold_value.Cell_OT_LV1)
                            {
                                try
                                {
                                    (*(pt + 4 * (row - 9) + column)) = Convert.ToByte(textbox_setting_data[column, row].Text);
                                }
                                catch (System.FormatException ex)
                                {
                                    ;
                                }

                            }
                        }


                    }
                    if (row <= 24 && row >= 17)
                    {
                        fixed (byte* pt = &DATA.Threshold_value.Fans_Start_OT)
                        {
                            try
                            {
                                (*(pt + (row - 17))) = Convert.ToByte(textbox_setting_data[0, row].Text);
                            }
                            catch (System.FormatException ex)
                            {
                                ;
                            }

                        }
                    }
                }
                fixed (ushort* pt = &DATA.Threshold_value.OTV_LV1)
                {

                    //0x140-0x14d
                    byte[] threshold_data = new byte[8];
                    for (UInt16 threshold_id = 0x140; threshold_id <= 0x14d; threshold_id++)
                    {
                        for (int count = 0; count < 8; count++)
                        {
                            threshold_data[count] = *((byte*)pt + (threshold_id - 0x140) * 8 + count);

                        }
                        CAN.Can_Send(threshold_id, threshold_data);
                    }


                }
            }
        }

        private void button1_init_threshold_Click(object sender, EventArgs e)//初始化阈值
        {
            //发送阈值请求指令至BMS
            byte[] threshold_sign = new byte[8] { 0, 0, 0, 0, 0, 0, 0, 0 };
            CAN.Can_Send(0x101, threshold_sign);
            Thread.Sleep(100);
            Threshold_Value_Refresh();
        }


    }
}

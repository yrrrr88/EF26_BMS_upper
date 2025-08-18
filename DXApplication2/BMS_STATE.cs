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
using System.IO;



namespace BMS_E_UpperComputer
{
    public partial class BMS_STATE : DevExpress.XtraEditors.XtraUserControl
    {
        //全局变量定义//EF25
        public int[] start_and_end = new int[158];//电压断线信息标志位，前面是96个单体电压断线标志位，后面6个是模组断线标志位
        //EF25 140+14=154，原152=144+8
        public int[] start_and_end_tem = new int[72];//温度断线标志位，共采集36个当体温度//EF25，原48
        public int[] alarm_judge = new int[18];//告警标志位，用来不重复写入告警信息
        //public int s_e_count = 0;
        public int[] Fault_shielding_bit = new int[64];//故障屏蔽位数组，只用到了前面19个位,用来调试的时候屏蔽不想要发生的故障
        public static string username = System.Environment.UserName;//获取使用电脑的用户名，是告警日志的保存路径
        public string file_path = "C:\\Users\\" + username + "\\Desktop\\告警日志_" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".txt";//看你的桌面地址是哪一个就把下面的复制上去
        //private StreamWriter Offline_data = new StreamWriter(@file_path);
        // "C:\\Users\\" +username + "\\Desktop\\告警日志_"+DateTime.Now.ToString("yyyyMMddHHmmss")+".txt"//一般是这个桌面地址
        //"D:" + "\\桌面\\告警日志_"+DateTime.Now.ToString("yyyyMMddHHmmss")+".txt"
        //按位与常量
        int OV_mute = 1 << 0;
        int UV_mute = 1 << 1;
        int OT_mute = 1 << 2;
        int UT_mute = 1 << 3;
        int Vol_Openwires_mute = 1 << 4;
        int Temp_Openwires_mute = 1 << 5;
        int ODV_mute = 1 << 6;
        int ODT_mute = 1 << 7;
        int StaticDischarge_OC_mute = 1 << 8;
        int StaticCharge_OC_mute = 1 << 9;
        int Chargemachine_Error_mute = 1 << 10;
        int IMD_Error_mute = 1 << 11;
        int Hall_Openwires_mute = 1 << 12;
        int Hall_Error_mute = 1<<13;
        int Daisy_Openwires_mute = 1 << 14;
        int Precharge_Fail_mute = 1 << 15;
        int Relay_Error_mute = 1 << 16;
        int Vol_Error_mute = 1 << 17;
        int Openwire_Vol_mute = 1 << 18;   //电池断线检测,第十三位检测C0断线,位从小到大按照MODULE1-6排列
        int Openwire_Temp_mute = 1 << 19;  //温度采样线断线检测,其实只有36位,多出了4位
        static int count_vol = 152;
        static int count_tem = 48;

        //int 64位



        public BMS_STATE()
        {
            InitializeComponent();
        }

        

        private void BMS_STATE_Load(object sender, EventArgs e)
        {
            //设置了发送自动上高压的指令间隔
            textBox_order1.Text = Convert.ToString(1000); //工装到主负
            textBox_order2.Text = Convert.ToString(1000); //主负到预充
            textBox_order3.Text = Convert.ToString(5000); //预充到主正
            textBox_order4.Text = Convert.ToString(1000); //主正到工装

        }

        private void timer_refresh_Tick(object sender, EventArgs e)
        {
            Refresh_BMS_State();//更新BMS状态信息
            Refresh_Alarm_State();//更新告警信息
            Refresh_OC();//更新断线信息
            Refresh_error_mute();//告警状态屏蔽位，用于扫描主控板内的屏蔽位并在上位机做出相应改变
            Refresh_Cell_State();//单体极值状态更新
           // this.Refresh_Realy_State();
            //this.Refresh_Charge_State();
        }
        private void Refresh_error_mute()//根据ECUl里面的屏蔽位，时刻刷新原点标志的状态
        {
            if ((DATA.Alarm_state.error_mute & OV_mute) == 0) label_OV_judge.ForeColor = Color.White;
            else label_OV_judge.ForeColor = Color.Red;
            if ((DATA.Alarm_state.error_mute & UV_mute) == 0) label_UV_judge.ForeColor = Color.White;
            else label_UV_judge.ForeColor = Color.Red;
            if ((DATA.Alarm_state.error_mute & OT_mute) == 0) label_OT_judge.ForeColor = Color.White;
            else label_OT_judge.ForeColor = Color.Red;
            if ((DATA.Alarm_state.error_mute & UT_mute) == 0) label_UT_judge.ForeColor = Color.White;
            else label_UT_judge.ForeColor = Color.Red;
            if ((DATA.Alarm_state.error_mute & Vol_Openwires_mute) == 0) label_Vol_Openwires_judge.ForeColor = Color.White;
            else label_Vol_Openwires_judge.ForeColor = Color.Red;
            if ((DATA.Alarm_state.error_mute & Temp_Openwires_mute) == 0) label_Tem_Openwires_judge.ForeColor = Color.White;
            else label_Tem_Openwires_judge.ForeColor = Color.Red;
            if ((DATA.Alarm_state.error_mute & ODV_mute) == 0) label_ODV_judge.ForeColor = Color.White;
            else label_ODV_judge.ForeColor = Color.Red;
            if ((DATA.Alarm_state.error_mute & ODT_mute) == 0) label_ODT_judge.ForeColor = Color.White;
            else label_ODT_judge.ForeColor = Color.Red;
            if ((DATA.Alarm_state.error_mute & StaticDischarge_OC_mute) == 0) label_StaticDischarge_OC_judge.ForeColor = Color.White;
            else label_StaticDischarge_OC_judge.ForeColor = Color.Red;
            if ((DATA.Alarm_state.error_mute & StaticCharge_OC_mute) == 0) label_StaticCharge_OC_judge.ForeColor = Color.White;
            else label_StaticCharge_OC_judge.ForeColor = Color.Red;
            if ((DATA.Alarm_state.error_mute & Chargemachine_Error_mute) == 0) label_Chargemachine_Error_judge.ForeColor = Color.White;
            else label_Chargemachine_Error_judge.ForeColor = Color.Red;
            if ((DATA.Alarm_state.error_mute & IMD_Error_mute) == 0) label_IMD_Error_judge.ForeColor = Color.White;
            else label_IMD_Error_judge.ForeColor = Color.Red;
            if ((DATA.Alarm_state.error_mute & Hall_Openwires_mute) == 0) label_Hall_Openwires_judge.ForeColor = Color.White;
            else label_Hall_Openwires_judge.ForeColor = Color.Red;
            //if ((DATA.Alarm_state.error_mute & Hall_Error_mute) == 0) label_Hall_Error_judge.ForeColor = Color.White;
            //else label_Hall_Error_judge.ForeColor = Color.Red;
            if ((DATA.Alarm_state.error_mute & Daisy_Openwires_mute) == 0) label_Daisy_Openwires_judge.ForeColor = Color.White;
            else label_Daisy_Openwires_judge.ForeColor = Color.Red;
            if ((DATA.Alarm_state.error_mute & Precharge_Fail_mute) == 0) label_Precharge_Fail_judge.ForeColor = Color.White;
            else label_Precharge_Fail_judge.ForeColor = Color.Red;
            if ((DATA.Alarm_state.error_mute & Relay_Error_mute) == 0) label_Relay_Error_judge.ForeColor = Color.White;
            else label_Relay_Error_judge.ForeColor = Color.Red;
            if ((DATA.Alarm_state.error_mute & Vol_Error_mute) == 0) label_Vol_Error_judge.ForeColor = Color.White;
            else label_Vol_Error_judge.ForeColor = Color.Red;
            if ((DATA.Alarm_state.error_mute & Daisy_Openwires_mute) == 0) label_Daisy_Openwires_judge.ForeColor = Color.White;
            else label_Daisy_Openwires_judge.ForeColor = Color.Red;
        }
        private void Refresh_BMS_State()//更新一些BMS的基础状态
        {
            string[] bms_state = new string[11] { "--", "初始化", "自检", "待命", "预充", "运行", "安回断开", "故障", "充电", "充电完成", "工装模式" };
            string[] alarm_lv = new string[5] { "无告警", "一级告警", "二级告警", "三级告警", "四级告警" };
            if (DATA.BMS_state.TotalCurrent >= 0)//保证负数的显示
                label_TotalCurrent.Text = (DATA.BMS_state.TotalCurrent / 1000).ToString() + "." + (DATA.BMS_state.TotalCurrent / 100 % 10).ToString() + "A";
            else
                label_TotalCurrent.Text = "-" + (-DATA.BMS_state.TotalCurrent / 1000).ToString() + "." + (-DATA.BMS_state.TotalCurrent / 100 % 10).ToString() + "A";

            label_TotalVoltage.Text = (DATA.BMS_state.TotalVoltage / 10).ToString() + "." + (DATA.BMS_state.TotalVoltage % 10).ToString() + "V";
            label_TotalVoltage_cal.Text = (DATA.BMS_state.TotalVoltage_cal / 10).ToString() + "." + (DATA.BMS_state.TotalVoltage_cal % 10).ToString() + "V";
            label_PrechargeVoltage.Text = (DATA.BMS_state.PrechargeVoltage / 10).ToString() + "." + (DATA.BMS_state.PrechargeVoltage % 10).ToString() + "V";

            uiBattery_SOC.Power = DATA.BMS_state.SOC / 10;
            label_SOC.Text = (DATA.BMS_state.SOC / 10).ToString() + "." + (DATA.BMS_state.SOC % 10).ToString() + "％";
            try
            {
                label_State.Text = bms_state[DATA.BMS_state.State];
            }
            catch (IndexOutOfRangeException ex)
            {
                label_State.Text = "数据错误";
            }
            label_RTC_time.Text = DATA.BMS_state.RTC_time.ToString() + "ms";//下电时间，没有用上
            label_Power.Text = (DATA.BMS_state.TotalCurrent * DATA.BMS_state.TotalVoltage / 10 / 1000 / 1000).ToString() + "." + (DATA.BMS_state.TotalCurrent * DATA.BMS_state.TotalVoltage / 10 / 1000 / 100 % 10).ToString() + "kW";//SOC

        }
        private void Refresh_Alarm_State()//更新报警信息
        {

            string[] alarm_lv = new string[5] { "无告警", "一级告警", "二级告警", "三级告警", "四级告警" };

            string[] name = new string[18]{"OV","UV", "OT", "UT", "Vol_Openwires", "Tem_Openwires", "ODV", "ODT", "StaticDischarge_OC", "StaticCharge_OC",
                                    "TransientDischarge_OC", "TransientCharge_OC", "Hall_Openwires", "Hall_Error", "Daisy_Openwires", "Precharge_Fail",
                                    "Relay_Error", "Vol_Error" };
            try
            {
                label_OV.Text = alarm_lv[DATA.Alarm_state.OV];//更新报警信息
                if (DATA.Alarm_state.OV != 0 && alarm_judge[0]==0)//将新的报警信息写入报警日志里面
                {
                    alarm_judge[0] = 1;
                    using (System.IO.StreamWriter file = new System.IO.StreamWriter(file_path, true))
                    {

                        file.WriteLine(DateTime.Now.ToString("yyyy:MM:dd:HH:mm:ss  ") + "单体过压" + alarm_lv[DATA.Alarm_state.OV]);// 直接追加文件末尾，换行


                    }

                }
                if(alarm_judge[0] == 1)
                {
                    if (DATA.Alarm_state.OV == 0)
                    {
                        alarm_judge[0] = 0;
                    }
                }
               
                label_UV.Text = alarm_lv[DATA.Alarm_state.UV];
                if (DATA.Alarm_state.UV != 0 && alarm_judge[1] == 0)
                {
                    alarm_judge[1] = 1;
                    using (System.IO.StreamWriter file = new System.IO.StreamWriter(file_path, true))
                    {

                        file.WriteLine(DateTime.Now.ToString("yyyy:MM:dd:HH:mm:ss  ") + "单体欠压" + alarm_lv[DATA.Alarm_state.UV]);// 直接追加文件末尾，换行


                    }

                }
                if (alarm_judge[1] == 1)
                {
                    if (DATA.Alarm_state.UV == 0)
                    {
                        alarm_judge[1] = 0;
                    }
                }

                label_OT.Text = alarm_lv[DATA.Alarm_state.OT];
                if (DATA.Alarm_state.OT != 0 && alarm_judge[2] == 0)
                {
                    alarm_judge[2] = 1;
                    using (System.IO.StreamWriter file = new System.IO.StreamWriter(file_path, true))
                    {

                        file.WriteLine(DateTime.Now.ToString("yyyy:MM:dd:HH:mm:ss  ") + "电池过温" + alarm_lv[DATA.Alarm_state.OT]);// 直接追加文件末尾，换行


                    }

                }
                if (alarm_judge[2] == 1)
                {
                    if (DATA.Alarm_state.OT == 0)
                    {
                        alarm_judge[2] = 0;
                    }
                }
                label_UT.Text = alarm_lv[DATA.Alarm_state.UT];
                if (DATA.Alarm_state.UT != 0 && alarm_judge[3] == 0)
                {
                    alarm_judge[3] = 1;
                    using (System.IO.StreamWriter file = new System.IO.StreamWriter(file_path, true))
                    {

                        file.WriteLine(DateTime.Now.ToString("yyyy:MM:dd:HH:mm:ss  ") + "电池低温" + alarm_lv[DATA.Alarm_state.UT]);// 直接追加文件末尾，换行


                    }

                }
                if (alarm_judge[3] == 1)
                {
                    if (DATA.Alarm_state.UT == 0)
                    {
                        alarm_judge[3] = 0;
                    }
                }
                label_Vol_Openwires.Text = alarm_lv[DATA.Alarm_state.Vol_Openwires];
                if (DATA.Alarm_state.Vol_Openwires != 0 && alarm_judge[4] == 0)
                {
                    alarm_judge[4] = 1;
                    using (System.IO.StreamWriter file = new System.IO.StreamWriter(file_path, true))
                    {

                        file.WriteLine(DateTime.Now.ToString("yyyy:MM:dd:HH:mm:ss  ") + "电压断线" + alarm_lv[DATA.Alarm_state.Vol_Openwires]);// 直接追加文件末尾，换行


                    }

                }
                if (alarm_judge[4] == 1)
                {
                    if (DATA.Alarm_state.Vol_Openwires == 0)
                    {
                        alarm_judge[4] = 0;
                    }
                }
                label_Tem_Openwires.Text = alarm_lv[DATA.Alarm_state.Tem_Openwires];
                if (DATA.Alarm_state.Tem_Openwires != 0 && alarm_judge[5] == 0)
                {
                    alarm_judge[5] = 1;
                    using (System.IO.StreamWriter file = new System.IO.StreamWriter(file_path, true))
                    {

                        file.WriteLine(DateTime.Now.ToString("yyyy:MM:dd:HH:mm:ss  ") + "温度断线" + alarm_lv[DATA.Alarm_state.Tem_Openwires]);// 直接追加文件末尾，换行


                    }

                }
                if (alarm_judge[5] == 1)
                {
                    if (DATA.Alarm_state.Tem_Openwires == 0)
                    {
                        alarm_judge[5] = 0;
                    }
                }
                label_ODV.Text = alarm_lv[DATA.Alarm_state.ODV];
                if (DATA.Alarm_state.ODV != 0 && alarm_judge[6] == 0)
                {
                    alarm_judge[6] = 1;
                    using (System.IO.StreamWriter file = new System.IO.StreamWriter(file_path, true))
                    {

                        file.WriteLine(DateTime.Now.ToString("yyyy:MM:dd:HH:mm:ss  ") + "压差过大" + alarm_lv[DATA.Alarm_state.ODV]);// 直接追加文件末尾，换行


                    }

                }
                if (alarm_judge[6] == 1)
                {
                    if (DATA.Alarm_state.ODV == 0)
                    {
                        alarm_judge[6] = 0;
                    }
                }
                label_ODT.Text = alarm_lv[DATA.Alarm_state.ODT];
                if (DATA.Alarm_state.ODT != 0 && alarm_judge[7] == 0)
                {
                    alarm_judge[7] = 1;
                    using (System.IO.StreamWriter file = new System.IO.StreamWriter(file_path, true))
                    {

                        file.WriteLine(DateTime.Now.ToString("yyyy:MM:dd:HH:mm:ss  ") + "温差过大" + alarm_lv[DATA.Alarm_state.ODT]);// 直接追加文件末尾，换行


                    }

                }
                if (alarm_judge[7] == 1)
                {
                    if (DATA.Alarm_state.ODT == 0)
                    {
                        alarm_judge[7] = 0;
                    }
                }
                label_Chargemachine_Error.Text = alarm_lv[DATA.Alarm_state.Chargemachine_Error];
                if (DATA.Alarm_state.Chargemachine_Error != 0 && alarm_judge[8] == 0)
                {
                    alarm_judge[8] = 1;
                    using (System.IO.StreamWriter file = new System.IO.StreamWriter(file_path, true))
                    {

                        file.WriteLine(DateTime.Now.ToString("yyyy:MM:dd:HH:mm:ss  ") + "充电机故障" + alarm_lv[DATA.Alarm_state.Chargemachine_Error]);// 直接追加文件末尾，换行


                    }

                }
                if (alarm_judge[8] == 1)
                {
                    if (DATA.Alarm_state.Chargemachine_Error == 0)
                    {
                        alarm_judge[8] = 0;
                    }
                }
                label_IMD_Error.Text = alarm_lv[DATA.Alarm_state.IMD_Error];
                if (DATA.Alarm_state.IMD_Error != 0 && alarm_judge[9] == 0)
                {
                    alarm_judge[9] = 1;
                    using (System.IO.StreamWriter file = new System.IO.StreamWriter(file_path, true))
                    {

                        file.WriteLine(DateTime.Now.ToString("yyyy:MM:dd:HH:mm:ss  ") + "IMD接地故障" + alarm_lv[DATA.Alarm_state.IMD_Error]);// 直接追加文件末尾，换行


                    }

                }
                if (alarm_judge[9] == 1)
                {
                    if (DATA.Alarm_state.IMD_Error == 0)
                    {
                        alarm_judge[9] = 0;
                    }
                }
                label_Hall_Openwires.Text = alarm_lv[DATA.Alarm_state.Hall_Openwires];
                if (DATA.Alarm_state.Hall_Openwires != 0 && alarm_judge[10] == 0)
                {
                    alarm_judge[10] = 1;
                    using (System.IO.StreamWriter file = new System.IO.StreamWriter(file_path, true))
                    {

                        file.WriteLine(DateTime.Now.ToString("yyyy:MM:dd:HH:mm:ss  ") + "霍尔断线" + alarm_lv[DATA.Alarm_state.Hall_Openwires]);// 直接追加文件末尾，换行


                    }

                }
                if (alarm_judge[10] == 1)
                {
                    if (DATA.Alarm_state.Hall_Openwires == 0)
                    {
                        alarm_judge[10] = 0;
                    }
                }
                label_Daisy_Openwires.Text = alarm_lv[DATA.Alarm_state.Daisy_Openwires];
                if (DATA.Alarm_state.Daisy_Openwires != 0 && alarm_judge[11] == 0)
                {
                    alarm_judge[11] = 1;
                    using (System.IO.StreamWriter file = new System.IO.StreamWriter(file_path, true))
                    {

                        file.WriteLine(DateTime.Now.ToString("yyyy:MM:dd:HH:mm:ss  ") + "采集板断线" + alarm_lv[DATA.Alarm_state.Daisy_Openwires]);// 直接追加文件末尾，换行


                    }

                }
                if (alarm_judge[11] == 1)
                {
                    if (DATA.Alarm_state.Daisy_Openwires == 0)
                    {
                        alarm_judge[11] = 0;
                    }
                }
                label_Precharge_Fail.Text = alarm_lv[DATA.Alarm_state.Precharge_Fail];
                if (DATA.Alarm_state.Precharge_Fail != 0 && alarm_judge[12] == 0)
                {
                    alarm_judge[12] = 1;
                    using (System.IO.StreamWriter file = new System.IO.StreamWriter(file_path, true))
                    {

                        file.WriteLine(DateTime.Now.ToString("yyyy:MM:dd:HH:mm:ss  ") + "预充失败" + alarm_lv[DATA.Alarm_state.Precharge_Fail]);// 直接追加文件末尾，换行


                    }

                }
                if (alarm_judge[12] == 1)
                {
                    if (DATA.Alarm_state.Precharge_Fail == 0)
                    {
                        alarm_judge[12] = 0;
                    }
                }
                label_Vol_Error.Text = alarm_lv[DATA.Alarm_state.Vol_Error];
                if (DATA.Alarm_state.Vol_Error != 0 && alarm_judge[13] == 0)
                {
                    alarm_judge[13] = 1;
                    using (System.IO.StreamWriter file = new System.IO.StreamWriter(file_path, true))
                    {

                        file.WriteLine(DateTime.Now.ToString("yyyy:MM:dd:HH:mm:ss  ") + "高压异常" + alarm_lv[DATA.Alarm_state.Vol_Error]);// 直接追加文件末尾，换行


                    }

                }
                if (alarm_judge[13] == 1)
                {
                    if (DATA.Alarm_state.Vol_Error == 0)
                    {
                        alarm_judge[13] = 0;
                    }
                }
                label_Relay_Error.Text = alarm_lv[DATA.Alarm_state.Relay_Error];
                if (DATA.Alarm_state.Relay_Error != 0 && alarm_judge[14] == 0)
                {
                    alarm_judge[14] = 1;
                    using (System.IO.StreamWriter file = new System.IO.StreamWriter(file_path, true))
                    {

                        file.WriteLine(DateTime.Now.ToString("yyyy:MM:dd:HH:mm:ss  ") + "单体过压" + alarm_lv[DATA.Alarm_state.Relay_Error]);// 直接追加文件末尾，换行


                    }

                }
                if (alarm_judge[14] == 1)
                {
                    if (DATA.Alarm_state.Relay_Error == 0)
                    {
                        alarm_judge[14] = 0;
                    }
                }

                label_StaticDischarge_OC.Text = alarm_lv[DATA.Alarm_state.StaticDischarge_OC];
                if (DATA.Alarm_state.StaticDischarge_OC != 0 && alarm_judge[15] == 0)
                {
                    alarm_judge[15] = 1;
                    using (System.IO.StreamWriter file = new System.IO.StreamWriter(file_path, true))
                    {

                        file.WriteLine(DateTime.Now.ToString("yyyy:MM:dd:HH:mm:ss  ") + "放电过流" + alarm_lv[DATA.Alarm_state.StaticDischarge_OC]);// 直接追加文件末尾，换行


                    }

                }
                if (alarm_judge[15] == 1)
                {
                    if (DATA.Alarm_state.StaticDischarge_OC == 0)
                    {
                        alarm_judge[15] = 0;
                    }
                }
                label_StaticCharge_OC.Text = alarm_lv[DATA.Alarm_state.StaticCharge_OC];
                if (DATA.Alarm_state.StaticCharge_OC != 0 && alarm_judge[16] == 0)
                {
                    alarm_judge[16] = 1;
                    using (System.IO.StreamWriter file = new System.IO.StreamWriter(file_path, true))
                    {

                        file.WriteLine(DateTime.Now.ToString("yyyy:MM:dd:HH:mm:ss  ") + "充电过流" + alarm_lv[DATA.Alarm_state.StaticCharge_OC]);// 直接追加文件末尾，换行


                    }

                }
                if (alarm_judge[16] == 1)
                {
                    if (DATA.Alarm_state.StaticCharge_OC == 0)
                    {
                        alarm_judge[16] = 0;
                    }
                }


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }
        /*private void Refresh_Realy_State()
        {
            string[] state = new string[4] { "--", "开启", "关闭", "断线" };
            label_AIRP_State.Text = state[DATA.Relay_state.AIRP_State];
            label_AIRN_State.Text = state[DATA.Relay_state.AIRN_State];
            label_AIRPRE_State.Text = state[DATA.Relay_state.AIRPRE_State];
            label_Fans_State.Text = state[DATA.Relay_state.Fans_State];
        }*/

        /*private void Refresh_Charge_State()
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
        }*/
        
        
        private void Refresh_OC()//更新断线信息
        {
            if (DATA.Model == 1)
            {
                count_vol = 152;
                count_tem = 48; //AF25
            }
            else if (DATA.Model == 2)
            {
                count_vol = 158;
                count_tem = 70; //EF25
            }
            for (int count = 0; count < count_vol; count++)//96+6=102,前面是96片电芯主正的断线标志位，后面是六个模组的主负断线标志位//EF25 144+14=158，原152=144+8
                {
                    if (((DATA.Alarm_state.Openwire_Vol[count / 8] & (1 << (count % 8))) != 0) && count < 144 && start_and_end[count] == 0)//EF25，原count144
                    {
                        start_and_end[count] = 1;
                        listBox_OC.Items.Add("单体" + count + "电压采集断线" + DateTime.Now.ToString("yyyy:MM:dd:HH:mm:ss  "));
                        //Offline_data.WriteLine(DateTime.Now.ToString("yyyy:MM:dd:HH:mm:ss  ") + "单体" + count + "电压采集断线");
                        using (System.IO.StreamWriter file = new System.IO.StreamWriter(file_path, true))
                        {
                            file.WriteLine("单体" + count + "电压采集断线" + DateTime.Now.ToString("yyyy:MM:dd:HH:mm:ss  "));// 直接追加文件末尾，换行
                        }
                    }
                    if (start_and_end[count] == 1)
                    {
                        if ((DATA.Alarm_state.Openwire_Vol[count / 8] & (1 << count % 8)) == 0)
                            start_and_end[count] = 0;
                    }
                    if (count > count_vol && ((DATA.Alarm_state.Openwire_Vol[count / 8] & (1 << count % 8)) != 0) && start_and_end[count] == 0)
                    {
                        start_and_end[count] = 1;
                        listBox_OC.Items.Add("模组" + count % 8 + "主负断线" + DateTime.Now.ToString("yyyy:MM:dd:HH:mm:ss  "));
                        //Offline_data.WriteLine(DateTime.Now.ToString("yyyy:MM:dd:HH:mm:ss  ") + "模组" + count % 8 + "主负断线");
                        using (System.IO.StreamWriter file = new System.IO.StreamWriter(file_path, true))
                        {
                            file.WriteLine("模组" + count % 8 + "主负断线" + DateTime.Now.ToString("yyyy:MM:dd:HH:mm:ss  "));// 直接追加文件末尾，换行
                        }
                    }

                }
            for (int count = 0; count < count_tem; count++)
            {
                if (((DATA.Alarm_state.Openwire_Tem[count / 8] & (1 << count % 8)) != 0) && start_and_end_tem[count] == 0)
                {
                    start_and_end_tem[count] = 1;
                    listBox_OC.Items.Add("单体温度采集" + count + "断线" + DateTime.Now.ToString("yyyy:MM:dd:HH:mm:ss  "));
                    //Offline_data.WriteLine(DateTime.Now.ToString("yyyy:MM:dd:HH:mm:ss  ") + "单体温度采集" + count % 8 + "断线");
                    using (System.IO.StreamWriter file = new System.IO.StreamWriter(file_path, true))
                    {
                        file.WriteLine("单体温度采集" + count + "断线" + DateTime.Now.ToString("yyyy:MM:dd:HH:mm:ss  "));// 直接追加文件末尾，换行
                    }
                }
                if (start_and_end_tem[count] == 1)
                {
                    if ((DATA.Alarm_state.Openwire_Tem[count / 8] & (1 << (count % 8))) == 0)
                        start_and_end_tem[count] = 0;
                }
            }
        }
        private  void Refresh_Cell_State()//更新极值信息
        {
            label_MaxVol.Text = DATA.Cell_state.MaxVol.ToString()+" mV";
            label_MinVol.Text = DATA.Cell_state.MinVol.ToString() + " mV";
            label_MaxTem.Text = DATA.Cell_state.MaxTem.ToString() + " ℃";
            label_MinTem.Text = DATA.Cell_state.MinTem.ToString() + " ℃";

            label_MaxVol_No.Text = DATA.Cell_state.MaxVol_No.ToString();
            label_MinVol_No.Text = DATA.Cell_state.MinVol_No.ToString();
            label_MaxTem_No.Text = DATA.Cell_state.MaxTem_No.ToString();
            label_MinTem_No.Text = DATA.Cell_state.MinTem_No.ToString();

        }

        private void listBox_Tem_OC_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            listBox_OC.Items.Clear();
            listBox_OC.Items.Add("断线信息：");
           
        }

        private void label_TotalVoltage_Click(object sender, EventArgs e)
        {

        }
        #region//故障屏蔽处理,修改对应颜色以及储存对应的标志位

        private void label_OV_Click(object sender, EventArgs e)
        {
            if (Fault_shielding_bit[0] == 1) 
            {
                Fault_shielding_bit[0] = 0; 
                label_OV.ForeColor = System.Drawing.Color.White; 
            }
            else
            {
                label_OV.ForeColor = System.Drawing.Color.Red;
                Fault_shielding_bit[0] = 1;

            }
            
        }

        private void label_UV_Click(object sender, EventArgs e)
        {
            if (Fault_shielding_bit[1] == 1)
            {
                Fault_shielding_bit[1] = 0;
                label_UV.ForeColor = System.Drawing.Color.White;
            }
            else
            {
                label_UV.ForeColor = System.Drawing.Color.Red;
                Fault_shielding_bit[1] = 1;

            }
        }

        private void label_OT_Click(object sender, EventArgs e)
        {
            if (Fault_shielding_bit[2] == 1)
            {
                Fault_shielding_bit[2] = 0;
                label_OT.ForeColor = System.Drawing.Color.White;
            }
            else
            {
                label_OT.ForeColor = System.Drawing.Color.Red;
                Fault_shielding_bit[2] = 1;

            }
        }

        private void label_UT_Click(object sender, EventArgs e)
        {
            if (Fault_shielding_bit[3] == 1)
            {
                Fault_shielding_bit[3] = 0;
                label_UT.ForeColor = System.Drawing.Color.White;
            }
            else
            {
                label_UT.ForeColor = System.Drawing.Color.Red;
                Fault_shielding_bit[3] = 1;

            }
        }

        private void label_Vol_Openwires_Click(object sender, EventArgs e)
        {
            if (Fault_shielding_bit[4] == 1)
            {
                Fault_shielding_bit[4] = 0;
                label_Vol_Openwires.ForeColor = System.Drawing.Color.White;
            }
            else
            {
                label_Vol_Openwires.ForeColor = System.Drawing.Color.Red;
                Fault_shielding_bit[4] = 1;

            }
        }

        private void label_Tem_Openwires_Click(object sender, EventArgs e)
        {
            if (Fault_shielding_bit[5] == 1)
            {
                Fault_shielding_bit[5] = 0;
                label_Tem_Openwires.ForeColor = System.Drawing.Color.White;
            }
            else
            {
                label_Tem_Openwires.ForeColor = System.Drawing.Color.Red;
                Fault_shielding_bit[5] = 1;

            }
        }

        private void label_ODV_Click(object sender, EventArgs e)
        {
            if (Fault_shielding_bit[6] == 1)
            {
                Fault_shielding_bit[6] = 0;
                label_ODV.ForeColor = System.Drawing.Color.White;
            }
            else
            {
                label_ODV.ForeColor = System.Drawing.Color.Red;
                Fault_shielding_bit[6] = 1;

            }
        }

        private void label_ODT_Click(object sender, EventArgs e)
        {
            if (Fault_shielding_bit[7] == 1)
            {
                Fault_shielding_bit[7] = 0;
                label_ODT.ForeColor = System.Drawing.Color.White;
            }
            else
            {
                label_ODT.ForeColor = System.Drawing.Color.Red;
                Fault_shielding_bit[7] = 1;

            }
        }
        private void label_StaticDischarge_OC_Click(object sender, EventArgs e)
        {
            if (Fault_shielding_bit[8] == 1)
            {
                Fault_shielding_bit[8] = 0;
                label_StaticDischarge_OC.ForeColor = System.Drawing.Color.White;
            }
            else
            {
                label_StaticDischarge_OC.ForeColor = System.Drawing.Color.Red;
                Fault_shielding_bit[8] = 1;

            }
        }

        private void label_StaticCharge_OC_Click(object sender, EventArgs e)
        {
            if (Fault_shielding_bit[9] == 1)
            {
                Fault_shielding_bit[9] = 0;
                label_StaticCharge_OC.ForeColor = System.Drawing.Color.White;
            }
            else
            {
                label_StaticCharge_OC.ForeColor = System.Drawing.Color.Red;
                Fault_shielding_bit[9] = 1;

            }
        }
        private void label_TChargemachine_Error_Click(object sender, EventArgs e)
        {
            if (Fault_shielding_bit[10] == 1)
            {
                Fault_shielding_bit[10] = 0;
                label_Chargemachine_Error.ForeColor = System.Drawing.Color.White;
            }
            else
            {
                label_Chargemachine_Error.ForeColor = System.Drawing.Color.Red;
                Fault_shielding_bit[10] = 1;

            }
        }
        
        private void label_IMD_Error_Click(object sender, EventArgs e)
        {
            if (Fault_shielding_bit[11] == 1)
            {
                Fault_shielding_bit[11] = 0;
                label_IMD_Error.ForeColor = System.Drawing.Color.White;
            }
            else
            {
                label_IMD_Error.ForeColor = System.Drawing.Color.Red;
                Fault_shielding_bit[11] = 1;

            }
        }
        

        private void label_Hall_Openwires_Click(object sender, EventArgs e)
        {
            if (Fault_shielding_bit[12] == 1)
            {
                Fault_shielding_bit[12] = 0;
                label_Hall_Openwires.ForeColor = System.Drawing.Color.White;
            }
            else
            {
                label_Hall_Openwires.ForeColor = System.Drawing.Color.Red;
                Fault_shielding_bit[12] = 1;

            }
        }
        
        private void label_Daisy_Openwires_Click(object sender, EventArgs e)
        {
            if (Fault_shielding_bit[14] == 1)
            {
                Fault_shielding_bit[14] = 0;
                label_Daisy_Openwires.ForeColor = System.Drawing.Color.White;
            }
            else
            {
                label_Daisy_Openwires.ForeColor = System.Drawing.Color.Red;
                Fault_shielding_bit[14] = 1;

            }
        }

        private void label_Precharge_Fail_Click(object sender, EventArgs e)
        {
            if (Fault_shielding_bit[15] == 1)
            {
                Fault_shielding_bit[15] = 0;
                label_Precharge_Fail.ForeColor = System.Drawing.Color.White;
            }
            else
            {
                label_Precharge_Fail.ForeColor = System.Drawing.Color.Red;
                Fault_shielding_bit[15] = 1;

            }

        }
        private void label_Relay_Error_Click(object sender, EventArgs e)
        {
            if (Fault_shielding_bit[16] == 1)
            {
                Fault_shielding_bit[16] = 0;
                label_Relay_Error.ForeColor = System.Drawing.Color.White;
            }
            else
            {
                label_Relay_Error.ForeColor = System.Drawing.Color.Red;
                Fault_shielding_bit[16] = 1;

            }
        }
        private void label_Vol_Error_Click(object sender, EventArgs e)
        {
            if (Fault_shielding_bit[17] == 1)
            {
                Fault_shielding_bit[17] = 0;
                label_Vol_Error.ForeColor = System.Drawing.Color.White;
            }
            else
            {
                label_Vol_Error.ForeColor = System.Drawing.Color.Red;
                Fault_shielding_bit[17] = 1;

            }
        }
        #endregion

        private void button_Fault_debugging_Click(object sender, EventArgs e)//故障屏蔽指令处理及发送
        {
           

            MessageBox.Show("确认操作", "危！！！", MessageBoxButtons.YesNo);
            byte[] Fault_shielding_bits = new byte[8] { 0, 0, 0, 0, 0, 0, 0, 0 };
            Fault_shielding_bits[0] = (byte)(Fault_shielding_bit[0] + (Fault_shielding_bit[1] << 1) + (Fault_shielding_bit[2] << 2) + (Fault_shielding_bit[3] << 3) + (Fault_shielding_bit[4] << 4) +
                (Fault_shielding_bit[5] << 5) + (Fault_shielding_bit[6] << 6) + (Fault_shielding_bit[7] << 7));
            Fault_shielding_bits[1] = (byte)(Fault_shielding_bit[8] + (Fault_shielding_bit[9] << 1) + (Fault_shielding_bit[10] << 2) + (Fault_shielding_bit[11] << 3) + (Fault_shielding_bit[12] << 4) +
                (Fault_shielding_bit[13] << 5) + (Fault_shielding_bit[14] << 6) + (Fault_shielding_bit[15] << 7));
            Fault_shielding_bits[2] = (byte)(Fault_shielding_bit[16] + (Fault_shielding_bit[17] << 1) + (Fault_shielding_bit[18] << 2) + (Fault_shielding_bit[19] << 3) + (Fault_shielding_bit[20] << 4) +
                (Fault_shielding_bit[21] << 5) + (Fault_shielding_bit[22] << 6) + (Fault_shielding_bit[23] << 7));
            CAN.Can_Send(0x132, Fault_shielding_bits);
        }



        private void button_BMS_fix_Click(object sender, EventArgs e)
        {
            System.Windows.Forms.SendKeys.Send("{A}");
            //上高压指令
            byte[] order1 = new byte[8] { 2, 2, 2, 2, 2, 0, 2, 0 };//发送工装模式指令
            byte[] order2 = new byte[8] { 2, 1, 2, 2, 2, 0, 2, 0 };//打开主负继电器
            byte[] order3 = new byte[8] { 2, 1, 1, 2, 2, 0, 2, 0 };//打开预充继电器
            byte[] order4 = new byte[8] { 1, 1, 2, 2, 2, 0, 2, 0 };//打开主正继电器同时关闭预充继电器
            byte[] order5 = new byte[8] { 1, 1, 2, 2, 2, 0, 1, 0 };//退出工装上高压，保留继电器状态，注意和工装模式的区别
            //byte[] order6 = new byte[8] { 1, 1, 2, 2, 2, 0, 1, 0 };
            //order1 =[2, 2, 2, 2, 2, 0, 2, 0];
            //order2 =[2, 1, 2, 2, 2, 0, 2, 0];
            //order3 =[2, 1, 1, 2, 2, 0, 2, 0];
            //order4 =[1, 1, 2, 2, 2, 0, 2, 0];
            //order5 =[1, 1, 2, 2, 2, 0, 1, 0];
            //if (e.KeyCode == Keys.A)
            //{发送指令
                CAN.Can_Send(0x150, order1);
                System.Threading.Thread.Sleep(Convert.ToInt32(textBox_order1.Text));
                CAN.Can_Send(0x150, order2);
                System.Threading.Thread.Sleep(Convert.ToInt32(textBox_order2.Text));
                CAN.Can_Send(0x150, order3);
                System.Threading.Thread.Sleep(Convert.ToInt32(textBox_order3.Text));
                CAN.Can_Send(0x150, order4);
                System.Threading.Thread.Sleep(Convert.ToInt32(textBox_order4.Text));
                CAN.Can_Send(0x150, order5);
            //}
            
           


        }//BMS调试按钮，用于快速手动上高压

        private void label_SOC_Click(object sender, EventArgs e)
        {

        }

        private void button_Falut_Clear_Click(object sender, EventArgs e)
        {
            DialogResult mess = MessageBox.Show("请确认操作", "危！！！", MessageBoxButtons.YesNo);
            if (mess == DialogResult.No)
                return;
            byte[] Fault_Clear = new byte[8] { 0, 0, 0, 0, 0, 0, 0, 0 };
            CAN.Can_Send(0x154, Fault_Clear);
        }
    }
}
                              
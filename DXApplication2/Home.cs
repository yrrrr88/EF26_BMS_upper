using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Reflection;
using System.Threading.Tasks;
using System.Threading;
using DevExpress.XtraRichEdit.Import.Html;
using DevExpress.TreeMap.Native;
using DevExpress.XtraEditors;

namespace BMS_E_UpperComputer
{
    public partial class Home : DevExpress.XtraEditors.XtraForm
    {
        public TEST test;
        public static CAN win1 = new CAN();
        public static BMS_STATE win2 = new BMS_STATE();
        public static realy_charge win3 = new realy_charge();
        public static Cell_Vol_1 win4 = new Cell_Vol_1();
        public static Cell_Vol_2 win5 = new Cell_Vol_2();
        public static Cell_Tem_1 win6 = new Cell_Tem_1();
        public static Cell_Tem_2 win7 = new Cell_Tem_2();
        public static Threshold_Value1 win8 = new Threshold_Value1();
        public static int test_model_select = 0;
        public int select = 1;

        public void Home_Load(object sender, EventArgs e)
        {
            buttton_color_sselect();    
            groupControl1.Controls.Clear();     //清除区域
            groupControl1.Controls.Add(win1);   //显示串口配置窗体
        }

        public Home()
        {
            InitializeComponent();
            //SetStyle(ControlStyles.UserPaint, true);
            //SetStyle(ControlStyles.AllPaintingInWmPaint, true);
            //SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
        }
        public void buttton_color_sselect()
        {
            if (select == 1)
            {
                simpleButton1.BackColor = Color.FromArgb(192, 0, 0);
                simpleButton2.BackColor = Color.FromArgb(64, 64, 64);
                simpleButton3.BackColor = Color.FromArgb(64, 64, 64);
                simpleButton4.BackColor = Color.FromArgb(64, 64, 64);
                simpleButton5.BackColor = Color.FromArgb(64, 64, 64);
                simpleButton6.BackColor = Color.FromArgb(64, 64, 64);
            }
            if (select == 2)
            {
                simpleButton2.BackColor = Color.FromArgb(192, 0, 0);
                simpleButton1.BackColor = Color.FromArgb(64, 64, 64);
                simpleButton3.BackColor = Color.FromArgb(64, 64, 64);
                simpleButton4.BackColor = Color.FromArgb(64, 64, 64);
                simpleButton5.BackColor = Color.FromArgb(64, 64, 64);
                simpleButton6.BackColor = Color.FromArgb(64, 64, 64);

            }
            if (select == 3)
            {
                simpleButton3.BackColor = Color.FromArgb(192, 0, 0);
                simpleButton2.BackColor = Color.FromArgb(64, 64, 64);
                simpleButton1.BackColor = Color.FromArgb(64, 64, 64);
                simpleButton4.BackColor = Color.FromArgb(64, 64, 64);
                simpleButton5.BackColor = Color.FromArgb(64, 64, 64);
                simpleButton6.BackColor = Color.FromArgb(64, 64, 64);
            }
            if (select == 4)
            {
                simpleButton4.BackColor = Color.FromArgb(192, 0, 0);
                simpleButton2.BackColor = Color.FromArgb(64, 64, 64);
                simpleButton3.BackColor = Color.FromArgb(64, 64, 64);
                simpleButton1.BackColor = Color.FromArgb(64, 64, 64);
                simpleButton5.BackColor = Color.FromArgb(64, 64, 64);
                simpleButton6.BackColor = Color.FromArgb(64, 64, 64);
            }
            if (select == 5)
            {
                simpleButton5.BackColor = Color.FromArgb(192, 0, 0);
                simpleButton2.BackColor = Color.FromArgb(64, 64, 64);
                simpleButton3.BackColor = Color.FromArgb(64, 64, 64);
                simpleButton4.BackColor = Color.FromArgb(64, 64, 64);
                simpleButton1.BackColor = Color.FromArgb(64, 64, 64);
                simpleButton6.BackColor = Color.FromArgb(64, 64, 64);
            }
            if (select == 6)
            {
                simpleButton6.BackColor = Color.FromArgb(192, 0, 0);
                simpleButton2.BackColor = Color.FromArgb(64, 64, 64);
                simpleButton3.BackColor = Color.FromArgb(64, 64, 64);
                simpleButton4.BackColor = Color.FromArgb(64, 64, 64);
                simpleButton5.BackColor = Color.FromArgb(64, 64, 64);
                simpleButton1.BackColor = Color.FromArgb(64, 64, 64);
            }
        }

        private void simpleButton1_Click(object sender, EventArgs e)
        {
            //public Task StartNew(Action action);//委托类型参数Action。委托给异步执行
            //public delegate void Action();//执行返回void型的方法。
            //Task.Factory.StartNew(Action act),异步去执行Loop方法。
            //Task.Factory.StartNew(() =>
            //{
            //delegate void show1(string text);  //异步不好弄，不如现在这样放到同一个线程
            select = 1;
            groupControl1.Controls.Clear();     //清除区域
            groupControl1.Controls.Add(win1);   //显示串口配置窗体
            buttton_color_sselect();
            // });
        }


        private void simpleButton1_Click_1(object sender, EventArgs e)
        {
            //this.Invoke(new Action(() =>
            //{
            select = 2;
            groupControl1.Controls.Clear();     //清除区域
            groupControl1.Controls.Add(win2);   //显示串口配置窗体
            buttton_color_sselect();
            // }));
        }

        private void simpleButton3_Click(object sender, EventArgs e)
        {
            select = 3;
            groupControl1.Controls.Clear();     //清除区域
            groupControl1.Controls.Add(win3);   //显示串口配置窗体
            buttton_color_sselect();
        }

        private void simpleButton2_Click(object sender, EventArgs e)
        {
            select = 4;
            groupControl1.Controls.Clear();     //清除区域
            if (DATA.Model == 1)
            {
                groupControl1.Controls.Add(win4);   //显示串口配置窗体
                win4.Cell_Vol1();
            }
            else if (DATA.Model == 2)
            {
                groupControl1.Controls.Add(win5);   //显示串口配置窗体
                win5.Cell_Vol2();
            }
            else
            {
                groupControl1.Controls.Add(win2);   //显示串口配置窗体
                //提高健壮性
            }
                buttton_color_sselect();
        }

        private void simpleButton4_Click(object sender, EventArgs e)
        {
            select = 5;
            groupControl1.Controls.Clear();     //清除区域
            if (DATA.Model == 1)
            {
                groupControl1.Controls.Add(win6);   //显示串口配置窗体
                win6.Cell_Tem1();
            }
            else if (DATA.Model == 2)
            {
                groupControl1.Controls.Add(win7);   //显示串口配置窗体
                win7.Cell_Tem2();
            }
            else
            {
                groupControl1.Controls.Add(win2);   //显示串口配置窗体
                //提高健壮性
            }
            buttton_color_sselect();
        }

        private void simpleButton5_Click(object sender, EventArgs e)
        {
            select = 6;
            groupControl1.Controls.Clear();     //清除区域
            groupControl1.Controls.Add(win8);   //显示串口配置窗体
            win8.Threshold_Value_setting();
            buttton_color_sselect();
        }

        private void timer_home_Tick(object sender, EventArgs e)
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

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.Invoke(new Action(() =>
            {
                timer_home.Stop();
                win4.timer_vol.Stop();
                win5.timer_vol.Stop();
                win6.timer_tem.Stop();
                win7.timer_tem.Stop();
                win3.timer_refresh.Stop();
                this.Hide();
                test = new TEST(this);
                test.Show();
            }));
        }
    }

    unsafe public class DATA  //指针操作需要不安全代码
    {
        static public BMS_State BMS_state = new BMS_State();
        static public Cell_State Cell_state = new Cell_State();
        static public Relay_State Relay_state = new Relay_State();
        static public Charge_State Charge_state = new Charge_State();
        static public Alarm_State Alarm_state = new Alarm_State();
        static public Threshold_Value Threshold_value = new Threshold_Value();
        static public Manual_Mode Manual_mode = new Manual_Mode();
        static public Charging_Value Charging_value = new Charging_Value();
        static public int Model = 0;//1-AF 2-EF
        static public int Cell_Flag = 0;
        static public int Tem_Flag = 0;

        public static void Data_Transfer(VCI_CAN_OBJ obj_in)
        {
            Type type = typeof(DATA);


            MethodInfo method = null;/*= type.GetMethod("CAN_buffer_0x"+ obj_in.ID.ToString("X"));*/

            //C#的反射机制可以通过字符串获取方法    通过类型type获取方法method，再从方法执行invoke

            //根据CAN ID选择方法
            if (obj_in.ID <= 0x101 && obj_in.ID >= 0x100)
            {
                method = type.GetMethod("CAN_buffer_BMS_State");
            }

            else if (obj_in.ID <= 0x127 && obj_in.ID >= 0x104)
            {
                method = type.GetMethod("CAN_buffer_Cell_Vol");
            }

            else if ((obj_in.ID >= 0x128 && obj_in.ID <= 0x133) ||
                     (obj_in.ID >= 0x13A && obj_in.ID <= 0x13F))
            {
                method = type.GetMethod("CAN_buffer_Cell_Tem");
            }

            //EF25_温度05

            else if (obj_in.ID <= 0x134 && obj_in.ID >= 0x134)
            {
                method = type.GetMethod("CAN_buffer_Cell_Extreme");
            }

            else if (obj_in.ID <= 0x137 && obj_in.ID >= 0x135)
            {
                method = type.GetMethod("CAN_buffer_Cell_DCC");
            }

            else if (obj_in.ID <= 0x138 && obj_in.ID >= 0x138)
            {
                method = type.GetMethod("CAN_buffer_Cell_ExtremeNo");
            }

            else if (obj_in.ID <= 0x139 && obj_in.ID >= 0x139)
            {
                method = type.GetMethod("CAN_buffer_Relay_State");
            }

            else if (obj_in.ID <= 0x140 && obj_in.ID >= 0x140)
            {
                method = type.GetMethod("CAN_buffer_Charge_State");
            }

            else if (obj_in.ID <= 0x143 && obj_in.ID >= 0x141)
            {
                method = type.GetMethod("CAN_buffer_Alarm_State");
            }

            else if (obj_in.ID <= 0x146 && obj_in.ID >= 0x144)
            {
                method = type.GetMethod("CAN_buffer_Alarm_Openwire_Vol");
            }

            else if (obj_in.ID <= 0x148 && obj_in.ID >= 0x147)
            {
                method = type.GetMethod("CAN_buffer_Alarm_Openwire_Tem");
            }

            else if (obj_in.ID <= 0x15E && obj_in.ID >= 0x150)
            {
                method = type.GetMethod("CAN_buffer_Threshold_Value");
            }
            else if (obj_in.ID == 0x15F)
            {
                method = type.GetMethod("CAN_buffer_Charging_Value");
            }


            else if (obj_in.ID == 0x160)
            {
                method = type.GetMethod("CAN_buffer_Manual_Mode");
            }

            else if (obj_in.ID == 0x162)
            {
                method = type.GetMethod("CAN_Fault_Location_Clear");
            }
            else if (obj_in.ID <= 0x17B && obj_in.ID >= 0x170)
            {
                method = type.GetMethod("CAN_buffer_Tem_Codes");
                
            }
            else if (obj_in.ID <= 0x17D && obj_in.ID >= 0x17C)
            {
                method = type.GetMethod("CAN_buffer_Tem_VERG");
            }
            else if (obj_in.ID <= 0x1A1 && obj_in.ID >= 0x17E)
            {
                Model = 2;
                method = type.GetMethod("CAN_buffer_Cell_Delta");
            }


            object[] para = new object[] { obj_in };

            try
            {
                method.Invoke(null, para);
            }
            catch (NullReferenceException ex)
            {
                //MessageBox.Show("该ID超出数据界限", "提示", MessageBoxButtons.OK);
            }

            for (int i = 17; i <= 125; i += 18)
            {
                if (Cell_state.Vol[i] < 10)
                {
                    Cell_Flag = 1;
                    continue;
                }
                Cell_Flag = 2;
            }

            for (int i = 48; i < 70; i++)
            {
                if (Cell_state.Tem[i] == 0)
                {
                    Tem_Flag = 1;
                    continue;
                }
                Tem_Flag = 2;
            }

            if (Home.test_model_select == 0)
            {
                if (Cell_Flag == 1 && Tem_Flag == 1)
                    Model = 1;
                else if (Cell_Flag == 2 && Tem_Flag == 2)
                    Model = 2;
                else
                    Model = 2;
            }
            else if (Home.test_model_select == 1)
                Model = 1;
            else
                Model = 2;

        }
        /*****************************///系统状态///******************************************/
        public static void CAN_buffer_BMS_State(VCI_CAN_OBJ obj_in)//ID：0x100-0x101
        {
            UInt32 BMS_State_buffer = obj_in.ID - 0x100;
            fixed (Int32* pt = &BMS_state.TotalCurrent)
            {
                for (int count = 0; count < 8; count++)
                {
                    if (BMS_State_buffer * 8 + count >= 16)//防止超出阈值
                        break;
                    *((byte*)pt + BMS_State_buffer * 8 + count) = obj_in.Data[count];
                }

            }
            Console.WriteLine("接收ID:0x{0:x}", obj_in.ID);
        }
        //在指针移动过程中，fixed固定内存，防止被垃圾回收机制移动


        /*****************************///单体状态///******************************************/
        unsafe public static void CAN_buffer_Cell_Vol(VCI_CAN_OBJ obj_in)//ID：0x104-0x123 单体电压
        {
            UInt32 Cell_State_buffer = obj_in.ID - 0x104;
            fixed (UInt16* pt = &Cell_state.Vol[0])
            {
                for (int count = 0; count < 8; count++)
                {
                    *((byte*)pt + Cell_State_buffer * 8 + count) = obj_in.Data[count];
                }
            }
            Console.WriteLine("接收ID:0x{0:x}", obj_in.ID);
        }
        unsafe public static void CAN_buffer_Cell_Delta(VCI_CAN_OBJ obj_in)
        {
            UInt32 Cell_State_buffer = obj_in.ID - 0x17E;
            fixed (UInt16* pt = &Cell_state.Vol_Delta[0])
            {
                for (int count = 0; count < 8; count++)
                {
                    *((byte*)pt + Cell_State_buffer * 8 + count) = obj_in.Data[count];
                }
            }
            Console.WriteLine("接收ID:0x{0:x}", obj_in.ID);
        }

        //EF25_温度06
        unsafe public static void CAN_buffer_Cell_Tem(VCI_CAN_OBJ obj_in)//ID：0x128-0x133 单体温度
        {
            uint offset;// 存储到Tem数组的起始位置
            uint baseId;//起始ID

            if (obj_in.ID >= 0x128 && obj_in.ID <= 0x133)
            {
                baseId = 0x128;
                offset = 0;
            }
            else
            {
                baseId = 0x13A;
                offset = 48;
            }
            // 计算存储位置
            UInt32 Cell_State_buffer = obj_in.ID - baseId;
            // 写入数据
            fixed (UInt16* pt = &Cell_state.Tem[offset])
            {
                for (int count = 0; count < 8; count++)
                {
                    *((byte*)pt + Cell_State_buffer * 8 + count) = obj_in.Data[count];
                }
            }
            Console.WriteLine("接收ID:0x{0:x}", obj_in.ID);
        }
        unsafe public static void CAN_buffer_Tem_Codes(VCI_CAN_OBJ obj_in)//ID：0x104-0x123 单体电压
        {
            UInt32 Cell_State_buffer = obj_in.ID - 0x170;
            fixed (UInt16* pt = &Cell_state.Tem_Codes[0])
            {
                for (int count = 0; count < 8; count++)
                {
                    *((byte*)pt + Cell_State_buffer * 8 + count) = obj_in.Data[count];
                }
            }
            Console.WriteLine("接收ID:0x{0:x}", obj_in.ID);
        }
        unsafe public static void CAN_buffer_Tem_VERG(VCI_CAN_OBJ obj_in)//ID：0x104-0x123 单体电压
        {
            UInt32 Cell_State_buffer = obj_in.ID - 0x17C;
            fixed (UInt16* pt = &Cell_state.Tem_VERG[0])
            {
                for (int count = 0; count < 8; count++)
                {
                    *((byte*)pt + Cell_State_buffer * 8 + count) = obj_in.Data[count];
                }
            }
            Console.WriteLine("接收ID:0x{0:x}", obj_in.ID);
        }
        unsafe public static void CAN_buffer_Cell_Extreme(VCI_CAN_OBJ obj_in)//ID： 单体电压&温度极值
        {

            UInt32 Cell_State_buffer = obj_in.ID - 0x134;
            fixed (UInt16* pt = &Cell_state.MaxVol)
            {
                for (int count = 0; count < 8; count++)
                {
                    *((byte*)pt + Cell_State_buffer * 8 + count) = obj_in.Data[count];
                }
            }
            Console.WriteLine("接收ID:0x{0:x}", obj_in.ID);
        }
        unsafe public static void CAN_buffer_Cell_DCC(VCI_CAN_OBJ obj_in)//ID： 单体均衡
        {
            UInt32 Cell_State_buffer = obj_in.ID - 0x135;
            fixed (byte* pt = &Cell_state.DCC[0])
            {
                for (int count = 0; count < 8; count++)
                {
                    if (Cell_State_buffer * 8 + count == 18)
                        break;
                    *((byte*)pt + Cell_State_buffer * 8 + count) = obj_in.Data[count];

                }
            }
            Console.WriteLine("接收ID:0x{0:x}", obj_in.ID);
        }

        unsafe public static void CAN_buffer_Cell_ExtremeNo(VCI_CAN_OBJ obj_in)//ID： 单体极值序号
        {
            UInt32 Cell_State_buffer = obj_in.ID - 0x138;
            fixed (byte* pt = &Cell_state.MaxVol_No)
            {
                for (int count = 0; count < 8; count++)
                {
                    if (Cell_State_buffer * 8 + count == 4)
                        break;
                    *((byte*)pt + Cell_State_buffer * 8 + count) = obj_in.Data[count];

                }
            }
            Console.WriteLine("接收ID:0x{0:x}", obj_in.ID);
        }
        /******************************///继电器状态///***************************************/
        public static void CAN_buffer_Relay_State(VCI_CAN_OBJ obj_in)//ID：
        {
            Relay_state.AIRP_State = obj_in.Data[0];
            Relay_state.AIRN_State = obj_in.Data[1];
            Relay_state.AIRPRE_State = obj_in.Data[2];
            Relay_state.Fans_State = obj_in.Data[3];
            Console.WriteLine("接收ID:0x{0:x}", obj_in.ID);
        }

        /******************************///充电机状态///***************************************/
        public static void CAN_buffer_Charge_State(VCI_CAN_OBJ obj_in)//ID：
        {
            Charge_state.ChargeVol = (UInt16)(obj_in.Data[0] + (obj_in.Data[1] << 8));
            Charge_state.ChargeCur = (UInt16)(obj_in.Data[2] + (obj_in.Data[3] << 8));
            Charge_state.ChargeStatus = obj_in.Data[4];
            Console.WriteLine("接收ID:0x{0:x}", obj_in.ID);
        }

        /******************************///告警状态///*****************************************/
        public static void CAN_buffer_Alarm_State(VCI_CAN_OBJ obj_in)//ID： 
        {
            UInt32 Alarm_State_buffer;
            if (obj_in.ID >= 0x141 && obj_in.ID <= 0x143)
            {
                Alarm_State_buffer = obj_in.ID - 0x141;
                fixed (UInt32* pt = &Alarm_state.error_mute)
                {
                    for (int count = 0; count < 8; count++)
                    {
                        if (Alarm_State_buffer * 8 + count == 22)
                            break;
                        *((byte*)pt + Alarm_State_buffer * 8 + count) = obj_in.Data[count];
                    }
                }
            }
            Console.WriteLine("接收ID:0x{0:x}", obj_in.ID);
        }
        public static void CAN_buffer_Alarm_Openwire_Vol(VCI_CAN_OBJ obj_in)//ID：
        {
            UInt32 Alarm_State_buffer;
            if (obj_in.ID >= 0x144 && obj_in.ID <= 0x146)
            {
                Alarm_State_buffer = obj_in.ID - 0x144;
                fixed (byte* pt = &Alarm_state.Openwire_Vol[0])
                {
                    for (int count = 0; count < 8; count++)
                    {
                        if (Alarm_State_buffer * 8 + count == 20)
                            break;
                        *(pt + Alarm_State_buffer * 8 + count) = obj_in.Data[count];
                    }
                }
            }
            Console.WriteLine("接收ID:0x{0:x}", obj_in.ID);
        }
        public static void CAN_buffer_Alarm_Openwire_Tem(VCI_CAN_OBJ obj_in)//ID：
        {
            UInt32 Alarm_State_buffer;
            if (obj_in.ID >= 0x147 && obj_in.ID <= 0x148)
            {
                Alarm_State_buffer = obj_in.ID - 0x147;
                fixed (byte* pt = &Alarm_state.Openwire_Tem[0])
                {
                    for (int count = 0; count < 8; count++)
                    {
                        if (Alarm_State_buffer * 8 + count == 9)
                            break;
                        *(pt + Alarm_State_buffer * 8 + count) = obj_in.Data[count];
                    }
                }
            }
            Console.WriteLine("接收ID:0x{0:x}", obj_in.ID);
        }


        /******************************///阈值参数///*****************************************/
        public static void CAN_buffer_Threshold_Value(VCI_CAN_OBJ obj_in)//ID：
        {
            if (obj_in.ID >= 0x150 && obj_in.ID <= 0x15E)
            {
                UInt32 Alarm_State_buffer = obj_in.ID - 0x150;
                fixed (ushort* pt = &Threshold_value.OTV_LV1)
                {
                    for (int count = 0; count < 8; count++)
                    {

                        *((byte*)pt + Alarm_State_buffer * 8 + count) = obj_in.Data[count];
                    }

                }
            }
            Console.WriteLine("接收ID:0x{0:x}", obj_in.ID);

        }

        /******************************///充电参数///*****************************************/

        public static void CAN_buffer_Charging_Value(VCI_CAN_OBJ obj_in)
        {
            if (obj_in.ID >= 0x15F && obj_in.ID <= 0x15F)
            {
                fixed (ushort* pt = &Charging_value.CV_1)
                {
                    for (int count = 0; count < 4; count++)
                    {

                        *((byte*)pt + count) = obj_in.Data[count];
                    }
                    //for (int count = 0; count < 2; count ++)
                    //{
                    //    *pt = 0;
                    //    *(pt+count) |= obj_in.Data[2*count];
                    //    *(pt+count) |= (ushort)(obj_in.Data[2*count + 1] << 8);
                    //}
                }
                Console.WriteLine("接收ID:0x{0:x}", obj_in.ID);

            }
        }

        /******************************///手动模式///*****************************************/
        public static void CAN_buffer_Manual_Mode(VCI_CAN_OBJ obj_in)//ID：
        {
            fixed (byte* pt = &Manual_mode.AIRP_Ctrl)
            {
                for (int count = 0; count < 6; count++)
                {
                    *(pt + count) = obj_in.Data[count];
                }

            }
            Console.WriteLine("接收ID:0x{0:x}", obj_in.ID);
        }


    }
    public class BMS_State
    {
        public Int32 TotalCurrent;
        public UInt16 TotalVoltage_cal;
        public UInt16 TotalVoltage;
        public UInt16 PrechargeVoltage;
        public UInt16 SOC;
        public UInt16 RTC_time;//上次下电RTC计时-后续改成实时时钟
        public byte State;//BMS状态
        public byte Alarm;//告警等级
    }
    public class Cell_State
    {
        public UInt16[] Vol;//0x104-0x11a
        public UInt16[] Vol_Delta;
        public UInt16[] Tem;//0x11b-
        public UInt16[] Tem_Codes;
        public UInt16[] Tem_VERG;
        public UInt16 MaxVol;
        public UInt16 MinVol;
        public UInt16 MaxTem;
        public UInt16 MinTem;
        public byte[] DCC;
        public byte MaxVol_No;
        public byte MinVol_No;
        public byte MaxTem_No;
        public byte MinTem_No;
        public Cell_State()
        {
            //EF25_温度04
            //EF25_单体电压04
            Vol = new UInt16[144];
            Tem = new UInt16[72];
            DCC = new byte[18];
            Vol_Delta = new UInt16[144];
            Tem_Codes = new UInt16[72];
            Tem_VERG = new UInt16[10];
        }
    }
    public class Relay_State
    {
        public byte AIRP_State;
        public byte AIRN_State;
        public byte AIRPRE_State;
        public byte Fans_State;
    }
    public class Charge_State
    {
        public UInt16 ChargeVol;
        public UInt16 ChargeCur;
        public byte ChargeStatus;
    }
    public class Alarm_State
    {
        public UInt32 error_mute;
        public byte OV;
        public byte UV;
        public byte OT;
        public byte UT;
        public byte Vol_Openwires;
        public byte Tem_Openwires;
        public byte ODV;
        public byte ODT;
        public byte StaticDischarge_OC;
        public byte StaticCharge_OC;
        public byte Chargemachine_Error;
        public byte IMD_Error; //IMD接地故障
        public byte Hall_Openwires;
        public byte Hall_Error;
        public byte Daisy_Openwires;
        public byte Precharge_Fail;
        public byte Relay_Error;
        public byte Vol_Error;//18字节
        public byte[] Openwire_Vol;           //电池断线检测,第十三位检测C0断线,位从小到大按照MODULE1-6排列
        public byte[] Openwire_Tem;			//温度采样线断线检测,其实只有36位,多出了4位
        public Alarm_State()
        {
            Openwire_Vol = new byte[20];
            Openwire_Tem = new byte[9];
        }
    }
    public class Charging_Value
    {
        public UInt16 CV_1;
        public UInt16 CV_2;
    }
    public class Threshold_Value
    {
        public UInt16 OTV_LV1;//0x140
        public UInt16 OTV_LV2;
        public UInt16 OTV_LV3;
        public UInt16 OTV_LV4;

        public UInt16 UTV_LV1;//0x141
        public UInt16 UTV_LV2;
        public UInt16 UTV_LV3;
        public UInt16 UTV_LV4;

        public UInt16 StaticDischarge_OC_LV1;//0x142
        public UInt16 StaticDischarge_OC_LV2;
        public UInt16 StaticDischarge_OC_LV3;
        public UInt16 StaticDischarge_OC_LV4;

        public UInt16 StaticCharge_OC_LV1;//0x143
        public UInt16 StaticCharge_OC_LV2;
        public UInt16 StaticCharge_OC_LV3;
        public UInt16 StaticCharge_OC_LV4;

        public UInt16 TransientDischarge_OC_LV1;//0x144
        public UInt16 TransientDischarge_OC_LV2;
        public UInt16 TransientDischarge_OC_LV3;
        public UInt16 TransientDischarge_OC_LV4;

        public UInt16 TransientCharge_OC_LV1;//0x145
        public UInt16 TransientCharge_OC_LV2;
        public UInt16 TransientCharge_OC_LV3;
        public UInt16 TransientCharge_OC_LV4;

        public UInt16 Cell_OV_LV1;//0x146
        public UInt16 Cell_OV_LV2;
        public UInt16 Cell_OV_LV3;
        public UInt16 Cell_OV_LV4;

        public UInt16 Cell_UV_LV1;//0x147
        public UInt16 Cell_UV_LV2;
        public UInt16 Cell_UV_LV3;
        public UInt16 Cell_UV_LV4;

        public UInt16 Cell_ODV_LV1;//0x148
        public UInt16 Cell_ODV_LV2;
        public UInt16 Cell_ODV_LV3;
        public UInt16 Cell_ODV_LV4;

        public byte Cell_OT_LV1;//0x149
        public byte Cell_OT_LV2;
        public byte Cell_OT_LV3;
        public byte Cell_OT_LV4;

        public byte Cell_UT_LV1;
        public byte Cell_UT_LV2;
        public byte Cell_UT_LV3;
        public byte Cell_UT_LV4;

        public byte Cell_ODT_LV1;//0x14a
        public byte Cell_ODT_LV2;
        public byte Cell_ODT_LV3;
        public byte Cell_ODT_LV4;

        public byte Daisy_Openwires_LV1;
        public byte Daisy_Openwires_LV2;
        public byte Daisy_Openwires_LV3;
        public byte Daisy_Openwires_LV4;

        public byte Cell_Vol_Openwires_LV1;//0x14b
        public byte Cell_Vol_Openwires_LV2;
        public byte Cell_Vol_Openwires_LV3;
        public byte Cell_Vol_Openwires_LV4;

        public byte Cell_Tem_Openwires_LV1;
        public byte Cell_Tem_Openwires_LV2;
        public byte Cell_Tem_Openwires_LV3;
        public byte Cell_Tem_Openwires_LV4;

        public byte Hall_Openwires_LV1;//0x14c
        public byte Hall_Openwires_LV2;
        public byte Hall_Openwires_LV3;
        public byte Hall_Openwires_LV4;

        public byte Vol_Error_LV1;
        public byte Vol_Error_LV2;
        public byte Vol_Error_LV3;
        public byte Vol_Error_LV4;

        public byte Fans_Start_OT;//0x14d
        public byte Fans_End_OT;
        public byte Fans_Start_ODT;
        public byte Fans_End_ODT;


        public byte Balance_Start_DV;
        public byte Balance_End_DV;
        public byte Precharge_End_Vol_Percent;
        public byte Precharge_Time;

        public byte Init_Flag;//不收
    }
    public class Manual_Mode
    {
        public byte AIRP_Ctrl;
        public byte AIRN_Ctrl;
        public byte PrechargeAIR_Ctrl;
        public byte Error_Ctrl;
        public byte Fans_Ctrl;
        public byte Manual_Enable;
    }
}
           
         

 

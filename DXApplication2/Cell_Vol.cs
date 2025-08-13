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

namespace BMS_E_UpperComputer
{
    public partial class Cell_Vol : DevExpress.XtraEditors.XtraUserControl
    {
        public Cell_Vol()
        {
            InitializeComponent();
        }
        System.Windows.Forms.Label[] label_vol_name = new System.Windows.Forms.Label[144];//
                                                                                          //EF25_单体电压01
        System.Windows.Forms.Label[] label_vol_balance = new System.Windows.Forms.Label[144];


        public void Cell_Vol2()
        {
            //EF25_单体电压02
            label_vol_name[0] = label_vol_data0;
            label_vol_name[1] = label_vol_data1;
            label_vol_name[2] = label_vol_data2;
            label_vol_name[3] = label_vol_data3;
            label_vol_name[4] = label_vol_data4;
            label_vol_name[5] = label_vol_data5;
            label_vol_name[6] = label_vol_data6;
            label_vol_name[7] = label_vol_data7;
            label_vol_name[8] = label_vol_data8;
            label_vol_name[9] = label_vol_data9;
            label_vol_name[10] = label_vol_data10;
            label_vol_name[11] = label_vol_data11;
            label_vol_name[12] = label_vol_data12;
            label_vol_name[13] = label_vol_data13;
            label_vol_name[14] = label_vol_data14;
            label_vol_name[15] = label_vol_data15;
            label_vol_name[16] = label_vol_data16;
            label_vol_name[17] = label_vol_data17;
            label_vol_name[18] = label_vol_data18;
            label_vol_name[19] = label_vol_data19;
            label_vol_name[20] = label_vol_data20;
            label_vol_name[21] = label_vol_data21;
            label_vol_name[22] = label_vol_data22;
            label_vol_name[23] = label_vol_data23;
            label_vol_name[24] = label_vol_data24;
            label_vol_name[25] = label_vol_data25;
            label_vol_name[26] = label_vol_data26;
            label_vol_name[27] = label_vol_data27;
            label_vol_name[28] = label_vol_data28;
            label_vol_name[29] = label_vol_data29;
            label_vol_name[30] = label_vol_data30;
            label_vol_name[31] = label_vol_data31;
            label_vol_name[32] = label_vol_data32;
            label_vol_name[33] = label_vol_data33;
            label_vol_name[34] = label_vol_data34;
            label_vol_name[35] = label_vol_data35;
            label_vol_name[36] = label_vol_data36;
            label_vol_name[37] = label_vol_data37;
            label_vol_name[38] = label_vol_data38;
            label_vol_name[39] = label_vol_data39;
            label_vol_name[40] = label_vol_data40;
            label_vol_name[41] = label_vol_data41;
            label_vol_name[42] = label_vol_data42;
            label_vol_name[43] = label_vol_data43;
            label_vol_name[44] = label_vol_data44;
            label_vol_name[45] = label_vol_data45;
            label_vol_name[46] = label_vol_data46;
            label_vol_name[47] = label_vol_data47;
            label_vol_name[48] = label_vol_data48;
            label_vol_name[49] = label_vol_data49;
            label_vol_name[50] = label_vol_data50;
            label_vol_name[51] = label_vol_data51;
            label_vol_name[52] = label_vol_data52;
            label_vol_name[53] = label_vol_data53;
            label_vol_name[54] = label_vol_data54;
            label_vol_name[55] = label_vol_data55;
            label_vol_name[56] = label_vol_data56;
            label_vol_name[57] = label_vol_data57;
            label_vol_name[58] = label_vol_data58;
            label_vol_name[59] = label_vol_data59;
            label_vol_name[60] = label_vol_data60;
            label_vol_name[61] = label_vol_data61;
            label_vol_name[62] = label_vol_data62;
            label_vol_name[63] = label_vol_data63;
            label_vol_name[64] = label_vol_data64;
            label_vol_name[65] = label_vol_data65;
            label_vol_name[66] = label_vol_data66;
            label_vol_name[67] = label_vol_data67;
            label_vol_name[68] = label_vol_data68;
            label_vol_name[69] = label_vol_data69;
            label_vol_name[70] = label_vol_data70;
            label_vol_name[71] = label_vol_data71;
            label_vol_name[72] = label_vol_data72;
            label_vol_name[73] = label_vol_data73;
            label_vol_name[74] = label_vol_data74;
            label_vol_name[75] = label_vol_data75;
            label_vol_name[76] = label_vol_data76;
            label_vol_name[77] = label_vol_data77;
            label_vol_name[78] = label_vol_data78;
            label_vol_name[79] = label_vol_data79;
            label_vol_name[80] = label_vol_data80;
            label_vol_name[81] = label_vol_data81;
            label_vol_name[82] = label_vol_data82;
            label_vol_name[83] = label_vol_data83;
            label_vol_name[84] = label_vol_data84;
            label_vol_name[85] = label_vol_data85;
            label_vol_name[86] = label_vol_data86;
            label_vol_name[87] = label_vol_data87;
            label_vol_name[88] = label_vol_data88;
            label_vol_name[89] = label_vol_data89;
            label_vol_name[90] = label_vol_data90;
            label_vol_name[91] = label_vol_data91;
            label_vol_name[92] = label_vol_data92;
            label_vol_name[93] = label_vol_data93;
            label_vol_name[94] = label_vol_data94;
            label_vol_name[95] = label_vol_data95;
            label_vol_name[96] = label_vol_data96;
            label_vol_name[97] = label_vol_data97;
            label_vol_name[98] = label_vol_data98;
            label_vol_name[99] = label_vol_data99;
            label_vol_name[100] = label_vol_data100;
            label_vol_name[101] = label_vol_data101;
            label_vol_name[102] = label_vol_data102;
            label_vol_name[103] = label_vol_data103;
            label_vol_name[104] = label_vol_data104;
            label_vol_name[105] = label_vol_data105;
            label_vol_name[106] = label_vol_data106;
            label_vol_name[107] = label_vol_data107;
            label_vol_name[108] = label_vol_data108;
            label_vol_name[109] = label_vol_data109;
            label_vol_name[110] = label_vol_data110;
            label_vol_name[111] = label_vol_data111;
            label_vol_name[112] = label_vol_data112;
            label_vol_name[113] = label_vol_data113;
            label_vol_name[114] = label_vol_data114;
            label_vol_name[115] = label_vol_data115;
            label_vol_name[116] = label_vol_data116;
            label_vol_name[117] = label_vol_data117;
            label_vol_name[118] = label_vol_data118;
            label_vol_name[119] = label_vol_data119;
            label_vol_name[120] = label_vol_data120;
            label_vol_name[121] = label_vol_data121;
            label_vol_name[122] = label_vol_data122;
            label_vol_name[123] = label_vol_data123;
            label_vol_name[124] = label_vol_data124;
            label_vol_name[125] = label_vol_data125;
            label_vol_name[126] = label_vol_data126;
            label_vol_name[127] = label_vol_data127;
            label_vol_name[128] = label_vol_data128;
            label_vol_name[129] = label_vol_data129;
            label_vol_name[130] = label_vol_data130;
            label_vol_name[131] = label_vol_data131;
            label_vol_name[132] = label_vol_data132;
            label_vol_name[133] = label_vol_data133;
            label_vol_name[134] = label_vol_data134;
            label_vol_name[135] = label_vol_data135;
            label_vol_name[136] = label_vol_data136;
            label_vol_name[137] = label_vol_data137;
            label_vol_name[138] = label_vol_data138;
            label_vol_name[139] = label_vol_data139;
            //label_vol_name[140] = label_vol_data140;
            //label_vol_name[141] = label_vol_data141;
            //label_vol_name[142] = label_vol_data142;
            //label_vol_name[143] = label_vol_data143;


           label_vol_balance[0] = label_vol_balance0;
           label_vol_balance[1] = label_vol_balance1;
           label_vol_balance[2] = label_vol_balance2;
           label_vol_balance[3] = label_vol_balance3;
           label_vol_balance[4] = label_vol_balance4;
           label_vol_balance[5] = label_vol_balance5;
           label_vol_balance[6] = label_vol_balance6;
           label_vol_balance[7] = label_vol_balance7;
           label_vol_balance[8] = label_vol_balance8;
           label_vol_balance[9] = label_vol_balance9;
           label_vol_balance[10] = label_vol_balance10;
           label_vol_balance[11] = label_vol_balance11;
           label_vol_balance[12] = label_vol_balance12;
           label_vol_balance[13] = label_vol_balance13;
           label_vol_balance[14] = label_vol_balance14;
           label_vol_balance[15] = label_vol_balance15;
           label_vol_balance[16] = label_vol_balance16;
           label_vol_balance[17] = label_vol_balance17;
           label_vol_balance[18] = label_vol_balance18;
           label_vol_balance[19] = label_vol_balance19;
           label_vol_balance[20] = label_vol_balance20;
           label_vol_balance[21] = label_vol_balance21;
           label_vol_balance[22] = label_vol_balance22;
           label_vol_balance[23] = label_vol_balance23;
           label_vol_balance[24] = label_vol_balance24;
           label_vol_balance[25] = label_vol_balance25;
           label_vol_balance[26] = label_vol_balance26;
           label_vol_balance[27] = label_vol_balance27;
           label_vol_balance[28] = label_vol_balance28;
           label_vol_balance[29] = label_vol_balance29;
           label_vol_balance[30] = label_vol_balance30;
           label_vol_balance[31] = label_vol_balance31;
           label_vol_balance[32] = label_vol_balance32;
           label_vol_balance[33] = label_vol_balance33;
           label_vol_balance[34] = label_vol_balance34;
           label_vol_balance[35] = label_vol_balance35;
           label_vol_balance[36] = label_vol_balance36;
           label_vol_balance[37] = label_vol_balance37;
           label_vol_balance[38] = label_vol_balance38;
           label_vol_balance[39] = label_vol_balance39;
           label_vol_balance[40] = label_vol_balance40;
           label_vol_balance[41] = label_vol_balance41;
           label_vol_balance[42] = label_vol_balance42;
           label_vol_balance[43] = label_vol_balance43;
           label_vol_balance[44] = label_vol_balance44;
           label_vol_balance[45] = label_vol_balance45;
           label_vol_balance[46] = label_vol_balance46;
           label_vol_balance[47] = label_vol_balance47;
           label_vol_balance[48] = label_vol_balance48;
           label_vol_balance[49] = label_vol_balance49;
           label_vol_balance[50] = label_vol_balance50;
           label_vol_balance[51] = label_vol_balance51;
           label_vol_balance[52] = label_vol_balance52;
           label_vol_balance[53] = label_vol_balance53;
           label_vol_balance[54] = label_vol_balance54;
           label_vol_balance[55] = label_vol_balance55;
           label_vol_balance[56] = label_vol_balance56;
           label_vol_balance[57] = label_vol_balance57;
           label_vol_balance[58] = label_vol_balance58;
           label_vol_balance[59] = label_vol_balance59;
           label_vol_balance[60] = label_vol_balance60;
           label_vol_balance[61] = label_vol_balance61;
           label_vol_balance[62] = label_vol_balance62;
           label_vol_balance[63] = label_vol_balance63;
           label_vol_balance[64] = label_vol_balance64;
           label_vol_balance[65] = label_vol_balance65;
           label_vol_balance[66] = label_vol_balance66;
           label_vol_balance[67] = label_vol_balance67;
           label_vol_balance[68] = label_vol_balance68;
           label_vol_balance[69] = label_vol_balance69;
           label_vol_balance[70] = label_vol_balance70;
           label_vol_balance[71] = label_vol_balance71;
           label_vol_balance[72] = label_vol_balance72;
           label_vol_balance[73] = label_vol_balance73;
           label_vol_balance[74] = label_vol_balance74;
           label_vol_balance[75] = label_vol_balance75;
           label_vol_balance[76] = label_vol_balance76;
           label_vol_balance[77] = label_vol_balance77;
           label_vol_balance[78] = label_vol_balance78;
           label_vol_balance[79] = label_vol_balance79;
           label_vol_balance[80] = label_vol_balance80;
           label_vol_balance[81] = label_vol_balance81;
           label_vol_balance[82] = label_vol_balance82;
           label_vol_balance[83] = label_vol_balance83;
           label_vol_balance[84] = label_vol_balance84;
           label_vol_balance[85] = label_vol_balance85;
           label_vol_balance[86] = label_vol_balance86;
           label_vol_balance[87] = label_vol_balance87;
           label_vol_balance[88] = label_vol_balance88;
           label_vol_balance[89] = label_vol_balance89;
           label_vol_balance[90] = label_vol_balance90;
           label_vol_balance[91] = label_vol_balance91;
           label_vol_balance[92] = label_vol_balance92;
           label_vol_balance[93] = label_vol_balance93;
           label_vol_balance[94] = label_vol_balance94;
           label_vol_balance[95] = label_vol_balance95;
           label_vol_balance[96] = label_vol_balance96;
           label_vol_balance[97] = label_vol_balance97;
           label_vol_balance[98] = label_vol_balance98;
           label_vol_balance[99] = label_vol_balance99;
           label_vol_balance[100] = label_vol_balance100;
           label_vol_balance[101] = label_vol_balance101;
           label_vol_balance[102] = label_vol_balance102;
           label_vol_balance[103] = label_vol_balance103;
           label_vol_balance[104] = label_vol_balance104;
           label_vol_balance[105] = label_vol_balance105;
           label_vol_balance[106] = label_vol_balance106;
           label_vol_balance[107] = label_vol_balance107;
           label_vol_balance[108] = label_vol_balance108;
           label_vol_balance[109] = label_vol_balance109;
           label_vol_balance[110] = label_vol_balance110;
           label_vol_balance[111] = label_vol_balance111;
           label_vol_balance[112] = label_vol_balance112;
           label_vol_balance[113] = label_vol_balance113;
           label_vol_balance[114] = label_vol_balance114;
           label_vol_balance[115] = label_vol_balance115;
           label_vol_balance[116] = label_vol_balance116;
           label_vol_balance[117] = label_vol_balance117;
           label_vol_balance[118] = label_vol_balance118;
           label_vol_balance[119] = label_vol_balance119;
           label_vol_balance[120] = label_vol_balance120;
           label_vol_balance[121] = label_vol_balance121;
           label_vol_balance[122] = label_vol_balance122;
           label_vol_balance[123] = label_vol_balance123;
           label_vol_balance[124] = label_vol_balance124;
           label_vol_balance[125] = label_vol_balance125;
           label_vol_balance[126] = label_vol_balance126;
           label_vol_balance[127] = label_vol_balance127;
           label_vol_balance[128] = label_vol_balance128;
           label_vol_balance[129] = label_vol_balance129;
           label_vol_balance[130] = label_vol_balance130;
           label_vol_balance[131] = label_vol_balance131;
           label_vol_balance[132] = label_vol_balance132;
           label_vol_balance[133] = label_vol_balance133;

           label_vol_balance[134] = label_vol_balance134;
           label_vol_balance[135] = label_vol_balance135;
           label_vol_balance[136] = label_vol_balance136;
           label_vol_balance[137] = label_vol_balance137;
           label_vol_balance[138] = label_vol_balance138;
           label_vol_balance[139] = label_vol_balance139;
           //label_vol_balance[140] = label_vol_balance140;
           //label_vol_balance[141] = label_vol_balance141;
           //label_vol_balance[142] = label_vol_balance142;
           //label_vol_balance[143] = label_vol_balance143;


            //**************************************************************************************



        }
        //显示144个电池单元的实时电压，通过颜色变化显示电池均衡状态
        public void Cell_vol_refresh()
        {
            Cell_Vol2();
            int balance_bit = 0, balance_byte = 0;
            for (int count = 0; count < 140; count++)    //EF25_单体电压03
            {
                label_vol_name[count].Text = DATA.Cell_state.Vol[count].ToString();
                balance_byte = count / 8;
                balance_bit = 1 << (count % 8);
                //byte选择数组，bit选择位  后面做与运算检测是否均衡   为何是8，因为一个字节8位

                if (((int)DATA.Cell_state.DCC[balance_byte] & balance_bit) != 0)
                {
                    label_vol_balance[count].ForeColor = Color.FromArgb(250, 145, 25);
                }
                else
                {
                    label_vol_balance[count].ForeColor = Color.FromArgb(0, 126, 250);
                }

            }
        }

        //当Timer的间隔时间到达时，就会触发这个事件，执行里面的代码
        private void timer_vol_Tick(object sender, EventArgs e)
        {
            Cell_vol_refresh();


        }

        private void cell_vol48_95_Click(object sender, EventArgs e)
        {

        }
    }
 
       
           

    
}    






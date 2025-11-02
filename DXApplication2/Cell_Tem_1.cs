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
    public partial class Cell_Tem_1 : DevExpress.XtraEditors.XtraUserControl
    {
        public Cell_Tem_1()
        {
            InitializeComponent();
        }
        System.Windows.Forms.Label[] label_tem_name = new System.Windows.Forms.Label[48];
        System.Windows.Forms.Label[] label_Tem_acodes = new System.Windows.Forms.Label[48];
        System.Windows.Forms.Label[] label_Tem_verg = new System.Windows.Forms.Label[48];
        public void Cell_Tem1()
        {
            label_tem_name[0] = label_tem_data0;
            label_tem_name[1] = label_tem_data1;
            label_tem_name[2] = label_tem_data2;
            label_tem_name[3] = label_tem_data3;
            label_tem_name[4] = label_tem_data4;
            label_tem_name[5] = label_tem_data5;
            label_tem_name[6] = label_tem_data6;
            label_tem_name[7] = label_tem_data7;
            label_tem_name[8] = label_tem_data8;
            label_tem_name[9] = label_tem_data9;
            label_tem_name[10] = label_tem_data10;
            label_tem_name[11] = label_tem_data11;
            label_tem_name[12] = label_tem_data12;
            label_tem_name[13] = label_tem_data13;
            label_tem_name[14] = label_tem_data14;
            label_tem_name[15] = label_tem_data15;
            label_tem_name[16] = label_tem_data16;
            label_tem_name[17] = label_tem_data17;
            label_tem_name[18] = label_tem_data18;
            label_tem_name[19] = label_tem_data19;
            label_tem_name[20] = label_tem_data20;
            label_tem_name[21] = label_tem_data21;
            label_tem_name[22] = label_tem_data22;
            label_tem_name[23] = label_tem_data23;
            label_tem_name[24] = label_tem_data24;
            label_tem_name[25] = label_tem_data25;
            label_tem_name[26] = label_tem_data26;
            label_tem_name[27] = label_tem_data27;
            label_tem_name[28] = label_tem_data28;
            label_tem_name[29] = label_tem_data29;
            label_tem_name[30] = label_tem_data30;
            label_tem_name[31] = label_tem_data31;
            label_tem_name[32] = label_tem_data32;
            label_tem_name[33] = label_tem_data33;
            label_tem_name[34] = label_tem_data34;
            label_tem_name[35] = label_tem_data35;
            label_tem_name[36] = label_tem_data36;
            label_tem_name[37] = label_tem_data37;
            label_tem_name[38] = label_tem_data38;
            label_tem_name[39] = label_tem_data39;
            label_tem_name[40] = label_tem_data40;
            label_tem_name[41] = label_tem_data41;
            label_tem_name[42] = label_tem_data42;
            label_tem_name[43] = label_tem_data43;
            label_tem_name[44] = label_tem_data44;
            label_tem_name[45] = label_tem_data45;
            label_tem_name[46] = label_tem_data46;
            label_tem_name[47] = label_tem_data47;


            label_Tem_acodes[0] = Tem_codes0;
            label_Tem_acodes[1] = Tem_codes1;
            label_Tem_acodes[2] = Tem_codes2;
            label_Tem_acodes[3] = Tem_codes3;
            label_Tem_acodes[4] = Tem_codes4;
            label_Tem_acodes[5] = Tem_codes5;
            label_Tem_acodes[6] = Tem_codes6;
            label_Tem_acodes[7] = Tem_codes7;
            label_Tem_acodes[8] = Tem_codes8;
            label_Tem_acodes[9] = Tem_codes9;
            label_Tem_acodes[10] = Tem_codes10;
            label_Tem_acodes[11] = Tem_codes11;
            label_Tem_acodes[12] = Tem_codes12;
            label_Tem_acodes[13] = Tem_codes13;
            label_Tem_acodes[14] = Tem_codes14;
            label_Tem_acodes[15] = Tem_codes15;
            label_Tem_acodes[16] = Tem_codes16;
            label_Tem_acodes[17] = Tem_codes17;
            label_Tem_acodes[18] = Tem_codes18;
            label_Tem_acodes[19] = Tem_codes19;
            label_Tem_acodes[20] = Tem_codes20;
            label_Tem_acodes[21] = Tem_codes21;
            label_Tem_acodes[22] = Tem_codes22;
            label_Tem_acodes[23] = Tem_codes23;
            label_Tem_acodes[24] = Tem_codes24;
            label_Tem_acodes[25] = Tem_codes25;
            label_Tem_acodes[26] = Tem_codes26;
            label_Tem_acodes[27] = Tem_codes27;
            label_Tem_acodes[28] = Tem_codes28;
            label_Tem_acodes[29] = Tem_codes29;
            label_Tem_acodes[30] = Tem_codes30;
            label_Tem_acodes[31] = Tem_codes31;
            label_Tem_acodes[32] = Tem_codes32;
            label_Tem_acodes[33] = Tem_codes33;
            label_Tem_acodes[34] = Tem_codes34;
            label_Tem_acodes[35] = Tem_codes35;
            label_Tem_acodes[36] = Tem_codes36;
            label_Tem_acodes[37] = Tem_codes37;
            label_Tem_acodes[38] = Tem_codes38;
            label_Tem_acodes[39] = Tem_codes39;
            label_Tem_acodes[40] = Tem_codes40;
            label_Tem_acodes[41] = Tem_codes41;
            label_Tem_acodes[42] = Tem_codes42;
            label_Tem_acodes[43] = Tem_codes43;
            label_Tem_acodes[44] = Tem_codes44;
            label_Tem_acodes[45] = Tem_codes45;
            label_Tem_acodes[46] = Tem_codes46;
            label_Tem_acodes[47] = Tem_codes47;


            label_Tem_verg[0] = Tem_verg0;
            label_Tem_verg[1] = Tem_verg1;
            label_Tem_verg[2] = Tem_verg2;
            label_Tem_verg[3] = Tem_verg3;
            label_Tem_verg[4] = Tem_verg4;
            label_Tem_verg[5] = Tem_verg5;
            label_Tem_verg[6] = Tem_verg6;
            label_Tem_verg[7] = Tem_verg7;
        }
        public void Cell_Tem2_refresh()
        {
            Cell_Tem1();
            for (int count = 0; count < 48; count++)
            {
                //单体温度显示标签
                if(count<8) label_Tem_verg[count].Text = DATA.Cell_state.Tem_VERG[count].ToString();
                label_tem_name[count].Text = DATA.Cell_state.Tem[count].ToString();
                label_Tem_acodes[count].Text = DATA.Cell_state.Tem_Codes[count].ToString();
            }
            

        }

        private void timer_tem_Tick(object sender, EventArgs e)
        {
            Cell_Tem2_refresh();
        }

        private void Cell_Tem_1_Load(object sender, EventArgs e)
        {

        }
    }
}

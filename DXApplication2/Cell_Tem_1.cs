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


        }
        public void Cell_Tem2_refresh()
        {
            Cell_Tem1();
            int cell_count = 0;
            for (int count = 0; count < 48; count++)
            {

                //单体温度显示标签

                label_tem_name[count].Text = DATA.Cell_state.Tem[cell_count].ToString();

                cell_count++;
            }
            

        }

        private void timer_tem_Tick(object sender, EventArgs e)
        {
            Cell_Tem2_refresh();
        }
    }
}

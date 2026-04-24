using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Mawanay_IT201NS_LabExam1_Midterm
{
    public partial class Lesson4_Example3_PrintReceipt : Form
    {
        public Lesson4_Example3_PrintReceipt()
        {
            InitializeComponent();
        }

        public Lesson4_Example3_PrintReceipt(System.Windows.Forms.ListBox.ObjectCollection items)
        {
            InitializeComponent();
            if (items != null)
            {
                foreach (var it in items)
                {
                    listBox1.Items.Add(it);
                }
            }
        }
    }
}

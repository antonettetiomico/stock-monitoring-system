using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Stock_Monitoring_System
{
    public partial class Window_Error_Msg : Form
    {
        public Window_Error_Msg()
        {
            InitializeComponent();
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            Window_Create_First_User createFirst = new Window_Create_First_User();
            createFirst.Show();
            this.Hide();
        }
    }
}

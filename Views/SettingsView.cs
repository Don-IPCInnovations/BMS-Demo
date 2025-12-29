using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BMS_Demo.Views
{
    public partial class SettingsView : UserControl
    {
        public SettingsView()
        {
            InitializeComponent();
        }

        private void aHUToolStripMenuItem_Click(object sender, EventArgs e)
        {
            label1.Text = "System: AHU";
        }

        private void chillerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            label1.Text = "System: Chiller";
        }

        private void pumpsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            label1.Text = "System: Pumps";
        }

        private void vSDToolStripMenuItem_Click(object sender, EventArgs e)
        {
            label1.Text = "System: VSD";
        }
    }
}

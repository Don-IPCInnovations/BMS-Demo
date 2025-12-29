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
    public partial class HomeView : UserControl
    {
        public HomeView()
        {
            InitializeComponent();
            ShowOffline();
        }
        private void ShowView(UserControl view)
        {
            panel1.Controls.Clear();
            panel1.Controls.Add(view);
        }
        public void SetBacnetService(BacnetService service)
        {
            home_ahu1.SetBacnetService(service);
        }

        public void UpdateValues(float temp, float rh)
        {
            // Update your textboxes
            home_ahu1.UpdateValues(temp, rh);
        }
        public void ShowOffline()
        {
            home_ahu1.ShowOffline();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            ShowView(home_ahu1);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            ShowView(home_chiller1);
        }
    }
}

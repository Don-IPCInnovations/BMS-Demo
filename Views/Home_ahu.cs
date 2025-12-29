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
    public partial class Home_ahu : UserControl
    {
        private BacnetService bacnet;
        private bool do8State = false; // track ON/OFF

        public Home_ahu()
        {
            InitializeComponent();
        }

        // This is the key line
        public void SetBacnetService(BacnetService service)
        {
            bacnet = service;
        }

        public void UpdateValues(float temp, float rh)
        {
            label1.Text = temp.ToString("0.00 °C");
            label5.Text = rh.ToString("0.00 %");
        }
        public void ShowOffline()
        {
            label1.Text = "--.- °C"; 
            label5.Text = "--.- %";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (bacnet == null) return;
            else
            {
                // Toggle state
                do8State = !do8State;

                // Write to device
                bacnet.WriteDigitalOutput(8, do8State);  // DO8

                // Update button image
                button1.Image = do8State ? Properties.Resources.icons8_toggle_on_96
                                         : Properties.Resources.icons8_toggle_off_96;

                Console.WriteLine($"Button toggled DO8 to {(do8State ? "ON" : "OFF")}");
            }
        }
    }
}

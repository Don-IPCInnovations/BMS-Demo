using BMS_Demo.Views;
using System;
using System.Windows.Forms;

namespace BMS_Demo
{
    public partial class Form1 : Form
    {
        private BacnetService bacnet;
        private bool isConnected;

        public Form1()
        {
            InitializeComponent();

            // Optional: show HomeView by default
            ShowView(homeView1);

            // Hook up timer tick (already done via toolbox, just in case)
            timer1.Tick += timer1_Tick;
        }

        private void button5_Click(object sender, EventArgs e) // Exit
        {
            timer1.Stop();
            bacnet?.Stop();
            Application.Exit();
        }

        private void ShowView(UserControl view)
        {
            panel1.Controls.Clear();
            panel1.Controls.Add(view);
        }

        private void button1_Click(object sender, EventArgs e) // Home
        {
            ShowView(homeView1);
        }

        private void button2_Click(object sender, EventArgs e) // Settings
        {
            ShowView(settingsView1);
        }

        private void button3_Click(object sender, EventArgs e) // Alarms
        {
            ShowView(alarmsView1);
        }

        private void button4_Click(object sender, EventArgs e) // Connect / Disconnect
        {
            if (!isConnected)
            {
                // Instantiate BacnetService if null
                if (bacnet == null)
                {
                    bacnet = new BacnetService();
                    bacnet.OnSensorUpdate += Bacnet_OnSensorUpdate;
                    homeView1.SetBacnetService(bacnet); // 🔑 THIS LINE
                }

                bacnet.Start();

                timer1.Start(); // start polling
                isConnected = true;
                button4.Text = "Disconnect";
            }
            else
            {
                timer1.Stop();

                // Stop safely
                bacnet?.Stop();
                bacnet = null; // clear reference

                isConnected = false;
                button4.Text = "Connect";


            }
        }

        private void Bacnet_OnSensorUpdate(float temp, float rh)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => Bacnet_OnSensorUpdate(temp, rh)));
                return;
            }

            // Update HomeView with live values
            homeView1.UpdateValues(temp, rh);
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            bacnet?.ReadSensors();
        }
    }
}

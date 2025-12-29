using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Text;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BMS_Demo.Views
{
    public partial class SettingsView : UserControl
    {
        private const string SettingsFolder = @"D:\Visual Studio codes\BMS Demo\Settings";

        public SettingsView()
        {
            InitializeComponent();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            // Load the most recent settings file (if any) when the control is shown
            LoadMostRecentSettings();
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

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                Directory.CreateDirectory(SettingsFolder);

                string content = textBox1?.Text ?? string.Empty;

                if (string.IsNullOrWhiteSpace(content))
                {
                    MessageBox.Show("Nothing to save. Please enter some text before saving.", "Save Settings",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string timestamp = DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss");
                string fileName = $"Settings{timestamp}.txt";
                string path = Path.Combine(SettingsFolder, fileName);

                File.WriteAllText(path, content, Encoding.UTF8);

                MessageBox.Show($"Settings saved to:\n{path}", "Save Successful",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to save settings:\n{ex.Message}", "Save Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Load the most recent "Settings*.txt" file (by last-write time) and populate text boxes.
        // If file contains multiple lines, first line -> textBox1, second line -> textBox2.
        private void LoadMostRecentSettings()
        {
            try
            {
                if (!Directory.Exists(SettingsFolder)) return;

                var files = Directory.GetFiles(SettingsFolder, "Settings*.txt");
                if (files == null || files.Length == 0) return;

                string latest = files.OrderByDescending(f => File.GetLastWriteTimeUtc(f)).FirstOrDefault();
                if (latest == null) return;

                var lines = File.ReadAllLines(latest, Encoding.UTF8);

                if (lines.Length > 0)
                    textBox1.Text = lines[0];

                if (lines.Length > 1)
                    textBox2.Text = lines[1];
            }
            catch (Exception ex)
            {
                // Don't interrupt UI startup; write to console for diagnostics.
                Console.WriteLine($"LoadMostRecentSettings error: {ex.Message}");
            }
        }
    }
}

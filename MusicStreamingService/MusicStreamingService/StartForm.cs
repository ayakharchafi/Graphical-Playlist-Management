using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MusicStreamingService
{
    public partial class StartForm : Form
    {
        public StartForm()
        {
            InitializeComponent();
        }

        private void getStartedButton_Click(object sender, EventArgs e)
        {

            if (Program.MainForm == null)
            {
                Program.MainForm = new MusicStreamingGUI();
            }
            //Program.PlaylistForm = Program.MainForm;
            Program.MainForm.Show();
            this.Hide();
        }

        private void languagesComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (languagesComboBox.SelectedIndex)
            {
                case 0:
                    Thread.CurrentThread.CurrentUICulture = new System.Globalization.CultureInfo("en");
                    break;
                case 1:
                    Thread.CurrentThread.CurrentUICulture = new System.Globalization.CultureInfo("fr-CA");
                    break;
            }
            

            this.Controls.Clear();
            InitializeComponent();

        }
    }
}

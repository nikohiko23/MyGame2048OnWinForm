using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _2048
{
    public partial class SettingsWindow : Form
    {
        public SettingsWindow()
        {
            InitializeComponent();
        }

        private void SettingsExitToMenuButton_Click(object sender, EventArgs e)
        {
            MenuWindow settingstomenuWindow = new MenuWindow();
            settingstomenuWindow.Show();
            this.Close();
        }
    }
}

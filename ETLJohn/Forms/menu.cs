using ETLJohn.Classes;
using ETLJohn.Forms;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ETLJohn
{
    public partial class menu : Form
    {

        private DirectoryFolder directory;

        public menu()
        {
            InitializeComponent();
            string jsonFilePath = Path.Combine(Path.GetDirectoryName(Application.ExecutablePath), "ConfigConnections.json");
            if (File.Exists(jsonFilePath))
            {
                string jsonString = File.ReadAllText(jsonFilePath);
                directory = JsonConvert.DeserializeObject<DirectoryFolder>(jsonString);
            }
            else
            {
                MessageBox.Show("Config Connection File not found!!");
            }
        }


        private void btnConnectionConfig_Click(object sender, EventArgs e)
        {
            configConection screenConfig = new configConection();
            screenConfig.FormClosed += (s, args) => this.Show();
            this.Hide();
            screenConfig.ShowDialog();
            this.Show();
        }
    }
}

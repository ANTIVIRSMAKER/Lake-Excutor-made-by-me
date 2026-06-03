using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CloudyApi;
using CloudyApis;  // or whatever namespace it uses

namespace Lake
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Replace or correct the method call below according to the actual API
            // For example, if the method is called Initialize in CloudyApi:
            // CloudyApi.Initialize();

            // If you are unsure, please provide the correct method name or the API definition.
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Api.misc.killRoblox();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            string script = richTextBox1.Text;
            Api.Internal.execute(script);
            
            
        }
    }
}

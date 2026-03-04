using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace GreetingGenerator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string name = textBox1.Text;

            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Спочатку введіть ім'я!");
                return;
            }

            progressBar1.Value = 0;
            for (int i = 0; i <= 100; i += 20)
            {
                progressBar1.Value = i;
                System.Threading.Thread.Sleep(50);
            }

            string ending = checkBox1.Checked ? "!!!" : ".";

            MessageBox.Show("Привіт, " + name + ending);
        }

    }
}

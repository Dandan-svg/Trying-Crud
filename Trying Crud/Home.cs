using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Trying_Crud
{
    public partial class Home : Form
    {
        public Home()
        {
            InitializeComponent();
            StartPosition = FormStartPosition.CenterScreen;
        }

        private void gunaLabel1_Click(object sender, EventArgs e)
        {

        }

        private void gunaLabel4_Click(object sender, EventArgs e)
        {

        }

        private void gunaLabel3_Click(object sender, EventArgs e)
        {

        }

      
        private async void gunaButton1_Click(object sender, EventArgs e)
        {
            await FadeOut(this, 5);

            Form1 we = new Form1();
            we.Opacity = 0;
            we.Show();

            await FadeIn(we, 10); 
            this.Hide();
        }

        private async Task FadeOut(Form form, int speed)
        {
            for (double i = 1.0; i >= 0; i -= 0.05)
            {
                form.Opacity = i;
                await Task.Delay(speed);
            }
        }

        private async Task FadeIn(Form form, int speed)
        {
            for (double i = 0.0; i <= 1.0; i += 0.05)
            {
                form.Opacity = i;
                await Task.Delay(speed);
            }
        }
    }
}

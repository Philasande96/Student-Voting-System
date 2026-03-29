using System;
using System.Windows.Forms;

namespace Candidate_Voting_Roll
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            timer1.Start();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            progree.Value+=2;
            progree.MaximumValue = 100;
            if (progree.Value < 100)
            {

            }
            else
            {
                timer1.Stop();
                User_Login we = new User_Login();
                we.Show();
                this.Hide();
            }
        }
    }
}

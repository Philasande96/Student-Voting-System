using System;
using System.Windows.Forms;

namespace Candidate_Voting_Roll
{
    public partial class Closing_SYstem : Telerik.WinControls.UI.ShapedForm
    {
        public Closing_SYstem()
        {
            InitializeComponent();
        }

        private void Closing_SYstem_Load(object sender, EventArgs e)
        {
            lblDate.Text = System.DateTime.Today.ToShortDateString();
            lblTime.Text = System.DateTime.Now.ToShortTimeString();
            lblTime.Refresh();
        }

        private void radGroupBox1_Click(object sender, EventArgs e)
        {

        }

        private void bunifuButton2_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to cancel the process? ", "Axxes Voting system", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Admin_Dashboard dsah = new Admin_Dashboard();
                dsah.Show();
                this.Hide();
            }
            else
            {
                this.Refresh();
                return;
            }
        }
    }
}

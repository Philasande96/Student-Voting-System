using System;
using System.Windows.Forms;

namespace Candidate_Voting_Roll
{
    public partial class AddCND : Telerik.WinControls.UI.RadForm
    {
        public AddCND()
        {
            InitializeComponent();
        }

        private void bunifuButton1_Click(object sender, EventArgs e)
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

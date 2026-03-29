using System;
using System.Windows.Forms;

namespace Candidate_Voting_Roll
{
    public partial class EditCND : Telerik.WinControls.UI.ShapedForm
    {
        public EditCND()
        {
            InitializeComponent();
        }

        private void EditCND_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'axxess_ServersDataSet.VotingCandidate' table. You can move, or remove it, as needed.
            this.votingCandidateTableAdapter.Fill(this.axxess_ServersDataSet.VotingCandidate);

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

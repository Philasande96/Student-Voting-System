using System;
using System.Windows.Forms;

namespace Candidate_Voting_Roll
{
    public partial class StudentDashboard : Telerik.WinControls.UI.ShapedForm
    {
        public StudentDashboard()
        {
            InitializeComponent();
        }

        private void StudentDashboard_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'axxess_ServersDataSet.VotingCandidate' table. You can move, or remove it, as needed.
            this.votingCandidateTableAdapter.Fill(this.axxess_ServersDataSet.VotingCandidate);

        }


        private void bunifuButton2_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to Cancel the process? ", "Axxes Voting system", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                User_Login er = new User_Login();
                er.Show();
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

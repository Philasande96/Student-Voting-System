using System;
using System.Windows.Forms;

namespace Candidate_Voting_Roll
{
    public partial class Admin_Dashboard : Form
    {
        public Admin_Dashboard()
        {
            InitializeComponent();
        }

        private void Admin_Dashboard_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'axxess_ServersDataSet.VotingCandidate' table. You can move, or remove it, as needed.

            VotePaleView.Enabled = false;

        }

        private void gunaPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnAddCND_Click(object sender, EventArgs e)
        {
            AddCND cnd = new AddCND();
            cnd.ShowDialog();
        }

        private void bunifuThinButton23_Click(object sender, EventArgs e)
        {
            EditCND cnd = new EditCND();
            cnd.ShowDialog();
            this.Hide();
        }

        private void bunifuThinButton26_Click(object sender, EventArgs e)
        {
            Closing_SYstem cnd = new Closing_SYstem();
            cnd.ShowDialog();
        }

        private void bunifuThinButton25_Click(object sender, EventArgs e)
        {
            VotePaleView.Enabled = true;

        }

        private void btnViewAll_Click(object sender, EventArgs e)
        {
            try
            {

                this.votingCandidateTableAdapter.Fill(this.axxess_ServersDataSet.VotingCandidate);
            }
            catch (Exception e1)
            {
                MessageBox.Show(e1.Message);
                this.Refresh();
                return;
            }
        }

        private void bunifuThinButton24_Click(object sender, EventArgs e)
        {
            EditCND cnd = new EditCND();
            cnd.ShowDialog();
            this.Hide();

        }
        private void bunifuButton1_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to Exit the process? ", "Axxes Voting system", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                User_Login dsah = new User_Login();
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

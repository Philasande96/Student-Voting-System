using System;
using System.Windows.Forms;

namespace Candidate_Voting_Roll
{
    public partial class User_Login : Form
    {
        public User_Login()
        {
            InitializeComponent();
        }

        private void bunifuButton2_Click(object sender, EventArgs e)
        {

            if (radstuednt.Checked == true && string.IsNullOrEmpty(txtUsername.Text) == false && string.IsNullOrEmpty(txtPassword.Text) == false)
            {
                StudentDashboard std = new StudentDashboard();
                std.ShowDialog();
                this.Hide();

            }
            else if (radorg.Checked == true && string.IsNullOrEmpty(txtUsername.Text) == false && string.IsNullOrEmpty(txtPassword.Text) == false)
            {
                Admin_Dashboard we = new Admin_Dashboard();
                we.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Rectify your Login. \n", "Axxes Voting System", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

        }

        private void btnStudLog_Click(object sender, EventArgs e)
        {
            StudentDashboard we = new StudentDashboard();
            we.Show();
            this.Hide();
        }

        private void User_Login_Load(object sender, EventArgs e)
        {
            panelCred.Enabled = false;
            btnLogin.Enabled = false;
            radorg.Checked = false;
            radstuednt.Checked = false;
            pcbShow.BringToFront();
            pcbHide.SendToBack();
        }

        private void radstuednt_Click(object sender, EventArgs e)
        {
            if (radstuednt.Checked)
            {
                panelCred.Enabled = true;
                txtUsername.Focus();
                btnLogin.Enabled = false;
                txtPassword.Clear();
                txtUsername.Clear();



            }
            else
            {
                panelCred.Enabled = false;
                btnLogin.Enabled = false;
                txtPassword.Clear();
                txtUsername.Clear();

            }
        }

        private void radorg_Click(object sender, EventArgs e)
        {
            if (radorg.Checked)
            {
                panelCred.Enabled = true;
                txtUsername.Focus();
                btnLogin.Enabled = false;
                txtPassword.Clear();
                txtUsername.Clear();

            }
            else
            {
                panelCred.Enabled = false;
                btnLogin.Enabled = false;
                txtPassword.Clear();
                txtUsername.Clear();


            }
        }

        private void guna2CheckBox1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {
            if (txtPassword.TextLength == 5)
            {
                btnLogin.Enabled = true;
            }
            else
            {
                btnLogin.Enabled = false;
            }
        }

        private void bunifuButton1_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to Exit the Application? ", "Axxes Voting system", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Application.Exit();
            }
            else
            {
                this.Refresh();
                return;
            }
        }

        private void pcbShow_Click(object sender,
                                   EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = false;
            pcbShow.SendToBack();
            pcbHide.BringToFront();
        }

        private void pcbHide_Click(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = true;
            pcbHide.SendToBack();
            pcbShow.BringToFront();
        }

        private void pcbShow_MouseClick(object sender, MouseEventArgs e)
        {
            txtPassword.UseSystemPasswordChar = false;
            pcbShow.SendToBack();
            pcbHide.BringToFront();
        }

        private void pcbHide_DoubleClick(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = false;
            pcbShow.SendToBack();
            pcbHide.BringToFront();
        }
    }
}

using System;
using System.Windows.Forms;

namespace Assignment_4._2
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();

            // Connect the buttons to their click methods.
            btnLogin.Click += btnLogin_Click;
            btnExit.Click += btnExit_Click;
        }

        private void btnLogin_Click(object? sender, EventArgs e)
        {
            string userId = txtUserId.Text.Trim();
            string password = txtPassword.Text;

            if (userId == "Alex87" && password == "Admin!!")
            {
                TeacherForm teacherForm = new TeacherForm();

                // Hide the login form while the teacher form is open.
                Hide();

                teacherForm.ShowDialog();

                // Return to the login form when the teacher form closes.
                Show();

                txtPassword.Clear();
                txtUserId.Focus();
            }
            else
            {
                MessageBox.Show(
                    "Incorrect user ID or password.",
                    "Login Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtPassword.Clear();
                txtPassword.Focus();
            }
        }

        private void btnExit_Click(object? sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
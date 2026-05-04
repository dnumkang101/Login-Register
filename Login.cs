using System;
using System.Data;
using MySql.Data.MySqlClient;
using System.Windows.Forms;

namespace Login_Signup
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();

            // Wire up events in constructor
            this.btnLogin.Click += new EventHandler(this.btnLogin_Click);
            this.linkLabelSignup.LinkClicked += new LinkLabelLinkClickedEventHandler(this.linkLabelSignup_LinkClicked);
            this.linkLabelforgotpassword.LinkClicked += new LinkLabelLinkClickedEventHandler(this.linkLabelforgotpassword_LinkClicked);

            // Start masked and allow toggle on the right-icon click (Guna2TextBox supports IconRightClick)
            try
            {
                txtPassword.PasswordChar = '●';
                txtPassword.IconRightClick += TxtPassword_IconRightClick;
            }
            catch
            {
                // Ignore designer/runtime differences
            }
        }

        private void TxtPassword_IconRightClick(object? sender, EventArgs e)
        {
            if (sender is Guna.UI2.WinForms.Guna2TextBox tb) TogglePassword(tb);
        }

        private static void TogglePassword(Guna.UI2.WinForms.Guna2TextBox tb)
        {
            if (tb == null) return;

            // Toggle between masked (bullet) and plain text
            tb.PasswordChar = tb.PasswordChar == '\0' ? '●' : '\0';
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string loginInput = txtEmail.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(loginInput))
            {
                MessageBox.Show("Please enter Email or Student ID.", "Login Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please enter Password.", "Login Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Focus();
                return;
            }

            try
            {
                DataTable dt = new DataTable();

                // Join roles to get the role_name (matches `roles` table in dump)
                string sql = @"
                    SELECT u.*, r.role_name
                    FROM users u
                    LEFT JOIN roles r ON u.user_role_id = r.role_id
                    WHERE (u.email = @Input OR u.student_id = @Input)
                      AND u.password = @Password
                ";

                using (var conn = DbDirectConnection.GetConnection())
                {
                    conn.Open();
                    using var cmd = new MySqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@Input", loginInput);
                    cmd.Parameters.AddWithValue("@Password", password);

                    using var adapter = new MySqlDataAdapter(cmd);
                    adapter.Fill(dt);
                }

                if (dt.Rows.Count > 0)
                {
                    var user = dt.Rows[0];
                    string role = user["role_name"] == DBNull.Value ? string.Empty : user["role_name"].ToString();
                    string firstName = user["first_name"]?.ToString() ?? string.Empty;
                    string lastName = user["last_name"]?.ToString() ?? string.Empty;
                    string email = user["email"].ToString();

                    // Update last_login (matches `last_login` column in dump)
                    using (var conn = DbDirectConnection.GetConnection())
                    {
                        conn.Open();
                        using (var up = new MySqlCommand("UPDATE users SET last_login = @LastLogin WHERE email = @Email", conn))
                        {
                            up.Parameters.AddWithValue("@LastLogin", DateTime.Now);
                            up.Parameters.AddWithValue("@Email", email);
                            up.ExecuteNonQuery();
                        }
                    }

                    // Set global session so other forms can read current user
                    Session.UserId = user["user_id"] == DBNull.Value ? (int?)null : Convert.ToInt32(user["user_id"]);
                    Session.Email = email;
                    Session.FirstName = firstName;
                    Session.LastName = lastName;
                    Session.Role = role;

                    MessageBox.Show($"Welcome {firstName} {lastName}!\n\nRole: {role}", "Login Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Open Dashboard for both Admin and Student and pass role and name so Dashboard_Load shows appropriate welcome
                    Dashboard dashboardForm = new Dashboard
                    {
                        Email = email,
                        UserId = Session.UserId,
                        LastName = lastName
                    };

                    dashboardForm.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Invalid Email/Student ID or Password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtPassword.Clear();
                    txtPassword.Focus();
                }
            }
            catch (Exception ex)
            {
                // Show full exception for debugging (stack trace)
                MessageBox.Show($"Database Error: {ex.ToString()}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void linkLabelSignup_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Register register = new Register();
            register.Show();
            this.Hide();
        }

        private void linkLabelforgotpassword_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            MessageBox.Show("Please contact your system administrator to reset your password.\n\nEmail: admin@system.com",
                            "Forgot Password",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
        }

        private void PanelBackgroud_Paint(object sender, PaintEventArgs e)
        {

        }
    }

}
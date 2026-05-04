using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Login_Signup
{
    public partial class profile : Form
    {
        private int? userId;
        private string? userEmail;

        public profile() : this(null, null) { }

        public profile(int id) : this(id, null) { }

        public profile(string email) : this(null, email) { }

        private profile(int? id, string? email)
        {
            InitializeComponent();
            userId = id;
            userEmail = email;

            Load += Profile_Load;
            changeInfo.Click += ChangeInfo_Click;
        }

        private void Profile_Load(object? sender, EventArgs e)
        {
            LoadUser();
        }

        private void LoadUser()
        {
            try
            {
                using var conn = DbDirectConnection.GetConnection();
                conn.Open();

                string where;
                var cmd = new MySqlCommand();
                cmd.Connection = conn;

                if (userId.HasValue)
                {
                    where = "u.user_id = @UserId";
                    cmd.Parameters.AddWithValue("@UserId", userId.Value);
                }
                else if (!string.IsNullOrWhiteSpace(userEmail))
                {
                    where = "u.email = @Email";
                    cmd.Parameters.AddWithValue("@Email", userEmail!.Trim());
                }
                else if (!string.IsNullOrWhiteSpace(txtEmail.Text))
                {
                    where = "u.email = @Email";
                    cmd.Parameters.AddWithValue("@Email", txtEmail.Text.Trim());
                }
                else
                {
                    MessageBox.Show("No user specified.", "Profile", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Close();
                    return;
                }

                cmd.CommandText = @"
SELECT
    u.user_id,
    u.student_id,
    u.email,
    u.first_name,
    u.last_name,
    u.password,
    c.course_name,
    y.year_level_name,
    u.section
FROM users u
LEFT JOIN courses c ON u.course_id = c.course_id
LEFT JOIN year_levels y ON u.year_level_id = y.year_level_id
WHERE " + where + @"
LIMIT 1;
";
                using var reader = cmd.ExecuteReader();
                if (!reader.Read())
                {
                    MessageBox.Show("User not found.", "Profile", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Close();
                    return;
                }

                userId = Convert.ToInt32(reader["user_id"]);
                // populate UI (labels and also text box where appropriate)
                studentId.Text = reader["student_id"]?.ToString() ?? "";
                email.Text = reader["email"]?.ToString() ?? "";
                txtEmail.Text = reader["email"]?.ToString() ?? "";
                firstName.Text = reader["first_name"]?.ToString() ?? "";
                lastName.Text = reader["last_name"]?.ToString() ?? "";
                course.Text = reader["course_name"]?.ToString() ?? "";
                yearLevel.Text = reader["year_level_name"]?.ToString() ?? "";
                section.Text = reader["section"]?.ToString() ?? "";
                // Be careful with passwords in production — showing only because DB stores plain text in your dump.
                password.Text = reader["password"]?.ToString() ?? "";

                // ensure sidebar name/role update if controls exist
                try { nameHolder.Text = $"{firstName.Text} {lastName.Text}".Trim(); } catch { }
                try { roleHolder.Text = "Student"; } catch { }
                try { titleHolder.Text = "My Profile"; } catch { }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load profile: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Close();
            }
        }

        private void ChangeInfo_Click(object? sender, EventArgs e)
        {
            if (!userId.HasValue)
            {
                MessageBox.Show("Cannot edit: missing user identifier.", "Edit Profile", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using var edit = new User_Info_edit(userId.Value);
                var dr = edit.ShowDialog(this);
                if (dr == DialogResult.OK)
                {
                    // reload after successful edit
                    LoadUser();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to open edit form: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void changeInfo_Click(object? sender, EventArgs e)
        {
            // Designer wires to this exact name. Forward to the existing handler.
            try
            {
                ChangeInfo_Click(sender, e);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to open edit form: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

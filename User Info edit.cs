using System;
using System.Data;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Login_Signup
{
    public partial class User_Info_edit : Form
    {
        private int? userId;
        // keep existing FK values so we don't lose them if form doesn't expose controls to change them
        private int? courseId;
        private int? yearLevelId;
        private string? sectionDb;
        private string existingPassword = string.Empty;

        public User_Info_edit()
        {
            InitializeComponent();
            WireEvents();
        }

        // Open by user_id
        public User_Info_edit(int id) : this()
        {
            userId = id;
        }

        // Open by email
        public User_Info_edit(string email) : this()
        {
            // resolve user_id by email at load time
            txtEmail.Text = email;
        }

        private void WireEvents()
        {
            Load += User_Info_edit_Load;
            btnSaveChanges.Click += BtnSaveChanges_Click;
            btnCancel.Click += BtnCancel_Click;
            btnExit.Click += BtnCancel_Click;
        }

        private int? GetUserId()
        {
            return userId;
        }

        // Corrected signature: event handlers must match (object, EventArgs)
        private void User_Info_edit_Load(object? sender, EventArgs e)
        {
            try
            {
                using var conn = DbDirectConnection.GetConnection();
                conn.Open();

                // Decide how to identify user: userId or txtEmail content
                string where;
                var cmd = new MySqlCommand();
                cmd.Connection = conn;

                if (userId.HasValue)
                {
                    where = "u.user_id = @UserId";
                    cmd.Parameters.AddWithValue("@UserId", userId.Value);
                }
                else if (!string.IsNullOrWhiteSpace(txtEmail.Text))
                {
                    where = "u.email = @Email";
                    cmd.Parameters.AddWithValue("@Email", txtEmail.Text.Trim());
                }
                else
                {
                    MessageBox.Show("No user specified to edit.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    Close();
                    return;
                }

                cmd.CommandText = $@"
SELECT
    u.user_id,
    u.student_id,
    u.email,
    u.first_name,
    u.last_name,
    u.password,
    u.course_id,
    u.year_level_id,
    u.section
FROM users u
WHERE {where}
LIMIT 1;
";
                using var reader = cmd.ExecuteReader();
                if (!reader.Read())
                {
                    MessageBox.Show("User not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Close();
                    return;
                }

                // populate fields
                var id = Convert.ToInt32(reader["user_id"]);
                userId = id; // now allowed because userId is mutable

                txtStudentId.Text = reader["student_id"]?.ToString() ?? "";
                txtEmail.Text = reader["email"]?.ToString() ?? "";
                txtFirstName.Text = reader["first_name"]?.ToString() ?? "";
                txtLastName.Text = reader["last_name"]?.ToString() ?? "";

                existingPassword = reader["password"]?.ToString() ?? "";
                // leave password textboxes empty (user enters new password to change)
                txtPassword.Text = "";
                txtConfirmPassword.Text = "";

                // store FK values so update preserves them (form doesn't expose course/year)
                courseId = reader["course_id"] == DBNull.Value ? null : (int?)Convert.ToInt32(reader["course_id"]);
                yearLevelId = reader["year_level_id"] == DBNull.Value ? null : (int?)Convert.ToInt32(reader["year_level_id"]);
                sectionDb = reader["section"]?.ToString() ?? "";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed loading user info: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Close();
            }
        }

        private void BtnSaveChanges_Click(object? sender, EventArgs e)
        {
            // Basic validation
            var sid = txtStudentId.Text.Trim();
            var email = txtEmail.Text.Trim();
            var first = txtFirstName.Text.Trim();
            var last = txtLastName.Text.Trim();
            var pwd = txtPassword.Text;
            var pwdConfirm = txtConfirmPassword.Text;

            if (string.IsNullOrEmpty(sid) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(first) || string.IsNullOrEmpty(last))
            {
                MessageBox.Show("Student ID, Email, First Name and Last Name are required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!IsValidEmail(email))
            {
                MessageBox.Show("Please enter a valid email address.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Focus();
                return;
            }

            bool wantsPassword = !string.IsNullOrEmpty(pwd) || !string.IsNullOrEmpty(pwdConfirm);
            if (wantsPassword)
            {
                if (pwd.Length < 6)
                {
                    MessageBox.Show("Password must be at least 6 characters.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtPassword.Focus();
                    return;
                }
                if (pwd != pwdConfirm)
                {
                    MessageBox.Show("Password and Confirm Password do not match.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtConfirmPassword.Focus();
                    return;
                }
            }

            try
            {
                using var conn = DbDirectConnection.GetConnection();
                conn.Open();

                // check duplicates: email and student_id
                using (var chkEmail = new MySqlCommand("SELECT COUNT(*) FROM users WHERE email = @Email AND user_id <> @Id", conn))
                {
                    chkEmail.Parameters.AddWithValue("@Email", email);
                    chkEmail.Parameters.AddWithValue("@Id", userId ?? 0);
                    var c = Convert.ToInt32(chkEmail.ExecuteScalar() ?? 0);
                    if (c > 0)
                    {
                        MessageBox.Show("Email is already used by another account.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

                using (var chkSid = new MySqlCommand("SELECT COUNT(*) FROM users WHERE student_id = @StudentId AND user_id <> @Id", conn))
                {
                    chkSid.Parameters.AddWithValue("@StudentId", sid);
                    chkSid.Parameters.AddWithValue("@Id", userId ?? 0);
                    var c = Convert.ToInt32(chkSid.ExecuteScalar() ?? 0);
                    if (c > 0)
                    {
                        MessageBox.Show("Student ID is already used by another account.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

                // Build update statement. Preserve course_id/year_level_id/section stored earlier.
                var sql = new System.Text.StringBuilder();
                sql.Append("UPDATE users SET student_id = @StudentId, first_name = @FirstName, last_name = @LastName, email = @Email, ");
                sql.Append("course_id = @CourseId, year_level_id = @YearLevelId, section = @Section");

                if (wantsPassword)
                {
                    sql.Append(", password = @Password");
                }

                sql.Append(" WHERE user_id = @Id");

                using var upd = new MySqlCommand(sql.ToString(), conn);
                upd.Parameters.AddWithValue("@StudentId", sid);
                upd.Parameters.AddWithValue("@FirstName", first);
                upd.Parameters.AddWithValue("@LastName", last);
                upd.Parameters.AddWithValue("@Email", email);
                upd.Parameters.AddWithValue("@CourseId", courseId ?? (object)DBNull.Value);
                upd.Parameters.AddWithValue("@YearLevelId", yearLevelId ?? (object)DBNull.Value);
                upd.Parameters.AddWithValue("@Section", sectionDb ?? "");
                if (wantsPassword)
                {
                    // Note: dump uses plain text. Strongly recommend hashing; keeping plain per dump.
                    upd.Parameters.AddWithValue("@Password", pwd);
                }
                upd.Parameters.AddWithValue("@Id", userId ?? 0);

                var affected = upd.ExecuteNonQuery();
                if (affected > 0)
                {
                    MessageBox.Show("Profile updated successfully.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    DialogResult = DialogResult.OK;
                    Close();
                }
                else
                {
                    MessageBox.Show("No changes were saved. The record might not exist anymore.", "Update", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Update failed: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnCancel_Click(object? sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private static bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email)) return false;
            try
            {
                // simple regex
                return Regex.IsMatch(email,
                    @"^[^@\s]+@[^@\s]+\.[^@\s]+$",
                    RegexOptions.IgnoreCase, TimeSpan.FromMilliseconds(250));
            }
            catch
            {
                return false;
            }
        }

        private void guna2Separator2_Click(object sender, EventArgs e)
        {
            // existing empty handler - left intentionally
        }
    }
}

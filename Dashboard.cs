using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Login_Signup
{
    public partial class Dashboard : Form
    {
        // Identifiers set by the caller (Login). Prefer email, fall back to user_id if provided.
        public string? Email { get; set; }
        public int? UserId { get; set; }

        // Cached profile fields
        public string Role { get; private set; } = "Student";
        public string FirstName { get; private set; } = string.Empty;
        public string LastName { get; set; }
        public string StudentId { get; private set; } = string.Empty;
        public string CourseName { get; private set; } = string.Empty;
        public string YearLevelName { get; private set; } = string.Empty;
        public string Section { get; private set; } = string.Empty;

        // Timer to refresh numeric metrics periodically (keeps lblTotalStudent active)
        private System.Windows.Forms.Timer metricsTimer;

        public Dashboard()
        {
            InitializeComponent();

            // Ensure Load handler runs even if designer didn't wire it.
            this.Load += Dashboard_Load;

            // Wire clickable sidebar name to open profile
            try
            {
                nameHolder.Click += NameHolder_Click;
            }
            catch
            {
                // ignore if control not present
            }

            // Create timer to refresh metrics (runs on UI thread)
            metricsTimer = new System.Windows.Forms.Timer
            {
                Interval = 5000 // refresh every 5 seconds (adjust as needed)
            };
            metricsTimer.Tick += MetricsTimer_Tick;
            // stop/dispose handled in FormClosed
            this.FormClosed += Dashboard_FormClosed;
        }

        private void Dashboard_Load(object? sender, EventArgs e)
        {
            // If we have identifying info, refresh from DB to ensure latest values
            TryLoadUserFromDatabase();

            // Update UI after load
            UpdateNameAndRoleDisplay();

            // initial metrics load and start periodic refresh
            UpdateMetricsFromDb();
            try { metricsTimer.Start(); } catch { /* ignore start failures */ }
        }

        private void MetricsTimer_Tick(object? sender, EventArgs e)
        {
            // Refresh metrics periodically
            UpdateMetricsFromDb();
        }

        private void Dashboard_FormClosed(object? sender, FormClosedEventArgs e)
        {
            try
            {
                metricsTimer?.Stop();
                metricsTimer?.Dispose();
            }
            catch { }
        }

        // Try to load user info from DB (email, student_id or user_id)
        private void TryLoadUserFromDatabase()
        {
            try
            {
                using var conn = DbDirectConnection.GetConnection();
                conn.Open();

                var sql = @"
SELECT
    u.user_id,
    u.student_id,
    u.email,
    u.first_name,
    u.last_name,
    u.section,
    c.course_name,
    y.year_level_name,
    r.role_name
FROM users u
LEFT JOIN courses c ON u.course_id = c.course_id
LEFT JOIN year_levels y ON u.year_level_id = y.year_level_id
LEFT JOIN roles r ON u.user_role_id = r.role_id
WHERE 1 = 0
";

                // Build WHERE depending on provided identifiers
                if (!string.IsNullOrWhiteSpace(Email))
                {
                    sql += " OR u.email = @Ident OR u.student_id = @Ident";
                }
                if (UserId.HasValue)
                {
                    sql += " OR u.user_id = @UserId";
                }

                using var cmd = new MySqlCommand(sql, conn);
                if (!string.IsNullOrWhiteSpace(Email))
                {
                    cmd.Parameters.AddWithValue("@Ident", Email.Trim());
                }
                if (UserId.HasValue)
                {
                    cmd.Parameters.AddWithValue("@UserId", UserId.Value);
                }

                using var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    // Map DB fields to properties
                    if (reader["first_name"] != DBNull.Value) FirstName = reader["first_name"].ToString()!;
                    if (reader["last_name"] != DBNull.Value) LastName = reader["last_name"].ToString()!;
                    if (reader["student_id"] != DBNull.Value) StudentId = reader["student_id"].ToString()!;
                    if (reader["course_name"] != DBNull.Value) CourseName = reader["course_name"].ToString()!;
                    if (reader["year_level_name"] != DBNull.Value) YearLevelName = reader["year_level_name"].ToString()!;
                    if (reader["section"] != DBNull.Value) Section = reader["section"].ToString()!;
                    if (reader["role_name"] != DBNull.Value) Role = reader["role_name"].ToString()!;

                    // Ensure Email/UserId reflect DB
                    if (reader["email"] != DBNull.Value) Email = reader["email"].ToString();
                    if (reader["user_id"] != DBNull.Value) UserId = Convert.ToInt32(reader["user_id"]);
                }
            }
            catch
            {
                // Keep silent on DB errors here to avoid blocking UI; UpdateNameAndRoleDisplay will use whatever data we have.
            }
        }

        // Centralized welcome, role and title display logic
        private void UpdateNameAndRoleDisplay()
        {
            // Prefer full name when available
            var fullName = $"{FirstName} {LastName}".Trim();
            if (!string.IsNullOrEmpty(fullName))
            {
                try { lblWelcome.Text = $"Welcome, {fullName}!"; } catch { }
                try { nameHolder.Text = fullName; } catch { }
            }
            else
            {
                if (string.Equals(Role, "Admin", StringComparison.OrdinalIgnoreCase))
                {
                    try { lblWelcome.Text = "Welcome, Admin!"; } catch { }
                    try { nameHolder.Text = "Admin"; } catch { }
                }
                else
                {
                    try { lblWelcome.Text = "Welcome, Student!"; } catch { }
                    try { nameHolder.Text = "Student"; } catch { }
                }
            }

            // Role text for sidebar
            try
            {
                if (!string.IsNullOrEmpty(Role))
                {
                    if (string.Equals(Role, "Admin", StringComparison.OrdinalIgnoreCase))
                        roleHolder.Text = "System Administrator";
                    else if (string.Equals(Role, "Student", StringComparison.OrdinalIgnoreCase))
                        roleHolder.Text = "Student";
                    else
                        roleHolder.Text = Role;
                }
            }
            catch { }

            // Optional: show additional quick info in title area (StudentId or Course)
            try
            {
                if (!string.IsNullOrEmpty(StudentId))
                {
                    titleHolder.Text = StudentId;
                }
                else if (!string.IsNullOrEmpty(CourseName))
                {
                    titleHolder.Text = CourseName;
                }
                else
                {
                    titleHolder.Text = string.Equals(Role, "Admin", StringComparison.OrdinalIgnoreCase) ? "Admin Panel" : "Student Panel";
                }
            }
            catch { }
        }

        // Update numeric metrics in the dashboard panels (total students, active courses)
        // This updates lblTotalStudent with the count of users where user_role_id = 1 (students)
        // and lblActiveCourses with the count of distinct course_id assigned to users,
        // excluding course_id = 10 (that course is ignored for the active count).
        private void UpdateMetricsFromDb()
        {
            try
            {
                using var conn = DbDirectConnection.GetConnection();
                conn.Open();

                // Count students only (user_role_id = 1)
                using (var cmd = new MySqlCommand("SELECT COUNT(*) FROM users WHERE user_role_id = 1", conn))
                {
                    var res = cmd.ExecuteScalar();
                    int totalStudents = res == null ? 0 : Convert.ToInt32(res);
                    try { lblTotalStudent.Text = totalStudents.ToString(); } catch { }
                }

                // Count active courses = number of distinct course_id that have students assigned,
                // but exclude course_id = 10 from counting.
                using (var cmd2 = new MySqlCommand(@"
SELECT COUNT(DISTINCT course_id) 
FROM users 
WHERE course_id IS NOT NULL 
  AND course_id != 0 
  AND course_id != 10
", conn))
                {
                    var res2 = cmd2.ExecuteScalar();
                    int activeCourses = res2 == null ? 0 : Convert.ToInt32(res2);
                    try { lblActiveCourses.Text = activeCourses.ToString(); } catch { }
                }
            }
            catch
            {
                // keep designer values if DB unavailable; do not throw
            }
        }

        // Open profile when sidebar name is clicked
        private void NameHolder_Click(object? sender, EventArgs e)
        {
            // prefer email; fall back to student id or user id
            if (string.IsNullOrWhiteSpace(Email) && string.IsNullOrWhiteSpace(StudentId) && !UserId.HasValue)
            {
                MessageBox.Show("No user information available to open the profile.", "Profile", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                profile prof;
                if (!string.IsNullOrWhiteSpace(Email))
                    prof = new profile(Email!);
                else if (!string.IsNullOrWhiteSpace(StudentId))
                    prof = new profile(StudentId); // uses the constructor that accepts a single string argument
                else
                    prof = new profile(UserId!.Value);

                prof.ShowDialog(this);

                // reload in case profile was changed
                TryLoadUserFromDatabase();
                UpdateNameAndRoleDisplay();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to open profile: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Dashboard button - already on Dashboard page
        private void btnDashboard1_Click(object sender, EventArgs e)
        {
            UpdateNameAndRoleDisplay();
        }

        // Students button - Navigate to user.cs (Student Management)
        private void btnStudent1_Click(object sender, EventArgs e)
        {
            user userForm = new user();
            userForm.Show();
            this.Hide();
        }

        // Courses button
        private void btnCourse1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Courses Management - Coming Soon!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // Faculty button
        private void btnFaculty1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Faculty Management - Coming Soon!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // Attendance button
        private void btnAttendance1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Attendance Tracking - Coming Soon!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // Grades button
        private void btnGrades1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Grade Management - Coming Soon!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // Reports button
        private void btnReports1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Reports - Coming Soon!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // Ratings button
        private void btnRatings1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Ratings & Evaluations - Coming Soon!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // Designer placeholder methods (keep signatures to match designer)
        private void guna2Button2_Click(object sender, EventArgs e) { }
        private void guna2Separator1_Click(object sender, EventArgs e) { }
        private void guna2vSeparator1_Click(object sender, EventArgs e) { }
        private void guna2Button10_Click(object sender, EventArgs e) { }
        private void guna2HtmlLabel3_Click(object sender, EventArgs e) { }
        private void guna2Panel1_Paint(object sender, PaintEventArgs e) { }
        private void guna2Panel4_Paint(object sender, PaintEventArgs e) { }

        private void btnStudent1_Click_1(object sender, EventArgs e)
        {
            user userform = new user();
            userform.Show();
            this.Hide();
        }

        private void guna2Button13_Click(object sender, EventArgs e)
        {
        }
    }
}
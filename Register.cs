using System;
using System.Data;
using MySql.Data.MySqlClient;
using System.Windows.Forms;

namespace Login_Signup
{
    public partial class Register : Form
    {
        public Register()
        {
            InitializeComponent();

            // wire UI events
            this.btnCreateAccount.Click += btnCreateAccount_Click;
            this.linkLabelLogin.LinkClicked += linkLabelLogin_LinkClicked;

            // Make password fields masked by default and allow eye-icon toggle
            try
            {
                // Guna2TextBox supports PasswordChar; start masked
                txtPassword.PasswordChar = '●';
                txtConfirmPassword.PasswordChar = '●';

                // Toggle on icon click
                txtPassword.IconRightClick += TxtPassword_IconRightClick;
                txtConfirmPassword.IconRightClick += TxtConfirmPassword_IconRightClick;
            }
            catch
            {
                // ignore if control not yet ready in designer scenarios
            }

            LoadCoursesFromDb();
            LoadYearLevelsFromDb();
            LoadComboBoxes();

            // optional: remove TestDbConnection() after you confirm DB works
            TestDbConnection();
        }

        // toggle handler helpers
        private void TxtPassword_IconRightClick(object? sender, EventArgs e)
        {
            if (sender is Guna.UI2.WinForms.Guna2TextBox tb) TogglePassword(tb);
        }

        private void TxtConfirmPassword_IconRightClick(object? sender, EventArgs e)
        {
            if (sender is Guna.UI2.WinForms.Guna2TextBox tb) TogglePassword(tb);
        }

        private static void TogglePassword(Guna.UI2.WinForms.Guna2TextBox tb)
        {
            if (tb == null) return;

            // If currently masked (PasswordChar set), unmask by clearing PasswordChar.
            // Otherwise set a visible bullet char to mask again.
            tb.PasswordChar = tb.PasswordChar == '\0' ? '●' : '\0';
        }

        // add to Register class for quick debugging (call once from ctor)
        private void TestDbConnection()
        {
            try
            {
                using var conn = DbDirectConnection.GetConnection();
                conn.Open();
                MessageBox.Show("DB connected OK: " + conn.Database, "DB Test", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("DB connection failed: " + ex.Message, "DB Test", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadComboBoxes()
        {
            if (cmbCourse.Items.Count > 0 && cmbCourse.SelectedIndex == -1)
            {
                cmbCourse.SelectedIndex = 0;
            }

            if (cmbYearlevel.Items.Count > 0 && cmbYearlevel.SelectedIndex == -1)
            {
                cmbYearlevel.SelectedIndex = 0;
            }

            if (cmbsSections.Items.Count > 0 && cmbsSections.SelectedIndex == -1)
            {
                cmbsSections.SelectedIndex = 0;
            }
        }

        private void LoadCoursesFromDb()
        {
            var dt = new DataTable();
            using var conn = DbDirectConnection.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand("SELECT course_id, course_name FROM courses ORDER BY course_name", conn);
            using var adapter = new MySqlDataAdapter(cmd);
            adapter.Fill(dt);

            // Insert a placeholder first row so the UI still shows "Course"
            var placeholder = dt.NewRow();
            placeholder["course_id"] = 0;
            placeholder["course_name"] = "Course";
            dt.Rows.InsertAt(placeholder, 0);

            cmbCourse.DisplayMember = "course_name";
            cmbCourse.ValueMember = "course_id";
            cmbCourse.DataSource = dt;
        }

        private void LoadYearLevelsFromDb()
        {
            var dt = new DataTable();
            using var conn = DbDirectConnection.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand("SELECT year_level_id, year_level_name FROM year_levels ORDER BY year_level_id", conn);
            using var adapter = new MySqlDataAdapter(cmd);
            adapter.Fill(dt);

            var placeholder = dt.NewRow();
            placeholder["year_level_id"] = 0;
            placeholder["year_level_name"] = "Year Level";
            dt.Rows.InsertAt(placeholder, 0);

            cmbYearlevel.DisplayMember = "year_level_name";
            cmbYearlevel.ValueMember = "year_level_id";
            cmbYearlevel.DataSource = dt;
        }

        private void btnCreateAccount_Click(object sender, EventArgs e)
        {
            try
            {
                // --- validation (unchanged) ---
                if (string.IsNullOrWhiteSpace(txtStudentId.Text)) { MessageBox.Show("Please enter Student ID.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning); txtStudentId.Focus(); return; }
                if (string.IsNullOrWhiteSpace(txtFirstName.Text)) { MessageBox.Show("Please enter First Name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning); txtFirstName.Focus(); return; }
                if (string.IsNullOrWhiteSpace(txtLastName.Text)) { MessageBox.Show("Please enter Last Name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning); txtLastName.Focus(); return; }
                if (string.IsNullOrWhiteSpace(txtEmail.Text) || !txtEmail.Text.Contains("@") || !txtEmail.Text.Contains(".")) { MessageBox.Show("Please enter a valid Email.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning); txtEmail.Focus(); return; }
                if (string.IsNullOrWhiteSpace(txtPassword.Text) || txtPassword.Text.Length < 6) { MessageBox.Show("Password must be at least 6 characters.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning); txtPassword.Focus(); return; }
                if (txtPassword.Text != txtConfirmPassword.Text) { MessageBox.Show("Passwords do not match!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning); txtConfirmPassword.Clear(); txtConfirmPassword.Focus(); return; }
                if (cmbCourse.SelectedIndex == 0 || cmbCourse.Text == "Course") { MessageBox.Show("Please select a Course.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning); cmbCourse.Focus(); return; }
                if (cmbYearlevel.SelectedIndex == 0 || cmbYearlevel.Text == "Year Level") { MessageBox.Show("Please select Year Level.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning); cmbYearlevel.Focus(); return; }
                if (cmbsSections.SelectedIndex == 0 || cmbsSections.Text == "Sections") { MessageBox.Show("Please select Section.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning); cmbsSections.Focus(); return; }
                if (!chkTermsIAgree.Checked) { MessageBox.Show("Please agree to the Terms & Conditions.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

                // Normalize values so they match DB
                string courseNormalized = cmbCourse.Text.Trim();
                string yearLevelNormalized = NormalizeYearLevel(cmbYearlevel.Text.Trim());
                string sectionNormalized = NormalizeSection(cmbsSections.Text.Trim());

                // If normalization failed, show message and abort
                if (string.IsNullOrEmpty(yearLevelNormalized))
                {
                    MessageBox.Show("Unsupported Year Level selected. Please choose a valid Year Level.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cmbYearlevel.Focus();
                    return;
                }

                if (string.IsNullOrEmpty(sectionNormalized))
                {
                    MessageBox.Show("Unsupported Section selected. Please choose a valid Section.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cmbsSections.Focus();
                    return;
                }

#if DEBUG
                try
                {
                    MessageBox.Show($"DEBUG insert values:\nStudentId={txtStudentId.Text.Trim()}\nFirstName={txtFirstName.Text.Trim()}\nLastName={txtLastName.Text.Trim()}\nEmail={txtEmail.Text.Trim()}\nCourse={courseNormalized}\nYearLevel={yearLevelNormalized}\nSection={sectionNormalized}\nRole={(txtEmail.Text.ToLower().Contains("admin") ? "Admin" : "Student")}", "Insert Debug", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch { }
#endif

                // Use centralized connection
                using (var conn = DbDirectConnection.GetConnection())
                {
                    conn.Open();

                    // Check existing student_id (matches dump: `student_id`)
                    using (var checkId = new MySqlCommand("SELECT COUNT(*) FROM users WHERE student_id = @StudentId", conn))
                    {
                        checkId.Parameters.AddWithValue("@StudentId", txtStudentId.Text.Trim());
                        var exists = Convert.ToInt32(checkId.ExecuteScalar() ?? 0) > 0;
                        if (exists)
                        {
                            MessageBox.Show("Student ID already exists!", "Registration Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            txtStudentId.Clear(); txtStudentId.Focus();
                            return;
                        }
                    }

                    // Check existing email (matches dump: `email`)
                    using (var checkEmail = new MySqlCommand("SELECT COUNT(*) FROM users WHERE email = @Email", conn))
                    {
                        checkEmail.Parameters.AddWithValue("@Email", txtEmail.Text.Trim());
                        var exists = Convert.ToInt32(checkEmail.ExecuteScalar() ?? 0) > 0;
                        if (exists)
                        {
                            MessageBox.Show("Email already registered!", "Registration Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            txtEmail.Clear(); txtEmail.Focus();
                            return;
                        }
                    }

                    // Resolve course_id robustly:
                    int courseId = 0;

                    // 1) If combo is data-bound use SelectedValue
                    if (cmbCourse.DataSource != null && int.TryParse(cmbCourse.SelectedValue?.ToString(), out var parsedCourseId) && parsedCourseId > 0)
                    {
                        courseId = parsedCourseId;
                    }
                    else
                    {
                        // 2) Try to find by displayed text or by common short-code mapping
                        string selectedCourseText = (cmbCourse.Text ?? "").Trim();
                        if (string.IsNullOrEmpty(selectedCourseText) || selectedCourseText == "Course")
                        {
                            MessageBox.Show("Please select a valid Course.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            cmbCourse.Focus();  
                            return;
                        }

                        // Short-code -> full name mapping to support designer items like "BSEd"
                        var shortToFull = new System.Collections.Generic.Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
                        {
                            { "BEEd", "Bachelor of Elementary Education" },
                            { "BSEd", "Bachelor of Secondary Education" },
                            { "BTLEd", "Bachelor of Technical and Livelihood Education" }, // may not exist in DB
                            { "BPEd", "Bachelor of Physical Education" },
                            { "BSBA", "Bachelor of Science in Business Administration" },
                            { "BSN", "Bachelor of Science in Nursing" },
                            { "BPA", "Bachelor of Public Administration" },
                            { "AB English", "Bachelor of Arts in English Language" },
                            { "BSIT", "Bachelor of Science in Information Technology" },
                            { "BECEd", "Bachelor of Early Childhood Education" }
                        };

                        // Try exact match first
                        using (var getCourse = new MySqlCommand("SELECT course_id FROM courses WHERE course_name = @CourseName LIMIT 1", conn))
                        {
                            getCourse.Parameters.AddWithValue("@CourseName", selectedCourseText);
                            var res = getCourse.ExecuteScalar();
                            if (res != null)
                            {
                                courseId = Convert.ToInt32(res);
                            }
                            else
                            {
                                // Try mapped full name for a short-code
                                if (shortToFull.TryGetValue(selectedCourseText, out var mappedFull))
                                {
                                    getCourse.Parameters["@CourseName"].Value = mappedFull;
                                    res = getCourse.ExecuteScalar();
                                    if (res != null) courseId = Convert.ToInt32(res);
                                }

                                // Last fallback: LIKE search (matches parts of name)
                                if (courseId == 0)
                                {
                                    using var getCourseLike = new MySqlCommand("SELECT course_id FROM courses WHERE course_name LIKE @LikeName LIMIT 1", conn);
                                    getCourseLike.Parameters.AddWithValue("@LikeName", $"%{selectedCourseText}%");
                                    var resLike = getCourseLike.ExecuteScalar();
                                    if (resLike != null) courseId = Convert.ToInt32(resLike);
                                }
                            }
                        }

                        if (courseId == 0)
                        {
                            MessageBox.Show("Selected course not found in database. Please contact admin.", "Registration Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                    }

                    // Resolve year_level_id robustly:
                    int yearLevelId = 0;
                    if (!int.TryParse(cmbYearlevel.SelectedValue?.ToString(), out yearLevelId) || yearLevelId == 0)
                    {
                        // fallback: use normalized text (e.g. "1st Year")
                        using var getYear = new MySqlCommand("SELECT year_level_id FROM year_levels WHERE year_level_name = @YearLevelName LIMIT 1", conn);
                        getYear.Parameters.AddWithValue("@YearLevelName", yearLevelNormalized);
                        var res = getYear.ExecuteScalar();
                        if (res == null)
                        {
                            MessageBox.Show("Please select a valid Year Level.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            cmbYearlevel.Focus();
                            return;
                        }
                        yearLevelId = Convert.ToInt32(res);
                    }

                    // Map role to user_role_id (dump: roles {1 Student, 2 Admin})
                    int userRoleId = txtEmail.Text.ToLower().Contains("admin") ? 2 : 1;

                    // Insert using columns that match the `infosys` dump
                    using (var insert = new MySqlCommand(@"
INSERT INTO users (student_id, first_name, last_name, email, password, course_id, year_level_id, section, user_role_id, date_created)
VALUES (@StudentId, @FirstName, @LastName, @Email, @Password, @CourseId, @YearLevelId, @Section, @UserRoleId, @DateCreated)", conn))
                    {
                        insert.Parameters.AddWithValue("@StudentId", txtStudentId.Text.Trim());
                        insert.Parameters.AddWithValue("@FirstName", txtFirstName.Text.Trim());
                        insert.Parameters.AddWithValue("@LastName", txtLastName.Text.Trim());
                        insert.Parameters.AddWithValue("@Email", txtEmail.Text.Trim());
                        insert.Parameters.AddWithValue("@Password", txtPassword.Text);
                        insert.Parameters.AddWithValue("@CourseId", courseId);
                        insert.Parameters.AddWithValue("@YearLevelId", yearLevelId);
                        insert.Parameters.AddWithValue("@Section", sectionNormalized);
                        insert.Parameters.AddWithValue("@UserRoleId", userRoleId);
                        insert.Parameters.AddWithValue("@DateCreated", DateTime.Now);

                        try
                        {
                            var rows = insert.ExecuteNonQuery();
                            if (rows <= 0) throw new Exception("Insert failed.");
                        }
                        catch (MySqlException mex) when (mex.Number == 3819)
                        {
                            // CHECK constraint violation
                            MessageBox.Show($"Database Error: Check constraint violated.\n\nServer message:\n{mex.Message}\n\nRun SHOW CREATE TABLE `users`; in phpMyAdmin to inspect constraints.", "Registration Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                    }
                }

                MessageBox.Show("Account Created Successfully! You can now login.", "Registration Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

#if DEBUG
                try
                {
                    MessageBox.Show($"Connection string:\n{DbDirectConnection.ConnectionString}", "Database (debug)", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch { }
#endif

                txtStudentId.Clear(); txtFirstName.Clear(); txtLastName.Clear(); txtEmail.Clear();
                txtPassword.Clear(); txtConfirmPassword.Clear();
                cmbCourse.SelectedIndex = 0; cmbYearlevel.SelectedIndex = 0; cmbsSections.SelectedIndex = 0; chkTermsIAgree.Checked = false;

                var login = new Login();
                login.Show();
                this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Database Error: {ex.ToString()}", "Registration Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static string NormalizeYearLevel(string raw)
        {
            if (string.IsNullOrEmpty(raw)) return null;

            raw = raw.Trim();
            // common UI inputs -> DB style "1st Year", "2nd Year", "3rd Year", "4th Year"
            return raw.ToLower() switch
            {
                "first year" => "1st Year",
                "1st year" => "1st Year",
                "1" => "1st Year",
                "second year" => "2nd Year",
                "2nd year" => "2nd Year",
                "2" => "2nd Year",
                "third year" => "3rd Year",
                "3rd year" => "3rd Year",
                "3" => "3rd Year",
                "fourth year" => "4th Year",
                "4th year" => "4th Year",
                "4" => "4th Year",
                _ => raw // fallback: return as-is; may still fail constraint
            };
        }

        private static string NormalizeSection(string raw)
        {
            if (string.IsNullOrEmpty(raw)) return null;

            raw = raw.Trim();

            // If already a single letter, use uppercase
            if (raw.Length == 1 && char.IsLetter(raw[0]))
            {
                return raw.ToUpper();
            }

            // If numeric like "1", "2" convert to letters (1->A, 2->B, 3->C, 4->D)
            if (int.TryParse(raw, out int n))
            {
                if (n >= 1 && n <= 26) // map 1->A, 2->B...
                {
                    char c = (char)('A' + (n - 1));
                    return c.ToString();
                }
            }

            // Otherwise return cleaned string (may still fail DB check)
            return raw;
        }

        private void linkLabelLogin_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Login login = new Login();
            login.Show();
            this.Hide();
        }
    }
}
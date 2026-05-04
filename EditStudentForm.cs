using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Login_Signup
{
    public partial class EditStudentForm : Form
    {
        private readonly int userId;
        private readonly DataRowView row;
        private readonly bool isAdd;

        // Constructor for Edit (existing)
        public EditStudentForm(int id, DataRowView drv)
        {
            InitializeComponent();
            isAdd = false;
            userId = id;
            row = drv ?? throw new ArgumentNullException(nameof(drv));
            CommonSetup();
        }

        // Constructor for Add (new)
        public EditStudentForm()
        {
            InitializeComponent();
            isAdd = true;
            CommonSetup();
        }

        private void CommonSetup()
        {
            // borderless modal (panel-only)
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.CenterParent;
            ShowInTaskbar = false;
            ControlBox = false;
            Text = string.Empty;

            // ensure panel sits flush inside the form
            modalpanel.Location = new System.Drawing.Point(0, 0);
            ClientSize = new System.Drawing.Size(modalpanel.Width, modalpanel.Height);

            // match background so there is no visible chrome
            BackColor = modalpanel.FillColor;

            // wire events
            Load += EditStudentForm_Load;
            btnSaveChanges.Click += BtnSaveChanges_Click;
            btnCancel.Click += BtnCancel_Click;
            btnExit.Click += BtnCancel_Click;

            // set title / subtitle according to mode (designer names)
            lblstudent.Text = isAdd ? "Add New Student" : "Edit Student";
            lblinformation.Text = isAdd ? "Fill in the details to register a new student" : "Update the student information";

            // optional: allow dragging the panel to move the window
            bool dragging = false;
            System.Drawing.Point dragStart = System.Drawing.Point.Empty;
            modalpanel.MouseDown += (s, e) =>
            {
                if (e.Button == MouseButtons.Left) { dragging = true; dragStart = e.Location; }
            };
            modalpanel.MouseMove += (s, e) =>
            {
                if (dragging)
                {
                    var screen = modalpanel.PointToScreen(e.Location);
                    Location = new System.Drawing.Point(screen.X - dragStart.X, screen.Y - dragStart.Y);
                }
            };
            modalpanel.MouseUp += (s, e) => { dragging = false; };
        }

        private void EditStudentForm_Load(object? sender, EventArgs e)
        {
            // Load courses/year-levels from DB so combo items match the database values
            try
            {
                LoadCoursesFromDb();
                LoadYearLevelsFromDb();
            }
            catch
            {
                // Keep UI stable if DB isn't available — designer fallback items remain
            }

            // Ensure password fields visible
            txtPassword.Visible = true;
            txtConfirmPassword.Visible = true;
            txtPassword.PlaceholderText = isAdd ? "Password" : "New password (leave blank to keep)";
            txtConfirmPassword.PlaceholderText = isAdd ? "Confirm password" : "Confirm new password";
            txtPassword.BringToFront();
            txtConfirmPassword.BringToFront();

            if (isAdd)
            {
                // Clear fields for add
                txtStudentId.Text = "";
                txtFirstName.Text = "";
                txtLastName.Text = "";
                txtEmail.Text = "";

                // ensure combos show placeholder if present
                if (cmbCourse.Items.Count > 0) cmbCourse.SelectedIndex = 0;
                if (cmbYearlevel.Items.Count > 0) cmbYearlevel.SelectedIndex = 0;
                if (cmbsSections.Items.Count > 0) cmbsSections.SelectedIndex = 0;
                return;
            }

            // populate controls from the DataRowView for edit
            txtStudentId.Text = row["StudentId"]?.ToString() ?? "";
            txtFirstName.Text = row["FirstName"]?.ToString() ?? "";
            txtLastName.Text = row["LastName"]?.ToString() ?? "";
            txtEmail.Text = row["Email"]?.ToString() ?? "";

            // Course: select matching item
            var course = row["Course"]?.ToString() ?? "";
            if (!string.IsNullOrEmpty(course))
            {
                // If combo is data-bound (DisplayMember set) FindStringExact will search display text
                int found = -1;
                try { found = cmbCourse.FindStringExact(course); } catch { found = -1; }
                if (found >= 0)
                {
                    cmbCourse.SelectedIndex = found;
                }
                else
                {
                    // fallback: iterate Items (handles designer hardcoded strings)
                    for (int i = 0; i < cmbCourse.Items.Count; i++)
                    {
                        if (string.Equals(cmbCourse.GetItemText(cmbCourse.Items[i]), course, StringComparison.OrdinalIgnoreCase))
                        {
                            cmbCourse.SelectedIndex = i;
                            break;
                        }
                    }
                }
            }

            // Year level mapping DB -> combo
            var yl = (row["YearLevel"]?.ToString() ?? "").Trim();
            var dbYearToCombo = new System.Collections.Generic.Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                { "1st Year", "First Year" },
                { "2nd Year", "Second Year" },
                { "3rd Year", "Third Year" },
                { "4th Year", "Fourth Year" },
                { "First Year", "First Year" },
                { "Second Year", "Second Year" },
                { "Third Year", "Third Year" },
                { "Fourth Year", "Fourth Year" }
            };
            string desiredYearItem = dbYearToCombo.TryGetValue(yl, out var mappedYear) ? mappedYear : yl;

            int foundYear = -1;
            try { foundYear = cmbYearlevel.FindStringExact(desiredYearItem); } catch { foundYear = -1; }
            if (foundYear >= 0)
            {
                cmbYearlevel.SelectedIndex = foundYear;
            }
            else
            {
                for (int i = 0; i < cmbYearlevel.Items.Count; i++)
                {
                    var item = cmbYearlevel.GetItemText(cmbYearlevel.Items[i]) ?? "";
                    if (string.Equals(item, desiredYearItem, StringComparison.OrdinalIgnoreCase))
                    {
                        cmbYearlevel.SelectedIndex = i;
                        break;
                    }
                }
            }

            // Section: map DB letter -> combo number
            var sec = (row["Section"]?.ToString() ?? "").Trim();
            string desiredSectionItem = sec switch
            {
                "A" => "1",
                "B" => "2",
                "C" => "3",
                _ => sec
            };
            int foundSec = -1;
            try { foundSec = cmbsSections.FindStringExact(desiredSectionItem); } catch { foundSec = -1; }
            if (foundSec >= 0)
            {
                cmbsSections.SelectedIndex = foundSec;
            }
            else
            {
                for (int i = 0; i < cmbsSections.Items.Count; i++)
                {
                    if (string.Equals(cmbsSections.GetItemText(cmbsSections.Items[i]), desiredSectionItem, StringComparison.OrdinalIgnoreCase))
                    {
                        cmbsSections.SelectedIndex = i;
                        break;
                    }
                }
            }

            // Passwords remain empty (not loaded)
            txtPassword.Text = "";
            txtConfirmPassword.Text = "";
        }

        private void BtnCancel_Click(object? sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void BtnSaveChanges_Click(object? sender, EventArgs e)
        {
            // Basic validation
            if (string.IsNullOrWhiteSpace(txtStudentId.Text) ||
                string.IsNullOrWhiteSpace(txtFirstName.Text) ||
                string.IsNullOrWhiteSpace(txtLastName.Text) ||
                string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("Student ID, First Name, Last Name and Email are required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool wantsPassword = !string.IsNullOrEmpty(txtPassword.Text) || !string.IsNullOrEmpty(txtConfirmPassword.Text);
            if (isAdd && !wantsPassword)
            {
                MessageBox.Show("Password is required when creating a new student.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (wantsPassword && txtPassword.Text != txtConfirmPassword.Text)
            {
                MessageBox.Show("Password and Confirm Password do not match.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Map selection values to DB values
            string yearDb = (cmbYearlevel.SelectedItem != null ? cmbYearlevel.GetItemText(cmbYearlevel.SelectedItem) : "").Trim() switch
            {
                "First Year" => "1st Year",
                "Second Year" => "2nd Year",
                "Third Year" => "3rd Year",
                "Fourth Year" => "4th Year",
                _ => cmbYearlevel.SelectedItem != null ? cmbYearlevel.GetItemText(cmbYearlevel.SelectedItem) : ""
            };

            string sectionSelected = (cmbsSections.SelectedItem != null ? cmbsSections.GetItemText(cmbsSections.SelectedItem) : "").Trim();
            string sectionDb = sectionSelected switch
            {
                "1" => "A",
                "2" => "B",
                "3" => "C",
                _ => sectionSelected
            };

            try
            {
                using var conn = DbDirectConnection.GetConnection();
                conn.Open();

                // Resolve course_id from bound value if available, otherwise query by name
                int courseId = 0;
                if (cmbCourse.DataSource != null && int.TryParse(cmbCourse.SelectedValue?.ToString(), out var parsedCourseId) && parsedCourseId > 0)
                {
                    courseId = parsedCourseId;
                }
                else
                {
                    // fallback: attempt to look up by displayed text
                    using (var getCourse = new MySqlCommand("SELECT course_id FROM courses WHERE course_name = @CourseName LIMIT 1", conn))
                    {
                        getCourse.Parameters.AddWithValue("@CourseName", cmbCourse.GetItemText(cmbCourse.SelectedItem) ?? "");
                        var res = getCourse.ExecuteScalar();
                        if (res == null)
                        {
                            MessageBox.Show("Selected course not found in database. Please contact admin.", "Registration Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                        courseId = Convert.ToInt32(res);
                    }
                }

                // Resolve year_level_id from bound value if available, otherwise query
                int yearLevelId = 0;
                if (cmbYearlevel.DataSource != null && int.TryParse(cmbYearlevel.SelectedValue?.ToString(), out var parsedYearId) && parsedYearId > 0)
                {
                    yearLevelId = parsedYearId;
                }
                else
                {
                    using (var getYear = new MySqlCommand("SELECT year_level_id FROM year_levels WHERE year_level_name = @YearLevelName LIMIT 1", conn))
                    {
                        getYear.Parameters.AddWithValue("@YearLevelName", yearDb);
                        var res = getYear.ExecuteScalar();
                        if (res == null)
                        {
                            MessageBox.Show("Selected year level not found in database. Please contact admin.", "Registration Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                        yearLevelId = Convert.ToInt32(res);
                    }
                }

                if (isAdd)
                {
                    const string insertSql = @"
INSERT INTO users (student_id, first_name, last_name, email, password, course_id, year_level_id, section, user_role_id, date_created)
VALUES (@StudentId, @FirstName, @LastName, @Email, @Password, @CourseId, @YearLevelId, @Section, @UserRoleId, @DateCreated)";
                    using var cmd = new MySqlCommand(insertSql, conn);
                    cmd.Parameters.AddWithValue("@StudentId", txtStudentId.Text.Trim());
                    cmd.Parameters.AddWithValue("@FirstName", txtFirstName.Text.Trim());
                    cmd.Parameters.AddWithValue("@LastName", txtLastName.Text.Trim());
                    cmd.Parameters.AddWithValue("@Email", txtEmail.Text.Trim());
                    cmd.Parameters.AddWithValue("@Password", txtPassword.Text); // consider hashing
                    cmd.Parameters.AddWithValue("@CourseId", courseId);
                    cmd.Parameters.AddWithValue("@YearLevelId", yearLevelId);
                    cmd.Parameters.AddWithValue("@Section", sectionDb);
                    // default to Student role (1). If you want Admin creation, change this logic.
                    cmd.Parameters.AddWithValue("@UserRoleId", 1);
                    cmd.Parameters.AddWithValue("@DateCreated", DateTime.Now);

                    int affected = cmd.ExecuteNonQuery();
                    if (affected > 0)
                    {
                        DialogResult = DialogResult.OK;
                        Close();
                        return;
                    }
                    else
                    {
                        MessageBox.Show("Insert failed.", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }
                else
                {
                    // Update existing - use snake_case column names and user_id PK
                    string sql = @"
UPDATE users SET
    student_id = @StudentId,
    first_name = @FirstName,
    last_name = @LastName,
    email = @Email,
    course_id = @CourseId,
    year_level_id = @YearLevelId,
    section = @Section";
                    if (wantsPassword) sql += ", password = @Password";
                    sql += " WHERE user_id = @Id";

                    using var cmd = new MySqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@StudentId", txtStudentId.Text.Trim());
                    cmd.Parameters.AddWithValue("@FirstName", txtFirstName.Text.Trim());
                    cmd.Parameters.AddWithValue("@LastName", txtLastName.Text.Trim());
                    cmd.Parameters.AddWithValue("@Email", txtEmail.Text.Trim());
                    cmd.Parameters.AddWithValue("@CourseId", courseId);
                    cmd.Parameters.AddWithValue("@YearLevelId", yearLevelId);
                    cmd.Parameters.AddWithValue("@Section", sectionDb);
                    if (wantsPassword) cmd.Parameters.AddWithValue("@Password", txtPassword.Text);
                    cmd.Parameters.AddWithValue("@Id", userId);

                    int affected = cmd.ExecuteNonQuery();
                    if (affected > 0)
                    {
                        DialogResult = DialogResult.OK;
                        Close();
                        return;
                    }
                    else
                    {
                        MessageBox.Show("No record was updated. The record may have been deleted.", "Update", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }
            }
            catch (MySqlException mex) when (mex.Number == 1062)
            {
                MessageBox.Show("The email is already in use. Choose a different email.", "Duplicate", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Database error: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // keep designer paint placeholder
        private void modalpanel_Paint(object? sender, PaintEventArgs e) { }

        /// <summary>
        /// Loads courses into cmbCourse from the database and sets DisplayMember/ValueMember.
        /// This ensures the UI values match the DB course_name values (avoids mismatch like "BSEd" vs full name).
        /// </summary>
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

        /// <summary>
        /// Loads year levels into cmbYearlevel from the database and sets DisplayMember/ValueMember.
        /// </summary>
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
    }
}

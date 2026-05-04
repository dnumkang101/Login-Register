using System;
using System.Data;
using MySql.Data.MySqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace Login_Signup
{
    public partial class user : Form
    {
        private DataGridView studentGrid = null!;
        private DataTable usersTable = null!;
        private Label lblShowing = null!;
        private int hoveredRowIndex = -1;
        private int hoveredColIndex = -1;

        // Mapping short-code -> DB course name (fallback if combo isn't data-bound)
        private static readonly System.Collections.Generic.Dictionary<string, string> CourseShortToFull = new(System.StringComparer.OrdinalIgnoreCase)
        {
            { "BEEd", "Bachelor of Elementary Education" },
            { "BSEd", "Bachelor of Secondary Education" },
            { "BTLEd", "Bachelor of Technical and Livelihood Education" },
            { "BPEd", "Bachelor of Physical Education" },
            { "BSBA", "Bachelor of Science in Business Administration" },
            { "BSN", "Bachelor of Science in Nursing" },
            { "BPA", "Bachelor of Public Administration" },
            { "AB English", "Bachelor of Arts in English Language" },
            { "BSIT", "Bachelor of Science in Information Technology" },
            { "BECEd", "Bachelor of Early Childhood Education" }
        };

        private static readonly System.Collections.Generic.Dictionary<string, int> YearLevelNameToId = new(System.StringComparer.OrdinalIgnoreCase)
        {
            { "First Year", 1 },
            { "Second Year", 2 },
            { "Third Year", 3 },
            { "Fourth Year", 4 }
        };

        public user()
        {
            InitializeComponent();

            // Ensure we show current user in sidebar when the form appears
            this.Load += User_Load;

            // Wire dashboard button so clicking the sidebar opens the Dashboard
            btnDashboard1.Click += btnDashboard1_Click;

            // Ensure the table search box placeholder matches the UX text
            try
            {
                tableSearchBox.PlaceholderText = "Search students, courses...";
            }
            catch
            {
                // designer may not be fully initialized in some design-time scenarios
            }

            // Wire search & filter events
            tableSearchBox.TextChanged += guna2TextBox1_TextChanged;
            cmballcourse.SelectedIndexChanged += Cmballcourse_SelectedIndexChanged;

            // Keep existing SelectedIndexChanged handler for designer compatibility,
            // and also subscribe to SelectedValueChanged so data-bound changes fire reliably.
            cmbYearlevel.SelectedIndexChanged += CmbYearlevel_SelectedIndexChanged;
            cmbYearlevel.SelectedValueChanged += CmbYearlevel_SelectedIndexChanged;

            // Ensure cmbYearlevel has the standard items (designer already sets this; this guarantees them at runtime)
            try
            {
                cmbYearlevel.Items.Clear();
                cmbYearlevel.Items.AddRange(new object[] { "Year Level", "First Year", "Second Year", "Third Year", "Fourth Year" });
                cmbYearlevel.SelectedIndex = 0;
            }
            catch
            {
                // ignore designer/runtime differences
            }

            // Populate course & yearlevel combos from DB (preferred)
            LoadCoursesFromDb();
            LoadYearLevelsFromDb(); // will overwrite items if DB binding succeeds

            LoadStudents();
        }

        private void User_Load(object? sender, EventArgs e)
        {
            try
            {
                // Prefer full name if available
                var fullName = $"{Session.FirstName} {Session.LastName}".Trim();
                if (!string.IsNullOrWhiteSpace(fullName))
                    nameHolder.Text = fullName;
                else if (!string.IsNullOrWhiteSpace(Session.Email))
                    nameHolder.Text = Session.Email;
                else
                    nameHolder.Text = "User";

                // Map role to friendly text (match Dashboard behavior)
                if (!string.IsNullOrWhiteSpace(Session.Role))
                {
                    if (string.Equals(Session.Role, "Admin", StringComparison.OrdinalIgnoreCase))
                        roleHolder.Text = "System Administrator";
                    else
                        roleHolder.Text = Session.Role;
                }
                else
                {
                    roleHolder.Text = "Student";
                }

                // Make welcome label static (non-responsive) and show "Hello {FirstName}"
                lblWelcome.AutoSize = false;
                UpdateWelcomeText();
            }
            catch
            {
                // keep UI stable
            }
        }

        private void UpdateWelcomeText()
        {
            try
            {
                // Static greeting: "Hello {FirstName}" with fallback to "Hello User"
                lblWelcome.AutoSize = false;
                var first = string.IsNullOrWhiteSpace(Session.FirstName) ? "User" : Session.FirstName;
                lblWelcome.Text = $"Hello, {first}";
            }
            catch
            {
                // ignore errors updating UI
            }
        }

        private void SetupStudentGrid()
        {
            if (studentGrid != null) return;

            // Create grid
            studentGrid = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = Color.FromArgb(28, 26, 50),
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                EnableHeadersVisualStyles = false,
                ForeColor = Color.FromArgb(220, 220, 230),
                GridColor = Color.FromArgb(45, 43, 75),
                RowTemplate = { Height = 44 },
                ColumnHeadersVisible = false,
                AllowUserToResizeRows = false,
                MultiSelect = false,
                CellBorderStyle = DataGridViewCellBorderStyle.None // rows sit flush
            };

            // Font tuning
            studentGrid.DefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            studentGrid.DefaultCellStyle.Padding = new Padding(8, 6, 8, 6);

            // Row appearance
            studentGrid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(36, 34, 62);
            studentGrid.DefaultCellStyle.BackColor = Color.FromArgb(30, 28, 55);
            studentGrid.DefaultCellStyle.ForeColor = Color.FromArgb(210, 210, 220);

            // Selection: neutralize selection colors (no blue glow)
            studentGrid.DefaultCellStyle.SelectionBackColor = studentGrid.DefaultCellStyle.BackColor;
            studentGrid.DefaultCellStyle.SelectionForeColor = studentGrid.DefaultCellStyle.ForeColor;
            studentGrid.RowsDefaultCellStyle.SelectionBackColor = studentGrid.DefaultCellStyle.BackColor;
            studentGrid.RowsDefaultCellStyle.SelectionForeColor = studentGrid.DefaultCellStyle.ForeColor;

            // Columns (bound to DataTable fields) - tuned widths to prevent wrapping
            studentGrid.AutoGenerateColumns = false;
            studentGrid.Columns.Clear();

            // StudentID wider to avoid header wrap
            var colStudentId = new DataGridViewTextBoxColumn
            {
                Name = "StudentID",
                HeaderText = "STUDENT ID",
                DataPropertyName = "StudentId",
                FillWeight = 140,
                SortMode = DataGridViewColumnSortMode.NotSortable,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            };
            studentGrid.Columns.Add(colStudentId);

            studentGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "LastName", HeaderText = "LAST NAME", DataPropertyName = "LastName", FillWeight = 120, SortMode = DataGridViewColumnSortMode.NotSortable });
            studentGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "FirstName", HeaderText = "FIRST NAME", DataPropertyName = "FirstName", FillWeight = 110, SortMode = DataGridViewColumnSortMode.NotSortable });

            // reduce Email width
            studentGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Email", HeaderText = "EMAIL", DataPropertyName = "Email", FillWeight = 140, SortMode = DataGridViewColumnSortMode.NotSortable });

            // Course neutral (no badge)
            studentGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Course", HeaderText = "COURSE", DataPropertyName = "Course", FillWeight = 80, SortMode = DataGridViewColumnSortMode.NotSortable });

            studentGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "YearLevel", HeaderText = "LEVEL", DataPropertyName = "YearLevel", FillWeight = 70, SortMode = DataGridViewColumnSortMode.NotSortable });
            studentGrid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Section", HeaderText = "SECTION", DataPropertyName = "Section", FillWeight = 60, SortMode = DataGridViewColumnSortMode.NotSortable });

            // Actions column (hover allowed only here)
            var actionsCol = new DataGridViewButtonColumn
            {
                Name = "Actions",
                HeaderText = "ACTIONS",
                FillWeight = 60,
                Text = "",
                UseColumnTextForButtonValue = false,
                FlatStyle = FlatStyle.Flat,
            };
            actionsCol.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            actionsCol.DefaultCellStyle.Padding = new Padding(6, 4, 6, 4);
            actionsCol.DefaultCellStyle.SelectionBackColor = studentGrid.DefaultCellStyle.BackColor;
            actionsCol.DefaultCellStyle.SelectionForeColor = studentGrid.DefaultCellStyle.ForeColor;
            studentGrid.Columns.Add(actionsCol);

            // Ensure StudentID is neutral (no accent)
            studentGrid.Columns["StudentID"].DefaultCellStyle.ForeColor = Color.FromArgb(210, 210, 220);
            studentGrid.Columns["StudentID"].DefaultCellStyle.BackColor = studentGrid.DefaultCellStyle.BackColor;
            studentGrid.Columns["StudentID"].DefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Regular);

            // Events for styling and interaction
            studentGrid.CellFormatting += StudentGrid_CellFormatting;
            studentGrid.CellClick += StudentGrid_CellClick;
            studentGrid.CellMouseEnter += StudentGrid_CellMouseEnter;
            studentGrid.CellMouseLeave += StudentGrid_CellMouseLeave;
            studentGrid.CellToolTipTextNeeded += StudentGrid_CellToolTipTextNeeded;
            studentGrid.SelectionChanged += StudentGrid_SelectionChanged;
            studentGrid.RowPrePaint += StudentGrid_RowPrePaint;

            // Prepare showing label and header area
            lblShowing = new Label
            {
                Dock = DockStyle.Top,
                Height = 22,
                ForeColor = Color.FromArgb(200, 200, 210),
                Font = new Font("Segoe UI", 9F, FontStyle.Regular),
                Text = ""
            };

            // Clear and rebuild studenttablepanel: top showing label, then tablepanel (designer) as header, then grid
            studenttablepanel.Controls.Clear();

            // Add showing label
            studenttablepanel.Controls.Add(lblShowing);

            // Build header inside designer tablepanel
            tablepanel.Controls.Clear();

            // Make header area height match visual weight of the panel
            int headerHeight = 52;
            tablepanel.Height = headerHeight;
            tablepanel.Dock = DockStyle.Top;
            tablepanel.Padding = new Padding(0);
            tablepanel.BackColor = Color.FromArgb(20, 18, 40);

            // Create header layout that matches column FillWeight proportions
            var headerLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(20, 18, 40),
                Margin = new Padding(0),
                RowCount = 1,
                ColumnCount = studentGrid.Columns.Count,
                Height = headerHeight
            };

            float total = 0;
            foreach (DataGridViewColumn c in studentGrid.Columns) total += c.FillWeight;
            headerLayout.ColumnStyles.Clear();
            foreach (DataGridViewColumn c in studentGrid.Columns)
            {
                float percent = total > 0 ? (c.FillWeight / total) * 100f : (100f / studentGrid.Columns.Count);
                headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, percent));
            }
            headerLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, headerHeight));

            float headerFontSize = 9.0f; // slightly smaller so headers fit
            for (int i = 0; i < studentGrid.Columns.Count; i++)
            {
                var col = studentGrid.Columns[i];
                var lbl = new Label
                {
                    Text = col.HeaderText.ToUpper(),
                    Dock = DockStyle.Fill,
                    TextAlign = ContentAlignment.MiddleCenter,
                    ForeColor = Color.FromArgb(220, 220, 230),
                    BackColor = Color.Transparent,
                    Font = new Font("Segoe UI", headerFontSize, FontStyle.Bold),
                    Padding = new Padding(6, 0, 6, 0),
                    AutoEllipsis = true
                };

                // Keep header neutral (no blue accent)
                if (col.Name == "StudentID")
                {
                    lbl.TextAlign = ContentAlignment.MiddleLeft;
                    lbl.Padding = new Padding(10, 0, 6, 0);
                }

                headerLayout.Controls.Add(lbl, i, 0);
            }

            tablepanel.Controls.Add(headerLayout);

            // Add header panel (tablepanel) to main panel
            studenttablepanel.Controls.Add(tablepanel);

            // Finally add the grid which will fill remaining space
            studenttablepanel.Controls.Add(studentGrid);

            // Ensure order: showing label on top, header next, grid fills below
            studenttablepanel.Controls.SetChildIndex(lblShowing, studenttablepanel.Controls.Count - 1);
            studenttablepanel.Controls.SetChildIndex(tablepanel, studenttablepanel.Controls.Count - 1);
            studenttablepanel.Controls.SetChildIndex(studentGrid, 0);
        }

        private void StudentGrid_RowPrePaint(object? sender, DataGridViewRowPrePaintEventArgs e)
        {
            // rows fit flush
            var row = studentGrid.Rows[e.RowIndex];
            row.DividerHeight = 0;
        }

        private void StudentGrid_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = studentGrid.Rows[e.RowIndex];
            var colName = studentGrid.Columns[e.ColumnIndex].Name;

            // neutral StudentID (no accent)
            if (colName == "StudentID")
            {
                e.CellStyle.BackColor = studentGrid.DefaultCellStyle.BackColor;
                e.CellStyle.ForeColor = studentGrid.DefaultCellStyle.ForeColor;
                e.CellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
                e.CellStyle.Padding = new Padding(10, 6, 6, 6);
                e.CellStyle.SelectionBackColor = studentGrid.DefaultCellStyle.BackColor;
                e.CellStyle.SelectionForeColor = studentGrid.DefaultCellStyle.ForeColor;
                return;
            }

            // Course: neutral style (no colored badge) and neutralize selection visuals
            if (colName == "Course")
            {
                e.CellStyle.BackColor = studentGrid.DefaultCellStyle.BackColor;
                e.CellStyle.ForeColor = studentGrid.DefaultCellStyle.ForeColor;
                e.CellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
                e.CellStyle.Padding = new Padding(8, 0, 8, 0);
                e.CellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                e.CellStyle.SelectionBackColor = studentGrid.DefaultCellStyle.BackColor;
                e.CellStyle.SelectionForeColor = studentGrid.DefaultCellStyle.ForeColor;
                return;
            }

            // actions column: apply hover visual only for the actions cell the mouse is currently over
            if (colName == "Actions")
            {
                e.Value = "✎  🗑";
                e.CellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                e.CellStyle.ForeColor = Color.FromArgb(200, 200, 210);

                // If this cell is the hovered cell, apply action hover style
                if (e.RowIndex == hoveredRowIndex && e.ColumnIndex == hoveredColIndex)
                {
                    e.CellStyle.BackColor = Color.FromArgb(45, 44, 80);
                    e.CellStyle.ForeColor = Color.White;
                }
                else
                {
                    e.CellStyle.BackColor = studentGrid.DefaultCellStyle.BackColor;
                    e.CellStyle.ForeColor = Color.FromArgb(200, 200, 210);
                }

                e.CellStyle.SelectionBackColor = studentGrid.DefaultCellStyle.BackColor;
                e.CellStyle.SelectionForeColor = studentGrid.DefaultCellStyle.ForeColor;
                return;
            }

            // For all other cells: always use normal colors (no hover effect)
            e.CellStyle.BackColor = (e.RowIndex % 2 == 0)
                ? studentGrid.DefaultCellStyle.BackColor
                : studentGrid.AlternatingRowsDefaultCellStyle.BackColor;
            e.CellStyle.ForeColor = studentGrid.DefaultCellStyle.ForeColor;
            e.CellStyle.SelectionBackColor = studentGrid.DefaultCellStyle.BackColor;
            e.CellStyle.SelectionForeColor = studentGrid.DefaultCellStyle.ForeColor;
        }

        private void StudentGrid_CellMouseEnter(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            // Track hovered cell (row + column)
            hoveredRowIndex = e.RowIndex;
            hoveredColIndex = e.ColumnIndex;

            // Invalidate only the actions cell (previous and current) to minimize repaint
            studentGrid.InvalidateCell(e.ColumnIndex, e.RowIndex);
        }

        private void StudentGrid_CellMouseLeave(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            // Invalidate the cell being left
            studentGrid.InvalidateCell(e.ColumnIndex, e.RowIndex);

            // Clear hovered indices
            hoveredRowIndex = -1;
            hoveredColIndex = -1;
        }

        private void StudentGrid_CellToolTipTextNeeded(object? sender, DataGridViewCellToolTipTextNeededEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            var col = studentGrid.Columns[e.ColumnIndex];
            if (col.Name == "Actions")
            {
                e.ToolTipText = "Edit / Delete";
            }
            else if (col.Name == "StudentID")
            {
                e.ToolTipText = studentGrid.Rows[e.RowIndex].Cells["StudentID"].Value?.ToString();
            }
        }

        private void StudentGrid_SelectionChanged(object? sender, EventArgs e)
        {
            // neutral selection; still refresh to repaint hovered cell correctly
            studentGrid.Refresh();
        }

        private void StudentGrid_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            // If non-actions column clicked: keep selection logical but neutral visuals
            if (studentGrid.Columns[e.ColumnIndex].Name != "Actions")
            {
                studentGrid.ClearSelection();
                studentGrid.Rows[e.RowIndex].Selected = true;
                return;
            }

            // Actions column clicked: decide edit/delete by x position inside the cell
            var cellRect = studentGrid.GetCellDisplayRectangle(e.ColumnIndex, e.RowIndex, false);
            var relativeX = studentGrid.PointToClient(Cursor.Position).X - cellRect.Left;

            // Left half -> Edit
            if (relativeX < cellRect.Width / 2)
            {
                if (studentGrid.Rows[e.RowIndex].DataBoundItem is DataRowView drv)
                {
                    int id = Convert.ToInt32(drv["Id"]);
                    using var editForm = new EditStudentForm(id, drv);
                    if (editForm.ShowDialog(this) == DialogResult.OK)
                    {
                        // reload data to reflect changes (keeps existing filters/search)
                        LoadStudents();
                    }
                }
                else
                {
                    MessageBox.Show("Unable to load record for editing.", "Edit", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else // Right half -> Delete
            {
                if (MessageBox.Show("Delete this user?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    int id = Convert.ToInt32(((DataRowView)studentGrid.Rows[e.RowIndex].DataBoundItem)["Id"]);
                    DeleteUserById(id);
                    LoadStudents();
                }
            }
        }

        private void LoadStudents()
        {
            try
            {
                // Keep search text so reloading doesn't clear user's search.
                // If you prefer clearing search on refresh uncomment the next line:
                // tableSearchBox.Clear();

                using (var conn = DbDirectConnection.GetConnection())
                {
                    conn.Open();

                    // Query uses snake_case columns from `infosys` and aliases them to the PascalCase names expected by the UI.
                    // NOTE: include year_level_id as YearLevelId so filtering by numeric id is possible.
                    const string query = @"
SELECT
    u.user_id AS Id,
    u.student_id AS StudentId,
    u.first_name AS FirstName,
    u.last_name AS LastName,
    u.email AS Email,
    c.course_name AS Course,
    y.year_level_name AS YearLevel,
    u.year_level_id AS YearLevelId,
    u.section AS Section,
    r.role_name AS Role
FROM users u
LEFT JOIN courses c ON u.course_id = c.course_id
LEFT JOIN year_levels y ON u.year_level_id = y.year_level_id
LEFT JOIN roles r ON u.user_role_id = r.role_id
ORDER BY u.user_id DESC
";
                    using var cmd = new MySqlCommand(query, conn);
                    using var adapter = new MySqlDataAdapter(cmd);
                    usersTable = new DataTable();
                    adapter.Fill(usersTable);
                }

                SetupStudentGrid();

                // Apply any active filters (this will bind the grid as well)
                ApplyFilters();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DeleteUserById(int id)
        {
            using (var conn = DbDirectConnection.GetConnection())
            {
                conn.Open();
                using var cmd = new MySqlCommand("DELETE FROM users WHERE user_id = @Id", conn);
                cmd.Parameters.AddWithValue("@Id", id);
                cmd.ExecuteNonQuery();
            }
        }

        private void btnAddStudent_Click(object sender, EventArgs e)
        {
            try
            {
                // confirm handler runs
                MessageBox.Show("Opening Add Student dialog...", "Debug", MessageBoxButtons.OK, MessageBoxIcon.Information);

                using var addForm = new EditStudentForm(); // parameterless = Add mode

                var dr = addForm.ShowDialog(this);
                MessageBox.Show($"DialogResult = {dr}", "Debug", MessageBoxButtons.OK, MessageBoxIcon.Information);

                if (dr == DialogResult.OK)
                {
                    LoadStudents();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to open Add form: {ex.Message}\n{ex.StackTrace}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // This is the existing search handler (was previously unused). It calls ApplyFilters now.
        private void guna2TextBox1_TextChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        // Called when cmballcourse changes
        private void Cmballcourse_SelectedIndexChanged(object? sender, EventArgs e)
        {
            ApplyFilters();
        }

        // Called when cmbYearlevel changes
        private void CmbYearlevel_SelectedIndexChanged(object? sender, EventArgs e)
        {
            // selection changed -> reapply filters
            ApplyFilters();
        }

        // Build DataView.RowFilter from current UI controls and apply it to the grid
        private void ApplyFilters()
        {
            if (usersTable == null)
            {
                lblShowing.Text = "Showing 0 students";
                return;
            }

            var filters = new System.Collections.Generic.List<string>();

            // Text search (FirstName, LastName, StudentId, Email)
            var search = tableSearchBox.Text.Trim().Replace("'", "''");
            if (!string.IsNullOrWhiteSpace(search))
            {
                // use Convert(...) to avoid issues with non-string columns
                filters.Add($"(Convert(FirstName, 'System.String') LIKE '%{search}%' OR Convert(LastName, 'System.String') LIKE '%{search}%' OR Convert(StudentId, 'System.String') LIKE '%{search}%' OR Convert(Email, 'System.String') LIKE '%{search}%')");
            }

            // Course filter
            string courseFilterName = "";
            if (cmballcourse.DataSource != null)
            {
                // Combo is data-bound (preferred) — use its Text which equals course_name
                courseFilterName = cmballcourse.Text?.Trim() ?? "";
            }
            else
            {
                // Not data-bound: map short codes to DB course names if possible
                var courseSel = (cmballcourse.SelectedItem?.ToString() ?? cmballcourse.Text ?? "").Trim();
                if (!string.IsNullOrWhiteSpace(courseSel) && CourseShortToFull.TryGetValue(courseSel, out var mappedFull))
                {
                    courseFilterName = mappedFull;
                }
                else
                {
                    courseFilterName = courseSel; // maybe it's already the DB name
                }
            }

            if (!string.IsNullOrWhiteSpace(courseFilterName) && !courseFilterName.Equals("All Course", StringComparison.OrdinalIgnoreCase))
            {
                var c = courseFilterName.Replace("'", "''").Trim();
                // Use exact match on Course column to avoid accidental partial matches, or use LIKE if desired
                filters.Add($"Convert(Course, 'System.String') = '{c}'");
            }

            // Year level filter - prefer numeric id when combo is data-bound
            int selectedYearId = 0;

            if (cmbYearlevel.DataSource != null)
            {
                // Data-bound: prefer numeric SelectedValue (box may be int or string depending on datatable schema)
                var sv = cmbYearlevel.SelectedValue;
                if (sv != null && sv != DBNull.Value)
                {
                    try
                    {
                        selectedYearId = Convert.ToInt32(sv);
                    }
                    catch
                    {
                        // fall back to parsing string form if conversion fails
                        if (int.TryParse(sv.ToString(), out var parsed) && parsed > 0)
                            selectedYearId = parsed;
                    }
                }
            }
            else
            {
                // Not data-bound: try to map textual items to ids with YearLevelNameToId
                var yearSelText = (cmbYearlevel.SelectedItem?.ToString() ?? cmbYearlevel.Text ?? "").Trim();
                if (!string.IsNullOrWhiteSpace(yearSelText) && YearLevelNameToId.TryGetValue(yearSelText, out var mappedId))
                {
                    selectedYearId = mappedId;
                }
            }

            if (selectedYearId != 0)
            {
                // Filter by numeric YearLevelId column (added to usersTable in LoadStudents)
                // Use direct numeric comparison to avoid locale/string issues
                filters.Add($"YearLevelId = {selectedYearId}");
            }

            string finalFilter = filters.Count == 0 ? "" : string.Join(" AND ", filters);

            var dv = usersTable.DefaultView;
            dv.RowFilter = finalFilter;

            // Bind to grid and update showing label
            studentGrid.DataSource = dv;
            int count = dv.Count;
            lblShowing.Text = $"Showing {count} {(count == 1 ? "student" : "students")}";
        }

        // Load courses from DB and set cmballcourse.DataSource (preferred over hard-coded items)
        private void LoadCoursesFromDb()
        {
            try
            {
                using var conn = DbDirectConnection.GetConnection();
                conn.Open();
                using var cmd = new MySqlCommand("SELECT course_id, course_name FROM courses ORDER BY course_name", conn);
                using var adapter = new MySqlDataAdapter(cmd);
                var dt = new DataTable();
                adapter.Fill(dt);

                if (dt.Rows.Count == 0)
                {
                    // no courses in DB - keep designer items
                    return;
                }

                // Insert placeholder row for "All Course"
                var placeholder = dt.NewRow();
                placeholder["course_id"] = 0;
                placeholder["course_name"] = "All Course";
                dt.Rows.InsertAt(placeholder, 0);

                cmballcourse.DisplayMember = "course_name";
                cmballcourse.ValueMember = "course_id";
                cmballcourse.DataSource = dt;
                // select placeholder
                try { cmballcourse.SelectedIndex = 0; } catch { }
            }
            catch
            {
                // If DB not available, do nothing and keep designer items.
            }
        }

        // Load year levels from DB and set cmbYearlevel.DataSource (preferred over hard-coded items).
        // Exclude the "N/A. Admin" row (year_level_id = 5) as requested.
        private void LoadYearLevelsFromDb()
        {
            try
            {
                using var conn = DbDirectConnection.GetConnection();
                conn.Open();

                // Exclude id 5 (N/A. Admin)
                using var cmd = new MySqlCommand("SELECT year_level_id, year_level_name FROM year_levels WHERE year_level_id <> 5 ORDER BY year_level_id", conn);
                using var adapter = new MySqlDataAdapter(cmd);
                var dt = new DataTable();
                adapter.Fill(dt);

                if (dt.Rows.Count == 0)
                {
                    // no yearlevels in DB - keep designer items
                    return;
                }

                var placeholder = dt.NewRow();
                placeholder["year_level_id"] = 0;
                placeholder["year_level_name"] = "Year Level";
                dt.Rows.InsertAt(placeholder, 0);

                cmbYearlevel.DisplayMember = "year_level_name";
                cmbYearlevel.ValueMember = "year_level_id";
                cmbYearlevel.DataSource = dt;

                // ensure placeholder is selected (use SelectedIndex not StartIndex for runtime)
                try { cmbYearlevel.SelectedIndex = 0; } catch { }
            }
            catch
            {
                // leave designer items in case DB unreachable
            }
        }

        // ========== SIDEBAR NAVIGATION ==========
        private void btnDashboard1_Click(object sender, EventArgs e)
        {
            Dashboard dashboard = new Dashboard();
            dashboard.Show();
            this.Hide();
        }

        private void btnStudent1_Click(object sender, EventArgs e)
        {
            LoadStudents(); // Refresh the page
        }

        private void btnCourse1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Courses Management - Coming Soon!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnFaculty1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Faculty Management - Coming Soon!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnAttendance1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Attendance Tracking - Coming Soon!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnGrades1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Grade Management - Coming Soon!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnReports1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Reports - Coming Soon!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnRatings1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Ratings & Evaluations - Coming Soon!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void studenttablepanel_Paint(object sender, PaintEventArgs e)
        {
        }

        private void btnStudent1_Click_1(object sender, EventArgs e)
        {
        }

        private void tablepanel_Paint(object sender, PaintEventArgs e)
        {
        }

        private void usertablelayoutpanel_Paint(object sender, PaintEventArgs e)
        {
        }

        private void guna2HtmlLabel8_Click(object sender, EventArgs e)
        {
        }

        private void guna2HtmlLabel8_Click_1(object sender, EventArgs e)
        {
        }

        private void lblWelcome_Click(object sender, EventArgs e)
        {

        }

        private void lblNoAccount_Click(object sender, EventArgs e)
        {

        }

        private void nameHolder_Click(object sender, EventArgs e)
        {
            try
            {
                // Open the profile form. If your profile form accepts a user id or other data,
                // pass Session.UserId or other required arguments to its constructor.
                using var profForm = new profile();
                profForm.ShowDialog(this);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to open profile: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {
        }
    }
}
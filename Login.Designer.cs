namespace Login_Signup
{
    partial class Login
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges9 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges10 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges11 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges12 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges13 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Login));
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges14 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges15 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges16 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            PanelBackgroud = new Guna.UI2.WinForms.Guna2ShadowPanel();
            linkLabelforgotpassword = new LinkLabel();
            linkLabelSignup = new LinkLabel();
            lblWelcome = new Guna.UI2.WinForms.Guna2HtmlLabel();
            btnLogin = new Guna.UI2.WinForms.Guna2Button();
            txtEmail = new Guna.UI2.WinForms.Guna2TextBox();
            chkTermsRememberMe = new Guna.UI2.WinForms.Guna2CheckBox();
            txtPassword = new Guna.UI2.WinForms.Guna2TextBox();
            lblNoAccount = new Guna.UI2.WinForms.Guna2HtmlLabel();
            lblTitle = new Guna.UI2.WinForms.Guna2HtmlLabel();
            LeftPictureBox = new Guna.UI2.WinForms.Guna2PictureBox();
            toolStripContainer1 = new ToolStripContainer();
            PanelBackgroud.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)LeftPictureBox).BeginInit();
            toolStripContainer1.SuspendLayout();
            SuspendLayout();
            // 
            // PanelBackgroud
            // 
            PanelBackgroud.BackColor = Color.Transparent;
            PanelBackgroud.Controls.Add(linkLabelforgotpassword);
            PanelBackgroud.Controls.Add(linkLabelSignup);
            PanelBackgroud.Controls.Add(lblWelcome);
            PanelBackgroud.Controls.Add(btnLogin);
            PanelBackgroud.Controls.Add(txtEmail);
            PanelBackgroud.Controls.Add(chkTermsRememberMe);
            PanelBackgroud.Controls.Add(txtPassword);
            PanelBackgroud.Controls.Add(lblNoAccount);
            PanelBackgroud.Controls.Add(lblTitle);
            PanelBackgroud.Controls.Add(LeftPictureBox);
            PanelBackgroud.FillColor = Color.FromArgb(43, 39, 56);
            PanelBackgroud.ForeColor = Color.WhiteSmoke;
            PanelBackgroud.Location = new Point(65, 78);
            PanelBackgroud.Name = "PanelBackgroud";
            PanelBackgroud.Radius = 10;
            PanelBackgroud.ShadowColor = Color.Black;
            PanelBackgroud.Size = new Size(917, 521);
            PanelBackgroud.TabIndex = 0;
            PanelBackgroud.Paint += PanelBackgroud_Paint;
            // 
            // linkLabelforgotpassword
            // 
            linkLabelforgotpassword.ActiveLinkColor = Color.FromArgb(0, 0, 192);
            linkLabelforgotpassword.AutoSize = true;
            linkLabelforgotpassword.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            linkLabelforgotpassword.LinkColor = Color.FromArgb(106, 75, 178);
            linkLabelforgotpassword.Location = new Point(166, 397);
            linkLabelforgotpassword.Name = "linkLabelforgotpassword";
            linkLabelforgotpassword.Size = new Size(106, 15);
            linkLabelforgotpassword.TabIndex = 19;
            linkLabelforgotpassword.TabStop = true;
            linkLabelforgotpassword.Text = "Forgot Password?";
            // 
            // linkLabelSignup
            // 
            linkLabelSignup.ActiveLinkColor = Color.FromArgb(0, 0, 192);
            linkLabelSignup.AutoSize = true;
            linkLabelSignup.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            linkLabelSignup.LinkColor = Color.FromArgb(106, 75, 178);
            linkLabelSignup.Location = new Point(182, 159);
            linkLabelSignup.Name = "linkLabelSignup";
            linkLabelSignup.Size = new Size(51, 15);
            linkLabelSignup.TabIndex = 18;
            linkLabelSignup.TabStop = true;
            linkLabelSignup.Text = "Sign Up";
            // 
            // lblWelcome
            // 
            lblWelcome.BackColor = Color.Transparent;
            lblWelcome.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblWelcome.ForeColor = Color.White;
            lblWelcome.Location = new Point(155, 119);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(121, 22);
            lblWelcome.TabIndex = 17;
            lblWelcome.Text = "Welcome Back";
            // 
            // btnLogin
            // 
            btnLogin.BorderRadius = 5;
            btnLogin.CustomizableEdges = customizableEdges9;
            btnLogin.DisabledState.BorderColor = Color.DarkGray;
            btnLogin.DisabledState.CustomBorderColor = Color.DarkGray;
            btnLogin.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnLogin.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnLogin.FillColor = Color.FromArgb(106, 75, 178);
            btnLogin.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnLogin.ForeColor = Color.White;
            btnLogin.Location = new Point(120, 342);
            btnLogin.Name = "btnLogin";
            btnLogin.ShadowDecoration.CustomizableEdges = customizableEdges10;
            btnLogin.Size = new Size(212, 41);
            btnLogin.TabIndex = 16;
            btnLogin.Text = "Login";
            // 
            // txtEmail
            // 
            txtEmail.BorderColor = Color.FromArgb(43, 39, 56);
            txtEmail.BorderRadius = 5;
            txtEmail.CustomizableEdges = customizableEdges11;
            txtEmail.DefaultText = "";
            txtEmail.DisabledState.BorderColor = Color.FromArgb(208, 208, 208);
            txtEmail.DisabledState.FillColor = Color.FromArgb(226, 226, 226);
            txtEmail.DisabledState.ForeColor = Color.FromArgb(138, 138, 138);
            txtEmail.DisabledState.PlaceholderForeColor = Color.FromArgb(138, 138, 138);
            txtEmail.FillColor = Color.FromArgb(59, 51, 72);
            txtEmail.FocusedState.BorderColor = Color.FromArgb(94, 148, 255);
            txtEmail.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtEmail.ForeColor = Color.White;
            txtEmail.HoverState.BorderColor = Color.FromArgb(106, 75, 178);
            txtEmail.Location = new Point(32, 190);
            txtEmail.Margin = new Padding(3, 4, 3, 4);
            txtEmail.Name = "txtEmail";
            txtEmail.PlaceholderForeColor = Color.FromArgb(154, 146, 166);
            txtEmail.PlaceholderText = "Email/StudentId";
            txtEmail.RightToLeft = RightToLeft.No;
            txtEmail.SelectedText = "";
            txtEmail.ShadowDecoration.CustomizableEdges = customizableEdges12;
            txtEmail.Size = new Size(376, 40);
            txtEmail.TabIndex = 13;
            // 
            // chkTermsRememberMe
            // 
            chkTermsRememberMe.AutoSize = true;
            chkTermsRememberMe.Checked = true;
            chkTermsRememberMe.CheckedState.BorderColor = Color.FromArgb(94, 148, 255);
            chkTermsRememberMe.CheckedState.BorderRadius = 0;
            chkTermsRememberMe.CheckedState.BorderThickness = 0;
            chkTermsRememberMe.CheckedState.FillColor = Color.FromArgb(94, 148, 255);
            chkTermsRememberMe.CheckMarkColor = Color.Black;
            chkTermsRememberMe.CheckState = CheckState.Checked;
            chkTermsRememberMe.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            chkTermsRememberMe.ForeColor = Color.White;
            chkTermsRememberMe.Location = new Point(32, 313);
            chkTermsRememberMe.Name = "chkTermsRememberMe";
            chkTermsRememberMe.Size = new Size(95, 17);
            chkTermsRememberMe.TabIndex = 11;
            chkTermsRememberMe.Text = "Remember Me";
            chkTermsRememberMe.UncheckedState.BorderColor = Color.FromArgb(125, 137, 149);
            chkTermsRememberMe.UncheckedState.BorderRadius = 0;
            chkTermsRememberMe.UncheckedState.BorderThickness = 0;
            chkTermsRememberMe.UncheckedState.FillColor = Color.FromArgb(125, 137, 149);
            // 
            // txtPassword
            // 
            txtPassword.BorderColor = Color.FromArgb(43, 39, 56);
            txtPassword.BorderRadius = 5;
            txtPassword.CustomizableEdges = customizableEdges13;
            txtPassword.DefaultText = "";
            txtPassword.DisabledState.BorderColor = Color.FromArgb(208, 208, 208);
            txtPassword.DisabledState.FillColor = Color.FromArgb(226, 226, 226);
            txtPassword.DisabledState.ForeColor = Color.FromArgb(138, 138, 138);
            txtPassword.DisabledState.PlaceholderForeColor = Color.FromArgb(138, 138, 138);
            txtPassword.FillColor = Color.FromArgb(59, 51, 72);
            txtPassword.FocusedState.BorderColor = Color.FromArgb(94, 148, 255);
            txtPassword.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtPassword.ForeColor = Color.White;
            txtPassword.HoverState.BorderColor = Color.FromArgb(106, 75, 178);
            txtPassword.IconRight = (Image)resources.GetObject("txtPassword.IconRight");
            txtPassword.IconRightOffset = new Point(5, 0);
            txtPassword.Location = new Point(32, 247);
            txtPassword.Margin = new Padding(3, 4, 3, 4);
            txtPassword.Name = "txtPassword";
            txtPassword.PlaceholderForeColor = Color.FromArgb(154, 146, 166);
            txtPassword.PlaceholderText = "Password";
            txtPassword.RightToLeft = RightToLeft.No;
            txtPassword.SelectedText = "";
            txtPassword.ShadowDecoration.CustomizableEdges = customizableEdges14;
            txtPassword.Size = new Size(376, 40);
            txtPassword.TabIndex = 9;
            // 
            // lblNoAccount
            // 
            lblNoAccount.BackColor = Color.Transparent;
            lblNoAccount.Font = new Font("Microsoft Sans Serif", 9F);
            lblNoAccount.ForeColor = Color.White;
            lblNoAccount.Location = new Point(32, 159);
            lblNoAccount.Name = "lblNoAccount";
            lblNoAccount.Size = new Size(131, 17);
            lblNoAccount.TabIndex = 5;
            lblNoAccount.Text = "Don't have an account? ";
            // 
            // lblTitle
            // 
            lblTitle.BackColor = Color.Transparent;
            lblTitle.Font = new Font("Microsoft Sans Serif", 27.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = SystemColors.Control;
            lblTitle.Location = new Point(166, 63);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(123, 44);
            lblTitle.TabIndex = 4;
            lblTitle.Text = "LOGIN";
            // 
            // LeftPictureBox
            // 
            LeftPictureBox.BackColor = Color.Transparent;
            LeftPictureBox.BackgroundImageLayout = ImageLayout.Stretch;
            LeftPictureBox.BorderRadius = 20;
            LeftPictureBox.Cursor = Cursors.Cross;
            LeftPictureBox.CustomizableEdges = customizableEdges15;
            LeftPictureBox.FillColor = Color.Transparent;
            LeftPictureBox.Image = (Image)resources.GetObject("LeftPictureBox.Image");
            LeftPictureBox.ImageRotate = 0F;
            LeftPictureBox.InitialImage = null;
            LeftPictureBox.Location = new Point(455, 20);
            LeftPictureBox.Name = "LeftPictureBox";
            LeftPictureBox.ShadowDecoration.CustomizableEdges = customizableEdges16;
            LeftPictureBox.Size = new Size(430, 460);
            LeftPictureBox.SizeMode = PictureBoxSizeMode.StretchImage;
            LeftPictureBox.TabIndex = 3;
            LeftPictureBox.TabStop = false;
            // 
            // toolStripContainer1
            // 
            // 
            // toolStripContainer1.ContentPanel
            // 
            toolStripContainer1.ContentPanel.Size = new Size(10, 55);
            toolStripContainer1.Location = new Point(424, 705);
            toolStripContainer1.Name = "toolStripContainer1";
            toolStripContainer1.Size = new Size(10, 80);
            toolStripContainer1.TabIndex = 1;
            toolStripContainer1.Text = "toolStripContainer1";
            // 
            // Login
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(83, 79, 96);
            ClientSize = new Size(1044, 651);
            Controls.Add(toolStripContainer1);
            Controls.Add(PanelBackgroud);
            Name = "Login";
            Text = "Login";
            PanelBackgroud.ResumeLayout(false);
            PanelBackgroud.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)LeftPictureBox).EndInit();
            toolStripContainer1.ResumeLayout(false);
            toolStripContainer1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Guna.UI2.WinForms.Guna2ShadowPanel PanelBackgroud;
        private Guna.UI2.WinForms.Guna2PictureBox LeftPictureBox;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblTitle;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblNoAccount;
        private Guna.UI2.WinForms.Guna2TextBox txtFirstName;
        private Guna.UI2.WinForms.Guna2TextBox txtLastName;
        private Guna.UI2.WinForms.Guna2TextBox txtEmail;
        private Guna.UI2.WinForms.Guna2TextBox txtPassword;
        private Guna.UI2.WinForms.Guna2CheckBox chkTermsRememberMe;
        private Guna.UI2.WinForms.Guna2TextBox CourseTextBox;
        private Guna.UI2.WinForms.Guna2ComboBox cmbSection;
        private Guna.UI2.WinForms.Guna2TextBox txtConfirmPassword;
        private Guna.UI2.WinForms.Guna2Button btnLogin;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblWelcome;
        private LinkLabel linkLabelSignup;
        private LinkLabel linkLabelforgotpassword;
        private ToolStripContainer toolStripContainer1;
    }
}
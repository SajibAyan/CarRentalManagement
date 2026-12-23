namespace CarRentalManagement.Forms
{
    partial class RegisterForm
    {
        /// <summary>Required designer variable.</summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>Clean up any resources being used.</summary>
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
            _title = new Label();
            _subtitle = new Label();
            _nameLabel = new Label();
            _name = new TextBox();
            _emailLabel = new Label();
            _email = new TextBox();
            _mobileLabel = new Label();
            _mobile = new TextBox();
            _passwordLabel = new Label();
            _password = new TextBox();
            _againLabel = new Label();
            _again = new TextBox();
            _error = new Label();
            _save = new Button();
            _cancel = new Button();
            _hint = new Label();
            SuspendLayout();
            // 
            // _title
            // 
            _title.Font = new Font("Segoe UI", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            _title.ForeColor = Color.White;
            _title.Location = new Point(24, 18);
            _title.Name = "_title";
            _title.Size = new Size(422, 28);
            _title.TabIndex = 0;
            _title.Text = "Create account";
            // 
            // _subtitle
            // 
            _subtitle.ForeColor = Color.FromArgb(176, 164, 208);
            _subtitle.Location = new Point(24, 46);
            _subtitle.Name = "_subtitle";
            _subtitle.Size = new Size(422, 20);
            _subtitle.TabIndex = 1;
            _subtitle.Text = "Your login is saved in the database and works straight away.";
            // 
            // _nameLabel
            // 
            _nameLabel.AutoSize = true;
            _nameLabel.ForeColor = Color.FromArgb(176, 164, 208);
            _nameLabel.Location = new Point(24, 80);
            _nameLabel.Name = "_nameLabel";
            _nameLabel.Size = new Size(84, 23);
            _nameLabel.TabIndex = 2;
            _nameLabel.Text = "Full name";
            // 
            // _name
            // 
            _name.BackColor = Color.FromArgb(253, 252, 255);
            _name.BorderStyle = BorderStyle.FixedSingle;
            _name.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            _name.ForeColor = Color.FromArgb(36, 28, 58);
            _name.Location = new Point(24, 102);
            _name.Name = "_name";
            _name.Size = new Size(422, 30);
            _name.TabIndex = 3;
            // 
            // _emailLabel
            // 
            _emailLabel.AutoSize = true;
            _emailLabel.ForeColor = Color.FromArgb(176, 164, 208);
            _emailLabel.Location = new Point(24, 148);
            _emailLabel.Name = "_emailLabel";
            _emailLabel.Size = new Size(51, 23);
            _emailLabel.TabIndex = 4;
            _emailLabel.Text = "Email";
            // 
            // _email
            // 
            _email.BackColor = Color.FromArgb(253, 252, 255);
            _email.BorderStyle = BorderStyle.FixedSingle;
            _email.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            _email.ForeColor = Color.FromArgb(36, 28, 58);
            _email.Location = new Point(24, 170);
            _email.Name = "_email";
            _email.Size = new Size(422, 30);
            _email.TabIndex = 5;
            // 
            // _mobileLabel
            // 
            _mobileLabel.AutoSize = true;
            _mobileLabel.ForeColor = Color.FromArgb(176, 164, 208);
            _mobileLabel.Location = new Point(24, 216);
            _mobileLabel.Name = "_mobileLabel";
            _mobileLabel.Size = new Size(62, 23);
            _mobileLabel.TabIndex = 6;
            _mobileLabel.Text = "Mobile";
            // 
            // _mobile
            // 
            _mobile.BackColor = Color.FromArgb(253, 252, 255);
            _mobile.BorderStyle = BorderStyle.FixedSingle;
            _mobile.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            _mobile.ForeColor = Color.FromArgb(36, 28, 58);
            _mobile.Location = new Point(24, 238);
            _mobile.Name = "_mobile";
            _mobile.Size = new Size(422, 30);
            _mobile.TabIndex = 7;
            _mobile.TextChanged += _mobile_TextChanged;
            // 
            // _passwordLabel
            // 
            _passwordLabel.AutoSize = true;
            _passwordLabel.ForeColor = Color.FromArgb(176, 164, 208);
            _passwordLabel.Location = new Point(24, 284);
            _passwordLabel.Name = "_passwordLabel";
            _passwordLabel.Size = new Size(80, 23);
            _passwordLabel.TabIndex = 8;
            _passwordLabel.Text = "Password";
            // 
            // _password
            // 
            _password.BackColor = Color.FromArgb(253, 252, 255);
            _password.BorderStyle = BorderStyle.FixedSingle;
            _password.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            _password.ForeColor = Color.FromArgb(36, 28, 58);
            _password.Location = new Point(24, 306);
            _password.Name = "_password";
            _password.Size = new Size(422, 30);
            _password.TabIndex = 9;
            _password.UseSystemPasswordChar = true;
            // 
            // _againLabel
            // 
            _againLabel.AutoSize = true;
            _againLabel.ForeColor = Color.FromArgb(176, 164, 208);
            _againLabel.Location = new Point(24, 352);
            _againLabel.Name = "_againLabel";
            _againLabel.Size = new Size(139, 23);
            _againLabel.TabIndex = 10;
            _againLabel.Text = "Repeat password";
            // 
            // _again
            // 
            _again.BackColor = Color.FromArgb(253, 252, 255);
            _again.BorderStyle = BorderStyle.FixedSingle;
            _again.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            _again.ForeColor = Color.FromArgb(36, 28, 58);
            _again.Location = new Point(24, 374);
            _again.Name = "_again";
            _again.Size = new Size(422, 30);
            _again.TabIndex = 11;
            _again.UseSystemPasswordChar = true;
            // 
            // _error
            // 
            _error.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            _error.ForeColor = Color.FromArgb(255, 196, 210);
            _error.Location = new Point(24, 420);
            _error.Name = "_error";
            _error.Size = new Size(422, 46);
            _error.TabIndex = 12;
            // 
            // _save
            // 
            _save.BackColor = Color.FromArgb(124, 58, 237);
            _save.FlatAppearance.BorderSize = 0;
            _save.FlatStyle = FlatStyle.Flat;
            _save.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            _save.ForeColor = Color.White;
            _save.Location = new Point(246, 478);
            _save.Name = "_save";
            _save.Size = new Size(96, 34);
            _save.TabIndex = 14;
            _save.Text = "Create";
            _save.UseVisualStyleBackColor = false;
            _save.Click += registerSave_Click;
            // 
            // _cancel
            // 
            _cancel.BackColor = Color.FromArgb(52, 36, 92);
            _cancel.FlatAppearance.BorderSize = 0;
            _cancel.FlatStyle = FlatStyle.Flat;
            _cancel.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            _cancel.ForeColor = Color.FromArgb(242, 238, 255);
            _cancel.Location = new Point(350, 478);
            _cancel.Name = "_cancel";
            _cancel.Size = new Size(96, 34);
            _cancel.TabIndex = 15;
            _cancel.Text = "Cancel";
            _cancel.UseVisualStyleBackColor = false;
            _cancel.Click += registerCancel_Click;
            // 
            // _hint
            // 
            _hint.AutoSize = true;
            _hint.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            _hint.ForeColor = Color.FromArgb(176, 164, 208);
            _hint.Location = new Point(24, 488);
            _hint.Name = "_hint";
            _hint.Size = new Size(143, 20);
            _hint.TabIndex = 13;
            _hint.Text = "Press Enter to create";
            // 
            // RegisterForm
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.FromArgb(20, 13, 40);
            ClientSize = new Size(470, 540);
            Controls.Add(_title);
            Controls.Add(_subtitle);
            Controls.Add(_nameLabel);
            Controls.Add(_name);
            Controls.Add(_emailLabel);
            Controls.Add(_email);
            Controls.Add(_mobileLabel);
            Controls.Add(_mobile);
            Controls.Add(_passwordLabel);
            Controls.Add(_password);
            Controls.Add(_againLabel);
            Controls.Add(_again);
            Controls.Add(_error);
            Controls.Add(_hint);
            Controls.Add(_save);
            Controls.Add(_cancel);
            Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ForeColor = Color.FromArgb(242, 238, 255);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "RegisterForm";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "On The Go - Create account";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label _title;
        private System.Windows.Forms.Label _subtitle;
        private System.Windows.Forms.Label _nameLabel;
        private System.Windows.Forms.TextBox _name;
        private System.Windows.Forms.Label _emailLabel;
        private System.Windows.Forms.TextBox _email;
        private System.Windows.Forms.Label _mobileLabel;
        private System.Windows.Forms.TextBox _mobile;
        private System.Windows.Forms.Label _passwordLabel;
        private System.Windows.Forms.TextBox _password;
        private System.Windows.Forms.Label _againLabel;
        private System.Windows.Forms.TextBox _again;
        private System.Windows.Forms.Label _error;
        private System.Windows.Forms.Label _hint;
        private System.Windows.Forms.Button _save;
        private System.Windows.Forms.Button _cancel;
    }
}

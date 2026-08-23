namespace Foodhub
{
    partial class Loginpage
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
            this.FoodHubLogin = new System.Windows.Forms.Label();
            this.Username = new System.Windows.Forms.Label();
            this.Password = new System.Windows.Forms.Label();
            this.Usernametext = new System.Windows.Forms.TextBox();
            this.Passwordtext = new System.Windows.Forms.TextBox();
            this.Loginbtn = new System.Windows.Forms.Button();
            this.AdminradioButton = new System.Windows.Forms.RadioButton();
            this.StaffradioButton = new System.Windows.Forms.RadioButton();
            this.Regbtn = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // FoodHubLogin
            // 
            this.FoodHubLogin.AutoSize = true;
            this.FoodHubLogin.BackColor = System.Drawing.Color.LemonChiffon;
            this.FoodHubLogin.Font = new System.Drawing.Font("Times New Roman", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FoodHubLogin.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.FoodHubLogin.Location = new System.Drawing.Point(88, 33);
            this.FoodHubLogin.Name = "FoodHubLogin";
            this.FoodHubLogin.Size = new System.Drawing.Size(432, 68);
            this.FoodHubLogin.TabIndex = 0;
            this.FoodHubLogin.Text = "FoodHub Login";
            this.FoodHubLogin.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // Username
            // 
            this.Username.AutoSize = true;
            this.Username.BackColor = System.Drawing.Color.LemonChiffon;
            this.Username.Font = new System.Drawing.Font("Times New Roman", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Username.Location = new System.Drawing.Point(59, 152);
            this.Username.Name = "Username";
            this.Username.Size = new System.Drawing.Size(124, 33);
            this.Username.TabIndex = 0;
            this.Username.Text = "Username";
            // 
            // Password
            // 
            this.Password.AutoSize = true;
            this.Password.BackColor = System.Drawing.Color.LemonChiffon;
            this.Password.Font = new System.Drawing.Font("Times New Roman", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Password.Location = new System.Drawing.Point(62, 220);
            this.Password.Name = "Password";
            this.Password.Size = new System.Drawing.Size(121, 33);
            this.Password.TabIndex = 0;
            this.Password.Text = "Password";
            // 
            // Usernametext
            // 
            this.Usernametext.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Usernametext.Location = new System.Drawing.Point(274, 163);
            this.Usernametext.Name = "Usernametext";
            this.Usernametext.Size = new System.Drawing.Size(199, 22);
            this.Usernametext.TabIndex = 4;
            // 
            // Passwordtext
            // 
            this.Passwordtext.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Passwordtext.Location = new System.Drawing.Point(274, 228);
            this.Passwordtext.Name = "Passwordtext";
            this.Passwordtext.Size = new System.Drawing.Size(199, 22);
            this.Passwordtext.TabIndex = 5;
            // 
            // Loginbtn
            // 
            this.Loginbtn.BackColor = System.Drawing.Color.Orange;
            this.Loginbtn.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Loginbtn.Location = new System.Drawing.Point(108, 390);
            this.Loginbtn.Name = "Loginbtn";
            this.Loginbtn.Size = new System.Drawing.Size(142, 50);
            this.Loginbtn.TabIndex = 9;
            this.Loginbtn.Text = "Login";
            this.Loginbtn.UseVisualStyleBackColor = false;
            this.Loginbtn.Click += new System.EventHandler(this.Loginbtn_Click);
            // 
            // AdminradioButton
            // 
            this.AdminradioButton.AutoSize = true;
            this.AdminradioButton.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AdminradioButton.Location = new System.Drawing.Point(300, 317);
            this.AdminradioButton.Name = "AdminradioButton";
            this.AdminradioButton.Size = new System.Drawing.Size(99, 29);
            this.AdminradioButton.TabIndex = 11;
            this.AdminradioButton.TabStop = true;
            this.AdminradioButton.Text = "Admin";
            this.AdminradioButton.UseVisualStyleBackColor = true;
            // 
            // StaffradioButton
            // 
            this.StaffradioButton.AutoSize = true;
            this.StaffradioButton.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.StaffradioButton.Location = new System.Drawing.Point(168, 317);
            this.StaffradioButton.Name = "StaffradioButton";
            this.StaffradioButton.Size = new System.Drawing.Size(82, 29);
            this.StaffradioButton.TabIndex = 12;
            this.StaffradioButton.TabStop = true;
            this.StaffradioButton.Text = "Staff";
            this.StaffradioButton.UseVisualStyleBackColor = true;
            // 
            // Regbtn
            // 
            this.Regbtn.BackColor = System.Drawing.Color.Orange;
            this.Regbtn.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Regbtn.Location = new System.Drawing.Point(318, 390);
            this.Regbtn.Name = "Regbtn";
            this.Regbtn.Size = new System.Drawing.Size(142, 50);
            this.Regbtn.TabIndex = 9;
            this.Regbtn.Text = "Register";
            this.Regbtn.UseVisualStyleBackColor = false;
            this.Regbtn.Click += new System.EventHandler(this.Regbtn_Click);
            // 
            // Loginpage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::Foodhub.Properties.Resources.top_view_fast_food_mix_mozzarella_sticks_club_sandwich_hamburger_mushroom_pizza_caesar_shrimp_salad_french_fries_ketchup_mayo_cheese_sauces_table;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(582, 532);
            this.Controls.Add(this.StaffradioButton);
            this.Controls.Add(this.Regbtn);
            this.Controls.Add(this.AdminradioButton);
            this.Controls.Add(this.Loginbtn);
            this.Controls.Add(this.Passwordtext);
            this.Controls.Add(this.Usernametext);
            this.Controls.Add(this.Password);
            this.Controls.Add(this.Username);
            this.Controls.Add(this.FoodHubLogin);
            this.Name = "Loginpage";
            this.Text = "Login";
            this.Load += new System.EventHandler(this.Loginpage_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label FoodHubLogin;
        private System.Windows.Forms.Label Username;
        private System.Windows.Forms.Label Password;
        private System.Windows.Forms.TextBox Usernametext;
        private System.Windows.Forms.TextBox Passwordtext;
        private System.Windows.Forms.Button Loginbtn;
        private System.Windows.Forms.RadioButton AdminradioButton;
        private System.Windows.Forms.RadioButton StaffradioButton;
        private System.Windows.Forms.Button Regbtn;
    }
}


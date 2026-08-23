namespace Foodhub
{
    partial class Registerpage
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
            this.Registerbtn = new System.Windows.Forms.Button();
            this.RegpasstextBox = new System.Windows.Forms.TextBox();
            this.RegusernametextBox = new System.Windows.Forms.TextBox();
            this.RegnametextBox = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.LogRegbtn = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // Registerbtn
            // 
            this.Registerbtn.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Registerbtn.Location = new System.Drawing.Point(505, 340);
            this.Registerbtn.Name = "Registerbtn";
            this.Registerbtn.Size = new System.Drawing.Size(90, 39);
            this.Registerbtn.TabIndex = 37;
            this.Registerbtn.Text = "Register";
            this.Registerbtn.UseVisualStyleBackColor = true;
            this.Registerbtn.Click += new System.EventHandler(this.Registerbtn_Click);
            // 
            // RegpasstextBox
            // 
            this.RegpasstextBox.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.RegpasstextBox.Location = new System.Drawing.Point(203, 257);
            this.RegpasstextBox.Name = "RegpasstextBox";
            this.RegpasstextBox.Size = new System.Drawing.Size(288, 34);
            this.RegpasstextBox.TabIndex = 36;
            // 
            // RegusernametextBox
            // 
            this.RegusernametextBox.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.RegusernametextBox.Location = new System.Drawing.Point(203, 188);
            this.RegusernametextBox.Name = "RegusernametextBox";
            this.RegusernametextBox.Size = new System.Drawing.Size(288, 34);
            this.RegusernametextBox.TabIndex = 35;
            // 
            // RegnametextBox
            // 
            this.RegnametextBox.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.RegnametextBox.Location = new System.Drawing.Point(203, 119);
            this.RegnametextBox.Name = "RegnametextBox";
            this.RegnametextBox.Size = new System.Drawing.Size(414, 34);
            this.RegnametextBox.TabIndex = 34;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Times New Roman", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(65, 256);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(121, 33);
            this.label5.TabIndex = 33;
            this.label5.Text = "Password";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Times New Roman", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(65, 187);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(124, 33);
            this.label4.TabIndex = 32;
            this.label4.Text = "Username";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Times New Roman", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(65, 120);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(79, 33);
            this.label3.TabIndex = 31;
            this.label3.Text = "Name";
            // 
            // LogRegbtn
            // 
            this.LogRegbtn.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LogRegbtn.Location = new System.Drawing.Point(613, 340);
            this.LogRegbtn.Name = "LogRegbtn";
            this.LogRegbtn.Size = new System.Drawing.Size(90, 39);
            this.LogRegbtn.TabIndex = 37;
            this.LogRegbtn.Text = "Login";
            this.LogRegbtn.UseVisualStyleBackColor = true;
            this.LogRegbtn.Click += new System.EventHandler(this.LogRegbtn_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(302, 39);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(148, 42);
            this.label1.TabIndex = 38;
            this.label1.Text = "Register";
            // 
            // Registerpage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(735, 402);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.LogRegbtn);
            this.Controls.Add(this.Registerbtn);
            this.Controls.Add(this.RegpasstextBox);
            this.Controls.Add(this.RegusernametextBox);
            this.Controls.Add(this.RegnametextBox);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Name = "Registerpage";
            this.Text = "Register";
            this.Load += new System.EventHandler(this.Registerpage_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button Registerbtn;
        private System.Windows.Forms.TextBox RegpasstextBox;
        private System.Windows.Forms.TextBox RegusernametextBox;
        private System.Windows.Forms.TextBox RegnametextBox;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button LogRegbtn;
        private System.Windows.Forms.Label label1;
    }
}
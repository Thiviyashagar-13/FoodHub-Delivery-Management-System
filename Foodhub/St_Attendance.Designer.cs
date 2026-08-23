namespace Foodhub
{
    partial class St_Attendance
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
            this.St_AttdataGridView = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.S_AttIDtextBox = new System.Windows.Forms.TextBox();
            this.St_AttFKcomboBox = new System.Windows.Forms.ComboBox();
            this.DatedateTimePicker = new System.Windows.Forms.DateTimePicker();
            this.OutTimedateTimePicker = new System.Windows.Forms.DateTimePicker();
            this.InTimedateTimePicker = new System.Windows.Forms.DateTimePicker();
            this.Clearbtn = new System.Windows.Forms.Button();
            this.Deletebtn = new System.Windows.Forms.Button();
            this.Updatebtn = new System.Windows.Forms.Button();
            this.Savebtn = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.St_AttdataGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // St_AttdataGridView
            // 
            this.St_AttdataGridView.AllowUserToAddRows = false;
            this.St_AttdataGridView.AllowUserToDeleteRows = false;
            this.St_AttdataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.St_AttdataGridView.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.St_AttdataGridView.Location = new System.Drawing.Point(0, 464);
            this.St_AttdataGridView.Name = "St_AttdataGridView";
            this.St_AttdataGridView.ReadOnly = true;
            this.St_AttdataGridView.RowHeadersWidth = 51;
            this.St_AttdataGridView.RowTemplate.Height = 24;
            this.St_AttdataGridView.Size = new System.Drawing.Size(907, 232);
            this.St_AttdataGridView.TabIndex = 0;
            this.St_AttdataGridView.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.St_AttdataGridView_CellContentClick);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(336, 56);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(251, 42);
            this.label1.TabIndex = 1;
            this.label1.Text = "St_Attendance";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Times New Roman", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(147, 139);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(73, 33);
            this.label2.TabIndex = 2;
            this.label2.Text = "S_ID";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Times New Roman", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(427, 139);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(142, 33);
            this.label3.TabIndex = 3;
            this.label3.Text = "St_AttenID";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Times New Roman", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(199, 213);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(67, 33);
            this.label4.TabIndex = 4;
            this.label4.Text = "Date";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Times New Roman", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(199, 261);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(92, 33);
            this.label5.TabIndex = 5;
            this.label5.Text = "InTime";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Times New Roman", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(199, 309);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(112, 33);
            this.label6.TabIndex = 6;
            this.label6.Text = "OutTime";
            // 
            // S_AttIDtextBox
            // 
            this.S_AttIDtextBox.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.S_AttIDtextBox.Location = new System.Drawing.Point(592, 138);
            this.S_AttIDtextBox.Name = "S_AttIDtextBox";
            this.S_AttIDtextBox.Size = new System.Drawing.Size(158, 34);
            this.S_AttIDtextBox.TabIndex = 8;
            // 
            // St_AttFKcomboBox
            // 
            this.St_AttFKcomboBox.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.St_AttFKcomboBox.FormattingEnabled = true;
            this.St_AttFKcomboBox.Location = new System.Drawing.Point(243, 138);
            this.St_AttFKcomboBox.Name = "St_AttFKcomboBox";
            this.St_AttFKcomboBox.Size = new System.Drawing.Size(161, 34);
            this.St_AttFKcomboBox.TabIndex = 12;
            // 
            // DatedateTimePicker
            // 
            this.DatedateTimePicker.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.DatedateTimePicker.Location = new System.Drawing.Point(361, 213);
            this.DatedateTimePicker.Name = "DatedateTimePicker";
            this.DatedateTimePicker.Size = new System.Drawing.Size(356, 34);
            this.DatedateTimePicker.TabIndex = 19;
            // 
            // OutTimedateTimePicker
            // 
            this.OutTimedateTimePicker.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.OutTimedateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.Time;
            this.OutTimedateTimePicker.Location = new System.Drawing.Point(361, 309);
            this.OutTimedateTimePicker.Name = "OutTimedateTimePicker";
            this.OutTimedateTimePicker.Size = new System.Drawing.Size(170, 34);
            this.OutTimedateTimePicker.TabIndex = 20;
            // 
            // InTimedateTimePicker
            // 
            this.InTimedateTimePicker.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.InTimedateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.Time;
            this.InTimedateTimePicker.Location = new System.Drawing.Point(361, 261);
            this.InTimedateTimePicker.Name = "InTimedateTimePicker";
            this.InTimedateTimePicker.Size = new System.Drawing.Size(170, 34);
            this.InTimedateTimePicker.TabIndex = 21;
            // 
            // Clearbtn
            // 
            this.Clearbtn.BackColor = System.Drawing.SystemColors.Control;
            this.Clearbtn.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.Clearbtn.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Clearbtn.Location = new System.Drawing.Point(595, 381);
            this.Clearbtn.Name = "Clearbtn";
            this.Clearbtn.Size = new System.Drawing.Size(75, 37);
            this.Clearbtn.TabIndex = 25;
            this.Clearbtn.Text = "Clear";
            this.Clearbtn.UseVisualStyleBackColor = false;
            this.Clearbtn.Click += new System.EventHandler(this.Clearbtn_Click);
            // 
            // Deletebtn
            // 
            this.Deletebtn.BackColor = System.Drawing.SystemColors.Control;
            this.Deletebtn.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.Deletebtn.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Deletebtn.Location = new System.Drawing.Point(475, 381);
            this.Deletebtn.Name = "Deletebtn";
            this.Deletebtn.Size = new System.Drawing.Size(75, 37);
            this.Deletebtn.TabIndex = 24;
            this.Deletebtn.Text = "Delete";
            this.Deletebtn.UseVisualStyleBackColor = false;
            this.Deletebtn.Click += new System.EventHandler(this.Deletebtn_Click);
            // 
            // Updatebtn
            // 
            this.Updatebtn.BackColor = System.Drawing.SystemColors.Control;
            this.Updatebtn.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.Updatebtn.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Updatebtn.Location = new System.Drawing.Point(343, 381);
            this.Updatebtn.Name = "Updatebtn";
            this.Updatebtn.Size = new System.Drawing.Size(87, 37);
            this.Updatebtn.TabIndex = 23;
            this.Updatebtn.Text = "Update";
            this.Updatebtn.UseVisualStyleBackColor = false;
            this.Updatebtn.Click += new System.EventHandler(this.Updatebtn_Click);
            // 
            // Savebtn
            // 
            this.Savebtn.BackColor = System.Drawing.SystemColors.Control;
            this.Savebtn.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.Savebtn.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Savebtn.Location = new System.Drawing.Point(223, 381);
            this.Savebtn.Name = "Savebtn";
            this.Savebtn.Size = new System.Drawing.Size(75, 37);
            this.Savebtn.TabIndex = 22;
            this.Savebtn.Text = "Save";
            this.Savebtn.UseVisualStyleBackColor = false;
            this.Savebtn.Click += new System.EventHandler(this.Savebtn_Click);
            // 
            // St_Attendance
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(907, 696);
            this.Controls.Add(this.Clearbtn);
            this.Controls.Add(this.Deletebtn);
            this.Controls.Add(this.Updatebtn);
            this.Controls.Add(this.Savebtn);
            this.Controls.Add(this.InTimedateTimePicker);
            this.Controls.Add(this.OutTimedateTimePicker);
            this.Controls.Add(this.DatedateTimePicker);
            this.Controls.Add(this.St_AttFKcomboBox);
            this.Controls.Add(this.S_AttIDtextBox);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.St_AttdataGridView);
            this.Name = "St_Attendance";
            this.Text = "St_Attendance";
            this.Load += new System.EventHandler(this.St_Attendance_Load);
            ((System.ComponentModel.ISupportInitialize)(this.St_AttdataGridView)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView St_AttdataGridView;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox S_AttIDtextBox;
        private System.Windows.Forms.ComboBox St_AttFKcomboBox;
        private System.Windows.Forms.DateTimePicker DatedateTimePicker;
        private System.Windows.Forms.DateTimePicker OutTimedateTimePicker;
        private System.Windows.Forms.DateTimePicker InTimedateTimePicker;
        private System.Windows.Forms.Button Clearbtn;
        private System.Windows.Forms.Button Deletebtn;
        private System.Windows.Forms.Button Updatebtn;
        private System.Windows.Forms.Button Savebtn;
    }
}
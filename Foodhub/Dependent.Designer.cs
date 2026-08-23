namespace Foodhub
{
    partial class Dependent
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
            this.Dependentlab = new System.Windows.Forms.Label();
            this.R_IDlab = new System.Windows.Forms.Label();
            this.Namelab = new System.Windows.Forms.Label();
            this.Relationshiplab = new System.Windows.Forms.Label();
            this.DOBlab = new System.Windows.Forms.Label();
            this.Mobile_Nolab = new System.Windows.Forms.Label();
            this.DependentdataGridView = new System.Windows.Forms.DataGridView();
            this.R_IDFKcomboBox = new System.Windows.Forms.ComboBox();
            this.NametextBox = new System.Windows.Forms.TextBox();
            this.RelationshiptextBox = new System.Windows.Forms.TextBox();
            this.Mobile_NotextBox = new System.Windows.Forms.TextBox();
            this.DOBdateTimePicker = new System.Windows.Forms.DateTimePicker();
            this.Clearbtn = new System.Windows.Forms.Button();
            this.Deletebtn = new System.Windows.Forms.Button();
            this.Updatebtn = new System.Windows.Forms.Button();
            this.Savebtn = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.DependentdataGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // Dependentlab
            // 
            this.Dependentlab.AutoSize = true;
            this.Dependentlab.Font = new System.Drawing.Font("Times New Roman", 22.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Dependentlab.Location = new System.Drawing.Point(383, 42);
            this.Dependentlab.Name = "Dependentlab";
            this.Dependentlab.Size = new System.Drawing.Size(177, 42);
            this.Dependentlab.TabIndex = 0;
            this.Dependentlab.Text = "Dependent";
            // 
            // R_IDlab
            // 
            this.R_IDlab.AutoSize = true;
            this.R_IDlab.Font = new System.Drawing.Font("Times New Roman", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.R_IDlab.Location = new System.Drawing.Point(108, 127);
            this.R_IDlab.Name = "R_IDlab";
            this.R_IDlab.Size = new System.Drawing.Size(76, 33);
            this.R_IDlab.TabIndex = 1;
            this.R_IDlab.Text = "R_ID";
            // 
            // Namelab
            // 
            this.Namelab.AutoSize = true;
            this.Namelab.Font = new System.Drawing.Font("Times New Roman", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Namelab.Location = new System.Drawing.Point(108, 183);
            this.Namelab.Name = "Namelab";
            this.Namelab.Size = new System.Drawing.Size(79, 33);
            this.Namelab.TabIndex = 2;
            this.Namelab.Text = "Name";
            // 
            // Relationshiplab
            // 
            this.Relationshiplab.AutoSize = true;
            this.Relationshiplab.Font = new System.Drawing.Font("Times New Roman", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Relationshiplab.Location = new System.Drawing.Point(108, 235);
            this.Relationshiplab.Name = "Relationshiplab";
            this.Relationshiplab.Size = new System.Drawing.Size(157, 33);
            this.Relationshiplab.TabIndex = 3;
            this.Relationshiplab.Text = "Relationship";
            // 
            // DOBlab
            // 
            this.DOBlab.AutoSize = true;
            this.DOBlab.Font = new System.Drawing.Font("Times New Roman", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.DOBlab.Location = new System.Drawing.Point(108, 290);
            this.DOBlab.Name = "DOBlab";
            this.DOBlab.Size = new System.Drawing.Size(74, 33);
            this.DOBlab.TabIndex = 4;
            this.DOBlab.Text = "DOB";
            // 
            // Mobile_Nolab
            // 
            this.Mobile_Nolab.AutoSize = true;
            this.Mobile_Nolab.Font = new System.Drawing.Font("Times New Roman", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Mobile_Nolab.Location = new System.Drawing.Point(108, 347);
            this.Mobile_Nolab.Name = "Mobile_Nolab";
            this.Mobile_Nolab.Size = new System.Drawing.Size(144, 33);
            this.Mobile_Nolab.TabIndex = 5;
            this.Mobile_Nolab.Text = "Mobile_No";
            // 
            // DependentdataGridView
            // 
            this.DependentdataGridView.AllowUserToAddRows = false;
            this.DependentdataGridView.AllowUserToDeleteRows = false;
            this.DependentdataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DependentdataGridView.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.DependentdataGridView.Location = new System.Drawing.Point(0, 490);
            this.DependentdataGridView.Name = "DependentdataGridView";
            this.DependentdataGridView.ReadOnly = true;
            this.DependentdataGridView.RowHeadersWidth = 51;
            this.DependentdataGridView.RowTemplate.Height = 24;
            this.DependentdataGridView.Size = new System.Drawing.Size(907, 206);
            this.DependentdataGridView.TabIndex = 6;
            this.DependentdataGridView.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DependentdataGridView_CellContentClick);
            // 
            // R_IDFKcomboBox
            // 
            this.R_IDFKcomboBox.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.R_IDFKcomboBox.FormattingEnabled = true;
            this.R_IDFKcomboBox.Location = new System.Drawing.Point(288, 126);
            this.R_IDFKcomboBox.Name = "R_IDFKcomboBox";
            this.R_IDFKcomboBox.Size = new System.Drawing.Size(121, 34);
            this.R_IDFKcomboBox.TabIndex = 7;
            // 
            // NametextBox
            // 
            this.NametextBox.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.NametextBox.Location = new System.Drawing.Point(288, 182);
            this.NametextBox.Name = "NametextBox";
            this.NametextBox.Size = new System.Drawing.Size(414, 34);
            this.NametextBox.TabIndex = 8;
            // 
            // RelationshiptextBox
            // 
            this.RelationshiptextBox.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.RelationshiptextBox.Location = new System.Drawing.Point(288, 234);
            this.RelationshiptextBox.Name = "RelationshiptextBox";
            this.RelationshiptextBox.Size = new System.Drawing.Size(207, 34);
            this.RelationshiptextBox.TabIndex = 9;
            // 
            // Mobile_NotextBox
            // 
            this.Mobile_NotextBox.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Mobile_NotextBox.Location = new System.Drawing.Point(288, 346);
            this.Mobile_NotextBox.Name = "Mobile_NotextBox";
            this.Mobile_NotextBox.Size = new System.Drawing.Size(207, 34);
            this.Mobile_NotextBox.TabIndex = 11;
            // 
            // DOBdateTimePicker
            // 
            this.DOBdateTimePicker.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.DOBdateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.DOBdateTimePicker.Location = new System.Drawing.Point(288, 289);
            this.DOBdateTimePicker.Name = "DOBdateTimePicker";
            this.DOBdateTimePicker.Size = new System.Drawing.Size(207, 34);
            this.DOBdateTimePicker.TabIndex = 12;
            // 
            // Clearbtn
            // 
            this.Clearbtn.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Clearbtn.Location = new System.Drawing.Point(615, 419);
            this.Clearbtn.Name = "Clearbtn";
            this.Clearbtn.Size = new System.Drawing.Size(87, 39);
            this.Clearbtn.TabIndex = 34;
            this.Clearbtn.Text = " Clear";
            this.Clearbtn.UseVisualStyleBackColor = true;
            this.Clearbtn.Click += new System.EventHandler(this.Clearbtn_Click);
            // 
            // Deletebtn
            // 
            this.Deletebtn.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Deletebtn.Location = new System.Drawing.Point(483, 419);
            this.Deletebtn.Name = "Deletebtn";
            this.Deletebtn.Size = new System.Drawing.Size(96, 39);
            this.Deletebtn.TabIndex = 33;
            this.Deletebtn.Text = "Delete";
            this.Deletebtn.UseVisualStyleBackColor = true;
            this.Deletebtn.Click += new System.EventHandler(this.Deletebtn_Click);
            // 
            // Updatebtn
            // 
            this.Updatebtn.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Updatebtn.Location = new System.Drawing.Point(352, 419);
            this.Updatebtn.Name = "Updatebtn";
            this.Updatebtn.Size = new System.Drawing.Size(95, 39);
            this.Updatebtn.TabIndex = 32;
            this.Updatebtn.Text = "Update";
            this.Updatebtn.UseVisualStyleBackColor = true;
            this.Updatebtn.Click += new System.EventHandler(this.Updatebtn_Click);
            // 
            // Savebtn
            // 
            this.Savebtn.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Savebtn.Location = new System.Drawing.Point(226, 419);
            this.Savebtn.Name = "Savebtn";
            this.Savebtn.Size = new System.Drawing.Size(90, 39);
            this.Savebtn.TabIndex = 31;
            this.Savebtn.Text = "Save";
            this.Savebtn.UseVisualStyleBackColor = true;
            this.Savebtn.Click += new System.EventHandler(this.Savebtn_Click);
            // 
            // Dependent
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(907, 696);
            this.Controls.Add(this.Clearbtn);
            this.Controls.Add(this.Deletebtn);
            this.Controls.Add(this.Updatebtn);
            this.Controls.Add(this.Savebtn);
            this.Controls.Add(this.DOBdateTimePicker);
            this.Controls.Add(this.Mobile_NotextBox);
            this.Controls.Add(this.RelationshiptextBox);
            this.Controls.Add(this.NametextBox);
            this.Controls.Add(this.R_IDFKcomboBox);
            this.Controls.Add(this.DependentdataGridView);
            this.Controls.Add(this.Mobile_Nolab);
            this.Controls.Add(this.DOBlab);
            this.Controls.Add(this.Relationshiplab);
            this.Controls.Add(this.Namelab);
            this.Controls.Add(this.R_IDlab);
            this.Controls.Add(this.Dependentlab);
            this.Name = "Dependent";
            this.Text = "Dependent";
            this.Load += new System.EventHandler(this.Dependent_Load);
            ((System.ComponentModel.ISupportInitialize)(this.DependentdataGridView)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label Dependentlab;
        private System.Windows.Forms.Label R_IDlab;
        private System.Windows.Forms.Label Namelab;
        private System.Windows.Forms.Label Relationshiplab;
        private System.Windows.Forms.Label DOBlab;
        private System.Windows.Forms.Label Mobile_Nolab;
        private System.Windows.Forms.DataGridView DependentdataGridView;
        private System.Windows.Forms.ComboBox R_IDFKcomboBox;
        private System.Windows.Forms.TextBox NametextBox;
        private System.Windows.Forms.TextBox RelationshiptextBox;
        private System.Windows.Forms.TextBox Mobile_NotextBox;
        private System.Windows.Forms.DateTimePicker DOBdateTimePicker;
        private System.Windows.Forms.Button Clearbtn;
        private System.Windows.Forms.Button Deletebtn;
        private System.Windows.Forms.Button Updatebtn;
        private System.Windows.Forms.Button Savebtn;
    }
}
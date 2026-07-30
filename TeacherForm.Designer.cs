namespace Assignment_4._2
{
    partial class TeacherForm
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
            lblStudentId = new Label();
            txtStudentId = new TextBox();
            lblStudentName = new Label();
            txtStudentName = new TextBox();
            lblGPA = new Label();
            txtGPA = new TextBox();
            btnAdd = new Button();
            btnDelete = new Button();
            btnSaveHighest = new Button();
            btnClear = new Button();
            btnLogout = new Button();
            dgvStudents = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvStudents).BeginInit();
            SuspendLayout();
            // 
            // lblStudentId
            // 
            lblStudentId.AutoSize = true;
            lblStudentId.Location = new Point(55, 59);
            lblStudentId.Name = "lblStudentId";
            lblStudentId.Size = new Size(79, 20);
            lblStudentId.TabIndex = 0;
            lblStudentId.Text = "Student ID";
            // 
            // txtStudentId
            // 
            txtStudentId.Location = new Point(140, 59);
            txtStudentId.Name = "txtStudentId";
            txtStudentId.Size = new Size(155, 27);
            txtStudentId.TabIndex = 1;
            // 
            // lblStudentName
            // 
            lblStudentName.AutoSize = true;
            lblStudentName.Location = new Point(30, 104);
            lblStudentName.Name = "lblStudentName";
            lblStudentName.Size = new Size(104, 20);
            lblStudentName.TabIndex = 2;
            lblStudentName.Text = "Student Name";
            // 
            // txtStudentName
            // 
            txtStudentName.Location = new Point(140, 101);
            txtStudentName.Name = "txtStudentName";
            txtStudentName.Size = new Size(155, 27);
            txtStudentName.TabIndex = 3;
            // 
            // lblGPA
            // 
            lblGPA.AutoSize = true;
            lblGPA.Location = new Point(84, 155);
            lblGPA.Name = "lblGPA";
            lblGPA.Size = new Size(36, 20);
            lblGPA.TabIndex = 4;
            lblGPA.Text = "GPA";
            // 
            // txtGPA
            // 
            txtGPA.Location = new Point(140, 148);
            txtGPA.Name = "txtGPA";
            txtGPA.Size = new Size(155, 27);
            txtGPA.TabIndex = 5;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(40, 203);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(131, 29);
            btnAdd.TabIndex = 6;
            btnAdd.Text = "Add Student";
            btnAdd.UseVisualStyleBackColor = true;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(177, 203);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(132, 29);
            btnDelete.TabIndex = 7;
            btnDelete.Text = "Delete Student";
            btnDelete.UseVisualStyleBackColor = true;
            // 
            // btnSaveHighest
            // 
            btnSaveHighest.Location = new Point(315, 203);
            btnSaveHighest.Name = "btnSaveHighest";
            btnSaveHighest.Size = new Size(142, 29);
            btnSaveHighest.TabIndex = 8;
            btnSaveHighest.Text = "Save Highest GPA";
            btnSaveHighest.UseVisualStyleBackColor = true;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(43, 254);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(128, 29);
            btnClear.TabIndex = 9;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            // 
            // btnLogout
            // 
            btnLogout.Location = new Point(177, 254);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(132, 29);
            btnLogout.TabIndex = 10;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = true;
            // 
            // dgvStudents
            // 
            dgvStudents.AllowUserToAddRows = false;
            dgvStudents.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvStudents.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvStudents.Location = new Point(489, 12);
            dgvStudents.MultiSelect = false;
            dgvStudents.Name = "dgvStudents";
            dgvStudents.ReadOnly = true;
            dgvStudents.RowHeadersWidth = 51;
            dgvStudents.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvStudents.Size = new Size(541, 390);
            dgvStudents.TabIndex = 11;
            // 
            // TeacherForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1105, 450);
            Controls.Add(dgvStudents);
            Controls.Add(btnLogout);
            Controls.Add(btnClear);
            Controls.Add(btnSaveHighest);
            Controls.Add(btnDelete);
            Controls.Add(btnAdd);
            Controls.Add(txtGPA);
            Controls.Add(lblGPA);
            Controls.Add(txtStudentName);
            Controls.Add(lblStudentName);
            Controls.Add(txtStudentId);
            Controls.Add(lblStudentId);
            Name = "TeacherForm";
            Text = "TeacherForm";
            ((System.ComponentModel.ISupportInitialize)dgvStudents).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblStudentId;
        private TextBox txtStudentId;
        private Label lblStudentName;
        private TextBox txtStudentName;
        private Label lblGPA;
        private TextBox txtGPA;
        private Button btnAdd;
        private Button btnDelete;
        private Button btnSaveHighest;
        private Button btnClear;
        private Button btnLogout;
        private DataGridView dgvStudents;
    }
}
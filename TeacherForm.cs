using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace Assignment_4._2
{
    public partial class TeacherForm : Form
    {
        private readonly List<Student> students = new List<Student>();

        public TeacherForm()
        {
            InitializeComponent();

            btnAdd.Click += btnAdd_Click;
            btnDelete.Click += btnDelete_Click;
            btnSaveHighest.Click += btnSaveHighest_Click;
            btnClear.Click += btnClear_Click;
            btnLogout.Click += btnLogout_Click;

            dgvStudents.AutoGenerateColumns = true;
            dgvStudents.ReadOnly = true;
            dgvStudents.AllowUserToAddRows = false;
            dgvStudents.MultiSelect = false;
            dgvStudents.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvStudents.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            DisplayStudents();
        }

        private void btnAdd_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtStudentId.Text, out int studentId))
            {
                MessageBox.Show("Enter a valid student ID.");
                txtStudentId.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtStudentName.Text))
            {
                MessageBox.Show("Enter the student's name.");
                txtStudentName.Focus();
                return;
            }

            if (!double.TryParse(txtGPA.Text, out double gpa))
            {
                MessageBox.Show("Enter a valid GPA.");
                txtGPA.Focus();
                return;
            }

            if (gpa < 0 || gpa > 4.0)
            {
                MessageBox.Show("GPA must be between 0.0 and 4.0.");
                txtGPA.Focus();
                return;
            }

            if (students.Any(student =>
                student.StudentId == studentId))
            {
                MessageBox.Show("That student ID already exists.");
                txtStudentId.Focus();
                return;
            }

            Student newStudent = new Student
            {
                StudentId = studentId,
                StudentName = txtStudentName.Text.Trim(),
                GPA = gpa
            };

            students.Add(newStudent);

            DisplayStudents();
            ClearInputs();

            MessageBox.Show("Student added successfully.");
        }

        private void btnDelete_Click(object? sender, EventArgs e)
        {
            if (dgvStudents.CurrentRow == null ||
                dgvStudents.CurrentRow.DataBoundItem == null)
            {
                MessageBox.Show(
                    "Select a student from the grid.");
                return;
            }

            Student selectedStudent =
                (Student)dgvStudents.CurrentRow.DataBoundItem;

            DialogResult result = MessageBox.Show(
                $"Delete {selectedStudent.StudentName}?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                students.Remove(selectedStudent);
                DisplayStudents();
            }
        }

        private void btnSaveHighest_Click(
            object? sender,
            EventArgs e)
        {
            if (students.Count == 0)
            {
                MessageBox.Show(
                    "There are no students to save.");
                return;
            }

            Student highestStudent = students
                .OrderByDescending(student => student.GPA)
                .First();

            string filePath = Path.Combine(
                Application.StartupPath,
                "HighestGPAStudent.txt");

            string studentDetails =
                $"Student ID: {highestStudent.StudentId}" +
                Environment.NewLine +
                $"Student Name: {highestStudent.StudentName}" +
                Environment.NewLine +
                $"GPA: {highestStudent.GPA:F2}";

            File.WriteAllText(filePath, studentDetails);

            MessageBox.Show(
                "Highest-GPA student saved to:" +
                Environment.NewLine +
                filePath,
                "File Saved",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void btnClear_Click(object? sender, EventArgs e)
        {
            ClearInputs();
        }

        private void btnLogout_Click(object? sender, EventArgs e)
        {
            Close();
        }

        private void DisplayStudents()
        {
            dgvStudents.DataSource = null;
            dgvStudents.DataSource = students.ToList();
        }

        private void ClearInputs()
        {
            txtStudentId.Clear();
            txtStudentName.Clear();
            txtGPA.Clear();
            txtStudentId.Focus();
        }
    }
}
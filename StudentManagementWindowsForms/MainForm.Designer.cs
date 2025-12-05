using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace StudentManagementWindowsForms
{
    public partial class MainForm : Form
    {
        private AuthService authService;
        private StudentService studentService;
        private UserRole currentUserRole;

        

        private void InitializeComponent()
        {
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.системаToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.входToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.выходToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.выходИзСистемыToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.студентыToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.добавитьСтудентаToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.отчислитьСтудентаToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.оценкиToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.добавитьОценкуToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.справкаToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.оПрограммеToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnAddStudent = new System.Windows.Forms.Button();
            this.btnExpelStudent = new System.Windows.Forms.Button();
            this.menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.системаToolStripMenuItem,
            this.студентыToolStripMenuItem,
            this.оценкиToolStripMenuItem,
            this.справкаToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(982, 28);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // системаToolStripMenuItem
            // 
            this.системаToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.входToolStripMenuItem,
            this.выходToolStripMenuItem,
            this.выходИзСистемыToolStripMenuItem});
            this.системаToolStripMenuItem.Name = "системаToolStripMenuItem";
            this.системаToolStripMenuItem.Size = new System.Drawing.Size(81, 24);
            this.системаToolStripMenuItem.Text = "Система";
            // 
            // входToolStripMenuItem
            // 
            this.входToolStripMenuItem.Name = "входToolStripMenuItem";
            this.входToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.входToolStripMenuItem.Text = "Вход";
            // 
            // выходToolStripMenuItem
            // 
            this.выходToolStripMenuItem.Name = "выходToolStripMenuItem";
            this.выходToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.выходToolStripMenuItem.Text = "Выход";
            // 
            // выходИзСистемыToolStripMenuItem
            // 
            this.выходИзСистемыToolStripMenuItem.Name = "выходИзСистемыToolStripMenuItem";
            this.выходИзСистемыToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.выходИзСистемыToolStripMenuItem.Text = "Выход из системы";
            // 
            // студентыToolStripMenuItem
            // 
            this.студентыToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.добавитьСтудентаToolStripMenuItem,
            this.отчислитьСтудентаToolStripMenuItem});
            this.студентыToolStripMenuItem.Name = "студентыToolStripMenuItem";
            this.студентыToolStripMenuItem.Size = new System.Drawing.Size(87, 24);
            this.студентыToolStripMenuItem.Text = "Студенты";
            // 
            // добавитьСтудентаToolStripMenuItem
            // 
            this.добавитьСтудентаToolStripMenuItem.Name = "добавитьСтудентаToolStripMenuItem";
            this.добавитьСтудентаToolStripMenuItem.Size = new System.Drawing.Size(227, 26);
            this.добавитьСтудентаToolStripMenuItem.Text = "Добавить студента";
            // 
            // отчислитьСтудентаToolStripMenuItem
            // 
            this.отчислитьСтудентаToolStripMenuItem.Name = "отчислитьСтудентаToolStripMenuItem";
            this.отчислитьСтудентаToolStripMenuItem.Size = new System.Drawing.Size(227, 26);
            this.отчислитьСтудентаToolStripMenuItem.Text = "Отчислить студента";
            // 
            // оценкиToolStripMenuItem
            // 
            this.оценкиToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.добавитьОценкуToolStripMenuItem});
            this.оценкиToolStripMenuItem.Name = "оценкиToolStripMenuItem";
            this.оценкиToolStripMenuItem.Size = new System.Drawing.Size(76, 24);
            this.оценкиToolStripMenuItem.Text = "Оценки";
            // 
            // добавитьОценкуToolStripMenuItem
            // 
            this.добавитьОценкуToolStripMenuItem.Name = "добавитьОценкуToolStripMenuItem";
            this.добавитьОценкуToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.добавитьОценкуToolStripMenuItem.Text = "Добавить оценку ";
            // 
            // справкаToolStripMenuItem
            // 
            this.справкаToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.оПрограммеToolStripMenuItem});
            this.справкаToolStripMenuItem.Name = "справкаToolStripMenuItem";
            this.справкаToolStripMenuItem.Size = new System.Drawing.Size(81, 24);
            this.справкаToolStripMenuItem.Text = "Справка";
            // 
            // оПрограммеToolStripMenuItem
            // 
            this.оПрограммеToolStripMenuItem.Name = "оПрограммеToolStripMenuItem";
            this.оПрограммеToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.оПрограммеToolStripMenuItem.Text = "О программе";
            // 
            // dataGridView1
            // 
            this.dataGridView1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(126, 67);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(240, 150);
            this.dataGridView1.TabIndex = 1;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnExpelStudent);
            this.groupBox1.Controls.Add(this.btnAddStudent);
            this.groupBox1.Location = new System.Drawing.Point(150, 223);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(200, 118);
            this.groupBox1.TabIndex = 2;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "groupBox1";
            // 
            // btnAddStudent
            // 
            this.btnAddStudent.Location = new System.Drawing.Point(7, 22);
            this.btnAddStudent.Name = "btnAddStudent";
            this.btnAddStudent.Size = new System.Drawing.Size(147, 23);
            this.btnAddStudent.TabIndex = 0;
            this.btnAddStudent.Text = "Добавить студента";
            this.btnAddStudent.UseVisualStyleBackColor = true;
            // 
            // btnExpelStudent
            // 
            this.btnExpelStudent.Location = new System.Drawing.Point(7, 52);
            this.btnExpelStudent.Name = "btnExpelStudent";
            this.btnExpelStudent.Size = new System.Drawing.Size(75, 23);
            this.btnExpelStudent.TabIndex = 1;
            this.btnExpelStudent.Text = "Отчислить студента";
            this.btnExpelStudent.UseVisualStyleBackColor = true;
            // 
            // MainForm
            // 
            this.ClientSize = new System.Drawing.Size(982, 353);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Учет успеваемости студентов";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            // Показываем форму входа
            ShowLoginForm();
            LoadStudents();
        }

        private void ShowLoginForm()
        {
            throw new NotImplementedException();
        }

        private void LoadStudents()
        {
            var students = studentService.GetAllStudents();
            dgvStudents.DataSource = null;
            dgvStudents.DataSource = students.Select(s => new
            {
                s.Id,
                Фамилия = s.LastName,
                Имя = s.FirstName,
                Группа = s.Group,
                СреднийБалл = s.GetAverageGrade(),
                Статус = s.Status,
                ДатаПоступления = s.EnrollmentDate.ToString("dd.MM.yyyy")
            }).ToList();

            // Настройка столбцов
            dgvStudents.Columns["Id"].Visible = false;
            dgvStudents.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Раскраска строк
            foreach (DataGridViewRow row in dgvStudents.Rows)
            {
                if (row.Cells["Статус"].Value?.ToString() == "Отчислен")
                {
                    row.DefaultCellStyle.BackColor = Color.LightGray;
                    row.DefaultCellStyle.ForeColor = Color.DarkGray;
                }
            }
        }

        private void UpdateUI()
        {
            bool isAdmin = currentUserRole == UserRole.Admin;
            bool isTeacher = currentUserRole == UserRole.Teacher;

            // Кнопки
            btnAddStudent.Enabled = isAdmin;
            btnExpelStudent.Enabled = isAdmin;
            btnAddGrade.Enabled = isTeacher;

            // Меню
            добавитьСтудентаToolStripMenuItem.Enabled = isAdmin;
            отчислитьСтудентаToolStripMenuItem.Enabled = isAdmin;
            добавитьОценкуToolStripMenuItem.Enabled = isTeacher;
        }

        private void btnAddStudent_Click(object sender, EventArgs e)
        {
            using (var addForm = new AddStudentForm())
            {
                if (addForm.ShowDialog() == DialogResult.OK)
                {
                    studentService.AddStudent(addForm.FirstName, addForm.LastName, addForm.Group);
                    LoadStudents();
                    MessageBox.Show("Студент добавлен успешно", "Успех",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void btnExpelStudent_Click(object sender, EventArgs e)
        {
            if (dgvStudents.SelectedRows.Count > 0)
            {
                int id = (int)dgvStudents.SelectedRows[0].Cells["Id"].Value;
                var student = studentService.GetStudentById(id);

                if (student != null && student.IsActive)
                {
                    var result = MessageBox.Show($"Отчислить студента {student.FullName}?",
                        "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (result == DialogResult.Yes)
                    {
                        studentService.ExpelStudent(id);
                        LoadStudents();
                        MessageBox.Show("Студент отчислен", "Успех",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите студента для отчисления", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnAddGrade_Click(object sender, EventArgs e)
        {
            if (dgvStudents.SelectedRows.Count > 0)
            {
                int studentId = (int)dgvStudents.SelectedRows[0].Cells["Id"].Value;
                var student = studentService.GetStudentById(studentId);

                if (student != null && student.IsActive)
                {
                    using (var gradeForm = new AddGradeForm(studentId, student.FullName))
                    {
                        if (gradeForm.ShowDialog() == DialogResult.OK)
                        {
                            studentService.AddGrade(studentId, gradeForm.Subject, gradeForm.Grade);
                            LoadStudents();
                            MessageBox.Show("Оценка добавлена", "Успех",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите студента для добавления оценки", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadStudents();
        }

        private void входToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowLoginForm();
        }

        private void выходToolStripMenuItem_Click(object sender, EventArgs e)
        {
            authService.Logout();
            currentUserRole = UserRole.Admin;
            UpdateUI();
            lblStatus.Text = "Не авторизован";
        }

        private void выходИзПрограммыToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void добавитьСтудентаToolStripMenuItem_Click(object sender, EventArgs e)
        {
            btnAddStudent_Click(sender, e);
        }

        private void отчислитьСтудентаToolStripMenuItem_Click(object sender, EventArgs e)
        {
            btnExpelStudent_Click(sender, e);
        }

        private void добавитьОценкуToolStripMenuItem_Click(object sender, EventArgs e)
        {
            btnAddGrade_Click(sender, e);
        }

        private void оПрограммеToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Учет успеваемости студентов\nВерсия 1.0\n\nДоступные роли:\n" +
                "Администратор (admin/admin123) - добавление и отчисление студентов\n" +
                "Преподаватель (teacher/teacher123) - добавление оценок",
                "О программе", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (MessageBox.Show("Вы уверены, что хотите выйти?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                e.Cancel = true;
            }
        }

        private MenuStrip menuStrip1;
        private ToolStripMenuItem системаToolStripMenuItem;
        private ToolStripMenuItem входToolStripMenuItem;
        private ToolStripMenuItem выходToolStripMenuItem;
        private ToolStripMenuItem выходИзСистемыToolStripMenuItem;
        private ToolStripMenuItem студентыToolStripMenuItem;
        private ToolStripMenuItem добавитьСтудентаToolStripMenuItem;
        private ToolStripMenuItem отчислитьСтудентаToolStripMenuItem;
        private ToolStripMenuItem оценкиToolStripMenuItem;
        private ToolStripMenuItem добавитьОценкуToolStripMenuItem;
        private ToolStripMenuItem справкаToolStripMenuItem;
        private ToolStripMenuItem оПрограммеToolStripMenuItem;
        private DataGridView dataGridView1;
        private GroupBox groupBox1;
        private Button btnExpelStudent;
        private Button btnAddStudent;
    }
}
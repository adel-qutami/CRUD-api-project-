using DAL.Interfaces;
using BL.Models;
using DAL.Repositories;
using Microsoft.Extensions.Configuration;

using System.IO;

namespace CRUD_Project_with_postgresql.StudentApp.UI
{
    public partial class Main : Form
    {
        private readonly IStudentRepository _repository;
        private int selectedId = 0;
        public Main(IStudentRepository repository)
        {
            InitializeComponent(); // يجب أن يكون أول سطر في WinForms
            _repository = repository;
            PopulateCourses();
        }
        private void DisplayData()
        {
            var students = _repository.GetAll();
            dataGridView1.DataSource = students;
        }

        private void PopulateCourses()
        {
            comboBox1.Items.Clear();
            comboBox1.Items.Add("(CTE) College of Teacher Education");
            comboBox1.Items.Add("(COC) College of Commerce");
            comboBox1.Items.Add("(CJE) College of Criminal Justice Education");
            comboBox1.Items.Add("(CCS) College of Computer Studies");
            comboBox1.Items.Add("(Psych) Psychology Department");
        }

        private void ClearFields()
        {
            textBox1.Clear();
            comboBox1.SelectedIndex = -1;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            DisplayData();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text) || comboBox1.SelectedIndex == -1)
            {
                MessageBox.Show("يرجى تعبئة كل الحقول");
                return;
            }

            var student = new Student
            {
                Name = textBox1.Text,
                Course = comboBox1.Text
            };

            try
            {
                _repository.Add(student);
                DisplayData();
                ClearFields();
                MessageBox.Show("تمت الإضافة بنجاح");
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ: " + ex.Message);
            }
        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            try
            {
                if (selectedId != 0)
                {
                    var student = new Student
                    {
                        Id = selectedId,
                        Name = textBox1.Text,
                        Course = comboBox1.Text
                    };

                    _repository.Update(student);
                    DisplayData();
                    ClearFields();
                    MessageBox.Show("تم التحديث بنجاح");
                }
                else
                {
                    MessageBox.Show("يرجى تحديد طالب صالح للتحديث.", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"حدث خطأ أثناء التحديث: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            if (selectedId != 0)
            {
                var result = MessageBox.Show("هل تريد حذف هذا الطالب؟", "تأكيد الحذف", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (result == DialogResult.Yes)
                {
                    _repository.Delete(selectedId);
                    DisplayData();
                    ClearFields();
                    MessageBox.Show("تم الحذف بنجاح");
                }
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dataGridView1.Rows[e.RowIndex];
                selectedId = Convert.ToInt32(row.Cells["Id"].Value);
                textBox1.Text = row.Cells["Name"].Value.ToString();
                comboBox1.Text = row.Cells["Course"].Value.ToString();
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            DisplayData();
        }
    }
}

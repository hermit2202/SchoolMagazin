using SchoolMagazine;

namespace SchoolMagazine
{
    public partial class SchoolMagazineForm : Form
    {
        private List<Student> students = new List<Student>();

        public SchoolMagazineForm()
        {
            InitializeComponent();
            Students();
            dataGridView1.DataSource = students;
            dataGridView1.CellPainting += DataGridView1_CellPainting;
            UpdateStatistics();

            btnAdd.Click += btnAdd_Click;
        }

        private void DataGridView1_CellPainting(object? sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.ColumnIndex >= 0 && dataGridView1.Columns[e.ColumnIndex].Name == "AverageGrade" && e.RowIndex >= 0)
            {
                e.PaintBackground(e.CellBounds, true);

                var student = (Student)dataGridView1.Rows[e.RowIndex].DataBoundItem!;
                float grade = student.AverageGrade;

                var maxGrade = 5.0f;
                var ratio = Math.Clamp(grade / maxGrade, 0, 1);

                var margin = 2;
                var barWidth = (int)((e.CellBounds.Width - (margin * 2)) * ratio);
                var barRect = new Rectangle(
                    e.CellBounds.X + margin,
                    e.CellBounds.Y + margin,
                    barWidth,
                    e.CellBounds.Height - (margin * 2) - 1
                 );

                Color barColor = grade >= 4.5 ? Color.Green : (grade >= 3.0 ? Color.Yellow : Color.Coral);

                using (SolidBrush brush = new SolidBrush(barColor))
                {
                    e.Graphics!.FillRectangle(brush, barRect);
                }

                TextRenderer.DrawText(e.Graphics, grade.ToString("0.00"),
                    dataGridView1.Font, e.CellBounds, Color.Black,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

                e.Handled = true;
            }
        }

        private void SchoolMagazineForm_Load(object sender, EventArgs e)
        {

        }

        private void Students()
        {
            students.Add(new Student
            {
                FullName = "Артемьев Анатолий Андреевич",
                Gender = "М",
                DateBirth = new DateTime(2000, 8, 12),
                AverageGrade = 4.62f,
                Expelled = false,
                HasDebt = false,
            }
            );

            students.Add(new Student
            {
                FullName = "Петрова Анастасия Борисовна",
                Gender = "Ж",
                DateBirth = new DateTime(1998, 10, 25),
                AverageGrade = 3.20f,
                Expelled = false,
                HasDebt = true,
            }
            );

            students.Add(new Student
            {
                FullName = "Сидоров Александр Фёдорович",
                Gender = "М",
                DateBirth = new DateTime(2003, 2, 10),
                AverageGrade = 2.7f,
                Expelled = true,
                HasDebt = true,
            }
            );
        }

        private void UpdateStatistics()
        {
            if (students.Count == 0)
            {
                toolStripStatusLabel1.Text = "Нет данных";
                return;
            }

            var count = students.Count;
            var girls = students.Count(s => s.Gender == "Ж");
            var boys = students.Count(s => s.Gender == "М");
            var expelled = students.Count(s => s.Expelled);
            var hasDebt = students.Count(s => s.HasDebt);
            var averageGrade = students.Average(s => s.AverageGrade);

            toolStripStatusLabel1.Text = $"Кол-во учащихся: {count}  Девочек: {girls}  Мальчиков: {boys} " +
                $" Отчисленных: {expelled}  Должников: {hasDebt}  Средняя оценка: {averageGrade:0.00}";
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            using (var editForm = new StudentEditForm())
            {

            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (var addForm = new StudentAddForm())
            {
                var result = addForm.ShowDialog();

                if (result == DialogResult.OK)
                {
                    if (addForm.NewStudent != null)
                    {
                        students.Add(addForm.NewStudent);

                        dataGridView1.DataSource = null;
                        dataGridView1.DataSource = students;

                        UpdateStatistics();

                        MessageBox.Show("Студент добавлен!");
                    }
                    else
                    {
                        MessageBox.Show("NewStudent = null");
                    }
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            using (var editForm = new StudentDeleteForm())
            {

            }
        }
    }
}

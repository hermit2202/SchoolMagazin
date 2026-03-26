namespace SchoolMagazine
{
    public partial class StudentAddForm : Form
    {
        public StudentAddForm()
        {
            InitializeComponent();
        }

        public Student? NewStudent { get; private set; }

        private void save_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                MessageBox.Show(
                    "Введите ФИО студента!",
                    "Ошибка валидации",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                    );
                txtFullName.Focus();
                return;
            }

            if (txtFullName.Text.Trim().Length < 3)
            {
                MessageBox.Show(
                    "ФИО должно содержать минимум 3 символа!",
                    "Ошибка валидации",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                    );
                txtFullName.Focus();
                return;
            }

            if (cmbGender.SelectedItem == null)
            {
                MessageBox.Show(
                    "Выберете пол студента!",
                    "Ошибка валидации",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                    );
                cmbGender.Focus();
                return;
            }

            if (dtpDateBirth.Value > DateTime.Now)
            {
                MessageBox.Show(
                    "Дата рождения не может быть в будущем!",
                    "Ошибка валидации",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                    );
                dtpDateBirth.Focus();
                return;
            }

            int age = DateTime.Now.Year - dtpDateBirth.Value.Year;
            if (dtpDateBirth.Value.Date > DateTime.Now.AddYears(-age))
            {
                age--;
            }

            if (age < 10 || age > 100)
            {
                MessageBox.Show(
                    $"Возраст студента должен быть от 10 до 100 лет!/nСейчас: {age} лет",
                    "Ошибка валидации",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                    );
                dtpDateBirth.Focus();
                return;
            }

            NewStudent = new Student
            {
                FullName = txtFullName.Text,
                Gender = cmbGender.SelectedItem.ToString() ?? "М",
                DateBirth = dtpDateBirth.Value,
                AverageGrade = (float)nudAverageGrade.Value,
                Expelled = chkExpelled.Checked,
                HasDebt = chkHasDebt.Checked,
            };

            DialogResult = DialogResult.OK;
            Close();
        }

        private void cancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}

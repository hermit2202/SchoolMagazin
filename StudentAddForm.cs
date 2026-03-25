using SchoolMagazine;

namespace SchoolMagazin
{
    public partial class StudentAddForm : Form
    {
        public Student? NewStudent { get; private set; }

        private void btnSave_Click(object sender, EventArgs e)
        {
            NewStudent = new Student
            {
                FullName = txtFullName.Text,
                Gender = cmbGender.SelectedItem.ToSting(),
                DateBirth = dtpDateBirth.Value,
                AverageGrade = (float)nudAverageGrade.Value,
                Expelled = chkExpelled.Checked,
                HasDebt = chkHasDebt.Checked,
            };

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}

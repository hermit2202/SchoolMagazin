using System.ComponentModel;

namespace SchoolMagazine;

public class Student
{
    [DisplayName("ФИО")]
    public string FullName { get; set; }
    [DisplayName("Пол")]
    public string Gender { get; set; }
    [DisplayName("Дата рождения")]
    public DateTime DateBirth { get; set; }

    [DisplayName("Возраст")]
    public int Age
    {
        get
        {
            if (DateBirth == default)
            {
                return 0;
            }
            return DateTime.Now.Year - DateBirth.Year;
        }
    }
    [DisplayName("Средняя оценка")]
    public float AverageGrade { get; set; }
    [DisplayName("Отчислен")]
    public bool Expelled { get; set; }
    [DisplayName("Имеет задолжности")]
    public bool HasDebt { get; set; }
}

using System;

class Exam: IDateAndCopy
{
    public string Subject { get; set; }
    public int Assessment { get; set; }
    public DateTime ExamDate { get; set; }

    //глубокое копирование объекта
    public object DeepCopy()
    {
        return new Exam(Subject, Assessment, ExamDate);
    }
    public override bool Equals(object obj)
    {
        if (obj == null || GetType() != obj.GetType())
        {
            return false;
        }

        Exam exam = (Exam)obj;

        return Subject == exam.Subject &&
               Assessment == exam.Assessment &&
               ExamDate == exam.ExamDate;
    }
    public static bool operator ==(Exam e1, Exam e2)
    {
        if (ReferenceEquals(e1, e2))
        {
            return true;
        }

        if (e1 is null || e2 is null)
        {
            return false;
        }

        return e1.Equals(e2);
    }
    public static bool operator !=(Exam e1, Exam e2)
    {
        return !(e1 == e2);
    }
    public override int GetHashCode()
    {
        return HashCode.Combine(Subject, Assessment, ExamDate);
    }
    public DateTime Date
    {
        get { return ExamDate; }
        set { ExamDate = value; }
    }
    //конструктор без параметров
    public Exam()
    {
        Subject = "Предмет";
        Assessment = 0;
        ExamDate = new DateTime(2000, 1, 1);
    }

    public Exam(string subject, int assessment, DateTime examDate)
    {
        Subject = subject;
        Assessment = assessment;
        ExamDate = examDate;
    }

    public override string ToString()
    {
        return "Предмет: " + Subject  +
            ", Оценка: " + Assessment +
            ", Дата экзамена: " + ExamDate.ToShortDateString();
    }
}
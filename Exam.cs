using System;

class Exam
{
    public string Subject { get; set; }
    public int Assessment { get; set; }
    public DateTime ExamDate { get; set; }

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
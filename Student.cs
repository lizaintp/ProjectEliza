using System;
using System.Collections;

class Student: Person, IDateAndCopy, IEnumerable
{
    private Education education;
    private int groupNumber;
    private ArrayList tests;
    private ArrayList exams;

    public Student(Person person, Education education, int groupNumber)
    {
        this.name = person.Name;
        this.surname = person.Surname;
        this.birthDate = person.BirthDate;
        this.education = education;
        GroupNumber = groupNumber;

        tests = new ArrayList();
        exams = new ArrayList();
    }

    public Student() : base()
    {
        education = Education.Bachelor;
        groupNumber = 101;

        tests = new ArrayList();
        exams = new ArrayList();
    }

    public Person Person
    {
        get
        {
            return new Person(name, surname, birthDate);
        }
        set
        {
            name = value.Name;
            surname = value.Surname;
            birthDate = value.BirthDate;
        }
    }

    public Education Education
    {
        get { return education; }
        set { education = value; }
    }

    public int GroupNumber
    {
        get { return groupNumber; }
        set
        {
            if (value <= 100 || value > 599)
            {
                throw new ArgumentOutOfRangeException(
                    "GroupNumber",
                    "Номер группы должен быть от 101 до 599.");
            }

            groupNumber = value;
        }
    }

    public ArrayList Exams
    {
        get { return exams; }
        set { exams = value; }
    }


    //свойство для вычисления среднего балла студента
    public double AverageMark
    {
        get
        {
            if (exams.Count == 0)
            {
                return 0;
            }

            double sum = 0;

            foreach (Exam exam in exams)
            {
                sum += exam.Assessment;
            }

            return sum / exams.Count;
        }
    }   

    public bool this[Education index]
    {
        get { return education == index; }
    }



    public void AddExams(params Exam[] newExams)
    {
        foreach (Exam exam in newExams)
        {
            exams.Add(exam);
        }
    }

    public void AddTests(params Test[] newTests)
    {
        foreach (Test test in newTests)
        {
            tests.Add(test);
        }
    }

    public override string ToShortString()
    {
        return base.ToShortString() +
            ", Образование: " + education +
            ", Номер группы: " + groupNumber +
            ", Средний балл: " + AverageMark;
    }

    public override string ToString()
    {
        string result = base.ToString() +
            ", Образование: " + education +
            ", Номер группы: " + groupNumber +
            "\nЗачёты:\n";

        foreach (Test test in tests)
        {
            result += test.ToString() + "\n";
        }

        result += "Экзамены:\n";

        foreach (Exam exam in exams)
        {
            result += exam.ToString() + "\n";
        }

        return result;
    }

    //глубокое копирование объекта
    //глубокое копирование объекта
    public override object DeepCopy()
    {
        Student newStudent = new Student(Person, education, groupNumber);

        foreach (Test test in tests)
        {
            newStudent.tests.Add(new Test(test.Subject, test.Passed));
        }

        foreach (Exam exam in exams)
        {
            newStudent.exams.Add(exam.DeepCopy());
        }

        return newStudent;
    }

    //перебрать и выдать все экзамены и зачёты студента
    public IEnumerable GetAllItems()
    {
        foreach (Test test in tests)
        {
            yield return test;
        }

        foreach (Exam exam in exams)
        {
            yield return exam;
        }
    }

    public IEnumerable GetExamsWithAssessment(int assessment)
    {
        foreach (Exam exam in exams)
        {
            if (exam.Assessment > assessment)
            {
                yield return exam;
            }
        }
    }

    public IEnumerable GetPassedItems()
    {
        foreach (Test test in tests)
        {
            if (test.Passed)
            {
                yield return test;
            }
        }

        foreach (Exam exam in exams)
        {
            if (exam.Assessment > 2)
            {
                yield return exam;
            }
        }
    }

    public IEnumerable GetPassedTestsWithExam()
    {
        foreach (Test test in tests)
        {
            if (test.Passed)
            {
                foreach (Exam exam in exams)
                {
                    if (exam.Subject == test.Subject && exam.Assessment > 2)
                    {
                        yield return test;
                        break;
                    }
                }
            }
        }
    }

    public IEnumerator GetEnumerator()
    {
        return new StudentEnumerator(tests, exams);
    }
}
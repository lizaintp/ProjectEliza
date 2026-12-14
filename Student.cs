using System;

class Student
{
    private Person person;
    private Education education;
    private int groupNumber;
    private Exam[] exams;//exams это переменная которая хранит ссылку на массив объектов класса Exam

    public Student(Person person, Education education, int groupNumber)
    {
        this.person = person;
        this.education = education;
        this.groupNumber = groupNumber;
        exams = new Exam[0]; //инициализация массива экзаменов пустым массивом
    } 
    
    public Student()
    {
        person = new Person();
        education = Education.Bachelor;
        groupNumber = 1;
        exams = new Exam[0]; //инициализация массива экзаменов пустым массивом
    }

    public Person Person
    {
        get { return person; }
        set { person = value; }
    }

    public Education Education
    {
        get { return education; }
        set { education = value; }
    }

    public int GroupNumber
    {
        get { return groupNumber; }
        set { groupNumber = value; }
    }
    
    public Exam[] Exams
    {
        get { return exams; }
        set { exams = value; }
    }


    //свойство для вычисления среднего балла студента
    public double AverageMark
    {
        get
        {
            double sum = 0;

            for (int i = 0; i < exams.Length; i++)
            {
                sum += exams[i].Assessment;
            }

            if (exams.Length == 0)
            {
                return 0;
            }

            return sum / exams.Length;
        }
    }

    public bool this[Education index]
    {
        get { return education == index; }
    }

    public void AddExams(params Exam[] newExams)
    {
        int newLength = exams.Length + newExams.Length;

        Exam[] allExams = new Exam[newLength];

        for (int i = 0; i < exams.Length; i++)
        {
            allExams[i] = exams[i];
        }

        for (int i = 0; i < newExams.Length; i++)
        {
            allExams[exams.Length + i] = newExams[i];
        }

        exams = allExams;
    }

    public override string ToString()
    {
        string result = person.ToString() + "\n" +
                        "Образование: " + education + "\n" +
                        "Номер группы: " + groupNumber + "\n" +
                        "Средний балл: " + AverageMark + "\n" +
                        "Экзамены:\n";

        for (int i = 0; i < exams.Length; i++)
        {
            result += exams[i].ToString() + "\n";
        }

        return result;
    }

    public string ToShortString()
    {
        return person.ToShortString() +
               "\nОбразование: " + education +
               "\nНомер группы: " + groupNumber +
               "\nСредний балл: " + AverageMark;
    }
}
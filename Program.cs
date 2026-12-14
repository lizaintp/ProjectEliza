using System.Diagnostics;

Student student = new Student();
Console.WriteLine(student.ToShortString());

Console.WriteLine(student[Education.Bachelor]);
Console.WriteLine(student[Education.Specialist]);
Console.WriteLine(student[Education.SecondEducation]);

student.Person = new Person("Элиза", "Абдиллабекова", new DateTime(2007, 9, 7));

student.Education = Education.Specialist;
student.GroupNumber = 102;

Console.WriteLine();
Console.WriteLine(student.ToString());

student.AddExams(
    new Exam("Математика", 90, new DateTime(2026, 1, 15)),
    new Exam("Физика", 80, new DateTime(2026, 1, 20)),
    new Exam("ООП", 95, new DateTime(2026, 1, 25))
);

student.AddTests(
    new Test("Математика", true),
    new Test("Физика", false),
    new Test("ООП", true),
    new Test("История", true)
);

Console.WriteLine();
Console.WriteLine(student.ToString());

// Ввод количества строк и столбцов
Console.WriteLine("Введите количество строк и столбцов через пробел, запятую или точку с запятой (например: 3;4):");

string[] dimensions = Console.ReadLine().Split(
    new char[] { ' ', ',', ';' },
    StringSplitOptions.RemoveEmptyEntries
);

int nrow = int.Parse(dimensions[0]);
int ncolumn = int.Parse(dimensions[1]);

// Создание массивов
Exam[] oneDimensional = new Exam[nrow * ncolumn];
Exam[,] twoDimensional = new Exam[nrow, ncolumn];
Exam[][] jagged = new Exam[nrow][];

for (int i = 0; i < nrow; i++)
{
    jagged[i] = new Exam[ncolumn];
}

// Заполнение одномерного массива
for (int i = 0; i < oneDimensional.Length; i++)
{
    oneDimensional[i] = new Exam();
}

// Заполнение прямоугольного массива
for (int i = 0; i < nrow; i++)
{
    for (int j = 0; j < ncolumn; j++)
    {
        twoDimensional[i, j] = new Exam();
    }
}

// Заполнение ступенчатого массива
for (int i = 0; i < jagged.Length; i++)
{
    for (int j = 0; j < jagged[i].Length; j++)
    {
        jagged[i][j] = new Exam();
    }
}

// Измерение времени для одномерного массива
int startTime = Environment.TickCount;

for (int i = 0; i < oneDimensional.Length; i++)
{
    oneDimensional[i].Assessment = 90;
}

int oneDimensionalTime = Environment.TickCount - startTime;

// Измерение времени для прямоугольного массива
startTime = Environment.TickCount;

for (int i = 0; i < nrow; i++)
{
    for (int j = 0; j < ncolumn; j++)
    {
        twoDimensional[i, j].Assessment = 90;
    }
}

int twoDimensionalTime = Environment.TickCount - startTime;

// Измерение времени для ступенчатого массива
startTime = Environment.TickCount;

for (int i = 0; i < jagged.Length; i++)
{
    for (int j = 0; j < jagged[i].Length; j++)
    {
        jagged[i][j].Assessment = 90;
    }
}

int jaggedTime = Environment.TickCount - startTime;

// Вывод результатов
Console.WriteLine();
Console.WriteLine("Количество строк: " + nrow);
Console.WriteLine("Количество столбцов: " + ncolumn);
Console.WriteLine("Количество элементов: " + (nrow * ncolumn));

Console.WriteLine();
Console.WriteLine("Время выполнения операции:");
Console.WriteLine("Одномерный массив: " + oneDimensionalTime + " мс");
Console.WriteLine("Двумерный прямоугольный массив: " + twoDimensionalTime + " мс");
Console.WriteLine("Двумерный ступенчатый массив: " + jaggedTime + " мс");

Person person1 = new Person("Элиза", "Абдиллабекова", new DateTime(2007, 9, 7));
Person person2 = new Person("Элиза", "Абдиллабекова", new DateTime(2007, 9, 7));

Console.WriteLine(ReferenceEquals(person1, person2));
Console.WriteLine(person1 == person2);
Console.WriteLine(person1.Equals(person2));
Console.WriteLine(person1.GetHashCode());
Console.WriteLine(person2.GetHashCode());

Console.WriteLine();
Console.WriteLine("Все данные студента:");
Console.WriteLine(student.ToString());

Console.WriteLine();
Console.WriteLine("Все зачёты и экзамены:");

foreach (object item in student.GetAllItems())
{
    Console.WriteLine(item);
}

Console.WriteLine();
Console.WriteLine("Экзамены с оценкой выше 85:");

foreach (Exam exam in student.GetExamsWithAssessment(85))
{
    Console.WriteLine(exam);
}

Console.WriteLine();
Console.WriteLine("Сданные зачёты и экзамены:");

foreach (object item in student.GetPassedItems())
{
    Console.WriteLine(item);
}

Console.WriteLine();
Console.WriteLine("Сданные зачёты, по которым есть сданный экзамен:");

foreach (Test test in student.GetPassedTestsWithExam())
{
    Console.WriteLine(test);
}

Console.WriteLine();
Console.WriteLine("Предметы, которые есть и в зачётах, и в экзаменах:");

foreach (string subject in student)
{
    Console.WriteLine(subject);
}

Student studentCopy = (Student)student.DeepCopy();

Console.WriteLine();
Console.WriteLine("Исходный студент:");
Console.WriteLine(student);

Console.WriteLine("Копия студента:");
Console.WriteLine(studentCopy);

Console.WriteLine("Это один и тот же объект?");
Console.WriteLine(ReferenceEquals(student, studentCopy));

Console.WriteLine();
Console.WriteLine("Изменяем оценку в исходном студенте:");

student.Exams[0] = new Exam("Математика", 40, new DateTime(2026, 1, 15));

Console.WriteLine("Исходный студент:");
Console.WriteLine(student);

Console.WriteLine("Копия студента:");
Console.WriteLine(studentCopy);
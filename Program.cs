using System.Diagnostics;

Student student = new Student();
Console.WriteLine(student.ToShortString());

Console.WriteLine(student[Education.Bachelor]);
Console.WriteLine(student[Education.Specialist]);
Console.WriteLine(student[Education.SecondEducation]);

student.Person.Name = "Элиза";
student.Person.Surname = "Абдиллабекова";
student.Person.BirthDate = new DateTime(2007, 9, 7);

student.Education = Education.Specialist;
student.GroupNumber = 2;

Console.WriteLine();
Console.WriteLine(student.ToString());

student.AddExams(
    new Exam("Математика", 90, new DateTime(2026, 1, 15)),
    new Exam("Физика", 80, new DateTime(2026, 1, 20)),
    new Exam("ООП", 95, new DateTime(2026, 1, 25))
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
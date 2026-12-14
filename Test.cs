class Test
{
    public string Subject { get; set; }
    public bool Passed { get; set; }

    //конструктор без параметров
    public Test()
    {
        Subject = "Предмет";
        Passed = false;
    }

    public Test(string subject, bool passed)
    {
        Subject = subject;
        Passed = passed;
    }

    public override string ToString()
    {
        return "Предмет: " + Subject +
               ", Зачёт сдан: " + Passed;
    }
}


using System;

class Person: IDateAndCopy
{
    protected string name;
    protected string surname;
    protected DateTime birthDate;

    //конструктор без параметров
    public Person()
    {
        name = "Имя";
        surname = "Фамилия";
        birthDate = new DateTime(2000, 1, 1);
    }

    //конструктор с параметрами
    public Person(string name, string surname, DateTime birthDate)
    {
        this.name = name;
        this.surname = surname;
        this.birthDate = birthDate;
    }

    //свойства для доступа к полям класса
    public string Name
    {
        get { return name; }
        set { name = value; }
    }

    public string Surname
    {
        get { return surname; }
        set { surname = value; }
    }

    public DateTime BirthDate
    {
        get { return birthDate; }
        set { birthDate = value; }
    }

    public int BirthYear
    {
        get { return birthDate.Year; }
        set { birthDate = new DateTime(value, birthDate.Month, birthDate.Day); }
    }

    //реализация интерфейса IDateAndCopy
    public DateTime Date
    {
        get { return birthDate; }
        set { birthDate = value; }
    }
    //глубокое копирование объекта
    public virtual object DeepCopy()
    {
        return new Person(name, surname, birthDate);
    }
    //
    public override bool Equals(object obj)
    {
        if (obj == null || GetType() != obj.GetType())
        {
            return false;
        }

        Person person = (Person)obj;

        return name == person.name &&
               surname == person.surname &&
               birthDate == person.birthDate;
    }

    public static bool operator ==(Person p1, Person p2)
    {
        if (ReferenceEquals(p1, p2))
        {
            return true;
        }

        if (p1 is null || p2 is null)
        {
            return false;
        }

        return p1.Equals(p2);
    }

    public static bool operator !=(Person p1, Person p2)
    {
        return !(p1 == p2);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(name, surname, birthDate);
    }
    public override string ToString()
    {
        return "Имя: " + name + ", " +
            "Фамилия: " + surname + ", " +
            "Дата рождения: " + birthDate.ToShortDateString();
    }

    public virtual string ToShortString()
    {
        return "Имя: " + name +
            ", Фамилия: " + surname;
    }



}
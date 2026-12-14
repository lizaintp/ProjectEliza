using System;
using System.Collections;

class StudentEnumerator : IEnumerator
{
    private ArrayList subjects;
    private int position = -1;

    public StudentEnumerator(ArrayList tests, ArrayList exams)
    {
        subjects = new ArrayList();

        foreach (Test test in tests)
        {
            foreach (Exam exam in exams)
            {
                if (test.Subject == exam.Subject &&
                    !subjects.Contains(test.Subject))
                {
                    subjects.Add(test.Subject);
                }
            }
        }
    }

    public object Current
    {
        get
        {
            if (position < 0 || position >= subjects.Count)
            {
                throw new InvalidOperationException();
            }

            return subjects[position];
        }
    }

    public bool MoveNext()
    {
        position++;

        return position < subjects.Count;
    }

    public void Reset()
    {
        position = -1;
    }
}
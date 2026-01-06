using System;

class Semester
{
    public int SemesterNumber { get; }

    public Semester(int number)
    {
        SemesterNumber = number;
    }

    public void AddSubject(double credit, double gpa)
    {
        Globals.creditHours.Add(credit);
        Globals.gpas.Add(gpa);
    }
}

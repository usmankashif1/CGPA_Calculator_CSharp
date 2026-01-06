using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Student Name:");
        string StudentName = Console.ReadLine();

        Console.WriteLine("Your last Pass Semester:");
        int currentSemester = int.Parse(Console.ReadLine());

        Semester current = new Semester(currentSemester);

        Console.Write("Enter total subjects of this semester: ");
        int totalSubjects = int.Parse(Console.ReadLine());

        for (int i = 1; i <= totalSubjects; i++)
        {
            Console.Write($"Enter subject {i} name: ");
            string name = Console.ReadLine();

            Console.Write($"Enter credit hour of {name}: ");
            double credit = double.Parse(Console.ReadLine());

            Console.Write($"Enter obtained GPA of {name}: ");
            double gpa = double.Parse(Console.ReadLine());

            current.AddSubject(credit, gpa);
        }

        double currentSemCGPA = CGPACalculator.CalculateCurrentSemesterCGPA();
        Console.WriteLine();
        Console.WriteLine(
            "CGPA of Semester " + currentSemester + ": " + currentSemCGPA.ToString("0.00")
        );

        double totalPoints = currentSemCGPA;
        int semestersCounted = 1;

        for (int s = currentSemester - 1; s >= 1; s--)
        {
            Console.WriteLine();
            Console.Write("Enter CGPA of semester " + s + ": ");
            double semCGPA = double.Parse(Console.ReadLine());

            totalPoints += semCGPA;
            semestersCounted++;
        }

        double finalCGPA = totalPoints / semestersCounted;

        Console.WriteLine();
        Console.WriteLine("====================================");
        Console.WriteLine("Final Combined CGPA: " + finalCGPA.ToString("0.00"));
        Console.WriteLine("Out of 4.0");
        Console.WriteLine("====================================");
    }
}

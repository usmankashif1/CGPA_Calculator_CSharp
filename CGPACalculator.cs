class CGPACalculator
{
    public static double CalculateCurrentSemesterCGPA()
    {
        double totalPoints = 0;
        double totalCredits = 0;

        for (int i = 0; i < Globals.gpas.Count; i++)
        {
            totalPoints += Globals.gpas[i] * Globals.creditHours[i];
            totalCredits += Globals.creditHours[i];
        }

        return totalPoints / totalCredits;
    }
}

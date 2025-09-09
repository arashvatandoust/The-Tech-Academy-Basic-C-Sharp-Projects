using System;

class QuoteCalculator
{
    static void Main()
    {
        Console.WriteLine("Welcome to Package Express. Please follow the instructions below.");

        // Get package weight from user input
        Console.WriteLine("Please enter the package weight:");
        if (!double.TryParse(Console.ReadLine(), out double loadWeight))
        {
            Console.WriteLine("Invalid input. Please enter numbers only.");
            return;
        }

        // Reject if weight exceeds shipping limits
        if (loadWeight > 50)
        {
            Console.WriteLine("Package too heavy to be shipped via Package Express. Have a good day.");
            return;
        }

        // Capture the horizontal size from user
        Console.WriteLine("Please enter the package width:");
        if (!double.TryParse(Console.ReadLine(), out double widthInput))
        {
            Console.WriteLine("Invalid input. Please enter numbers only.");
            return;
        }

        // Capture the vertical size from user
        Console.WriteLine("Please enter the package height:");
        if (!double.TryParse(Console.ReadLine(), out double heightInput))
        {
            Console.WriteLine("Invalid input. Please enter numbers only.");
            return;
        }

        // Capture the depth from user
        Console.WriteLine("Please enter the package length:");
        if (!double.TryParse(Console.ReadLine(), out double depthInput))
        {
            Console.WriteLine("Invalid input. Please enter numbers only.");
            return;
        }

        // Check if total dimension exceeds policy threshold
        double dimensionSum = widthInput + heightInput + depthInput;
        if (dimensionSum > 50)
        {
            Console.WriteLine("Package too big to be shipped via Package Express.");
            return;
        }

        // Estimate shipping charge using dimensional weight formula
        double estimate = (widthInput * heightInput * depthInput * loadWeight) / 100;

        // Present the final estimated shipping cost
        Console.WriteLine("Your estimated total for shipping this package is: ${0:0.00}", estimate);
        Console.WriteLine("Thank you!");
    }
}

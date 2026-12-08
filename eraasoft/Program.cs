namespace eraasoft;

class Program
{
    static void Main(string[] args)
    {
        const decimal smallCarpetPrice = 25m;
        const decimal largeCarpetPrice = 35m;
        const decimal taxRate = 0.06m;
        const int validDays = 30;

        bool isSmallValid = true;
        bool isLargeValid = true;
        Console.WriteLine("===== WELCOME TO ISLAM'S CARPET CLEANING SERVICE =====");
        Console.Write("* Enter the number of small carpets: ");
        string smallInput = Console.ReadLine() ?? "";
        if (!int.TryParse(smallInput, out int smallCarpets) || smallCarpets < 0)
        {
            Console.WriteLine("Invalid input for small carpet! Must be a whole number >= 0.");
            isSmallValid = false;
        }

        Console.Write("* Enter the number of large carpets: ");
        string largeInput = Console.ReadLine() ?? "";
        if (!int.TryParse(largeInput, out int largeCarpets) || largeCarpets < 0)
        {
            Console.WriteLine("Invalid input for large carpet! Must be a whole number >= 0.");
            isLargeValid = false;
        }

        if (isSmallValid && isLargeValid)
        {
            decimal cost = (smallCarpets * smallCarpetPrice) + (largeCarpets * largeCarpetPrice);
            decimal tax = cost * taxRate;
            decimal totalEstimate = cost + tax;

            Console.WriteLine();
            Console.WriteLine("Estimate for carpet cleaning service");
            Console.WriteLine($"Number of small carpets: {smallCarpets} <--");
            Console.WriteLine($"Number of large carpets: {largeCarpets} <--");
            Console.WriteLine($"Price per small room: ${smallCarpetPrice}");
            Console.WriteLine($"Price per large room: ${largeCarpetPrice}");
            Console.WriteLine($"Cost : ${cost}");
            Console.WriteLine($"Tax: ${tax}");
            Console.WriteLine("===============================");
            Console.WriteLine($"Total estimate: ${totalEstimate}");
            Console.WriteLine($"This estimate is valid for {validDays} days");
        }
        else
        {
            Console.WriteLine();
            Console.WriteLine("Estimate was not generated due to invalid input.");
        }
    }
}
/* Standard Numeric Format Strings in C#
   
   Why does {X + Y:C} output $30.00
   
   In Console.WriteLine($"Equation: {X} + {Y} = {X + Y:C}"); string interpolation ($) evaluates X + Y (10 + 20 = 30) and applies the :C (Currency) standard format specifier. Based on the current system culture, it formats the number as currency with two decimal places by default, producing $30.00  
   
   
   What is its benefit
   
   Formats numbers cleanly (currency, percentages, or thousands separators) without manual string formatting Adapts automatically to the user's regional / culture settings ($ vs. other currencies or decimal symbols) Keeps code shorter, clearer, and less error-prone 
   
   Another Specifier Example
   
   double discount = 0.25;
   int balance = 15000;
   
   Console.WriteLine($"Discount: {discount:P0}");  // 25%
   Console.WriteLine($"Balance:  {balance:N2}");  // 15,000.00
   */
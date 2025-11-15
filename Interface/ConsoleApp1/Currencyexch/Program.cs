using ConsoleApp1.Currencyexch;
using ConsoleApp1.FigureS;
using ConsoleApp1.Temprature;
// Currency Conversion
Currencyexchange currencyexchange = new Currencyexchange();

Console.WriteLine("Enter Azn");
double azn = Convert.ToDouble(Console.ReadLine());

Console.WriteLine("Enter Currency Code (1-USD, 2-EUR, 3-TRY):");
int choice = Convert.ToInt32(Console.ReadLine());

Currency currency = choice switch
{
    1 => Currency.USD,
    2 => Currency.EUR,
    3 => Currency.TRY,
    _ => throw new ArgumentException("Invalid choice")
};

double result = Currencyexchange.ConvertToLocalCurrency(currency.ToString(), azn);

Console.WriteLine($"Result: {result}");

// Temperature Conversion
Console.WriteLine("enter the degree");
double degree = Convert.ToDouble(Console.ReadLine());
Celcius celcius = new Celcius(degree);
Kelvin kelvin = celcius;
Console.WriteLine($"Kelvin Degree: {kelvin.Degree}");

//figure area calculation


while (true)
{
    Console.WriteLine("=== MENU ===");
    Console.WriteLine("1. Square");
    Console.WriteLine("2. Rectangular");
    Console.WriteLine("0. Quit");

    Console.Write("Choice: ");
    string choices = Console.ReadLine();

    if (choices == "0") break;

    switch (choices)
    {
        case "1":
            Console.Write("Enter side: ");
            double side = Convert.ToDouble(Console.ReadLine());

            Square sq = new Square(side);
            Console.WriteLine($"Area = {sq.CalcArea()}");
            break;

        case "2":
            Console.Write("Enter width: ");
            double w = Convert.ToDouble(Console.ReadLine());

            Console.Write("Enter length: ");
            double l = Convert.ToDouble(Console.ReadLine());

            Rectangular rec = new Rectangular(w, l);
            Console.WriteLine($"Area = {rec.CalcArea()}");
            break;

        default:
            Console.WriteLine("Invalid choice");
            break;
    }

    Console.WriteLine();
}

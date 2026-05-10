namespace Day1_Activity3_Console
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter the Temperature in Celsius: ");
            string tCelsius = Console.ReadLine();
            double celsius = double.Parse(tCelsius);

            double fahrenheit = (celsius * 9 / 5) + 32;

            Console.WriteLine($"{celsius}°C is equal to {fahrenheit}°F ");
        }
    }
}

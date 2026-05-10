namespace Day1_Activity4_Console
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter the First Number: ");
            int number1 = int.Parse (Console.ReadLine());

            Console.Write("Enter the Second Number: ");
            int number2 = int.Parse (Console.ReadLine());
    
            int sum = number1 + number2;
            int difference = number1 - number2;
            int product = number1 * number2;
            double quotient = number1 / number2;

            Console.WriteLine("\nResults:");
            Console.WriteLine($"Sum is = {sum}");
            Console.WriteLine($"difference is = {difference}");
            Console.WriteLine($"product is = {product}");
            Console.WriteLine($"Quotient is = {quotient}");
            

        }
    }
}

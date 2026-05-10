namespace Day1_Activity5_Console
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Area Of aRectangle //
            Console.Write ("Enter the Width of a Rectangle: "); 
            int width = int.Parse (Console.ReadLine()) ;

            Console.Write("Enter the Height of a Rectangle: ");
            int Height = int.Parse(Console.ReadLine());
            int rectArea = width * Height ;

            Console.WriteLine("\nResults: ");
            Console.WriteLine($"Area of a Rectangle is: {rectArea}");

            // Area of aCircle //
            Console.WriteLine("\n");
            Console.Write("Enter the Radius of a Circle :");
            double radius = double.Parse(Console.ReadLine()) ;
            double circleArea = (Math.PI  * radius * radius);
            Console.WriteLine("\nResults: ");
            Console.WriteLine($"Area of a Circle is: {circleArea}");
        }
    }
}

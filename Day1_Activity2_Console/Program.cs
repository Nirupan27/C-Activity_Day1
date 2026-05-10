namespace Day1_Activity2_Console
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter Your First Name: ");
            string fName = Console.ReadLine();

            Console.Write("Enter Your Last Name: ");
            string lName = Console.ReadLine();


            Console.Write("Enter Your Favourite Color: ");
            string fColor = Console.ReadLine();


            Console.WriteLine( $"{fName} {lName}'s Favourite Color is {fColor} ");
        }
    }
}

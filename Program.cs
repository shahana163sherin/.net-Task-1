namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter first number");
            int num1 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter second number");
            int num2 = Convert.ToInt32(Console.ReadLine());
            int sum = num1 + num2;
            int diff = num1 - num2;
            int mul = num1 * num2;
            float div =(float) num1 / num2;
            float mod =(float) num1 % num2;
            Console.WriteLine("sum: " + sum);
            Console.WriteLine("Difference: " + diff);
            Console.WriteLine("Product: " + mul);
            Console.WriteLine("Division: " + div);
            Console.WriteLine("Reminder: " + mod);


        }
    }
}

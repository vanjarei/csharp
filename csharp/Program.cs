namespace csharp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int age;
            Console.WriteLine("Please enter your age:");

            age = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("You are " + age + " years old.");


            Console.ReadKey();

        }
    }
}

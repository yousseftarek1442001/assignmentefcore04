using assignmentefcore4.models;

namespace assignmentefcore4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Bank System Running...");

            using var context = new BankContext();

            context.Database.EnsureCreated();
        }
    }
}

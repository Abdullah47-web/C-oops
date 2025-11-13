namespace ConsoleApp21
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Car c2 = new Car (1, "Civic", "Civic", "Honda", 80);
            c2.start();
            c2.Acceleration();
            c2.deceleration();

            c2.Tellinfo();
        }
    }
}

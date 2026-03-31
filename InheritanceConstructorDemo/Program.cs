namespace InheritanceConstructorDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            HandHeld device = new HandHeld(
            new DateOnly(2026, 3, 31),
            21.5,
            1.9
        );

            Console.WriteLine($"Service Date: {device.ServiceDate}");
            Console.WriteLine($"Effect: {device.Effect}");
            Console.WriteLine($"Weight: {device.Weight}");
            Console.WriteLine(device.BookService());
        }
    }
}

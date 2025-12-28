namespace calculation
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("---Calcuation----");
            for(int y=-5; y<5; y++)//loop to run -5 to +5
            {
                int x = (y * y) + 2*(y) + 1;//formula to calculate
                Console.WriteLine(x);//print x value
            }
            Console.ReadKey();//wait user to enter any key 
        }
    }
}

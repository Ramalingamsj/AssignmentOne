namespace triangle
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("---Triangle----");
            Console.Write("Enter a number: ");
            int number = int.Parse(Console.ReadLine());//get input from user
            Console.Write("Enter a widtht: ");
            int width = int.Parse(Console.ReadLine());//get input from user

            for (int i=0; i<width; i++)//loop for column
            {
                for (int j = width; j>i; j--)//loop for row
                {
                    Console.Write(number);//print number
                }
                Console.WriteLine();//move to next line after loop ends
            }
            Console.ReadKey();//wait user to enter any key 
        }
    }
}

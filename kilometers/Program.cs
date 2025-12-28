namespace kilometers
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("----kilometers----");
            Console.Write("Enter a Distance: ");
            double distance = int.Parse(Console.ReadLine());//get input from user

            Console.Write("Enter a time: ");
            double time = int.Parse(Console.ReadLine());//get input from user
            double kilometers = distance / time;//calculate km/hr

            Console.Write("kilometers is "+kilometers);//print kilometers
            Console.ReadKey();//wait user to enter any key 
        }
    }
}

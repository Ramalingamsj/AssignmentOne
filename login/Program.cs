using login.Model;

namespace login
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("----Login----");
            Validate log = new Validate();
            int count = 0;//attempt to login
            int limit = 0;//to break loop
            while (limit==0)
            {
                Console.Write("Enter User Id: ");
                int userid = int.Parse(Console.ReadLine());//get user input

                Console.Write("Enter Password: ");
                string password = Console.ReadLine();//get user input
                if (count < 3)//condition to check attempt
                {
                    if (userid == log.userid && password == log.password)//condition to check userid and password are same
                    {
                        Console.WriteLine("Login Successful");//print message
                        Console.ReadKey();//to hold output by waiting user to press any key
                        limit = 1;//to break loop
                    }
                    else
                    {
                        count += 1;//increase limit
                        Console.WriteLine("Login Faild");// wrong password

                    }
                }
                else
                {
                    Console.WriteLine("login limit Reach");
                    limit = 1;//to break loop
                    Console.ReadKey();
                }
            }
        }
    }
}

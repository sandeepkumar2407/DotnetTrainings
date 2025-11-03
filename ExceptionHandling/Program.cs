namespace ExceptionHandling
{
    class ATMException : Exception
    {
        public ATMException(string message) : base(message) { }
    }
    internal class Program
    {
        static void Withdraw()
        {
            Console.Write("Enter amt: ");
            int.TryParse(Console.ReadLine(), out int amt);
            if (amt > 4000)
                throw new ATMException("Cannot withraw more than 4000");
            else
                Console.WriteLine("Withdrawn");
        }
        static void Main(string[] args)
        {
            try
            {
                Withdraw();
                HashSet<int> set = new HashSet<int>();

            }
            catch (ATMException e)
            {
                Console.WriteLine(e.Message);
            }
            /*   try
               {
                   Console.Write("Enter a number: ");
                   int num1 = Convert.ToInt32(Console.ReadLine());
                   int num2 = Convert.ToInt32(Console.ReadLine());
                   Console.WriteLine(num1/num2);
               }
               catch (FormatException ex)
               {
                   //Console.WriteLine(ex.Message);
                   Console.WriteLine("Enter numbers only");
                   //Console.WriteLine(ex.StackTrace);
               }
               catch(DivideByZeroException ex)
               {
                   Console.WriteLine(ex.Message);
               }
               catch(Exception ex)
               {
                   Console.WriteLine(ex.Message);
               }
            //only 1 catch is called if there is exception so be careful with the order of catch.
               finally
               {
                   Console.WriteLine("finally");
               }
            */
            Console.WriteLine("Done");
        }
    }
}

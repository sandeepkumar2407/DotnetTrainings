using System.Text.RegularExpressions;

namespace lambdademo
{
    public static class MyExtensions
    {
        public static bool ContainsNumber(this string s)
        {
            return Regex.IsMatch(s, @"\d");
        }
        public static bool IsEven(this int i) //extension method
        {
            return i % 2 == 0;
        }
    }
    internal class Program
    {
        delegate void add();
        delegate void Calculate(int a, int b);
        delegate int Calculate2(int a, int b);

        static void Main(string[] args)
        {
            int[] a1 = new int[5] { 1, 2, 3, 4, 5 };

            var res = from a in a1
                          //where a%2==0
                      where a.IsEven() //using the extension method
                      orderby a descending
                      select a;
            IEnumerable<int> evens = a1.Where(a => a % 2 == 0); //where method return Ienumerable this is using lambda


            Calculate add = (a,b) => Console.WriteLine(a+b);
            add(2, 3);
            Calculate sub = (a, b) => Console.WriteLine(a - b);
            sub(5, 3);

            Action<int,int> add1 = (a, b) => Console.WriteLine(a + b);
            add1(4, 3);
            
            //Calculate2 add2 = (a,b) => { return a + b; }; this is not completely sugar
            Calculate2 add2 = (a, b) => a + b;
            Console.WriteLine(add2(4, 7));

            Func<int,int,int> add3 = (a, b) => a + b;
            Console.WriteLine(add3(5, 1));

            Func<int, int> square = a => a * a;
            Console.WriteLine(square(7));
        }
    }
}

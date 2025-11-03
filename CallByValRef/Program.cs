namespace CallByValRef
{
    internal class Program
    {
        /*
        static void swap(int a,int b)
        //static void swap(ref int a,ref int b) for call by referance
        {
            Console.WriteLine($"a={a} and b={b}");
            int c = a;
            a = b;
            b = c;
            Console.WriteLine($"a={a} and b={b}");
        }
        static void Main(string[] args)
        {
            int x = 10, y = 20;
            Console.WriteLine($"x={x} and y={y}");
            swap(x, y);
            //swap(ref x,ref y) call by ref
            Console.WriteLine($"x={x} and y={y}");
        }
        */

        static void add(int x, int y,out int sum)
        {
            sum = x + y;
        }
        static void Main(string[] args)
        {
            int x = 10,y = 20;
            add(x, y,out int res);
            Console.WriteLine(res);
        }
    }
}

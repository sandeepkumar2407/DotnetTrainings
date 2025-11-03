namespace PartialDelegates
{
    /*
    internal class Program
    {
        delegate int MyDel(int i);

        static int Disp(int i)
        {
            Console.WriteLine($"Hello {i}");
            return i + 10;
        }

        static void Main(string[] args)
        {
            //Disp();
            //MyDel my = new MyDel(Disp);
            MyDel my = Disp;
            int r = my(1);
            Console.WriteLine(r);
            r = my.Invoke(100);
            Console.WriteLine(r);
        }
    }

    */
    internal class Program
    {
        delegate void MyDel(string name);
        static void Disp(string name)
        {
            Console.WriteLine($"Hello {name}");
        }
        void show(string n)
        {
            Console.WriteLine($"Hi {n}");
        }
        static void Display(MyDel d)
        {
            d("Sandy");
        }
        static void Main(string[] args)
        {
            Program p = new Program();
            MyDel my = p.show;
            my += Disp;
            Display(my);
            my -= p.show;
            Display(my);
        }
    }
}

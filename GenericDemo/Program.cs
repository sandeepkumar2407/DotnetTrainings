namespace GenericDemo
{
    /*
    class Demo
    {
        public void Disp(int x)
        {
            Console.WriteLine($"Integer {x}");
        }
        public void Disp(string x)
        {
            Console.WriteLine($"String {x}");
        }
    }
    */
    class Demo<T>
    {
        public void Disp(T x)
        {
            Console.WriteLine($"Template {x}");
        }
        
        //public void Disp(string x)                   Here after defining a separate method with string it overloads the generic method and calls this only
        //{
        //    Console.WriteLine($"String {x}");
        //}
    }
    class Demo2<T1,T2>
    {
        public void Disp( T1 x,T2 []y)
        {
            Console.Write($"T1: {x} , T2:");
            foreach(T2 t in y)
            {
                Console.Write($"{t},");
            }
        } 
    }
    class Demo3
    {
        public void Disp<T1,T2>(T1 x,T2 y)
        {
            Console.WriteLine($"T1:{x} , T2:{y}");
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            /*
            Demo<int> d1 = new Demo<int>();
            d1.Disp(100);
            Demo<string> d2 = new Demo<string>();


            d2.Disp("Sejgnwaibga");
            Demo2<int, string> d3 = new Demo2<int, string>();
            //d3.Disp(5, "Sande");
            Demo2<int, string> d4 = new Demo2<int, string>();
            d4.Disp(10, ["Sandeep", "Kumar", "Reddy"]);
           
            Demo3 d5 = new Demo3();
            //d5.Disp<int,string>(1,"aabb");
            d5.Disp("abc", 5);
            */

            List<int> list = new List<int>();
            list.Add(55);
            list.Add(-10);
            list.Add(89);
            list.Add(-5);
            list.Sort();
            int inde = list.BinarySearch(55);
            foreach(int i in list)
            {
                Console.WriteLine(i);
            }
            Console.WriteLine(inde);
        }
    }
}

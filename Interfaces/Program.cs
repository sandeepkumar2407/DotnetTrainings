namespace Interfaces
{
    interface IShape
    {
        void Area();
    }
    /*
    interface I2:IShape
    {
        void Show();
    }
    */
    interface I2
    {
        void Area();
    }
    class Circle : IShape,I2         //Multiple Inheritance
    {
        public void Area()
        {
            Console.WriteLine("Circle Area π*r*r");
        }
        public void Show()
        {
            Console.WriteLine("Circle Show");
        }
    }

    class Rectangle : IShape 
    {
        public void Area()
        {
            Console.WriteLine("Rectangle Area lxb");
        }
        public void Print()
        {
            Console.WriteLine("Rectangle Print");
        }
    }
    internal class Program
    {
        static void Disp(IShape s)
        {
            //s.Area();
            if(s is Circle)
            {
                //Circle c=(Circle)s;
                Circle? c = s as Circle; //this is better as it handles exception
                c.Show();
            }
            else
            {
                //Rectangle r = (Rectangle)s;
                Rectangle? r = s as Rectangle;
                r.Print();
            }
        }
        static void Main(string[] args)
        {
            Circle c = new Circle();
            Disp(c);

            IShape s1 = new Circle();
            //s1.Show();

            IShape s2 = new Rectangle();
            Disp(s2);
        }
    }
}

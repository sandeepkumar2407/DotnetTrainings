namespace Abstraction
{
    /*
    abstract class Parent
    {
        public abstract void Disp();
    }
    class Child : Parent
    {
        public override void Disp() //if we don't write this method we get an error because there is no option of not overriding in the abstract keyword we must override
        {                                   //new keyword also can't be used it definitely has to be override.
            Console.WriteLine("Child");
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            //Parent p = new Parent();//we cannot instantiate the abstract class
            //p.Disp();

            Child c = new Child();
            c.Disp();

            Parent pp = new Child();
            pp.Disp();
        }
    }
    */

    internal class Program
    {
        abstract class Collection
        {
            public abstract void stock();
            public abstract void price();
        }
        class Shirt : Collection
        {
            int qnt, money;
            public Shirt(int q, int m)
            {
                qnt = q;
                money = m;
            }

            public override void stock()
            {
                Console.WriteLine($"Quantity {qnt}");
            }
            public override void price()
            {
                Console.WriteLine($"Price {money}");
            }
        }
        class Pant : Collection
        {
            int qnt, money;
            public Pant(int q, int m)
            {
                qnt = q;
                money = m;
            }
            public override void stock()
            {
                Console.WriteLine($"Quantity {qnt}");
            }
            public override void price()
            {
                Console.WriteLine($"Price {money}");
            }
        }
        class Jacket : Collection
        {
            int qnt, money;
            public Jacket(int q,int m)
            {
                qnt = q;
                money = m;
            }
            public override void stock()
            {
                Console.WriteLine($"Quantity {qnt}");
            }
            public override void price()
            {
                Console.WriteLine($"Price {money}");
            }

        }
        static void Main(string[] args)
        {
            Collection[] collection = new Collection[]
            {
                new Shirt(10,1000),
                new Pant(7,1500),
                new Jacket(5,2000)
            };
            foreach(Collection c  in collection)
            {
                if(c is Shirt)
                {
                    Console.WriteLine("Shirt");
                }
                else if(c is Pant)
                {
                    Console.WriteLine("Pant");
                }
                else
                {
                    Console.WriteLine("Jacket");
                }
                c.price();
                c.stock();
            }
        }
    }
}

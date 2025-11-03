using System.Globalization;

namespace OOP
{
    class Parent
    {
        public Parent()
        {
            Console.WriteLine("P cons");
        }
        public Parent(int i)
        {
            Console.WriteLine($"P parameter cons {i}");
        }
    }
    class Child : Parent
    {
        public Child()
        {
            Console.WriteLine("C cons");
        }
        public Child(int i) //:base(i)  when you include this the parent parameter cons is called when child obj is created with parameter
        {
            Console.WriteLine($"C parameter cons {i}");
        }
        class Demo
        {
            /*The alternate code for all the process is here below
            private int a;
            public int A //property used to handle the access of private int a
            {
                get { return a; } //read
                set { a = value; } //write
            }
            */
            public int A { get; set; }
        }
        class Menu
        {
            public string[] beverages;
            public Menu()
            {
                beverages = new string[] { "Black Coffee", "Green Tea", "Lemon Tea", "Cappuccino", "Expresso", "Latte", "Americano" };
            }
            public string this[int index]
            {
                get { return this.beverages[index]; }
                set { this.beverages[index] = value; }
            }
            public int Length
            {
                get
                {
                    return beverages.Length;
                }
            }
            public int this[string name]
            {
                get
                {
                    int index = -1;
                    bool found = false;
                    foreach (string s in beverages)
                    {
                        index++;
                        if (s == name)
                        {
                            found = true;
                            break;
                        }
                    }
                    return found ? index : -1;
                    //return Array.IndexOf(beverages, name); easier way to return index
                }
            }
        }
        internal class Program
        {
            static void Main(string[] args)
            {
                //Parent p = new Parent();
                //Child c = new Child(); // when this is called as it is inherited from parent class both parent and child constructrs are called.
                //Child c = new Child(11); // when you call parameter constructor of child only parent base constuctor will be called not parent's parameterized constructor.
                /*
                Demo d = new Demo();
                d.A = 10; //write
                Console.WriteLine(d.A); //read
                */
                Menu menu = new Menu();

                /*
                string b = menu[0];
                Console.WriteLine(b);
                Console.WriteLine(menu.beverages.Length); //if we don't define propety we need to write this for length
                Console.WriteLine(menu.Length);
                for (int i = 0; i < menu.Length; i++)
                {
                    Console.WriteLine(menu[i]);
                }
                */

                Console.WriteLine(menu["Green Tea"]);
            }
        }
    }
}

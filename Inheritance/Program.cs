

namespace Inheritance
{
        class Addition
        {
            internal virtual void Add(int a,int b) //to make this fucntion overrride we need to mention virtual here.
            {
                Console.WriteLine($"int a={a} int b={b} Parent");
            }
            internal void Add(int a,int b,int c)
            {
                Console.WriteLine($"int a={a} int b={b} int c={c}");  
            }
        }
        class Ans : Addition
        {
            /* new ---Hiding
            internal new void Add(int a, int b) //intentional overriding using the new keyword in method name this is called as Hiding this method doesn't override the child we still get parent when we have parent reference to child class
            {
                Console.WriteLine($"int a={a} int b={b} Children");
            }
            */

    internal override void Add(int a, int b) //When we write override only it is overriden or else parent is only called in this case child is called
        {
            Console.WriteLine($"int a={a} int b={b} Children");
        }
    }
    internal class Program
    {
        int a; //Instance variable, If there are 100 objeccts there are 100 copies of a 
        static int s =100 ; //Static Variable has only 1 copy for all the objects. with object we can't access this (p1.a) can't be done 
        
        static Program() //THis will be called first even before main if the main method is in same class. becoz static constructor gets loaded into memory first. used to initialise static varible because static constructor is loaded into memory first so we need not need any object to initialise static variable
        {
            s = 101;
            Console.WriteLine("Static constructor",new Program().a); //TO access non static varible (a) we need to create a object in this static context
        }
        /*
        Program()
        {
            a = 1;  
            Console.WriteLine("Inside Constructor");
        }
        */


        /* For Static Variable Practice
        void Increment()
        {
            s++;
        }
        void show()
        {
            Console.WriteLine(s);
        }
        */


        /*Normal Consturctor variable thing
        void disp()
        {
            Console.WriteLine($"Hello {a}");
        }
        */

        static void Main(string[] args)
        {
            //Program p = new Program();
            //Program P; constuctur not called
            //new Program(); constructor called.

            /*normal varible thing
            Program p1 = new Program();
            Program p2 = new Program();
            p2.a = 20;
            Program p3 = new Program();
            p3.a = 30;
            p1.disp();
            p2.disp();
            p3.disp();
            */


            /*For Static variable thing
            Console.WriteLine(Program.s); //this is the way to access/call the static object using class name.
            Program p = new Program();
            p.Increment(); //when this is called the static variable is changed 

            Program p1 = new Program(); //so when you call this the changed static varible will come out

            p.show();
            p1.show();
            */
            Ans add=new Ans();
            add.Add(1,2);
            Addition add1 = new Addition();
            add1.Add(4, 5);
            Addition add2 = new Ans(); //parent reference to child object.
            add2.Add(4, 5);
        }
    }
}





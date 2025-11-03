using System.Collections;

namespace CollDemo
{
    internal class Program
    {
        delegate void DSandeep();

        static void Main(string[] args)
        {
            
            int[] a1 = new int[5] { 1, 2, 3, 4, 5 };

            var res = from a in a1
                      //where a%2==0 
                      orderby a descending
                      select a;
            //foreach(var r in res)
            //{
            //    Console.WriteLine(r);
            //}

            DSandeep ds = () => Console.WriteLine("Hello Lambda");
            ds();


            //Console.WriteLine("Creating the new array");
            //a1 = new int[15];
            //foreach(int i in a1)
            //{
            //    Console.WriteLine(i);
            //}
            

            /*
            String[] s1 = new string[5] { "Abhiram", "Angad", "Sandeep", "Athreya", "Reddy" };
            var res = from s in s1
                      //where s.ToLower().StartsWith("a")
                      where s[0]== 'a' || s[0]=='A'
                      orderby s ascending
                      select s;

            foreach ( var s in res )
            {
                Console.WriteLine(s);
            }
            */

            /*
            ArrayList arr = new ArrayList();
            int r = arr.Add(1);
            //Console.WriteLine(r);//returns the index of the object
            arr.Add("Sandy"); //the return type of add is int, it returns the index of the object in the collection
            arr.Add(22.44);
            arr.Insert(0, "Vamsi");
            //Console.WriteLine(r);
            //Console.WriteLine(arr[1]); 
            ArrayList arr2 = new ArrayList();
            arr2.Add(10);
            arr2.Add("Bean");
            arr.InsertRange(1,arr2);
            for (int i = 0; i < arr.Count; i++)
            {
                Console.WriteLine(arr[i]);
            }
            */

            /*
            Queue aQ = new Queue();
            aQ.Enqueue(1);
            aQ.Enqueue(2);
            aQ.Enqueue(3);
            aQ.Enqueue(4);
            aQ.Enqueue(5);
            Console.WriteLine(aQ.Dequeue());
            aQ.Enqueue("Sandeep");
            Console.WriteLine(aQ.Count);
            Console.WriteLine(aQ.Peek());
            */

            /*
            Implement Stack.
            */

            /*
            Hashtable ht = new Hashtable();
            ht.Add("LemonTea", 15);
            ht.Add("Tea", 0);
            ht.Add("Coffee", 200);
            ht.Add("Americano", 120);
            ht.Add("VedicTea", 60);
            foreach(DictionaryEntry o in ht)
            {
                Console.WriteLine(o.Key);
            }
            foreach(object o in ht.keys)
            {
                Console.WriteLine(o);
                Console.WriteLine(o[value]);
            }
            */

            
            /*
            SortedList ht = new SortedList();
            ht.Add("LemonTea", 15);
            ht.Add("Tea", 0);
            ht.Add("Coffee", 200);
            ht.Add("Americano", 120);
            ht.Add("VedicTea", 60);

            
            Console.WriteLine(ht.GetKey(0));
            */
            
            
        }
    }
}

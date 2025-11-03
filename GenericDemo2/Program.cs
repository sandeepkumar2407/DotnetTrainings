namespace GenericDemo2
{
    public class QueueLL<T>
    {
        LinkedList<T>? list=new LinkedList<T>();
        public void enqueue(T item)
        {
            list?.AddLast(item);
            
        }
        public void dequeue()
        {
            list?.RemoveFirst();
        }
        public void peek()
        {
            Console.WriteLine(list.Last());
        }
        public void Disp()
        {
            foreach (T a in list)
            {
                Console.WriteLine(a);
            }
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            

            QueueLL<int>? q = new QueueLL<int>();
            q.enqueue(1);
            q.enqueue(2);
            q.enqueue(3);
            q.enqueue(4);
            q.enqueue(5);
            
            q.dequeue();
            q.Disp();
            /*
            foreach(int i in q)
            {
                Console.WriteLine()
            }
            */
            q.peek();
            
            
        }
    }
}

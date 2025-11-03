namespace GenericDemo3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Dictionary<string,int> dict = new Dictionary<string,int>();
            dict.Add("Coffee", 100);
            dict.Add("Tea", 80);
            dict.Add("Green Tea", 90);
            dict.Add("Black Coffee", 110);
            dict.Add("Latte", 130);
            dict.Add("Cappuccino", 140);
            dict.Add("Espresso", 120);
            dict.Add("Hot Chocolate", 150);
            dict.Add("Lemonade", 70);
            dict.Add("Iced Tea", 85);
            dict.Add("Smoothie", 160);

            //var res = from bev in dict
            //          orderby bev.Value ascending
            //          select bev;
            //foreach (var item in res)
            //{
            //    Console.WriteLine($"{item.Key}:{item.Value}");
            //}

            //var res1 = from beve in dict 
            //           group beve by beve.Key[0] into grouped
            //           select grouped;

            var res2 = dict.GroupBy(beve => beve.Key[0]); //LINQ using Lambda


            foreach (var item in res2)
            {
                Console.WriteLine($"Group: {item.Key}");
                foreach (var bev in item)
                {
                    Console.WriteLine($"Value {bev}");
                }
            }
            /*
            Console.WriteLine("Enter the Beverage you want:");
            string beve = Console.ReadLine();
            bool k = false;
            foreach (string s in dict.Keys)
            {
                if(s.ToLower()==beve.ToLower())
                {
                    Console.WriteLine(dict[s]);
                    k = true;
                    break;
                } 
            }
            if (!k)
            {
                Console.WriteLine("Desired Beverage Not Available");
            }
            */
        }
    }
}

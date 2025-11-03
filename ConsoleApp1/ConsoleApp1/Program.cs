namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*
            int[] arr = new int[3];
            int input = 0;
            Console.WriteLine($"Enter {arr.Length} numbers");
            for(int i = 0; i < arr.Length; i++)
            {
                int.TryParse(Console.ReadLine(), out input);
                arr[i] = input;            
            }
            for(int i=0;i<arr.Length; i++)
            {
                Console.WriteLine(arr[i]);
            }
            */
            int[] nums = new int[5];
            int input;
            Console.WriteLine($"Enter {nums.Length} numbers");
            for(int i=0; i<nums.Length; i++)
            {
                int.TryParse(Console.ReadLine(), out input );
                nums[i] = input;
            }
            int sum = nums[0];
            int min = nums[0];
            int max = nums[0];
            double avg = 0;
            for(int i=1;i<nums.Length;i++)
            {
                sum += nums[i];
                if (nums[i] < min) min = nums[i];
                if (nums[i] > max) max = nums[i];
            }
            avg = (double) sum / nums.Length;
            Console.WriteLine($"Sum is {sum}");
            Console.WriteLine($"Min is {min}");
            Console.WriteLine($"Max is {max}");
            Console.WriteLine($"Avg is {avg}");
            Console.WriteLine("Enter a Number");
            int num;
            bool found = false;
            int.TryParse(Console.ReadLine() , out num );
            for(int i = 0; i < nums.Length; i++)
            {
                if(nums[i] == num)
                {
                    Console.WriteLine("Number Found");
                    found = true;
                    break;
                }
            }
            if (!found)
            {
                Console.WriteLine("Number not found");
            }
        }
    }
}

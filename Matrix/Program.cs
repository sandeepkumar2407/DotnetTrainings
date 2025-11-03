namespace Matrix
{
    internal class Matrix
    {
        private int[,] data;
        public Matrix(int rows,int cols)
        {
            data = new int[rows,cols];
        }
        public int this[int row, int col]
        {
            get { return data[row, col]; }
            set { data[row, col] = value; }
        }
        
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Matrix m1 = new Matrix(3, 3);
            m1[0, 0] = 1;
            m1[1,1] = 2;
            m1[2, 2] = 3;
            Console.WriteLine(m1[0, 0]);
            Console.WriteLine(m1[1, 1]);
            Console.WriteLine(m1[2, 2]);
        }
    }
}

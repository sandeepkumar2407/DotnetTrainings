using System.Threading.Tasks;

namespace WinFormsApp2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Hi");
        }

        long slow()
        {
            long sum = 0;
            for (int i = 0; i < 999999999; i++)
            {
                sum += i;
            }
            return sum;
        }

        private async void button2_Click(object sender, EventArgs e)
        {
            Task<long> task = new Task<long>(slow);
            task.Start();
            //label1.Text = slow().ToString(); synchronous
            long res = await task;
            label1.Text = res.ToString();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}

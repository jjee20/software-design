namespace BubbleSort
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        public int[] BubbleSort(int[] numbers)
        {
            int temp;
            for (int i = 0; i < numbers.Length; i++)
            {
                for (int j = 0; j < numbers.Length - 1; j++)
                {
                    if (numbers[j] > numbers[j + 1])
                    {
                        temp = numbers[j + 1];
                        numbers[j + 1] = numbers[j];
                        numbers[j] = temp;
                    }
                }
            }
            return numbers;
        }
        private void btnBubbleSort_Click(object sender, EventArgs e)
        {
            int[] numbers = { 5, 3, 8, 4, 2, 7, 1, 10, 6, 9 };
            int[] ints = BubbleSort(numbers);
            listBox1.DataSource = ints;
        }
    }
}

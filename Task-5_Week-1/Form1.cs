namespace Task_5_Week_1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        //CLASS TO SORT NUMBERS
        public class NumberSorter
        {
            public int[]? Numbers { get; set; }

            public NumberSorter(int[] numbers)
            {
                Numbers = numbers;
                return;
            }
        }

        //METHOD TO SORT NUMBERS USING BUBBLE SORT
        public void BoubleSort(int[] numbers)
        {
            if (numbers == null || numbers.Length == 0)
            {
                MessageBox.Show("No numbers to sort.");
                return;
            }
            for (int i = 0; i < numbers.Length - 1; i++)
            {
                for (int j = 0; j < numbers.Length - i - 1; j++)
                {
                    if (numbers[j] > numbers[j + 1])
                    {
                        int temp = numbers[j];
                        numbers[j] = numbers[j + 1];
                        numbers[j + 1] = temp;
                    }
                }
            }
        }

        //METHOD TO VIEW SORTED NUMBERS IN THE LISTBOX
        public void ViewSort()
        {
            int[] numbers = { 68, 12, 94, 5, 43, 81, 27, 59, 10, 72, 
                              36, 88, 1, 55, 19, 99, 47, 23, 64, 31};

            NumberSorter sorter = new NumberSorter(numbers);

            BoubleSort(sorter.Numbers);

            listBox1.DataSource = null;
            listBox1.DataSource = sorter.Numbers;
        }

        private void button1_Click(object sender, EventArgs e)
        {
           ViewSort();
        }
    }
}

namespace Task_4_Week_1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }


        public class NumberSorter
        {
            public int[]? Numbers { get; set; }

            public void SortNums(int[] nums)
            {
                Numbers = nums;
            }

            public void Sort()
            {
                if (Numbers != null)
                {
                    Array.Sort(Numbers);
                }
            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            int [] Data = { 3, 2, 1, 4, 5 };

            NumberSorter sorter = new NumberSorter();
            sorter.SortNums(Data);

            sorter.Sort();

            listBox1.DataSource = null;
            listBox1.DataSource = sorter.Numbers;
        }
    }
}

namespace Task_3_Week_1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        public int[] SortingList(int[] Nums)
        {
            Array.Sort(Nums);
            return Nums;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int[] Nums = {3, 1, 5, 2, 4};
            int[] SortedNums = SortingList(Nums);

            listBox1.DataSource = SortedNums;
        }
    }
}

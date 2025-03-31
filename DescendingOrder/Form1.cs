namespace DescendingOrder
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        public int[] DescendingOrder(int[] numbers)
        {
            Array.Sort(numbers);
            Array.Reverse(numbers);
            return numbers;
        }
        private void btnSort_Click(object sender, EventArgs e)
        {
            int[] numbers = { 1, 2, 3, 4, 5 ,10, 23, 54, 11};
            int[] sortedNumbers = DescendingOrder(numbers);
            listBoxDoSort.DataSource = sortedNumbers;
        }
    }
}

namespace Task_2_Week_2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        public int Factorialcalculation(int nums)
        {
            if (nums == 0) return 1;

            return nums * Factorialcalculation(nums - 1);
        }

        private void btnCalculateSum_Click(object sender, EventArgs e)
        {
            if(txtArrayInput == null || !int.TryParse(txtArrayInput.Text, out _))
            {
                MessageBox.Show("Please enter a valid integer.");
                return;
            }
            int cleanParse = int.Parse(txtArrayInput.Text);

            int result = Factorialcalculation(cleanParse);
            label1.Text = $"Factorial of {cleanParse} is: {result}";
        }

        private int CalculateSum(int[] nums, int n)
        {
            if (n == 0) return 0;
            return nums[n] + CalculateSum(nums, n - 1);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if(txtArrayInput == null)
            {
                MessageBox.Show("Please enter a valid array of integers separated by commas.");
                return;
            }
            int[] CleanParse = txtArrayInput.Text.Split(',').Select(int.Parse).ToArray();
            int result = CalculateSum(CleanParse, CleanParse.Length - 1);
            label1.Text = $"Sum of the array: {result}";
        }
    }
}

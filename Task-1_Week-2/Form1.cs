using System.Globalization;

namespace Task_1_Week_2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        public int CalculateFactorial(int nums)
        {
            if (nums == 0) return 1;
            return nums * CalculateFactorial(nums - 1);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if(string.IsNullOrWhiteSpace(maskedTextBox1.Text))
            {
                MessageBox.Show("Please enter a number.");
                return;
            }

            int number = int.Parse(maskedTextBox1.Text);
            int result = CalculateFactorial(number);

            label2.Text = $"The factorial of {number} is: {result}";
        }
    }
}

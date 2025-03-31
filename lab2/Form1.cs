namespace lab2
{
	public partial class Form1 : Form
	{
		public Form1()
		{
			InitializeComponent();
		}
		
		public int RecursiveFactorial(int n)
        {
            if (n == 0)
            {
                return 1;
            }
            else
            {
                return n * RecursiveFactorial(n - 1);
            }
        }   

        public void button1_Click(object sender, EventArgs e)
        {
            int n = int.Parse(textBoxInput.Text);
            int result = RecursiveFactorial(n);
            labelResult.Text = $"Result: {result}";
        }

        public int RecursiveArraySum(int[] numbers, int n)
        {
            if (n == 0)
            {
                return numbers[0];
            }
            else
            {
                return numbers[n] + RecursiveArraySum(numbers, n - 1);
            }
        }

        public void button2_Click(object sender, EventArgs e)
        {
            int[] numbers = textArrayInput.Text.Split(' ').Select(int.Parse).ToArray();
            int result = RecursiveArraySum(numbers, numbers.Length - 1);
            labelSumResult.Text = $"Result: {result}";
        }

        public int RecursiveFibonacci(int n)
        {
            if (n == 0)
            {
                return 0;
            }
            else if (n == 1)
            {
                return 1;
            }
            else
            {
                return RecursiveFibonacci(n - 1) + RecursiveFibonacci(n - 2);
            }
        }

        public void button3_Click(object sender, EventArgs e)
        {
            int n = int.Parse(textBoxFibonacci.Text);
            int result = RecursiveFibonacci(n);
            labelResultFibonacci.Text = $"Result: {result}";
        }

        public int RecursivePowerCalculation(int x, int n)
        {
            if (n == 0)
            {
                return 1;
            }
            else
            {
                return x * RecursivePowerCalculation(x, n - 1);
            }
        }

        public void button4_Click(object sender, EventArgs e)
        {
            int x = int.Parse(textBoxBase.Text);
            int n = int.Parse(textBoxExponent.Text);
            int result = RecursivePowerCalculation(x, n);
            labelResultPower.Text = $"Result: {result}";
        }
    }
}

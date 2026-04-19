namespace Task_3_Week_2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        public int PowerRuleCalculator(int number, int power)
        {
            if (power == 0) return 1;
            return number * PowerRuleCalculator(number, power - 1);
        }


        public int FibonaciSequence(int sequence)
        {
            if (sequence <= 1)
            {
                return sequence;
            }

            return FibonaciSequence(sequence - 1) + FibonaciSequence(sequence - 2);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (!inputtextBox1.Text.All(char.IsDigit))
            {
                MessageBox.Show("Please enter a valid number.");
                return;
            }

            int result = FibonaciSequence(int.Parse(inputtextBox1.Text));
            FIbtextBox2.Text = result.ToString();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (!textBox1.Text.All(char.IsDigit) || !textBox2.Text.All(char.IsDigit))
            {
                MessageBox.Show("Please enter valid numbers.");
                return;
            }

            int result = PowerRuleCalculator(int.Parse(textBox1.Text), int.Parse(textBox2.Text));

            PowertextBox3.Text = result.ToString();
        }
    }
}

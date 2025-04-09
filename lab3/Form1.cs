using System.Security.Cryptography.X509Certificates;

namespace lab3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        public class Book
        {
            public string Title { get; set; }
            public string Author { get; set; }

            public virtual string GetInfo()
            {
                return $"{Title} by {Author}";
            }
        }

        public class Magazine : Book
        {
            public string IssueNumber { get; set; }
            public override string GetInfo()
            {
                return $"{Title} by {Author}, Issue: {IssueNumber}";
            }
        }

        private void buttonShow_Click(object sender, EventArgs e)
        {
            Book mybook = new Magazine
            {
                Title = "Tech Weekly",
                Author = "John Doe",
                IssueNumber = "45",

            };
            MessageBox.Show(mybook.GetInfo());
        }
    }
}

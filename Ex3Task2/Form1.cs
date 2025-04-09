namespace Ex3Task2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        public class Books
        {
            public string Title { get; set; }
            public string Author { get; set; }
            public virtual string GetInfo()
            {
                return $"Title: {Title} by Author: {Author}";
            }
        }

        public class Magazine : Books
        {
            public int IssueNumber { get; set; }
            public override string GetInfo()
            {
                return $"{Title} = Issue Number: {IssueNumber}";
            }
        }

        public class Ebooks : Books
        {
            public string FileSize { get; set; }
            public override string GetInfo()
            {
                return $"{Title} = File Size: {FileSize}";
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var books = new List<Books>
    {
        new Books { Title = "The Great Gatsby", Author = "F. Scott Fitzgerald" },
        new Magazine { Title = "Tech Today", IssueNumber = 12 },
        new Books { Title = "To Kill a Mockingbird", Author = "Harper Lee" }
    };

            
            string bookInfo = "";
            foreach (var book in books)
            {
                bookInfo += book.GetInfo() + Environment.NewLine;
            }

            
            MessageBox.Show(bookInfo, "Books Information");

        }
    
}
}

namespace lab3task2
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

        class Program
        {
            static void HandleBooks(Books[] books)
            {
                foreach (var book in books)
                {
                    book.GetInfo();
                }
            }

            static void Main(string[] args)
            {
                Books[] books = new Books[3];
                new Magazine
                {
                    Title = "The Great Gatsby",
                    Author = "F. Scott Fitzgerald",
                    IssueNumber = 1
                };
                new Ebooks
                {
                    Title = "The Great Gatsby",
                    Author = "F. Scott Fitzgerald",
                    FileSize = "2MB"
                };
                new Books
                {
                    Title = "The Great Gatsby",
                    Author = "F. Scott Fitzgerald"
                };
                HandleBooks(books);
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

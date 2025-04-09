namespace Ex3Task3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        public class Books
        {
            public string Type { get; set; }
            public string Title { get; set; }
            public string Author { get; set; }
            public virtual string GetInfo()
            {
                return $"{Type}: {Title} by Author: {Author}";
            }
        }

        public class Textbook: Books
        {
            public string Type { get; set; }
            public string Subject { get; set; }

            public override string GetInfo()
            {
                return $"{Type}: {Title} = Subject: {Subject}";
            }
        }

        public class Magazine: Books
        {
            public string Type { get; set; }
            public int IssueNumber { get; set; }
            public override string GetInfo()
            {
                return $"{Type}: {Title} = Issue Number: {IssueNumber}";
            }
        }

        public class Ebooks : Books
        {
            public string Type { get; set; }
            public string FileSize { get; set; }
            public override string GetInfo()
            {
                return $"{Type}: {Title} = File Size: {FileSize}";
            }
        }

        public class Audiobooks : Books
        {
            public string Type { get; set; }
            public string Duration { get; set; }
            public override string GetInfo()
            {
                return $"{Type}: {Title} = Duration: {Duration}";
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var books = new List<Books>
            {
                new Books { Type = "Book", Title = "The Great Gatsby", Author = "F. Scott Fitzgerald" },
                new Magazine { Type = "Magzine", Title = "Tech Today", IssueNumber = 12 },
                new Textbook { Type = "Textbook", Title = "Calculus 101", Subject = "Mathematics" },
                new Ebooks { Type = "Ebook", Title = "C# Programming", FileSize = "2MB" },
                new Audiobooks { Type = "Audiobook", Title = "The Alchemist", Duration = "5 hours" }
            };
            
            string bookInfo = string.Empty;
            foreach (var book in books)
            {
                bookInfo += book.GetInfo() + Environment.NewLine;
            }

            MessageBox.Show(bookInfo, "Book Information");

        }
    }
}

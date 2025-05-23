using Microsoft.VisualStudio.TestTools.UnitTesting;
namespace lab3
{
    public class Book
    {
        [TestMethod]
        [ExpectedException (typeof (ArgumentNullException))]
        public void TestBookCreation()
        {
            Book book = new Book { Title = "C# Programming", Author = "John Smith" };
            Assert.AreEqual("C# Programming", book.Title);
            Assert.AreEqual("John Smith", book.Author);
        }


        private string _title = string.Empty;
        private string _author = string.Empty;

        public string Title
        {
            get => _title;
            set => _title = string.IsNullOrWhiteSpace(value)
                ? throw new ArgumentException("Title cannot be empty.")
                : value;
        }

        public string Author
        {
            get => _author;
            set => _author = string.IsNullOrWhiteSpace(value)
                ? throw new ArgumentException("Author cannot be empty.")
                : value;
        }

        public virtual string GetInfo()
        {
            return $"{Title} by {Author}";
        }
    }

    public class Magazine : Book
    {
        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void TestMagazineCreation()
        {
            Magazine magazine = new Magazine { Title = "Tech Weekly", Author = "Jane Doe", IssueNumber = 12 };
            Assert.AreEqual("Tech Weekly", magazine.Title);
            Assert.AreEqual("Jane Doe", magazine.Author);
            Assert.AreEqual(12, magazine.IssueNumber);
        }


        private int _issueNumber;

        public int IssueNumber
        {
            get => _issueNumber;
            set => _issueNumber = value < 0
                ? throw new ArgumentException("Issue number cannot be negative.")
                : value;
        }

        public override string GetInfo()
        {
            return $"{Title} by {Author}, Issue: {IssueNumber}";
        }
    }

    public class EBook : Book
    {
        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void TestEBookCreation()
        {
            EBook ebook = new EBook { Title = "Learn C#", Author = "Mark Jones", FileSize = "4MB" };
            Assert.AreEqual("Learn C#", ebook.Title);
            Assert.AreEqual("Mark Jones", ebook.Author);
            Assert.AreEqual("4MB", ebook.FileSize);
        }

        private string _fileSize = string.Empty;

        public string FileSize
        {
            get => _fileSize;
            set => _fileSize = string.IsNullOrWhiteSpace(value)
                ? throw new ArgumentException("File size cannot be empty.")
                : value;
        }

        public override string GetInfo()
        {
            return $"{Title} by {Author}, File Size: {FileSize}";
        }
    }

    public partial class Form1 : Form
    {
        private readonly List<Book> books = new List<Book>();

        public Form1()
        {
            InitializeComponent();
            books.Add(new Book
            {
                Title = "Basic Programming",
                Author = "Jane Smith"
            });

            books.Add(new Magazine
            {
                Title = "Tech Weekly",
                Author = "John Doe",
                IssueNumber = 45
            });

            books.Add(new EBook
            {
                Title = "Learn C# in 24 Hours",
                Author = "Alex Johnson",
                FileSize = "2.5MB"
            });
        }

        private void buttonShow_Click(object sender, EventArgs e)
        {
            string message = string.Join(Environment.NewLine, books.Select(b => b.GetInfo()));

            MessageBox.Show(message, "All Books");
        }
    }
}
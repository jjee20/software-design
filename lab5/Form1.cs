namespace lab5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        public class Author
        {
            public int AuthorID { get; set; }
            public string Name { get; set; }

            public virtual ICollection<Book> Books { get; set; }
        }

        public class Book
        {
            public int BookID { get; set; }
            public string Title { get; set; }
            public int AuthorID { get; set; }
            public virtual Author Author { get; set; }

        }

        private void btnAddBook_Click(object sender, EventArgs e)
        {

        }

        public void AddAuthorWithBook(string authorName, string bookTitle)
        {
            BookstoreContext bookstoreContext = new();
            using BookstoreContext context = bookstoreContext;
            //Create a new author
            var author = new Author { Name = authorName };
            //Create a new book and associate it with the author
            var book = new Book { Title = bookTitle, Author = author };

            context.Authors.Add(author);
            context.Books.Add(book);
            context.SaveChanges();
        }

        public List<string> GetBooksWithAuthors()
        {
            using (BookstoreContext context = new BookstoreContext())
            {
                //Use Entity Framework's Include method to load authors with books
                var booksWithAuthors = context.Books
                    .Include(b => b.Author)
                    .Select(b => $"{b.Title} by {b.Author.Name}")
                    .ToList();

                return booksWithAuthors;

            }
        }

        private void btnShowBooks_Click(object sender, EventArgs e)
        {
            var books = GetBooksWithAuthors();
            listBoxBooks.DataSource = books;
        }

        public void UpdateBookAndAuthor(int bookId, string newTitle, string newAuthorName)
        {
            BookstoreContext bookstoreContext = new();
            using var context = bookstoreContext;
            var book = context.Books.Include(b => b.Author).FirstOrDefault(b => b.BookID == bookId);

            if (book != null)
            {
                book.Title = newTitle;
                book.Author.Name = newAuthorName;
                context.SaveChanges();
            }
        }

        private void btnUpdateBook_Click(object sender, EventArgs e)
        {
            int bookId = int.Parse(txtBookID.Text);
            UpdateBookAndAuthor(bookId, txtBookTitle.Text, txtAuthorName.Text);
            MessageBox.Show("Book and Auhtor updated successfully.");
        }
    }
}

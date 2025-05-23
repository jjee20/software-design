using lab3;

namespace lab4.Tests
{
    [TestClass]
    public class BookTests
    {
        [TestMethod]
        public void TestBookCreation_EmptyTitle_ShouldThrowException()
        {
            Assert.ThrowsException<ArgumentException>(() =>
                new Book { Title = "", Author = "John Smith" });
        }

        [TestMethod]
        public void TestBookCreation_EmptyAuthor_ShouldThrowException()
        {
            Assert.ThrowsException<ArgumentException>(() =>
                new Book { Title = "C# Programming", Author = "" });
        }

        [TestMethod]
        public void TestMagazineCreation_NegativeIssueNumber_ShouldThrowException()
        {
            Assert.ThrowsException<ArgumentException>(() =>
                new Magazine { Title = "Tech Weekly", Author = "Jane Doe", IssueNumber = -1 });
        }

        [TestMethod]
        public void TestEbookCreation_EmptyFileFormat_ShouldThrowException()
        {
            Assert.ThrowsException<ArgumentException>(() =>
                new EBook { Title = "C# Guide", Author = "Alice Brown", FileSize = "" });
        }
    }
}

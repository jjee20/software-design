using Microsoft.VisualStudio.TestTools.UnitTesting;
using lab3;
using System;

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
                new Ebook { Title = "C# Guide", Author = "Alice Brown", FileFormat = "" });
        }

        [TestMethod]
        public void TestTextbookCreation_EmptySubject_ShouldThrowException()
        {
            Assert.ThrowsException<ArgumentException>(() =>
                new Textbook { Title = "Physics 101", Author = "Dr. Richard", Subject = "" });
        }

        [TestMethod]
        public void TestAudioBookCreation_EmptyNarrator_ShouldThrowException()
        {
            Assert.ThrowsException<ArgumentException>(() =>
                new AudioBook { Title = "Learn C#", Author = "Mike Ross", Narrator = "", Duration = 10.5 });
        }

        [TestMethod]
        public void TestAudioBookCreation_NegativeDuration_ShouldThrowException()
        {
            Assert.ThrowsException<ArgumentException>(() =>
                new AudioBook { Title = "Learn C#", Author = "Mike Ross", Narrator = "James Dean", Duration = -5 });
        }
    }
}

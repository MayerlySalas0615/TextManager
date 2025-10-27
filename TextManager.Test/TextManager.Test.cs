using System.Text.RegularExpressions;
using Xunit;
using Moq;
using Match = System.Text.RegularExpressions.Match;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.VisualBasic;

namespace TextManager.Test
{
    public class TextManagerTest
    {
        TextManager TextManagerGlobal;
        ILogger<TextManager> loggerTextManager;

        public TextManagerTest()
        {
            var mock = new Mock<ILogger<TextManager>>();
            loggerTextManager = mock.Object;
            TextManagerGlobal = new TextManager("hola hola desde xunit", loggerTextManager);
        }

        [Theory]
        [InlineData("Hola mundo", 2)]
        [InlineData("Hola mundo desde ", 3)]
        public void CountWords_(string text, int expected)
        {
            // Arrange
            TextManager textManager = new TextManager(text, loggerTextManager);

            // Act
            var wordCount = textManager.CountWords();

            // Assert
            Assert.True(wordCount > 1);
            Assert.Equal(expected, wordCount);
        }

         [Theory]
        [ClassData(typeof(TextManagerClassData))]
        public void CountWords_ClassData(string text, int expected)
        {
            // Arrange
            TextManager textManager = new TextManager(text, loggerTextManager);

            // Act
            var wordCount = textManager.CountWords();

            // Assert
            Assert.True(wordCount > 1);
            Assert.Equal(expected, wordCount);
        }

        [Fact]
        public void CountWords_NotZero()
        {
            // Arrange
            string testText = "Text";
            TextManager textManager = new TextManager(testText, loggerTextManager);

            // Act
            int wordCount = textManager.CountWords();

            // Assert
            Assert.NotEqual(0, wordCount);
        }

         [Fact]
        public void CountWords_NotZero_Mock()
        {
            // Arrange
            var mockTextManager = new Mock<TextManager>("Text", loggerTextManager);
            mockTextManager.Setup(tm => tm.CountWords()).Returns(1);

            // Act
            int wordCount = mockTextManager.Object.CountWords();

            // Assert
            Assert.NotEqual(0, wordCount);       
        }

        [Fact]
        public void FindWord_WordExists_ReturnsTrue()
        {
            // Arrange
            // var testText = "hola hola desde xunit";
            // TextManager textManager = new TextManager(testText);


            // Act
            // var wordFound = textManager.FindWord("hola", true);
            var wordFound = TextManagerGlobal.FindWord("hola", true);

            // Assert
            Assert.NotEmpty(wordFound);
            Assert.Contains(0, wordFound);
            Assert.Contains(5, wordFound);
        }

        [Fact]
        public void FindWord_WordDoesNotExist_ReturnsEmptyList()
        {
            // Arrange
            // var testText = "hola hola desde xunit";
            // TextManager textManager = new TextManager(testText);

            // Act
            var wordFound = TextManagerGlobal.FindWord("adios", true);

            // Assert
            Assert.Empty(wordFound);
        }

        [Fact(Skip="Esta prueba se omite por ahora")]
        public void FindExactWord()
        {
            // Arrange
            // var testText = "hola hola desde xunit";
            // TextManager textManager = new TextManager(testText);

            // Act
            var wordFound = TextManagerGlobal.FindExactWord("mundo", true);

            // Assert
            Assert.IsType<List<System.Text.RegularExpressions.Match>>(wordFound);
        }

        [Fact]
        public void FindExactWord_Exception()
        {
            // Arrange
            // var testText = "hola hola desde xunit";
            // TextManager textManager = new TextManager(testText);

            // Act & Assert
            Assert.ThrowsAny<Exception>(() => TextManagerGlobal.FindExactWord(null!, true));
        }


    }
}
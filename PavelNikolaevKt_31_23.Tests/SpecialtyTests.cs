using PavelNikolaevKt_31_23.Models;
using Xunit;

namespace PavelNikolaevKt_31_23.Tests
{
    public class SpecialtyTests
    {
        [Theory]
        [InlineData("09.02.07", true)]  // Корректный код
        [InlineData("38.02.01", true)]  // Корректный код
        [InlineData("09.03.011", false)] // Три цифры в конце
        [InlineData("09-02-07", false)]  // Дефисы
        [InlineData("", false)]          // Пустая строка
        public void IsValidCode_VariousCodes_ExpectedResults(string code, bool expected)
        {
            // Arrange
            var specialty = new Specialty { Code = code };

            // Act
            var result = specialty.IsValidCode();

            // Assert
            Assert.Equal(expected, result);
        }
    }
}

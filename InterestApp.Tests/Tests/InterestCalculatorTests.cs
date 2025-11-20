using LW7_8;
using System.Collections;
using Xunit;

namespace InterestApp.Tests
{
    public class InterestCalculatorTests
    {
        // =============================================
        // 1. Тест із атрибутом [Fact] - конкретний випадок
        // =============================================
        [Fact]
        public void CalculateInterest_WithValidParameters_ReturnsCorrectResult()
        {
            // Arrange
            var calculator = new InterestCalculator();
            decimal amount = 1000m;
            decimal rate = 10m;
            int years = 2;

            // Act
            decimal result = calculator.CalculateInterest(amount, rate, years);

            // Assert - перевірка значень (Equality)
            decimal expected = 1210m;
            Assert.Equal(expected, result);
        }

        // =============================================
        // 2. Тести із атрибутом [Theory] та [InlineData]
        // =============================================
        [Theory]
        [InlineData(1000, 5, 1, 1050)]    // Прості випадки
        [InlineData(2000, 10, 2, 2420)]
        [InlineData(500, 0, 3, 500)]      // Нульова ставка
        public void CalculateInterest_WithVariousData_ReturnsCorrectResults(
            decimal amount, decimal rate, int years, decimal expected)
        {
            // Arrange
            var calculator = new InterestCalculator();

            // Act
            decimal result = calculator.CalculateInterest(amount, rate, years);

            // Assert - перевірка значень (Equality)
            Assert.Equal(expected, result);
        }

        [Theory]
        [InlineData(-100, 5, 2)]    // Негативна сума
        [InlineData(1000, -5, 2)]   // Негативна ставка
        [InlineData(1000, 5, 0)]    // Нуль років
        public void CalculateInterest_WithInvalidParameters_ThrowsArgumentException(
            decimal amount, decimal rate, int years)
        {
            // Arrange
            var calculator = new InterestCalculator();

            // Act & Assert - перевірка винятків
            Assert.Throws<ArgumentException>(() =>
                calculator.CalculateInterest(amount, rate, years));
        }

        // =============================================
        // 3. Тести із атрибутом [MemberData]
        // =============================================
        public static IEnumerable<object[]> ValidCalculationData =>
            new List<object[]>
            {
                new object[] { 1000m, 8m, 3, 1259.71m },
                new object[] { 1500m, 6m, 5, 2007.34m }
            };

        public static IEnumerable<object[]> ThresholdTestData =>
            new List<object[]>
            {
                new object[] { 1000m, 5m, 5, 1200m, true },  // Перевищує поріг
                new object[] { 500m, 3m, 2, 600m, false }    // Не перевищує поріг
            };

        [Theory]
        [MemberData(nameof(ValidCalculationData))]
        public void CalculateInterest_WithMemberData_ReturnsCorrectResults(
            decimal amount, decimal rate, int years, decimal expected)
        {
            // Arrange
            var calculator = new InterestCalculator();

            // Act
            decimal result = calculator.CalculateInterest(amount, rate, years);

            // Assert - перевірка значень
            Assert.Equal(expected, result);
        }

        [Theory]
        [MemberData(nameof(ThresholdTestData))]
        public void ExceedsThreshold_WithMemberData_ReturnsCorrectBoolean(
            decimal amount, decimal rate, int years, decimal threshold, bool expected)
        {
            // Arrange
            var calculator = new InterestCalculator();

            // Act
            bool result = calculator.ExceedsThreshold(amount, rate, years, threshold);

            // Assert - перевірка булевих умов
            Assert.Equal(expected, result);
        }

        // =============================================
        // 4. Тести із атрибутом [ClassData]
        // =============================================
        [Theory]
        [ClassData(typeof(RangeTestData))]
        public void CalculateInterest_ResultInExpectedRange_ReturnsTrue(
            decimal amount, decimal rate, int years, decimal minRange, decimal maxRange)
        {
            // Arrange
            var calculator = new InterestCalculator();

            // Act
            decimal result = calculator.CalculateInterest(amount, rate, years);

            // Assert - перевірка діапазонів
            Assert.InRange(result, minRange, maxRange);
        }

        [Theory]
        [ClassData(typeof(StringTestData))]
        public void GetCalculationInfo_WithVariousData_ReturnsCorrectString(
            decimal amount, decimal rate, int years, string expectedSubstring)
        {
            // Arrange
            var calculator = new InterestCalculator();

            // Act
            string result = calculator.GetCalculationInfo(amount, rate, years);

            // Assert - перевірка рядків
            Assert.Contains(expectedSubstring, result);
        }

        // =============================================
        // ДОДАТКОВІ ТЕСТИ ДЛЯ РІЗНИХ КАТЕГОРІЙ АСЕРТІВ
        // =============================================

        // Перевірка референсів
        [Fact]
        public void GetSameInstance_ReturnsSameReference()
        {
            // Arrange
            var calculator = new InterestCalculator();

            // Act
            var sameInstance = calculator.GetSameInstance();

            // Assert - перевірка референсів
            Assert.Same(calculator, sameInstance);
        }

        [Fact]
        public void GetNewInstance_ReturnsDifferentReference()
        {
            // Arrange
            var calculator = new InterestCalculator();

            // Act
            var newInstance = calculator.GetNewInstance();

            // Assert - перевірка референсів
            Assert.NotSame(calculator, newInstance);
        }

        // Перевірка булевих умов
        [Fact]
        public void ExceedsThreshold_WhenResultGreater_ReturnsTrue()
        {
            // Arrange
            var calculator = new InterestCalculator();

            // Act
            bool result = calculator.ExceedsThreshold(1000, 10, 3, 1300);

            // Assert - перевірка булевих умов
            Assert.True(result);
        }

        [Fact]
        public void ExceedsThreshold_WhenResultLess_ReturnsFalse()
        {
            // Arrange
            var calculator = new InterestCalculator();

            // Act
            bool result = calculator.ExceedsThreshold(1000, 5, 1, 1100);

            // Assert - перевірка булевих умов
            Assert.False(result);
        }
    }

    // =============================================
    // КЛАСИ ДЛЯ ClassData
    // =============================================

    public class RangeTestData : IEnumerable<object[]>
    {
        public IEnumerator<object[]> GetEnumerator()
        {
            yield return new object[] { 1000m, 5m, 2, 1100m, 1110m };
            yield return new object[] { 500m, 10m, 3, 665m, 667m };
            yield return new object[] { 2000m, 7.5m, 4, 2670m, 2680m };
        }

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }

    public class StringTestData : IEnumerable<object[]>
    {
        public IEnumerator<object[]> GetEnumerator()
        {
            // ВИПРАВЛЕНО: використовуємо КРАПКУ замість КОМИ
            yield return new object[] { 1000m, 5m, 2, "1102.50" };  // Крапка!
            yield return new object[] { -100m, 5m, 2, "Помилка" };
            yield return new object[] { 500m, 10m, 1, "550.0" };    // Крапка!
        }

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }
}
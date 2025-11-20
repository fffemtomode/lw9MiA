using System;
using System.Globalization;

namespace LW7_8
{
    public class InterestCalculator
    {
        /// <summary>
        /// Розраховує суму з відсотками за вказаний період
        /// </summary>
        public decimal CalculateInterest(decimal amount, decimal rate, int years)
        {
            // Перевірка вхідних параметрів
            if (amount <= 0)
                throw new ArgumentException("Сума має бути більше 0", nameof(amount));

            if (rate < 0)
                throw new ArgumentException("Процентна ставка не може бути від'ємною", nameof(rate));

            if (years <= 0)
                throw new ArgumentException("Кількість років має бути більше 0", nameof(years));

            // Розрахунок складеного відсотка
            decimal multiplier = (decimal)Math.Pow(1 + (double)rate / 100, years);
            decimal result = amount * multiplier;

            return Math.Round(result, 2);
        }

        /// <summary>
        /// Формує рядок з інформацією про розрахунок
        /// </summary>
        public string GetCalculationInfo(decimal amount, decimal rate, int years)
        {
            try
            {
                decimal result = CalculateInterest(amount, rate, years);
                // Використовуємо InvariantCulture для завжди однакового формату
                return $"Початкова сума: {amount}, Ставка: {rate}%, Роки: {years} -> Результат: {result.ToString(CultureInfo.InvariantCulture)}";
            }
            catch (ArgumentException ex)
            {
                return $"Помилка розрахунку: {ex.Message}";
            }
        }

        /// <summary>
        /// Перевіряє чи результат перевищує вказаний поріг
        /// </summary>
        public bool ExceedsThreshold(decimal amount, decimal rate, int years, decimal threshold)
        {
            decimal result = CalculateInterest(amount, rate, years);
            return result > threshold;
        }

        /// <summary>
        /// Повертає той самий екземпляр калькулятора
        /// </summary>
        public InterestCalculator GetSameInstance()
        {
            return this;
        }

        /// <summary>
        /// Повертає новий екземпляр калькулятора
        /// </summary>
        public InterestCalculator GetNewInstance()
        {
            return new InterestCalculator();
        }
    }
}
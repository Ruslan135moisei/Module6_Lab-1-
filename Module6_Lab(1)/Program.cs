using System;
namespace TravelShippingStrategy
{
    public interface IShippingStrategy
    {
        decimal CalculateShippingCost(decimal weightKg, decimal distanceKm);
        string Name { get; }
    }
    public class StandardShippingStrategy : IShippingStrategy
    {
        public string Name => "Standard";
        public decimal CalculateShippingCost(decimal weightKg, decimal distanceKm)
        {
            return weightKg * 0.5m + distanceKm * 0.1m;
        }
    }
    public class ExpressShippingStrategy : IShippingStrategy
    {
        public string Name => "Express";
        public decimal CalculateShippingCost(decimal weightKg, decimal distanceKm)
        {
            return (weightKg * 0.75m + distanceKm * 0.2m) + 10m;
        }
    }
    public class InternationalShippingStrategy : IShippingStrategy
    {
        public string Name => "International";
        public decimal CalculateShippingCost(decimal weightKg, decimal distanceKm)
        {
            return weightKg * 1.0m + distanceKm * 0.5m + 15m;
        }
    }
    public class NightShippingStrategy : IShippingStrategy
    {
        private readonly decimal _surcharge;
        public string Name => "Night";
        public NightShippingStrategy(decimal surcharge = 20m)
        {
            _surcharge = surcharge;
        }

        public decimal CalculateShippingCost(decimal weightKg, decimal distanceKm)
        {
            return weightKg * 0.6m + distanceKm * 0.15m + _surcharge;
        }
    }
    public class DeliveryContext
    {
        private IShippingStrategy _strategy;
        public void SetShippingStrategy(IShippingStrategy strategy) => _strategy = strategy;

        public decimal CalculateCost(decimal weightKg, decimal distanceKm)
        {
            if (_strategy == null) throw new InvalidOperationException("Стратегия доставки не установлена.");
            return _strategy.CalculateShippingCost(weightKg, distanceKm);
        }
    }
    class Program
    {
        static void Main()
        {
            var ctx = new DeliveryContext();
            Console.WriteLine("Выберите стратегию доставки:");
            Console.WriteLine("1 - Standard");
            Console.WriteLine("2 - Express");
            Console.WriteLine("3 - International");
            Console.WriteLine("4 - Night (ночная доставка)");
            Console.Write("Ваш выбор: ");
            var choice = Console.ReadLine();
            switch (choice)
            {
                case "1": ctx.SetShippingStrategy(new StandardShippingStrategy()); break;
                case "2": ctx.SetShippingStrategy(new ExpressShippingStrategy()); break;
                case "3": ctx.SetShippingStrategy(new InternationalShippingStrategy()); break;
                case "4":
                    Console.Write("Введите надбавку за ночную доставку (Enter для 20): ");
                    var s = Console.ReadLine();
                    if (decimal.TryParse(s, out var surcharge)) ctx.SetShippingStrategy(new NightShippingStrategy(surcharge));
                    else ctx.SetShippingStrategy(new NightShippingStrategy());
                    break;
                default:
                    Console.WriteLine("Неверный выбор. Выход.");
                    return;
            }
            var weight = ReadDecimal("Введите вес посылки (кг): ");
            var distance = ReadDecimal("Введите расстояние доставки (км): ");
            if (weight < 0 || distance < 0)
            {
                Console.WriteLine("Ошибка: вес и расстояние должны быть неотрицательными.");
                return;
            }
            var cost = ctx.CalculateCost(weight, distance);
            Console.WriteLine($"Стоимость доставки: {cost:F2} $");
        }
        static decimal ReadDecimal(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                var s = Console.ReadLine();
                if (decimal.TryParse(s, out var v)) return v;
                Console.WriteLine("Некорректный ввод. Попробуйте ещё раз.");
            }
        }
    }
}
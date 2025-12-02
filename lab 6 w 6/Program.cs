using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;


namespace Lab6_V6
{
    // ВЛАСНИЙ ДЕЛЕГАТ ДЛЯ ОПЕРАЦІЙ ІЗ СУМОЮ ЗАМОВЛЕННЯ
    public delegate decimal OrderOperation(decimal amount);

    // Клас замовлення
    public class Order
    {
        public int Id { get; }
        public decimal Amount { get; }
        public string Status { get; }

        public Order(int id, decimal amount, string status)
        {
            if (amount < 0)
                throw new ArgumentOutOfRangeException(nameof(amount), "Сума замовлення не може бути від’ємною.");

            if (string.IsNullOrWhiteSpace(status))
                throw new ArgumentException("Статус не може бути порожнім.", nameof(status));

            Id = id;
            Amount = amount;
            Status = status;
        }

        public override string ToString()
        {
            return $"Order #{Id}: {Amount:0.00} ({Status})";
        }
    }

    internal class Program
    {
        private static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            Console.WriteLine("Лабораторна робота №6 – Лямбда-вирази, анонімні функції та делегати");
            Console.WriteLine("Виконав: Крупка Іван Олександрович, група ІПЗ 3/2");
            Console.WriteLine(new string('=', 80));

            // 1) Колекція замовлень
            var orders = new List<Order>
            {
                new Order(1, 1200m, "Completed"),
                new Order(2,  500m, "Pending"),
                new Order(3, 2500m, "Completed"),
                new Order(4,  150m, "Cancelled"),
                new Order(5,  800m, "Pending"),
                new Order(6, 3000m, "Completed")
            };

            Console.WriteLine("Початковий список замовлень:");
            foreach (var o in orders)
                Console.WriteLine($" - {o}");

            Console.WriteLine(new string('-', 80));

            // 2) Власний делегат + анонімний метод + лямбда

            // Анонімний метод: додає ПДВ 20%
            // Тип делегата: OrderOperation
            OrderOperation addVat = delegate (decimal amount)
            {
                return amount * 1.20m;
            };

            // Лямбда-вираз: застосувати знижку 5%
            // Тип делегата: OrderOperation
            OrderOperation applyDiscount = amount => amount * 0.95m;

            decimal sampleAmount = 1000m;
            Console.WriteLine("Приклад роботи власного делегата OrderOperation:");
            Console.WriteLine($"  Базова сума: {sampleAmount:0.00}");
            Console.WriteLine($"  З ПДВ 20%  : {addVat(sampleAmount):0.00}");
            Console.WriteLine($"  Зі знижкою 5%: {applyDiscount(sampleAmount):0.00}");

            Console.WriteLine(new string('-', 80));

            // 3) Вбудовані делегати Predicate<>, Func<>, Action<>

            // Predicate<Order> – перевірка Pending
            Predicate<Order> isPending = o =>
                o.Status.Equals("Pending", StringComparison.OrdinalIgnoreCase);

            // Func<Order, bool> – перевірка Completed
            Func<Order, bool> isCompleted = o =>
                o.Status.Equals("Completed", StringComparison.OrdinalIgnoreCase);

            // Action<Order> – вивід замовлення
            Action<Order> printOrder = o =>
                Console.WriteLine($"Id={o.Id}, Сума={o.Amount:0.00}, Статус={o.Status}");

            Console.WriteLine("Вивід усіх замовлень через Action<Order>:");
            orders.ForEach(printOrder);

            Console.WriteLine(new string('-', 80));

            // 4) LINQ-операції

            // Загальна сума виконаних замовлень (Completed)
            var completedOrders = orders.Where(o => isCompleted(o));
            decimal totalCompleted = completedOrders.Sum(o => o.Amount);
            Console.WriteLine($"Загальна сума виконаних замовлень (Completed): {totalCompleted:0.00}");

            // Кількість Pending
            int pendingCount = orders.Count(o => isPending(o));
            Console.WriteLine($"Кількість замовлень зі статусом Pending: {pendingCount}");

            Console.WriteLine(new string('-', 80));

            // Сортування за сумою
            var sortedByAmount = orders.OrderBy(o => o.Amount).ToList();
            Console.WriteLine("Замовлення, відсортовані за сумою (зростання):");
            sortedByAmount.ForEach(printOrder);

            Console.WriteLine(new string('-', 80));

            // Aggregate: загальна сума всіх замовлень
            decimal totalViaAggregate = orders.Aggregate(
                0m,
                (acc, o) => acc + o.Amount
            );
            Console.WriteLine($"Загальна сума всіх замовлень (через Aggregate): {totalViaAggregate:0.00}");

            Console.WriteLine(new string('-', 80));

            // Select: форматований текст
            Func<Order, string> formatOrder = o =>
                $"#{o.Id}: {o.Amount:0.00} [{o.Status}]";

            var formatted = orders
                .OrderByDescending(o => o.Amount)
                .Select(formatOrder)
                .ToList();

            Console.WriteLine("Форматований список замовлень (Select + Func<Order,string>):");
            formatted.ForEach(s => Console.WriteLine("  " + s));

            Console.WriteLine(new string('-', 80));

            // 5) Комбінований делегат (multicast) на Action<decimal>

            Action<decimal> info1 = a =>
                Console.WriteLine($"[Info1] Сума: {a:0.00}");

            Action<decimal> info2 = a =>
                Console.WriteLine($"[Info2] Подвоєна сума: {(a * 2):0.00}");

            Action<decimal> combinedInfo = info1 + info2;

            Console.WriteLine("Приклад комбінованого делегата Action<decimal>:");
            combinedInfo(500m);

            Console.WriteLine(new string('=', 80));
            Console.WriteLine("Натисніть будь-яку клавішу, щоб завершити...");
            Console.ReadKey();
        }
    }
}

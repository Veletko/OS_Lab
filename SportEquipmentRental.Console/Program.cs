using SportEquipmentRental.Models;
using SportEquipmentRental.Services;
using SportEquipmentRental.Stubs;

namespace SportEquipmentRental.ConsoleUi;

internal static class Program
{
    private static readonly (string Key, string Title)[] Categories =
    [
        ("Skis", "лыжи (Skis)"),
        ("Snowboard", "сноуборд (Snowboard)"),
        ("Bicycle", "велосипед (Bicycle)"),
        ("Tent", "палатка (Tent)"),
        ("Kayak", "каяк (Kayak)")
    ];

    private static readonly (string Key, string Title)[] Seasons =
    [
        ("OffPeak", "несезон (OffPeak)"),
        ("Regular", "обычный (Regular)"),
        ("Peak", "пик / праздники (Peak)")
    ];

    public static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.InputEncoding = System.Text.Encoding.UTF8;

        var calculator = new EquipmentRentalCalculator(
            new FixedSetupService(),
            new SimpleInsuranceCalculator(100m),
            new FixedDepositService());

        Console.WriteLine("=== Расчёт стоимости аренды спортинвентаря ===");
        Console.WriteLine("Используются те же правила и заглушки, что и в проекте (FixedSetupService, страховка 100, залог Premium 5000).");
        Console.WriteLine("Пустой ввод на шаге «категория» — выход.");
        Console.WriteLine();

        while (true)
        {
            try
            {
                var order = ReadOrder();
                var quote = calculator.CalculateRentalCost(order);
                PrintQuote(quote);
            }
            catch (OperationCanceledException)
            {
                Console.WriteLine("Выход.");
                return;
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }

            Console.WriteLine();
            Console.WriteLine("Enter — новый расчёт…");
            Console.ReadLine();
            Console.WriteLine();
        }
    }

    private static RentalOrder ReadOrder()
    {
        Console.WriteLine("Категория инвентаря:");
        for (var i = 0; i < Categories.Length; i++)
            Console.WriteLine($"  {i + 1}) {Categories[i].Title}");
        var catLine = Console.ReadLine()?.Trim() ?? "";
        if (string.IsNullOrEmpty(catLine))
            throw new OperationCanceledException();
        if (!int.TryParse(catLine, out var catIdx) || catIdx < 1 || catIdx > Categories.Length)
            throw new ArgumentException("Выберите номер категории из списка.");
        var category = Categories[catIdx - 1].Key;

        var hours = ReadInt("Срок аренды, часы (2–720): ", h => h is >= 2 and <= 720, "нужно целое от 2 до 720");
        var quantity = ReadInt("Количество единиц (1–10): ", q => q is >= 1 and <= 10, "нужно целое от 1 до 10");

        Console.WriteLine("Уровень оборудования: 1) Basic (эконом)  2) Standard  3) Premium (залог через внешнюю систему)");
        var gradeLine = Console.ReadLine()?.Trim() ?? "";
        if (!int.TryParse(gradeLine, out var g) || g is < 1 or > 3)
            throw new ArgumentException("Выберите 1, 2 или 3.");
        var grade = g switch { 1 => EquipmentGrade.Basic, 2 => EquipmentGrade.Standard, _ => EquipmentGrade.Premium };

        Console.WriteLine("Сезонный период:");
        for (var i = 0; i < Seasons.Length; i++)
            Console.WriteLine($"  {i + 1}) {Seasons[i].Title}");
        var seasonLine = Console.ReadLine()?.Trim() ?? "";
        if (!int.TryParse(seasonLine, out var sIdx) || sIdx < 1 || sIdx > Seasons.Length)
            throw new ArgumentException("Выберите номер сезона из списка.");
        var season = Seasons[sIdx - 1].Key;

        var requiresSetup = ReadYesNo("Нужен инструктаж / первичная настройка? (y/n): ");
        var requiresInsurance = ReadYesNo("Страховка от повреждений? (y/n): ");

        return new RentalOrder
        {
            Category = category,
            Hours = hours,
            Quantity = quantity,
            Grade = grade,
            Season = season,
            RequiresSetup = requiresSetup,
            RequiresInsurance = requiresInsurance
        };
    }

    private static int ReadInt(string prompt, Func<int, bool> valid, string hint)
    {
        while (true)
        {
            Console.Write(prompt);
            var line = Console.ReadLine()?.Trim() ?? "";
            if (int.TryParse(line, out var v) && valid(v))
                return v;
            Console.WriteLine($"  {hint}");
        }
    }

    private static bool ReadYesNo(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            var line = (Console.ReadLine() ?? "").Trim().ToLowerInvariant();
            if (line is "y" or "д" or "yes" or "да")
                return true;
            if (line is "n" or "н" or "no" or "нет")
                return false;
            Console.WriteLine("  Введите y или n.");
        }
    }

    private static void PrintQuote(RentalQuote q)
    {
        var rentalAndFees = q.TotalCost - q.DepositAmount;
        Console.WriteLine();
        Console.WriteLine("— Результат —");
        Console.WriteLine($"Без скидки (до скидки): {q.BaseCost:F2}");
        Console.WriteLine($"Скидка:               -{q.DiscountAmount:F2}");
        Console.WriteLine($"После скидки (аренда): {q.BaseCost - q.DiscountAmount:F2}");
        Console.WriteLine($"Настройка / инструктаж: {q.SetupFee:F2}");
        Console.WriteLine($"Страховка:             {q.InsuranceFee:F2}");
        Console.WriteLine($"Залог (Premium):       {q.DepositAmount:F2}");
        Console.WriteLine($"Аренда + услуги:       {rentalAndFees:F2}");
        Console.WriteLine($"Итого с залогом:       {q.TotalCost:F2}");
    }
}

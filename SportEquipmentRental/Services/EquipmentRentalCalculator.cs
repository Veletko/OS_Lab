using System;
using SportEquipmentRental.Interfaces;
using SportEquipmentRental.Models;

namespace SportEquipmentRental.Services
{
    /// <summary>
    /// Расчёт стоимости аренды спортивного снаряжения.
    /// </summary>
    public class EquipmentRentalCalculator
    {
        private readonly ISetupPriceService _setupService;
        private readonly IInsuranceCalculator _insuranceCalculator;
        private readonly IDepositService _depositService;

        public EquipmentRentalCalculator(
            ISetupPriceService setupService,
            IInsuranceCalculator insuranceCalculator,
            IDepositService depositService)
        {
            _setupService = setupService ?? throw new ArgumentNullException(nameof(setupService));
            _insuranceCalculator = insuranceCalculator ?? throw new ArgumentNullException(nameof(insuranceCalculator));
            _depositService = depositService ?? throw new ArgumentNullException(nameof(depositService));
        }

        /// <summary>
        /// Рассчитать стоимость по заказу: позиции в <see cref="RentalQuote"/>, итог в <see cref="RentalQuote.TotalCost"/>.
        /// </summary>
        public RentalQuote CalculateRentalCost(RentalOrder order)
        {
            if (order == null) throw new ArgumentNullException(nameof(order));
            if (order.Hours < 2 || order.Hours > 720)
                throw new ArgumentException("Срок аренды должен быть от 2 до 720 часов");
            if (order.Quantity < 1 || order.Quantity > 10)
                throw new ArgumentException("Количество единиц должно быть от 1 до 10");
            if (!IsValidCategory(order.Category))
                throw new ArgumentException("Недопустимая категория инвентаря");
            if (!IsValidSeason(order.Season))
                throw new ArgumentException("Недопустимый сезонный период");

            decimal baseRate = GetBaseRatePerHour(order.Category);
            decimal gradeCoeff = GetGradeCoefficient(order.Grade);
            decimal seasonCoeff = GetSeasonCoefficient(order.Season);
            decimal hourlyRate = baseRate * gradeCoeff * seasonCoeff;
            decimal baseCost = hourlyRate * order.Hours * order.Quantity;

            decimal discountCoeff = CalculateDiscountCoefficient(order.Hours);
            decimal discountedCost = baseCost * discountCoeff;
            decimal discountAmount = baseCost - discountedCost;

            decimal setupFee = 0;
            if (order.RequiresSetup && IsSetupApplicable(order.Category))
                setupFee = _setupService.GetSetupFee(order.Category);

            decimal insuranceFee = 0;
            if (order.RequiresInsurance)
                insuranceFee = _insuranceCalculator.CalculateInsurance(order.Category, order.Hours);

            decimal depositAmount = 0;
            if (order.Grade == EquipmentGrade.Premium)
                depositAmount = _depositService.GetDepositAmount(order.Category, GradeToString(order.Grade));

            decimal totalCost = discountedCost + setupFee + insuranceFee + depositAmount;

            return new RentalQuote
            {
                TotalCost = totalCost,
                BaseCost = baseCost,
                DiscountAmount = discountAmount,
                SetupFee = setupFee,
                InsuranceFee = insuranceFee,
                DepositAmount = depositAmount
            };
        }

        private static string GradeToString(EquipmentGrade grade) => grade.ToString();

        private decimal GetBaseRatePerHour(string category)
        {
            return category switch
            {
                "Skis" => 50m,
                "Snowboard" => 60m,
                "Kayak" => 40m,
                "Bicycle" => 30m,
                "Tent" => 20m,
                _ => throw new ArgumentException("Неизвестная категория")
            };
        }

        private static decimal GetGradeCoefficient(EquipmentGrade grade)
        {
            return grade switch
            {
                EquipmentGrade.Basic => 1.0m,
                EquipmentGrade.Standard => 1.5m,
                EquipmentGrade.Premium => 2.0m,
                _ => 1.0m
            };
        }

        private decimal GetSeasonCoefficient(string season)
        {
            return season switch
            {
                "OffPeak" => 0.8m,
                "Regular" => 1.0m,
                "Peak" => 1.2m,
                _ => throw new ArgumentException("Неизвестный сезон")
            };
        }

        private static decimal CalculateDiscountCoefficient(int hours)
        {
            if (hours < 24) return 1.0m;
            if (hours < 168) return 0.9m;
            return 0.8m;
        }

        private static bool IsSetupApplicable(string category)
        {
            return category is "Skis" or "Snowboard" or "Kayak";
        }

        private static bool IsValidCategory(string category)
        {
            return category is "Skis" or "Snowboard" or "Bicycle" or "Tent" or "Kayak";
        }

        private static bool IsValidSeason(string season)
        {
            return season is "OffPeak" or "Regular" or "Peak";
        }
    }
}

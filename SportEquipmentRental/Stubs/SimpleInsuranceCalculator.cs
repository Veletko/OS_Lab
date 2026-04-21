using SportEquipmentRental.Interfaces;

namespace SportEquipmentRental.Stubs
{
    /// <summary>
    /// Упрощённый калькулятор: фиксированный взнос или hours × ставка (например 0.5).
    /// </summary>
    public sealed class SimpleInsuranceCalculator : IInsuranceCalculator
    {
        private readonly bool _fixedFee;
        private readonly decimal _value;

        /// <summary>Константный размер страхового взноса (в тестах с моком обычно 100).</summary>
        public SimpleInsuranceCalculator(decimal fixedInsuranceFee)
        {
            _fixedFee = true;
            _value = fixedInsuranceFee;
        }

        /// <summary>Взнос = hours × rate (как в формулировке задания).</summary>
        public static SimpleInsuranceCalculator HoursTimes(decimal ratePerHour) =>
            new(ratePerHour, fixedFee: false);

        private SimpleInsuranceCalculator(decimal value, bool fixedFee)
        {
            _fixedFee = fixedFee;
            _value = value;
        }

        public decimal CalculateInsurance(string category, int hours) =>
            _fixedFee ? _value : hours * _value;
    }
}

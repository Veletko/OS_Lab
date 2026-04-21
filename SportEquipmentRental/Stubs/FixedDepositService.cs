using SportEquipmentRental.Interfaces;

namespace SportEquipmentRental.Stubs
{
    /// <summary>
    /// Залог только для уровня Premium (как в задании: 5000 для Premium, иначе 0).
    /// </summary>
    public sealed class FixedDepositService : IDepositService
    {
        private readonly decimal _premiumDeposit;

        public FixedDepositService(decimal premiumDeposit = 5000m)
        {
            _premiumDeposit = premiumDeposit;
        }

        public decimal GetDepositAmount(string category, string grade) =>
            string.Equals(grade, "Premium", StringComparison.OrdinalIgnoreCase)
                ? _premiumDeposit
                : 0m;
    }
}

using GloveBox.Models;

namespace GloveBox.ViewModels
{
    public class FuelRecordDisplayItem
    {
        public FuelRecord Record { get; }
        public string DateText { get; }
        public string DetailText { get; }
        public string TotalCostText { get; }
        public string? ReceiptImagePath { get; }
        public bool HasReceipt { get; }

        public FuelRecordDisplayItem(FuelRecord record, string unitKm, string unitL, string unitCurrency, System.Globalization.CultureInfo culture)
        {
            Record = record;
            DateText = record.Date.ToString("dd MMM yyyy", culture);
            DetailText = $"{record.Odometer:N0} {unitKm} · {record.Liters:F2} {unitL} · {record.PricePerLiter:F2} {unitCurrency}";
            TotalCostText = $"{record.TotalCost:F2} {unitCurrency}";
            ReceiptImagePath = record.ReceiptImagePath;
            HasReceipt = !string.IsNullOrEmpty(record.ReceiptImagePath);
        }
    }
}

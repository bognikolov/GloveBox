using GloveBox.Models;

namespace GloveBox.ViewModels
{
    public class RepairRecordDisplayItem
    {
        public RepairRecord Record { get; }
        public string DateText { get; }
        public string Description { get; }
        public string CostText { get; }
        public string? ReceiptImagePath { get; }
        public bool HasReceipt { get; }

        public RepairRecordDisplayItem(RepairRecord record, string unitCurrency, System.Globalization.CultureInfo culture)
        {
            Record = record;
            DateText = record.Date.ToString("dd MMM yyyy", culture);
            Description = record.Description;
            CostText = $"{record.Cost:F2} {unitCurrency}";
            ReceiptImagePath = record.ReceiptImagePath;
            HasReceipt = !string.IsNullOrEmpty(record.ReceiptImagePath);
        }
    }
}

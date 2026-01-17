public class StockLog
{
    public int Id { get; set; }
    public string MaterialNumber { get; set; }
    public string Description { get; set; }
    public decimal QuantityChange { get; set; }
    public string TransactionType { get; set; } // Contoh: "Goods Receipt"
    public DateTime TransactionDate { get; set; } = DateTime.Now;
    public string ReferenceNumber { get; set; } // Nomor PO
}
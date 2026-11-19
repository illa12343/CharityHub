namespace CharityHub.Models
{
    /// <summary>Один рядок вантажу, що надходить на склад: товар і кількість.</summary>
    public class ShipmentItem
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public decimal Quantity { get; set; }
    }
}

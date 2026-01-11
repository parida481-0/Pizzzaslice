// 🎯 [REPLACE] คัดลอกโค้ดนี้ไปวางทับไฟล์ OrderItem.cs
public class OrderItem
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal Discount { get; set; }
    public string Unit { get; set; } 

    public string Size { get; set; }
    public string Crust { get; set; }

    public decimal TotalPrice => (Quantity * UnitPrice) - Discount;
}
using System;

// ตรวจสอบให้แน่ใจว่า Namespace ของคุณคือ Pizzzaslice
namespace Pizzzaslice.Models
{
    // ✅ 1. พิมพ์เขียวสำหรับ "ของ 1 ชิ้นในตะกร้า" (ฉบับสมบูรณ์)
    public class CartItem
    {
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; } = 1; // กำหนดค่าเริ่มต้นตรงนี้ได้เลย
        public byte[] ImageBytes { get; set; }

        // --- สำหรับพิซซ่า ---
        public string Size { get; set; }
        public string Crust { get; set; }

        // --- [FIX] เพิ่ม Stock เข้ามา ---
        public int Stock { get; set; }

        // Property สำหรับคำนวณราคารวมของรายการนี้ (มีประโยชน์มาก)
        public decimal TotalPrice => Price * Quantity;

        // [IMPROVED] ปรับปรุงให้รองรับสินค้าที่ไม่มี Size/Crust
        public bool IsSameAs(CartItem other)
        {
            if (other == null) return false;

            // เช็คชื่อเป็นหลัก
            bool isSameBaseItem = this.Name == other.Name;

            // ถ้าเป็นสินค้าที่มีตัวเลือก (เช่น พิซซ่า) ให้เช็คตัวเลือกด้วย
            if (this.Size != null || this.Crust != null)
            {
                return isSameBaseItem && this.Size == other.Size && this.Crust == other.Crust;
            }

            // ถ้าเป็นสินค้าทั่วไป จะเช็คแค่ชื่อ
            return isSameBaseItem;
        }
    }

    // ✅ 2. พิมพ์เขียวสำหรับ "เหตุการณ์ตอนเพิ่มของ" (ถูกต้องแล้ว)
    public class ItemAddedToCartEventArgs : EventArgs
    {
        public CartItem Item { get; private set; }
        public ItemAddedToCartEventArgs(CartItem item) { this.Item = item; }
    }

    // ✅ 3. พิมพ์เขียวสำหรับ "ประเภทการกระทำในตะกร้า" (ถูกต้องแล้ว)
    public enum CartUpdateAction
    {
        Increase, // บวก
        Decrease, // ลบ
        Remove    // เอาออก
    }

    // ✅ 4. พิมพ์เขียวสำหรับ "เหตุการณ์ตอนกดปุ่มในตะกร้า" (ถูกต้องแล้ว)
    public class CartItemUpdateEventArgs : EventArgs
    {
        public CartItem Item { get; private set; }
        public CartUpdateAction Action { get; private set; }
        public CartItemUpdateEventArgs(CartItem item, CartUpdateAction action)
        {
            this.Item = item;
            this.Action = action;
        }
    }
}
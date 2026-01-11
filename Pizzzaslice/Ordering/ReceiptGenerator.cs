// 🎯 [REPLACE] คัดลอกโค้ดทั้งหมดนี้ไปวางทับไฟล์ ReceiptGenerator.cs
using PdfSharp.Drawing;
using PdfSharp.Pdf;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace Pizzzaslice.Ordering
{
    public static class ReceiptGenerator
    {
        // ✨ 1. อัปเดต Signature ของเมธอด (ลบ totalDiscount ออก)
        public static void Generate(
            string customerName,
            List<OrderItem> orderItems,
            decimal subTotalAfterDiscount, // ยอดก่อน VAT (หลังส่วนลด)
            decimal vatAmount,             // ยอด VAT
            decimal grandTotal,            // ยอดรวมสุทธิ
            DateTime orderDate)
        {
            PdfSharp.Fonts.GlobalFontSettings.FontResolver = new FontResolver();

            string receiptFileName = $"Receipt_{DateTime.Now:yyyyMMddHHmmss}.pdf";
            string receiptPath = Path.Combine(Path.GetTempPath(), receiptFileName);

            try
            {
                PdfDocument document = new PdfDocument();
                document.Info.Title = "ใบเสร็จรับเงิน Pizzaslice";
                PdfPage page = document.AddPage();
                XGraphics gfx = XGraphics.FromPdfPage(page);

                var fontTitle = new XFont("TH Sarabun New", 24, XFontStyleEx.Bold);
                var fontHeader = new XFont("TH Sarabun New", 16, XFontStyleEx.Bold);
                var fontBody = new XFont("TH Sarabun New", 14, XFontStyleEx.Regular);
                var fontBodyBold = new XFont("TH Sarabun New", 14, XFontStyleEx.Bold);

                double yPos = 60;
                double leftMargin = 50;
                double rightMargin = page.Width.Point - 50;

                gfx.DrawString("ใบเสร็จรับเงิน / Receipt", fontTitle, XBrushes.Black, new XRect(0, yPos, page.Width.Point, 0), XStringFormats.TopCenter);
                yPos += 40;
                gfx.DrawString("ร้าน Pizzaslice", fontHeader, XBrushes.Black, new XRect(leftMargin, yPos, 0, 0), XStringFormats.TopLeft);
                yPos += 20;
                gfx.DrawString($"วันที่: {orderDate:dd/MM/yyyy HH:mm:ss}", fontBody, XBrushes.Black, new XRect(leftMargin, yPos, 0, 0), XStringFormats.TopLeft);
                yPos += 20;
                gfx.DrawString($"สำหรับคุณ: {customerName}", fontBody, XBrushes.Black, new XRect(leftMargin, yPos, 0, 0), XStringFormats.TopLeft);
                yPos += 30;

                double columnItemX = leftMargin;
                double columnQuantityX = 350;
                double columnPriceX = 450;
                double columnTotalX = rightMargin;

                gfx.DrawString("รายการ", fontBodyBold, XBrushes.Black, new XRect(columnItemX, yPos, 0, 0), XStringFormats.TopLeft);
                gfx.DrawString("จำนวน", fontBodyBold, XBrushes.Black, new XRect(columnQuantityX, yPos, 0, 0), XStringFormats.TopRight);
                gfx.DrawString("ราคา", fontBodyBold, XBrushes.Black, new XRect(columnPriceX, yPos, 0, 0), XStringFormats.TopRight);
                gfx.DrawString("รวม", fontBodyBold, XBrushes.Black, new XRect(columnTotalX, yPos, 0, 0), XStringFormats.TopRight);
                yPos += 20;
                gfx.DrawLine(XPens.Black, leftMargin, yPos, rightMargin, yPos);
                yPos += 15;

                double itemColumnWidth = columnQuantityX - columnItemX - 10;

                foreach (var item in orderItems)
                {
                    string displayName = item.Name;
                    if (!string.IsNullOrEmpty(item.Size) && !string.IsNullOrEmpty(item.Crust))
                    {
                        displayName = $"{item.Name} ({item.Size}, {item.Crust})";
                    }

                    XRect itemRect = new XRect(columnItemX, yPos, itemColumnWidth, 0);
                    gfx.DrawString(displayName, fontBody, XBrushes.Black, itemRect, XStringFormats.TopLeft);

                    gfx.DrawString(item.Quantity.ToString(), fontBody, XBrushes.Black, new XRect(columnQuantityX, yPos, 0, 0), XStringFormats.TopRight);
                    gfx.DrawString(item.UnitPrice.ToString("N2"), fontBody, XBrushes.Black, new XRect(columnPriceX, yPos, 0, 0), XStringFormats.TopRight);
                    // item.TotalPrice คือยอด (ราคา*จำนวน)-ส่วนลด ซึ่งเป็นยอดก่อน VAT (ถูกต้อง)
                    gfx.DrawString(item.TotalPrice.ToString("N2"), fontBody, XBrushes.Black, new XRect(columnTotalX, yPos, 0, 0), XStringFormats.TopRight);

                    yPos += 20;
                }

                yPos += 10;
                gfx.DrawLine(XPens.Black, leftMargin, yPos, rightMargin, yPos);
                yPos += 20;

                double summaryLabelX = 350;

                // ✨ 2. [REMOVED] ลบส่วนที่คำนวณและแสดง "ยอดก่อนส่วนลด" และ "ส่วนลด" ออก

                // นี่คือยอด SubTotal (หลังส่วนลด)
                gfx.DrawString("ยอดรวม (ก่อน VAT)", fontBody, XBrushes.Black, new XRect(summaryLabelX, yPos, 0, 0), XStringFormats.TopLeft);
                gfx.DrawString(subTotalAfterDiscount.ToString("N2"), fontBody, XBrushes.Black, new XRect(rightMargin, yPos, 0, 0), XStringFormats.TopRight);
                yPos += 25;

                // บรรทัด VAT ที่เพิ่มเข้ามา
                gfx.DrawString("ภาษีมูลค่าเพิ่ม (7%)", fontBody, XBrushes.Black, new XRect(summaryLabelX, yPos, 0, 0), XStringFormats.TopLeft);
                gfx.DrawString(vatAmount.ToString("N2"), fontBody, XBrushes.Black, new XRect(rightMargin, yPos, 0, 0), XStringFormats.TopRight);
                yPos += 25;

                // ยอดสุทธิ (Grand Total)
                gfx.DrawString("ยอดสุทธิ", fontBodyBold, XBrushes.Black, new XRect(summaryLabelX, yPos, 0, 0), XStringFormats.TopLeft);
                gfx.DrawString(grandTotal.ToString("N2"), fontBodyBold, XBrushes.Black, new XRect(rightMargin, yPos, 0, 0), XStringFormats.TopRight);
                yPos += 40;


                gfx.DrawString("ขอบคุณที่ใช้บริการ", fontHeader, XBrushes.Black, new XRect(0, yPos, page.Width.Point, 0), XStringFormats.TopCenter);

                document.Save(receiptPath);
                Process.Start(new ProcessStartInfo(receiptPath) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"เกิดข้อผิดพลาดในการสร้างใบเสร็จ: {ex.Message}\n\n(ตรวจสอบว่าได้เพิ่มไฟล์ฟอนต์ลงในโฟลเดอร์ 'Fonts' และตั้งค่า 'Copy to Output Directory' แล้วหรือยัง)", "ข้อผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
// 🎯 [REPLACE] คัดลอกโค้ดนี้ไปทับไฟล์ FontResolver.cs ทั้งหมด
using PdfSharp.Fonts;
using System;
using System.IO;

namespace Pizzzaslice
{
    public class FontResolver : IFontResolver
    {
        // เมธอดนี้จะแปลงคำขอ (เช่น "TH Sarabun New", bold=true, italic=true)
        // ไปเป็น "ชื่อตรรกะ" (Logical Name)
        public FontResolverInfo ResolveTypeface(string familyName, bool isBold, bool isItalic)
        {
            // ตรวจสอบว่าใช่ฟอนต์ที่เราต้องการหรือไม่
            if (string.Equals(familyName, "TH Sarabun New", StringComparison.OrdinalIgnoreCase))
            {
                string faceName = "THSarabunNew";

                if (isBold && isItalic)
                    faceName += "-BoldItalic";
                else if (isBold)
                    faceName += "-Bold";
                else if (isItalic)
                    faceName += "-Italic";
                else
                    faceName += "-Regular";

                // คืนค่า "ชื่อตรรกะ" นี้ (เช่น "THSarabunNew-BoldItalic")
                return new FontResolverInfo(faceName);
            }
            return null; // ไม่ใช่ฟอนต์ที่เราสนใจ
        }

        // เมธอดนี้จะรับ "ชื่อตรรกะ" จากด้านบน
        // แล้วจับคู่กับ "ชื่อไฟล์จริง" ที่อยู่ในโฟลเดอร์ Fonts
        public byte[] GetFont(string faceName)
        {
            string fontFileName = "";

            switch (faceName)
            {
                // ✨ จับคู่ "ชื่อตรรกะ" กับ "ชื่อไฟล์จริง" ที่คุณมี ✨
                case "THSarabunNew-BoldItalic":
                    fontFileName = "THSarabunNew BoldItalic.ttf"; //
                    break;
                case "THSarabunNew-Bold":
                    fontFileName = "THSarabunNew Bold.ttf"; //
                    break;
                case "THSarabunNew-Italic":
                    fontFileName = "THSarabunNew Italic.ttf"; //
                    break;
                case "THSarabunNew-Regular":
                default:
                    fontFileName = "THSarabunNew.ttf"; //
                    break;
            }

            string fontPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Fonts", fontFileName);

            if (!File.Exists(fontPath))
            {
                throw new FileNotFoundException(
                    $"ไม่พบไฟล์ฟอนต์ '{fontFileName}' ที่ Path: {fontPath}\n\n" +
                    "กรุณาตรวจสอบว่า:\n" +
                    $"1. ไฟล์ '{fontFileName}' อยู่ในโฟลเดอร์ 'Fonts' จริง\n" +
                    "2. ตั้งค่าไฟล์ฟอนต์เป็น 'Copy to Output Directory' = 'Copy if newer' แล้ว"
                );
            }

            return File.ReadAllBytes(fontPath);
        }
    }
}
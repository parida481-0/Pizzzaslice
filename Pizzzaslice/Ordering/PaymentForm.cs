// 🎯 [REPLACE] คัดลอกโค้ดทั้งหมดนี้ไปวางทับไฟล์ PaymentForm.cs
using MySql.Data.MySqlClient;
using System.Configuration;
using QRCoder;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Pizzzaslice.Ordering
{
    public partial class PaymentForm : Form
    {
        // ✨ 1. กำหนดอัตรา VAT
        private const decimal _vatRate = 0.07m;

        private readonly List<OrderItem> _orderItems;
        private readonly string _customerName;
        private readonly decimal _totalAmount; // นี่คือ "ยอดรวมสุทธิ" (Grand Total)
        private readonly decimal _totalDiscount;
        private readonly decimal _subTotal; // ยอดรวม "ก่อน" VAT (แต่ "หลัง" ส่วนลด)
        private readonly decimal _vatAmount; // ยอด VAT

        public PaymentForm(List<OrderItem> orderItems, string customerName)
        {
            InitializeComponent();
            _orderItems = orderItems;
            _customerName = customerName;

            // ✨ 2. คำนวณยอดทั้งหมดใหม่
            _totalDiscount = _orderItems.Sum(item => item.Discount);
            // _subTotal คือยอดรวม "หลัง" หักส่วนลดแล้ว
            _subTotal = _orderItems.Sum(item => item.TotalPrice);

            // คำนวณ VAT จาก _subTotal
            _vatAmount = _subTotal * _vatRate;

            // _totalAmount คือยอดรวมสุทธิ (ยอดที่ต้องจ่ายจริง)
            _totalAmount = _subTotal + _vatAmount;
        }

        private void PaymentForm_Load(object sender, EventArgs e)
        {
            string promptPayId = ConfigurationManager.AppSettings["PromptPayId"] ?? "0924133697";

            // ✨ 3. สร้าง QR Code ด้วย _totalAmount (ยอดรวมสุทธิ) ซึ่งถูกต้องแล้ว
            string payload = GeneratePromptPayPayload(promptPayId, _totalAmount);

            QRCodeGenerator qrGenerator = new QRCodeGenerator();
            QRCodeData qrCodeData = qrGenerator.CreateQrCode(payload, QRCodeGenerator.ECCLevel.Q);
            QRCode qrCode = new QRCode(qrCodeData);

            qrPictureBox.Image = qrCode.GetGraphic(5);

            // Label นี้จะแสดงยอด "สุทธิ" ที่ลูกค้าต้องจ่าย
            lblAmount.Text = $"ยอดรวม: {_totalAmount:N2} บาท";
        }

        // [CHANGE] แก้ไขเมธอดนี้ให้เรียกใช้ ReceiptGenerator
        private void btnConfirmPay_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyPictures);
                openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";
                openFileDialog.Title = "แนบหลักฐานการโอนเงิน (สลิป)";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string proofFilePath = openFileDialog.FileName;

                    DateTime orderDate = DateTime.Now;

                    // ✨ 4. บันทึก Order ลงฐานข้อมูล (ใช้ _totalAmount ที่เป็นยอดสุทธิ ซึ่งถูกต้องแล้ว)
                    SaveOrderToDatabase(_orderItems, _customerName, proofFilePath, orderDate);

                    // ✨ 5. [FIXED] ส่งค่าไป ReceiptGenerator (ลบ _totalDiscount ออก)
                    ReceiptGenerator.Generate(
                        _customerName,
                        _orderItems,
                        _subTotal,       // ยอดก่อน VAT (หลังส่วนลด)
                                         // _totalDiscount,  (ลบตัวนี้ออก)
                        _vatAmount,      // ยอด VAT
                        _totalAmount,    // ยอดรวมสุทธิ
                        orderDate
                    );

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
        }

        // ⭐️ [CHANGED] แก้ไขเมธอดนี้
        private void SaveOrderToDatabase(List<OrderItem> items, string customerName, string proofPath, DateTime orderDate)
        {
            string connectionString = ConfigurationManager.AppSettings["DbConnectionString"];
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                MySqlTransaction transaction = null;
                try
                {
                    connection.Open();
                    transaction = connection.BeginTransaction();

                    string orderSql = @"
                        INSERT INTO orders (customer_name, total_amount, order_date, payment_proof_path)
                        VALUES (@CustomerName, @TotalAmount, @OrderDate, @ProofPath);
                        SELECT LAST_INSERT_ID();";

                    long lastOrderId = -1;
                    using (MySqlCommand orderCmd = new MySqlCommand(orderSql, connection, transaction))
                    {
                        orderCmd.Parameters.AddWithValue("@CustomerName", customerName);
                        // ✨ 6. @TotalAmount คือ _totalAmount (ยอดรวมสุทธิ) ซึ่งถูกต้อง
                        orderCmd.Parameters.AddWithValue("@TotalAmount", _totalAmount);
                        orderCmd.Parameters.AddWithValue("@OrderDate", orderDate);
                        orderCmd.Parameters.AddWithValue("@ProofPath", proofPath);
                        lastOrderId = Convert.ToInt64(orderCmd.ExecuteScalar());
                    }

                    if (lastOrderId <= 0)
                    {
                        throw new Exception("ไม่สามารถสร้าง Order ID ใหม่ได้");
                    }

                    string detailSql = @"
                        INSERT INTO order_details (order_id, product_name, quantity, unit_price, discount, total_price)
                        VALUES (@OrderId, @ProductName, @Quantity, @UnitPrice, @Discount, @TotalPrice);";

                    foreach (var item in items)
                    {
                        using (MySqlCommand detailCmd = new MySqlCommand(detailSql, connection, transaction))
                        {
                            string productNameForDb = item.Name;
                            if (!string.IsNullOrEmpty(item.Size) && !string.IsNullOrEmpty(item.Crust))
                            {
                                productNameForDb = $"{item.Name} ({item.Size}, {item.Crust})";
                            }

                            detailCmd.Parameters.AddWithValue("@OrderId", lastOrderId);
                            detailCmd.Parameters.AddWithValue("@ProductName", productNameForDb);
                            detailCmd.Parameters.AddWithValue("@Quantity", item.Quantity);
                            detailCmd.Parameters.AddWithValue("@UnitPrice", item.UnitPrice);
                            detailCmd.Parameters.AddWithValue("@Discount", item.Discount);
                            // total_price ในตาราง details ควรเป็นยอด "ก่อน" VAT ซึ่งถูกต้อง
                            detailCmd.Parameters.AddWithValue("@TotalPrice", item.TotalPrice);
                            detailCmd.ExecuteNonQuery();
                        }
                    }

                    transaction.Commit();
                }
                catch (Exception ex)
                {
                    try { transaction?.Rollback(); } catch { }
                    MessageBox.Show("เกิดข้อผิดพลาดในการบันทึกข้อมูล: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // [REMOVE] ลบเมธอด GenerateAndOpenReceipt() เดิมทิ้งไปทั้งหมด
        // เพราะเราจะไปใช้ ReceiptGenerator.cs แทน

        #region PromptPay QR Generator (โค้ดส่วนนี้เหมือนเดิม)
        private string GeneratePromptPayPayload(string target, decimal amount)
        {
            var sb = new StringBuilder();
            sb.Append("000201");
            sb.Append("010212");

            string formattedTarget = "0066" + target.Substring(1);
            string merchantInfo = $"0016A000000677010111{"01" + formattedTarget.Length.ToString("D2") + formattedTarget}";
            sb.Append($"29{merchantInfo.Length.ToString("D2")}{merchantInfo}");

            sb.Append("5802TH");
            sb.Append($"54{amount.ToString("F2", CultureInfo.InvariantCulture).Length.ToString("D2")}{amount.ToString("F2", CultureInfo.InvariantCulture)}");
            sb.Append("5303764");

            sb.Append("6304");

            string payloadToHash = sb.ToString();
            string crc = CalculateCrc16(payloadToHash);

            return payloadToHash + crc;
        }

        private string CalculateCrc16(string input)
        {
            byte[] bytes = Encoding.ASCII.GetBytes(input);
            ushort crc = 0xFFFF;
            ushort polynomial = 0x1021;

            foreach (byte b in bytes)
            {
                crc ^= (ushort)(b << 8);
                for (int i = 0; i < 8; i++)
                {
                    if ((crc & 0x8000) != 0)
                    {
                        crc = (ushort)((crc << 1) ^ polynomial);
                    }
                    else
                    {
                        crc <<= 1;
                    }
                }
            }

            return crc.ToString("X4");
        }
        #endregion
    }
}
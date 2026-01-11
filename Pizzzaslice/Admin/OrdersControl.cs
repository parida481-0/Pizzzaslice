// 🎯 [REPLACE] คัดลอกโค้ดทั้งหมดนี้ไปวางทับไฟล์ OrdersControl.cs
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using Pizzzaslice.Ordering;

namespace Pizzzaslice.Admin
{
    public partial class OrdersControl : UserControl
    {
        public OrdersControl()
        {
            InitializeComponent();
        }

        private void OrdersControl_Load(object sender, EventArgs e)
        {
            txtSearchName.Clear();
            chkEnableDate.Checked = false;
            dtpSearchDate.Enabled = false;
            dtpSearchDate.Value = DateTime.Now;

            // ✨ [ADD] ตั้งค่า ComboBox และ Format ของ DateTimePicker
            cmbDateFilterType.Enabled = false;
            cmbDateFilterType.SelectedIndex = 0; // "ตามวันที่"
            dtpSearchDate.Format = DateTimePickerFormat.Custom;
            dtpSearchDate.CustomFormat = "dd/MM/yyyy";

            // ✨ [CHANGED] อัปเดตการเรียกใช้
            LoadOrders(null, null, null);
        }

        // ✨ [CHANGED] แก้ไขเมธอดนี้ให้รองรับการค้นหาตามประเภท (วัน/เดือน/ปี)
        public void LoadOrders(string customerName, DateTime? orderDate, string dateFilterType)
        {
            flowLayoutPanelOrders.Controls.Clear();
            string connectionString = ConfigurationManager.AppSettings["DbConnectionString"];

            var queryBuilder = new StringBuilder("SELECT order_id, customer_name, total_amount, order_date FROM orders");
            var whereClauses = new List<string>();
            var parameters = new List<MySqlParameter>();

            if (!string.IsNullOrWhiteSpace(customerName))
            {
                whereClauses.Add("customer_name LIKE @customerName");
                parameters.Add(new MySqlParameter("@customerName", $"%{customerName}%"));
            }

            // ✨ [CHANGED] ตรรกะการค้นหาตามวันที่
            if (orderDate.HasValue && !string.IsNullOrEmpty(dateFilterType))
            {
                if (dateFilterType == "ตามวันที่")
                {
                    whereClauses.Add("DATE(order_date) = @orderDate");
                    parameters.Add(new MySqlParameter("@orderDate", orderDate.Value.Date));
                }
                else if (dateFilterType == "ตามเดือน")
                {
                    whereClauses.Add("YEAR(order_date) = @year AND MONTH(order_date) = @month");
                    parameters.Add(new MySqlParameter("@year", orderDate.Value.Year));
                    parameters.Add(new MySqlParameter("@month", orderDate.Value.Month));
                }
                else if (dateFilterType == "ตามปี")
                {
                    whereClauses.Add("YEAR(order_date) = @year");
                    parameters.Add(new MySqlParameter("@year", orderDate.Value.Year));
                }
            }

            if (whereClauses.Any())
            {
                queryBuilder.Append(" WHERE ");
                queryBuilder.Append(string.Join(" AND ", whereClauses));
            }

            queryBuilder.Append(" ORDER BY order_date DESC");

            using (var connection = new MySqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    string query = queryBuilder.ToString();
                    using (var adapter = new MySqlDataAdapter(query, connection))
                    {
                        if (parameters.Any())
                        {
                            adapter.SelectCommand.Parameters.AddRange(parameters.ToArray());
                        }

                        var dataTable = new DataTable();
                        adapter.Fill(dataTable);

                        foreach (DataRow row in dataTable.Rows)
                        {
                            CreateOrderCard(row);
                        }

                        if (dataTable.Rows.Count == 0)
                        {
                            var lblEmpty = new Label
                            {
                                Text = "ไม่พบข้อมูลออเดอร์ที่ตรงกับเงื่อนไข",
                                Font = new Font("Kanit", 14F, FontStyle.Regular),
                                ForeColor = Color.Gray,
                                AutoSize = false,
                                Width = flowLayoutPanelOrders.Width - 40,
                                Height = 100,
                                TextAlign = ContentAlignment.MiddleCenter,
                                Margin = new Padding(10)
                            };
                            flowLayoutPanelOrders.Controls.Add(lblEmpty);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"เกิดข้อผิดพลาดในการโหลดข้อมูลออเดอร์: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void CreateOrderCard(DataRow orderData)
        {
            // (ส่วนนี้เหมือนเดิม ไม่ได้แก้ไข)
            int orderId = Convert.ToInt32(orderData["order_id"]);
            string customerName = orderData["customer_name"].ToString();
            decimal totalAmount = Convert.ToDecimal(orderData["total_amount"]);
            DateTime orderDate = Convert.ToDateTime(orderData["order_date"]);

            var card = new Panel { BackColor = Color.White, Width = 900, Height = 80, Margin = new Padding(10, 5, 10, 5) };
            var lblOrderId = new Label { Text = $"Order #{orderId}", Font = new Font("Kanit", 12F, FontStyle.Bold), AutoSize = true, Location = new Point(20, 14) };
            var lblCustomer = new Label { Text = customerName, Font = new Font("Kanit", 9.75F, FontStyle.Regular), ForeColor = Color.Gray, AutoSize = true, Location = new Point(22, 42) };
            var lblDate = new Label { Text = orderDate.ToString("dd/MM/yyyy HH:mm"), Font = new Font("Kanit", 11.25F, FontStyle.Regular), Location = new Point(320, 28), Size = new Size(180, 24) };
            var lblAmount = new Label { Text = $"{totalAmount:N2} บาท", Font = new Font("Kanit", 11.25F, FontStyle.Bold), ForeColor = Color.ForestGreen, Location = new Point(550, 28), Size = new Size(120, 24), TextAlign = ContentAlignment.MiddleLeft };

            var btnViewDetails = new Button
            {
                Text = "📄 ดูรายละเอียด",
                Font = new Font("Kanit", 9.75F, FontStyle.Bold),
                BackColor = Color.LightSkyBlue,
                ForeColor = Color.White,
                Size = new Size(130, 30),
                Location = new Point(740, 25),
                FlatStyle = FlatStyle.Flat,
                Tag = orderId
            };
            btnViewDetails.FlatAppearance.BorderSize = 0;

            btnViewDetails.Click += BtnViewDetails_Click;

            card.Controls.Add(lblOrderId);
            card.Controls.Add(lblCustomer);
            card.Controls.Add(lblDate);
            card.Controls.Add(lblAmount);
            card.Controls.Add(btnViewDetails);

            flowLayoutPanelOrders.Controls.Add(card);
        }

        private async void BtnViewDetails_Click(object sender, EventArgs e)
        {
            // (ส่วนนี้เหมือนเดิม ไม่ได้แก้ไข)
            var button = sender as Button;
            if (button == null) return;
            int orderId = (int)button.Tag;

            try
            {
                var orderData = await GetOrderDetailsByIdAsync(orderId);
                if (orderData != null)
                {
                    string customerName = orderData.Item1;
                    List<OrderItem> items = orderData.Item2;
                    DateTime orderDate = orderData.Item3;
                    decimal subTotalAfterDiscount = items.Sum(i => i.TotalPrice);
                    const decimal _vatRate = 0.07m;
                    decimal vatAmount = subTotalAfterDiscount * _vatRate;
                    decimal grandTotal = subTotalAfterDiscount + vatAmount;

                    ReceiptGenerator.Generate(
                        customerName,
                        items,
                        subTotalAfterDiscount,
                        vatAmount,
                        grandTotal,
                        orderDate
                    );
                }
                else
                {
                    MessageBox.Show("ไม่พบข้อมูลสำหรับออเดอร์นี้", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"เกิดข้อผิดพลาด: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task<Tuple<string, List<OrderItem>, DateTime>> GetOrderDetailsByIdAsync(int orderId)
        {
            // (ส่วนนี้เหมือนเดิม ไม่ได้แก้ไข)
            string customerName = string.Empty;
            DateTime orderDate = DateTime.MinValue;
            var items = new List<OrderItem>();
            string connectionString = ConfigurationManager.AppSettings["DbConnectionString"];

            using (var connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();
                string orderQuery = "SELECT customer_name, order_date FROM orders WHERE order_id = @orderId";
                using (var cmd = new MySqlCommand(orderQuery, connection))
                {
                    cmd.Parameters.AddWithValue("@orderId", orderId);
                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            customerName = reader["customer_name"].ToString();
                            orderDate = Convert.ToDateTime(reader["order_date"]);
                        }
                    }
                }

                if (string.IsNullOrEmpty(customerName)) return null;

                string detailsQuery = "SELECT product_name, quantity, unit_price, discount FROM order_details WHERE order_id = @orderId";
                using (var cmd = new MySqlCommand(detailsQuery, connection))
                {
                    cmd.Parameters.AddWithValue("@orderId", orderId);
                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            items.Add(new OrderItem
                            {
                                Name = reader["product_name"].ToString(),
                                Quantity = Convert.ToInt32(reader["quantity"]),
                                UnitPrice = Convert.ToDecimal(reader["unit_price"]),
                                Discount = Convert.ToDecimal(reader["discount"])
                            });
                        }
                    }
                }
            }
            return new Tuple<string, List<OrderItem>, DateTime>(customerName, items, orderDate);
        }

        // ✨ [CHANGED] อัปเดต Event Handler สำหรับปุ่มค้นหา
        private void btnSearch_Click(object sender, EventArgs e)
        {
            string name = txtSearchName.Text.Trim();
            DateTime? date = null;
            string filterType = null;

            if (chkEnableDate.Checked)
            {
                date = dtpSearchDate.Value;
                filterType = cmbDateFilterType.SelectedItem.ToString();
            }

            LoadOrders(name, date, filterType);
        }

        // ✨ [CHANGED] อัปเดต Event Handler สำหรับปุ่มล้างค่า
        private void btnClearSearch_Click(object sender, EventArgs e)
        {
            txtSearchName.Clear();
            chkEnableDate.Checked = false;
            dtpSearchDate.Value = DateTime.Now;
            cmbDateFilterType.SelectedIndex = 0; // "ตามวันที่"

            LoadOrders(null, null, null);
        }

        // ✨ [CHANGED] อัปเดต Event Handler สำหรับ CheckBox วันที่
        private void chkEnableDate_CheckedChanged(object sender, EventArgs e)
        {
            dtpSearchDate.Enabled = chkEnableDate.Checked;
            cmbDateFilterType.Enabled = chkEnableDate.Checked; // ✨ [ADD] เปิด/ปิด ComboBox ด้วย
        }

        // ✨ [ADD] Event Handler ใหม่สำหรับ ComboBox
        private void cmbDateFilterType_SelectedIndexChanged(object sender, EventArgs e)
        {
            // เปลี่ยน Format ของ DateTimePicker ตามการเลือก
            string selected = cmbDateFilterType.SelectedItem.ToString();
            if (selected == "ตามวันที่")
            {
                dtpSearchDate.CustomFormat = "dd/MM/yyyy";
            }
            else if (selected == "ตามเดือน")
            {
                dtpSearchDate.CustomFormat = "MMMM yyyy"; // e.g. พฤศจิกายน 2568
            }
            else if (selected == "ตามปี")
            {
                dtpSearchDate.CustomFormat = "yyyy"; // e.g. 2568
            }
        }

        private void txtSearchName_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblSearchName_Click(object sender, EventArgs e)
        {

        }
    }
}
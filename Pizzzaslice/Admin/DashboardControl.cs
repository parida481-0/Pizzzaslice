// 🎯 [REPLACE] คัดลอกโค้ดทั้งหมดนี้ไปวางทับไฟล์ DashboardControl.cs
using MySql.Data.MySqlClient;
using Pizzzaslice.Ordering;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Pizzzaslice.Admin
{
    public partial class DashboardControl : UserControl
    {
        private readonly string connectionString;

        public DashboardControl()
        {
            InitializeComponent();

            connectionString = ConfigurationManager.AppSettings["DbConnectionString"];
            this.dgvDailyOrders.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDailyOrders_CellContentClickAsync);
            this.cmbFilterType.SelectedIndexChanged += new System.EventHandler(this.cmbFilterType_SelectedIndexChanged);
        }

        private async void DashboardControl_Load(object sender, EventArgs e)
        {
            InitializeFilterControls();
            if (string.IsNullOrEmpty(connectionString))
            {
                MessageBox.Show("ไม่พบข้อมูลการเชื่อมต่อฐานข้อมูลใน App.config");
                return;
            }
            await LoadDashboardDataAsync();
        }

        public async Task LoadDashboardDataAsync()
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                try
                {
                    await connection.OpenAsync();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("เชื่อมต่อ Database ไม่สำเร็จ! \n\nสาเหตุ: " + ex.Message, "Connection Failed", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return;
                }
                await LoadSummaryCardsAsync(connection);
                await LoadDataForPeriod(connection, DateTime.Today.Date, DateTime.Today.AddDays(1).Date);
                LoadRecentOrders(connection);
                LoadTopSellingProducts(connection);
            }
        }

        private async Task LoadSummaryCardsAsync(MySqlConnection connection)
        {
            string salesQuery = "SELECT SUM(total_amount) FROM orders";
            lblTotalSales.Text = await GetScalarValueAsync<decimal>(connection, salesQuery, $"฿{0:N2}");

            string ordersCountQuery = "SELECT COUNT(order_id) FROM orders";
            lblTotalOrders.Text = await GetScalarValueAsync<int>(connection, ordersCountQuery, "0");

            string todaySalesQuery = "SELECT SUM(total_amount) FROM orders WHERE DATE(order_date) = CURDATE()";
            lblTodaySales.Text = await GetScalarValueAsync<decimal>(connection, todaySalesQuery, $"฿{0:N2}");

            string todayOrdersQuery = "SELECT COUNT(order_id) FROM orders WHERE DATE(order_date) = CURDATE()";
            lblTodayOrders.Text = await GetScalarValueAsync<int>(connection, todayOrdersQuery, "0");
        }

        private void InitializeFilterControls()
        {
            cmbFilterType.Items.AddRange(new string[] { "รายวัน", "รายเดือน", "รายปี" });
            cmbFilterType.SelectedIndex = 0;
            cmbMonth.DataSource = CultureInfo.GetCultureInfo("th-TH").DateTimeFormat.MonthNames
                .Take(12)
                .Select((name, index) => new { Name = name, Value = index + 1 })
                .ToList();
            cmbMonth.DisplayMember = "Name";
            cmbMonth.ValueMember = "Value";
            cmbMonth.SelectedValue = DateTime.Today.Month;
            int currentYear = DateTime.Today.Year;
            for (int i = 0; i < 5; i++)
            {
                cmbYear.Items.Add(currentYear - i);
            }
            cmbYear.SelectedItem = currentYear;
            cmbFilterType_SelectedIndexChanged(null, null);
        }
        private void cmbFilterType_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selection = cmbFilterType.SelectedItem.ToString();
            switch (selection)
            {
                case "รายวัน":
                    dtpSelectDate.Visible = true;
                    cmbMonth.Visible = false;
                    cmbYear.Visible = false;
                    label2.Text = "ตรวจสอบยอดขายรายวัน";
                    break;
                case "รายเดือน":
                    dtpSelectDate.Visible = false;
                    cmbMonth.Visible = true;
                    cmbYear.Visible = true;
                    label2.Text = "ตรวจสอบยอดขายรายเดือน";
                    break;
                case "รายปี":
                    dtpSelectDate.Visible = false;
                    cmbMonth.Visible = false;
                    cmbYear.Visible = true;
                    label2.Text = "ตรวจสอบยอดขายรายปี";
                    break;
            }
        }
        private async void btnSearch_Click(object sender, EventArgs e)
        {
            DateTime startDate = new DateTime();
            DateTime endDate = new DateTime();
            string filterType = cmbFilterType.SelectedItem.ToString();
            int year = (int)cmbYear.SelectedItem;
            switch (filterType)
            {
                case "รายวัน":
                    startDate = dtpSelectDate.Value.Date;
                    endDate = startDate.AddDays(1);
                    break;
                case "รายเดือน":
                    int month = (int)cmbMonth.SelectedValue;
                    startDate = new DateTime(year, month, 1);
                    endDate = startDate.AddMonths(1);
                    break;
                case "รายปี":
                    startDate = new DateTime(year, 1, 1);
                    endDate = startDate.AddYears(1);
                    break;
            }
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                try
                {
                    await connection.OpenAsync();
                    await LoadDataForPeriod(connection, startDate, endDate);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("เกิดข้อผิดพลาดในการค้นหาข้อมูล: \n\n" + ex.Message, "Search Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private async Task LoadDataForPeriod(MySqlConnection conn, DateTime startDate, DateTime endDate)
        {
            string totalSalesQuery = "SELECT SUM(total_amount) FROM orders WHERE order_date >= @startDate AND order_date < @endDate";
            using (MySqlCommand cmd = new MySqlCommand(totalSalesQuery, conn))
            {
                cmd.Parameters.AddWithValue("@startDate", startDate);
                cmd.Parameters.AddWithValue("@endDate", endDate);
                object result = await cmd.ExecuteScalarAsync();
                lblDailySalesTotal.Text = (result != DBNull.Value && result != null) ? $"฿{Convert.ToDecimal(result):N2}" : "฿0.00";
            }
            string dailyOrdersQuery = @"
                SELECT order_id AS OrderID, customer_name AS Customer, total_amount AS Total,
                       payment_proof_path, order_date AS OrderDate 
                FROM orders WHERE order_date >= @startDate AND order_date < @endDate
                ORDER BY order_date DESC;";
            DataTable dt = new DataTable();
            using (MySqlDataAdapter adapter = new MySqlDataAdapter(dailyOrdersQuery, conn))
            {
                adapter.SelectCommand.Parameters.AddWithValue("@startDate", startDate);
                adapter.SelectCommand.Parameters.AddWithValue("@endDate", endDate);
                adapter.Fill(dt);
            }
            dgvDailyOrders.DataSource = null;
            dgvDailyOrders.Columns.Clear();
            dgvDailyOrders.AutoGenerateColumns = false;
            dgvDailyOrders.Columns.Add(new DataGridViewTextBoxColumn { Name = "OrderID", HeaderText = "#", DataPropertyName = "OrderID", AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells });
            dgvDailyOrders.Columns.Add(new DataGridViewTextBoxColumn { Name = "OrderDate", HeaderText = "วันที่", DataPropertyName = "OrderDate", DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy HH:mm" }, AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells });
            dgvDailyOrders.Columns.Add(new DataGridViewTextBoxColumn { Name = "Customer", HeaderText = "ลูกค้า", DataPropertyName = "Customer", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            dgvDailyOrders.Columns.Add(new DataGridViewTextBoxColumn { Name = "Total", HeaderText = "ยอดรวม", DataPropertyName = "Total", DefaultCellStyle = new DataGridViewCellStyle { Format = "N2" }, AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells });
            dgvDailyOrders.Columns.Add(new DataGridViewTextBoxColumn { Name = "payment_proof_path", DataPropertyName = "payment_proof_path", Visible = false });
            dgvDailyOrders.Columns.Add(new DataGridViewButtonColumn { Name = "ProofButton", HeaderText = "สลิป", Text = "ดูสลิป", UseColumnTextForButtonValue = true, AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells });
            dgvDailyOrders.Columns.Add(new DataGridViewButtonColumn { Name = "DetailsButton", HeaderText = "ใบเสร็จ", Text = "ดูรายละเอียด", UseColumnTextForButtonValue = true, AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells });
            dgvDailyOrders.DataSource = dt;
        }

        // ✨ [FIXED] แก้ไขเมธอดนี้ให้เรียกใช้ ReceiptGenerator โดยไม่มีส่วนลด
        private async void dgvDailyOrders_CellContentClickAsync(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var grid = (DataGridView)sender;

            // --- ส่วนของ Code การดูสลิป (เหมือนเดิม) ---
            if (grid.Columns[e.ColumnIndex].Name == "ProofButton")
            {
                var pathValue = grid.Rows[e.RowIndex].Cells["payment_proof_path"].Value;
                string filePath = (pathValue != DBNull.Value && pathValue != null) ? pathValue.ToString() : "";
                if (string.IsNullOrWhiteSpace(filePath)) { MessageBox.Show("ไม่พบไฟล์สลิปการโอนเงินสำหรับออเดอร์นี้", "ไม่พบข้อมูล", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
                if (!File.Exists(filePath)) { MessageBox.Show($"ไม่พบไฟล์ในที่อยู่: {filePath}\n\nไฟล์อาจถูกลบหรือย้ายที่อยู่", "หาไฟล์ไม่พบ", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }
                try { Process.Start(filePath); }
                catch (Exception ex) { MessageBox.Show("ไม่สามารถเปิดไฟล์ได้ เกิดข้อผิดพลาด: \n\n" + ex.Message, "เกิดข้อผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            }
            // --- ส่วนของการดูใบเสร็จ (ที่ต้องแก้ไข) ---
            else if (grid.Columns[e.ColumnIndex].Name == "DetailsButton")
            {
                var orderIdValue = grid.Rows[e.RowIndex].Cells["OrderID"].Value;
                if (orderIdValue == null || orderIdValue == DBNull.Value) return;
                int orderId = Convert.ToInt32(orderIdValue);
                try
                {
                    var orderData = await GetOrderDetailsByIdAsync(orderId);
                    if (orderData != null)
                    {
                        string customerName = orderData.Item1;
                        List<OrderItem> items = orderData.Item2;
                        DateTime orderDate = orderData.Item3;

                        // decimal totalDiscount = items.Sum(i => i.Discount); // (ไม่จำเป็นต้องใช้แล้ว)

                        // ✨ [CHANGED] เปลี่ยนชื่อตัวแปรเพื่อความชัดเจน
                        decimal subTotalAfterDiscount = items.Sum(i => i.TotalPrice);

                        // ✨ [ADD] คำนวณ VAT และ GrandTotal ที่ขาดไป
                        const decimal _vatRate = 0.07m;
                        decimal vatAmount = subTotalAfterDiscount * _vatRate;
                        decimal grandTotal = subTotalAfterDiscount + vatAmount;

                        // ✨ [FIXED] เรียกเมธอด Generate (ลบ totalDiscount ออก)
                        ReceiptGenerator.Generate(
                            customerName,
                            items,
                            subTotalAfterDiscount,  // ยอดก่อน VAT (หลังส่วนลด)
                                                    // totalDiscount,       (ลบตัวนี้ออก)
                            vatAmount,              // VAT
                            grandTotal,             // ยอดสุทธิ
                            orderDate               // วันที่
                        );
                    }
                    else { MessageBox.Show("ไม่พบข้อมูลสำหรับออเดอร์นี้", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
                }
                catch (Exception ex) { MessageBox.Show($"เกิดข้อผิดพลาด: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            }
        }

        // (โค้ดส่วนนี้ถูกต้องอยู่แล้ว)
        private async Task<Tuple<string, List<OrderItem>, DateTime>> GetOrderDetailsByIdAsync(int orderId)
        {
            string customerName = string.Empty;
            DateTime orderDate = DateTime.MinValue;
            var items = new List<OrderItem>();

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

        private async Task<string> GetScalarValueAsync<T>(MySqlConnection conn, string query, string defaultFormat = "0")
        {
            using (MySqlCommand cmd = new MySqlCommand(query, conn))
            {
                object result = await cmd.ExecuteScalarAsync();
                if (result != DBNull.Value && result != null)
                {
                    if (typeof(T) == typeof(decimal))
                    {
                        return $"฿{Convert.ToDecimal(result):N2}";
                    }
                    return result.ToString();
                }
                return defaultFormat;
            }
        }
        private void LoadTopSellingProducts(MySqlConnection connection)
        {
            string query = @"
        SELECT product_name, SUM(quantity) AS TotalQuantity
        FROM order_details
        GROUP BY product_name
        ORDER BY TotalQuantity DESC
        LIMIT 5;";

            DataTable dt = new DataTable();
            using (MySqlDataAdapter adapter = new MySqlDataAdapter(query, connection))
            {
                adapter.Fill(dt);
            }

            dt.Columns.Add("Rank", typeof(string));
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                dt.Rows[i]["Rank"] = $"#{i + 1}";
            }

            dgvTopProducts.DataSource = null;
            dgvTopProducts.Columns.Clear();
            dgvTopProducts.AutoGenerateColumns = false;

            dgvTopProducts.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Rank",
                HeaderText = "อันดับ",
                DataPropertyName = "Rank",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
            });
            dgvTopProducts.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "product_name",
                HeaderText = "สินค้า",
                DataPropertyName = "product_name",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });
            dgvTopProducts.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "TotalQuantity",
                HeaderText = "จำนวน (ชิ้น)",
                DataPropertyName = "TotalQuantity",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
            });

            dgvTopProducts.DataSource = dt;
        }
        private void LoadRecentOrders(MySqlConnection connection)
        {
            string recentOrdersQuery = @"
        SELECT order_id AS OrderID, customer_name AS Customer, total_amount AS Total 
        FROM orders ORDER BY order_date DESC LIMIT 5;";

            DataTable dt = new DataTable();
            using (MySqlDataAdapter adapter = new MySqlDataAdapter(recentOrdersQuery, connection))
            {
                adapter.Fill(dt);
            }

            dt.Columns.Add("Status", typeof(string));
            foreach (DataRow row in dt.Rows)
            {
                row["Status"] = "สำเร็จ";
            }

            dgvRecentOrders.DataSource = null;
            dgvRecentOrders.Columns.Clear();
            dgvRecentOrders.AutoGenerateColumns = false;

            dgvRecentOrders.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "OrderID",
                HeaderText = "#",
                DataPropertyName = "OrderID",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
            });
            dgvRecentOrders.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Customer",
                HeaderText = "ลูกค้า",
                DataPropertyName = "Customer",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });
            dgvRecentOrders.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Total",
                HeaderText = "ยอดรวม",
                DataPropertyName = "Total",
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N2" },
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
            });
            dgvRecentOrders.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Status",
                HeaderText = "สถานะ",
                DataPropertyName = "Status",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
            });

            dgvRecentOrders.DataSource = dt;
        }
    }
}
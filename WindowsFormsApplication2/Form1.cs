using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace $safeprojectname$
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog save = new SaveFileDialog())
            {
                save.Filter = "Excel CSV (*.csv)|*.csv";
                save.FileName = "BaoCaoDoanhThu.csv";

                if (save.ShowDialog() != DialogResult.OK)
                    return;

                StringBuilder sb = new StringBuilder();
                sb.AppendLine("Ngày;Số đơn;Doanh thu (VND)");

                foreach (DataGridViewRow row in dgvChiTiet.Rows)
                {
                    if (row.IsNewRow) continue;

                    sb.AppendLine(
                        Convert.ToString(row.Cells["Ngay"].Value) + ";" +
                        Convert.ToString(row.Cells["SoDon"].Value) + ";" +
                        Convert.ToString(row.Cells["DoanhThu"].Value));
                }

                System.IO.File.WriteAllText(save.FileName, sb.ToString(),
                    new UTF8Encoding(true));

                MessageBox.Show("Xuất báo cáo thành công!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {
        }

        private void button3_Click(object sender, EventArgs e)
        {
            DateTime tuNgay = dtpTuNgay.Value.Date;
            DateTime denNgay = dtpDenNgay.Value.Date;

            if (tuNgay > denNgay)
            {
                MessageBox.Show("Ngày bắt đầu không được lớn hơn ngày kết thúc!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Gọi dữ liệu từ lớp DatabaseHelper đã tách riêng
                DataTable dt = Class1.GetThongKeDoanhThu(tuNgay, denNgay);

                dgvChiTiet.Rows.Clear();
                chartDoanhThu.Series.Clear();

                Series series = new Series("Doanh thu");
                series.ChartType = SeriesChartType.Column;
                series.Color = Color.SteelBlue;

                int tongDon = 0;
                decimal tongDoanhThu = 0;

                foreach (DataRow row in dt.Rows)
                {
                    DateTime ngay = Convert.ToDateTime(row["Ngay"]);
                    int soDon = Convert.ToInt32(row["SoDon"]);
                    decimal doanhThu = Convert.ToDecimal(row["DoanhThu"]);

                    dgvChiTiet.Rows.Add(
                        ngay.ToString("dd/MM/yyyy"),
                        soDon,
                        doanhThu.ToString("N0")
                    );

                    series.Points.AddXY(ngay.ToString("dd/MM"), doanhThu);

                    tongDon += soDon;
                    tongDoanhThu += doanhThu;
                }

                // Thêm dòng "Tổng cộng" ở cuối bảng
                int rowIndex = dgvChiTiet.Rows.Add("Tổng cộng", tongDon, tongDoanhThu.ToString("N0"));
                dgvChiTiet.Rows[rowIndex].DefaultCellStyle.Font = new Font(dgvChiTiet.Font, FontStyle.Bold);
                dgvChiTiet.Rows[rowIndex].DefaultCellStyle.BackColor = Color.LightGray;

                // Cập nhật 2 ô tổng quan
                lblTongDoanhThu.Text = tongDoanhThu.ToString("N0") + " đ";
                lblTongDon.Text = tongDon + " đơn";

                chartDoanhThu.Series.Add(series);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối CSDL: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;

            int trai = 40;
            int tren = 45;
            int phai = panel3.Width - 15;
            int duoi = panel3.Height - 30;

            using (Pen pen = new Pen(Color.SlateGray, 1.5f))
            using (Font font = new Font("Arial", 9))
            {
                g.DrawLine(pen, trai, tren, trai, duoi);
                g.DrawLine(pen, trai, duoi, phai, duoi);

                var duLieu = dgvChiTiet.Rows
                    .Cast<DataGridViewRow>()
                    .Where(r => !r.IsNewRow && r.Cells["DoanhThu"].Value != null)
                    .ToList();

                if (duLieu.Count == 0)
                {
                    string thongBao = "Chưa có dữ liệu";
                    SizeF kichThuoc = g.MeasureString(thongBao, font);
                    g.DrawString(thongBao, font, Brushes.Gray,
                        (panel3.Width - kichThuoc.Width) / 2,
                        (panel3.Height - kichThuoc.Height) / 2);
                    g.DrawString("0", font, Brushes.Black, 15, duoi - 8);
                    return;
                }

                decimal max = 0;
                foreach (DataGridViewRow row in duLieu)
                {
                    decimal value;
                    if (decimal.TryParse(Convert.ToString(row.Cells["DoanhThu"].Value),
                        out value) && value > max)
                        max = value;
                }

                if (max <= 0) return;

                int chieuRong = phai - trai;
                int chieuCao = duoi - tren;
                int rongCot = Math.Max(8, chieuRong / (duLieu.Count * 2));

                for (int i = 0; i < duLieu.Count; i++)
                {
                    decimal value;
                    if (!decimal.TryParse(
                        Convert.ToString(duLieu[i].Cells["DoanhThu"].Value),
                        out value)) continue;

                    int caoCot = (int)(value / max * (chieuCao - 10));
                    int x = trai + (i * chieuRong / duLieu.Count) + rongCot / 2;
                    int y = duoi - caoCot;

                    g.FillRectangle(Brushes.SteelBlue, x, y, rongCot, caoCot);
                }

                g.DrawString("0", font, Brushes.Black, 15, duoi - 8);
            }
        }

        private void Form1_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Định dạng ngày hiển thị dd/MM/yyyy
            dtpTuNgay.Format = DateTimePickerFormat.Custom;
            dtpTuNgay.CustomFormat = "dd/MM/yyyy";
            dtpDenNgay.Format = DateTimePickerFormat.Custom;
            dtpDenNgay.CustomFormat = "dd/MM/yyyy";

            // Mặc định lọc 7 ngày gần nhất
            dtpTuNgay.Value = DateTime.Now.AddDays(-7);
            dtpDenNgay.Value = DateTime.Now;

            // Tạo cột cho DataGridView
            dgvChiTiet.Columns.Clear();
            dgvChiTiet.Columns.Add("Ngay", "Ngày");
            dgvChiTiet.Columns.Add("SoDon", "Số đơn");
            dgvChiTiet.Columns.Add("DoanhThu", "Doanh thu (VND)");
            dgvChiTiet.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvChiTiet.AllowUserToAddRows = false;
            dgvChiTiet.ReadOnly = true;

            // Khởi tạo biểu đồ rỗng
            chartDoanhThu.Series.Clear();
            chartDoanhThu.Titles.Clear();
            chartDoanhThu.Titles.Add("Biểu đồ doanh thu");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void chartDoanhThu_Click(object sender, EventArgs e)
        {

        }
   }   
}
   


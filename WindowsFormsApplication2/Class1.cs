using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace $safeprojectname$
{
    class Class1
    {
        private static string connectionString = @"Data Source=P201-GV\MISASME2017;Initial Catalog=QuanLyDoanhThu;Integrated Security=True";

        /// <summary>
        /// Hàm lấy dữ liệu thống kê doanh thu theo khoảng ngày
        /// </summary>
        public static System.Data.DataTable GetThongKeDoanhThu(DateTime tuNgay, DateTime denNgay)
        {
            System.Data.DataTable dt = new System.Data.DataTable();
            string query = @"
                SELECT 
                    NgayLap AS Ngay, 
                    COUNT(MaHD) AS SoDon, 
                    SUM(TongTien) AS DoanhThu
                FROM HoaDon
                WHERE NgayLap >= @TuNgay AND NgayLap <= @DenNgay
                GROUP BY NgayLap
                ORDER BY NgayLap ASC";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@TuNgay", tuNgay.Date);
                    cmd.Parameters.AddWithValue("@DenNgay", denNgay.Date);

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    conn.Open();
                    adapter.Fill(dt);
                }
            }
            return dt;
        }
    }
}

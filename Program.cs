using System;

namespace QuanLyBanHang
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            QuanLySanPham ql = new QuanLySanPham();

            int chon;
            do
            {
                Console.WriteLine("===== HỆ THỐNG QUẢN LÝ BÁN HÀNG =====");
                Console.WriteLine("1. Thêm sản phẩm");
                Console.WriteLine("2. Hiển thị danh sách sản phẩm");
                Console.WriteLine("3. Tính tổng doanh thu dự kiến");
                Console.WriteLine("4. Xóa sản phẩm theo mã");
                Console.WriteLine("0. Thoát");
                Console.Write("Mời bạn chọn: ");

                if (!int.TryParse(Console.ReadLine(), out chon))
                {
                    Console.WriteLine("Lựa chọn không hợp lệ!\n");
                    continue;
                }

                Console.WriteLine();
                switch (chon)
                {
                    case 1:
                        ql.ThemSanPham();
                        break;
                    case 2:
                        ql.HienThiDanhSach();
                        break;
                    case 3:
                        ql.TinhTongDoanhThu();
                        break;
                    case 4:
                        ql.XoaSanPhamTheoMa();
                        break;
                    case 0:
                        Console.WriteLine("Kết thúc chương trình.");
                        return;
                    default:
                        Console.WriteLine("Lựa chọn không hợp lệ!\n");
                        break;
                }

            } while (true);
        }
    }
}

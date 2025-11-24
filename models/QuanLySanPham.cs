using System;
using System.Collections.Generic;

namespace QuanLyBanHang
{
    class QuanLySanPham
    {
        private List<SanPham> danhSachSanPham = new List<SanPham>();

        // ===== Thêm sản phẩm =====
        public void ThemSanPham()
        {
            Console.WriteLine("Chọn loại sản phẩm cần thêm:");
            Console.WriteLine("1. Điện tử");
            Console.WriteLine("2. Thời trang");
            Console.WriteLine("3. Thực phẩm");
            Console.Write("Lựa chọn: ");

            if (!int.TryParse(Console.ReadLine(), out int loai))
            {
                Console.WriteLine("Lựa chọn không hợp lệ!\n");
                return;
            }

            Console.Write("Nhập mã sản phẩm: ");
            string ma = Console.ReadLine();

            Console.Write("Nhập tên sản phẩm: ");
            string ten = Console.ReadLine();

            Console.Write("Nhập giá gốc: ");
            if (!double.TryParse(Console.ReadLine(), out double giaGoc))
            {
                Console.WriteLine("Giá gốc không hợp lệ!\n");
                return;
            }

            switch (loai)
            {
                case 1:
                    Console.Write("Nhập phí bảo hành: ");
                    if (!double.TryParse(Console.ReadLine(), out double phiBH))
                    {
                        Console.WriteLine("Phí bảo hành không hợp lệ!\n");
                        return;
                    }
                    danhSachSanPham.Add(new DienTu(ma, ten, giaGoc, phiBH));
                    break;

                case 2:
                    Console.Write("Nhập phần trăm giảm giá: ");
                    if (!double.TryParse(Console.ReadLine(), out double giam))
                    {
                        Console.WriteLine("Giảm giá không hợp lệ!\n");
                        return;
                    }
                    Console.Write("Nhập mùa: ");
                    string mua = Console.ReadLine();
                    danhSachSanPham.Add(new ThoiTrang(ma, ten, giaGoc, giam, mua));
                    break;

                case 3:
                    Console.Write("Nhập hạn sử dụng (dd/MM/yyyy): ");
                    if (!DateTime.TryParseExact(Console.ReadLine(),
                                                "dd/MM/yyyy",
                                                null,
                                                System.Globalization.DateTimeStyles.None,
                                                out DateTime hsd))
                    {
                        Console.WriteLine("Hạn sử dụng không hợp lệ!\n");
                        return;
                    }

                    Console.Write("Nhập phí vận chuyển: ");
                    if (!double.TryParse(Console.ReadLine(), out double phiVC))
                    {
                        Console.WriteLine("Phí vận chuyển không hợp lệ!\n");
                        return;
                    }

                    danhSachSanPham.Add(new ThucPham(ma, ten, giaGoc, hsd, phiVC));
                    break;

                default:
                    Console.WriteLine("Loại sản phẩm không hợp lệ!\n");
                    return;
            }

            Console.WriteLine(">> Thêm sản phẩm thành công!\n");
        }

        // ===== Hiển thị danh sách =====
        public void HienThiDanhSach()
        {
            if (danhSachSanPham.Count == 0)
            {
                Console.WriteLine("Danh sách sản phẩm trống.\n");
                return;
            }

            Console.WriteLine("===== DANH SÁCH SẢN PHẨM =====");
            foreach (var sp in danhSachSanPham)
                sp.HienThiThongTin();
            Console.WriteLine();
        }

        // ===== Xóa sản phẩm theo mã =====
        public void XoaSanPhamTheoMa()
        {
            Console.Write("Nhập mã sản phẩm cần xóa: ");
            string ma = Console.ReadLine();

            SanPham sp = danhSachSanPham.Find(x => x.MaSanPham == ma);
            if (sp == null)
            {
                Console.WriteLine("Không tìm thấy sản phẩm!\n");
                return;
            }

            danhSachSanPham.Remove(sp);
            Console.WriteLine(">> Đã xóa sản phẩm.\n");
        }

        // ===== Tính tổng doanh thu =====
        public void TinhTongDoanhThu()
        {
            double tong = 0;
            foreach (var sp in danhSachSanPham)
                tong += sp.TinhGiaBan();

            Console.WriteLine($"Tổng doanh thu dự kiến: {tong:N0} VND\n");
        }
    }
}

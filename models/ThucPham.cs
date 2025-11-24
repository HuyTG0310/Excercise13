using System;

namespace QuanLyBanHang
{
    class ThucPham : SanPham
    {
        public DateTime HanSuDung { get; set; }
        public double PhiVanChuyen { get; set; }

        public ThucPham(string ma, string ten, double giaGoc,
                        DateTime hsd, double phiVanChuyen)
            : base(ma, ten, giaGoc)
        {
            HanSuDung = hsd;
            PhiVanChuyen = phiVanChuyen;
        }

        public override double TinhGiaBan()
        {
            return GiaGoc + PhiVanChuyen;
        }

        public override void HienThiThongTin()
        {
            Console.WriteLine("=== Sản phẩm Thực phẩm ===");
            base.HienThiThongTin();
            Console.WriteLine($"Hạn sử dụng  : {HanSuDung:dd/MM/yyyy}");
            Console.WriteLine($"Phí vận chuyển: {PhiVanChuyen:N0} VND");
            Console.WriteLine("------------------------------");
        }
    }
}

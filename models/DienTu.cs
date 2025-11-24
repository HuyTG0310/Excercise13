using System;

namespace QuanLyBanHang
{
    class DienTu : SanPham
    {
        public double PhiBaoHanh { get; set; }

        public DienTu(string ma, string ten, double giaGoc, double phiBaoHanh)
            : base(ma, ten, giaGoc)
        {
            PhiBaoHanh = phiBaoHanh;
        }

        public override double TinhGiaBan()
        {
            return GiaGoc + PhiBaoHanh;
        }

        public override void HienThiThongTin()
        {
            Console.WriteLine("=== Sản phẩm Điện tử ===");
            base.HienThiThongTin();
            Console.WriteLine($"Phí bảo hành: {PhiBaoHanh:N0} VND");
            Console.WriteLine("------------------------------");
        }
    }
}

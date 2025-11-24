using System;

namespace QuanLyBanHang
{
    class ThoiTrang : SanPham
    {
        public double PhanTramGiamGia { get; set; }
        public string Mua { get; set; }

        public ThoiTrang(string ma, string ten, double giaGoc,
                         double phanTramGiamGia, string mua)
            : base(ma, ten, giaGoc)
        {
            PhanTramGiamGia = phanTramGiamGia;
            Mua = mua;
        }

        public override double TinhGiaBan()
        {
            return GiaGoc * (1 - PhanTramGiamGia / 100.0);
        }

        public override void HienThiThongTin()
        {
            Console.WriteLine("=== Sản phẩm Thời trang ===");
            base.HienThiThongTin();
            Console.WriteLine($"Mùa        : {Mua}");
            Console.WriteLine($"Giảm giá   : {PhanTramGiamGia}%");
            Console.WriteLine("------------------------------");
        }
    }
}

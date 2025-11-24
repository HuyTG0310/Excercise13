using System;

namespace QuanLyBanHang
{
    abstract class SanPham
    {
        public string MaSanPham { get; set; }
        public string TenSanPham { get; set; }
        public double GiaGoc { get; set; }

        protected SanPham() { }

        protected SanPham(string ma, string ten, double giaGoc)
        {
            MaSanPham = ma;
            TenSanPham = ten;
            GiaGoc = giaGoc;
        }

        public abstract double TinhGiaBan();

        public virtual void HienThiThongTin()
        {
            Console.WriteLine($"Mã SP     : {MaSanPham}");
            Console.WriteLine($"Tên SP    : {TenSanPham}");
            Console.WriteLine($"Giá gốc   : {GiaGoc:N0} VND");
            Console.WriteLine($"Giá bán   : {TinhGiaBan():N0} VND");
        }
    }
}

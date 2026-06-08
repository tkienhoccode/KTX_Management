using KTX_Management.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KTX_Management.ViewModels
{
    public class DashboardViewModel : BaseViewModel
    {
        // Khai báo các thuộc tính chứa số liệu
        private int _tongSinhVien;
        public int TongSinhVien { get => _tongSinhVien; set { _tongSinhVien = value; OnPropertyChanged(); } }

        private int _tongPhong;
        public int TongPhong { get => _tongPhong; set { _tongPhong = value; OnPropertyChanged(); } }

        private int _tongHopDong;
        public int TongHopDong { get => _tongHopDong; set { _tongHopDong = value; OnPropertyChanged(); } }

        private int _tongHoaDon;
        public int TongHoaDon { get => _tongHoaDon; set { _tongHoaDon = value; OnPropertyChanged(); } }

        private int _phongDay;
        public int PhongDay { get => _phongDay; set { _phongDay = value; OnPropertyChanged(); } }

        private int _hoaDonChuaTT;
        public int HoaDonChuaTT { get => _hoaDonChuaTT; set { _hoaDonChuaTT = value; OnPropertyChanged(); } }

        public DashboardViewModel()
        {
            LoadData();
        }

        private void LoadData()
        {
            using (var db = new DB_QuanLyKyTucXaEntities2())
            {
                // Dùng LINQ để đếm (Count) số lượng dữ liệu
                TongSinhVien = db.SINH_VIEN.Count();
                TongPhong = db.PHONGs.Count();
                TongHopDong = db.HOP_DONG.Count(x => x.TrangThai == 1); // Chỉ đếm HĐ đang hiệu lực
                TongHoaDon = db.HOA_DON.Count();
                PhongDay = db.PHONGs.Count(x => x.TrangThai == 2);      // Trạng thái 2 = Đầy
                HoaDonChuaTT = db.HOA_DON.Count(x => x.TrangThaiThanhToan == 1 || x.TrangThaiThanhToan == 3); // Chưa TT hoặc Quá hạn
            }
        }
    }
}

using KTX_Management.Models;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Data.Entity; 

namespace KTX_Management.ViewModels
{
    public class HoaDonDetailViewModel : BaseViewModel
    {
        public HOA_DON CurrentHD { get; set; }

        // Thêm biến chứa tên sinh viên
        private string _tenSinhVien;
        public string TenSinhVien { get => _tenSinhVien; set { _tenSinhVien = value; OnPropertyChanged(); } }

        public ICommand PrintCommand { get; set; }
        public Visibility IsPaidVisible => CurrentHD.TrangThaiThanhToan == 2 ? Visibility.Visible : Visibility.Hidden;

        public HoaDonDetailViewModel(HOA_DON hd)
        {
            CurrentHD = hd;

            // Dùng DB kết nối bảng HOA_DON -> HOP_DONG -> SINH_VIEN để lấy tên
            using (var db = new DB_QuanLyKyTucXaEntities2())
            {
                var fullHoaDon = db.HOA_DON.Include("HOP_DONG.SINH_VIEN")
                                           .FirstOrDefault(x => x.MaHoaDon == hd.MaHoaDon);
                if (fullHoaDon?.HOP_DONG?.SINH_VIEN != null)
                {
                    TenSinhVien = fullHoaDon.HOP_DONG.SINH_VIEN.HoTen;
                }
            }

            PrintCommand = new RelayCommand<FrameworkElement>(ActionPrint);
        }

        private void ActionPrint(FrameworkElement areaToPrint)
        {
            if (areaToPrint == null) return;
            PrintDialog printDialog = new PrintDialog();
            if (printDialog.ShowDialog() == true)
            {
                printDialog.PrintVisual(areaToPrint, "Hóa đơn KTX - " + CurrentHD.MaHoaDon);
            }
        }
    }
}
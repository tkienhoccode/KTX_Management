using KTX_Management.Models;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace KTX_Management.ViewModels
{
    public class SinhVienFormViewModel : BaseViewModel
    {
        public SINH_VIEN CurrentSV { get; set; }

        // Biến kiểm tra xem đang Thêm hay Sửa
        public bool IsAddMode { get; set; }

        // Mẹo xử lý ComboBox Giới Tính (0: Nam, 1: Nữ)
        private int _gioiTinhIndex;
        public int GioiTinhIndex
        {
            get => _gioiTinhIndex;
            set { _gioiTinhIndex = value; OnPropertyChanged(); }
        }

        public ICommand SaveCommand { get; set; }

        public SinhVienFormViewModel(SINH_VIEN sv, bool isAdd)
        {
            CurrentSV = sv;
            IsAddMode = isAdd;

            // Xử lý hiển thị giới tính lên ComboBox
            // Trong DB: true (1) = Nam, false (0) = Nữ
            if (CurrentSV.GioiTinh == true) GioiTinhIndex = 0;
            else if (CurrentSV.GioiTinh == false) GioiTinhIndex = 1;
            else GioiTinhIndex = 0; // Mặc định

            SaveCommand = new RelayCommand<Window>(ActionSave);
        }

        private void ActionSave(Window window)
        {
            // Cập nhật lại giới tính từ ComboBox vào Object
            CurrentSV.GioiTinh = (GioiTinhIndex == 0) ? true : false;

            // Cập nhật hệ số miễn giảm mặc định nếu rỗng
            if (CurrentSV.HeSoMienGiam == null) CurrentSV.HeSoMienGiam = 1;
            if (CurrentSV.TrangThai == null) CurrentSV.TrangThai = true;

            using (var db = new DB_QuanLyKyTucXaEntities2())
            {
                try
                {
                    if (IsAddMode)
                    {
                        // Kiểm tra trùng mã
                        if (db.SINH_VIEN.Any(x => x.MaSV == CurrentSV.MaSV))
                        {
                            MessageBox.Show("Mã sinh viên này đã tồn tại!", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                            return;
                        }
                        db.SINH_VIEN.Add(CurrentSV);
                    }
                    else
                    {
                        // Chế độ sửa
                        var svInDb = db.SINH_VIEN.Find(CurrentSV.MaSV);
                        if (svInDb != null)
                        {
                            svInDb.HoTen = CurrentSV.HoTen;
                            svInDb.CCCD = CurrentSV.CCCD;
                            svInDb.NgaySinh = CurrentSV.NgaySinh;
                            svInDb.GioiTinh = CurrentSV.GioiTinh;
                            svInDb.SDT = CurrentSV.SDT;
                            svInDb.Email = CurrentSV.Email;
                            svInDb.DiaChi = CurrentSV.DiaChi;
                            svInDb.MaLop = CurrentSV.MaLop;
                        }
                    }

                    db.SaveChanges();
                    MessageBox.Show("Lưu thông tin thành công!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);

                    // Đóng cửa sổ Form lại
                    window?.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi lưu dữ liệu: " + ex.Message, "Lỗi hệ thống", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
    }
}
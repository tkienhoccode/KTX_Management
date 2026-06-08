using KTX_Management.Models;
using System;
using System.Collections.ObjectModel;
using System.Data.Entity.Core.Objects;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using System.Data.SqlClient;

namespace KTX_Management.ViewModels
{
    public class HopDongFormViewModel : BaseViewModel
    {
        public HOP_DONG CurrentHD { get; set; }
        public bool IsAddMode { get; set; }

        private ObservableCollection<SINH_VIEN> _danhSachSinhVien;
        public ObservableCollection<SINH_VIEN> DanhSachSinhVien
        {
            get => _danhSachSinhVien;
            set { _danhSachSinhVien = value; OnPropertyChanged(); }
        }

        private ObservableCollection<PHONG> _danhSachPhong;
        public ObservableCollection<PHONG> DanhSachPhong
        {
            get => _danhSachPhong;
            set { _danhSachPhong = value; OnPropertyChanged(); }
        }

        public ICommand SaveCommand { get; set; }

        public HopDongFormViewModel(HOP_DONG hd, bool isAdd)
        {
            CurrentHD = hd;
            IsAddMode = isAdd;

            LoadComboBoxData();

            SaveCommand = new RelayCommand<Window>(ActionSave);
        }

        private void LoadComboBoxData()
        {
            using (var db = new DB_QuanLyKyTucXaEntities2())
            {
                DanhSachSinhVien = new ObservableCollection<SINH_VIEN>(db.SINH_VIEN.ToList());

                if (IsAddMode)
                {
                    DanhSachPhong = new ObservableCollection<PHONG>(db.PHONGs.Where(p => p.TrangThai == 1).ToList());
                }
                else
                {
                    DanhSachPhong = new ObservableCollection<PHONG>(db.PHONGs.ToList());
                }
            }
        }

        private void ActionSave(Window window)
        {
            if (CurrentHD.TienCoc == null) CurrentHD.TienCoc = 0;
            if (CurrentHD.TienThueThang == null) CurrentHD.TienThueThang = 0;

            using (var db = new DB_QuanLyKyTucXaEntities2())
            {
                // 1. ĐƯA BIẾN HỨNG KẾT QUẢ RA NGOÀI ĐỂ KHỐI CATCH CŨNG ĐỌC ĐƯỢC
                ObjectParameter ketQua = new ObjectParameter("KetQua", typeof(string));

                try
                {
                    if (IsAddMode)
                    {
                        db.sp_DangKyPhong(
                            CurrentHD.MaHopDong,
                            CurrentHD.MaSV,
                            CurrentHD.MaPhong,
                            CurrentHD.NgayBatDau,
                            CurrentHD.NgayKetThuc,
                            CurrentHD.TienCoc,
                            CurrentHD.TienThueThang,
                            ketQua
                        );

                        string message = ketQua.Value?.ToString();

                        if (!string.IsNullOrEmpty(message) && message.Contains("Lỗi"))
                        {
                            MessageBox.Show(message, "Từ chối đăng ký", MessageBoxButton.OK, MessageBoxImage.Warning);
                            return;
                        }
                        else
                        {
                            MessageBox.Show(message, "Thành công", MessageBoxButton.OK, MessageBoxImage.Information);
                        }
                    }
                    else
                    {
                        var hdInDb = db.HOP_DONG.Find(CurrentHD.MaHopDong);
                        if (hdInDb != null)
                        {
                            hdInDb.MaSV = CurrentHD.MaSV;
                            hdInDb.MaPhong = CurrentHD.MaPhong;
                            hdInDb.NgayBatDau = CurrentHD.NgayBatDau;
                            hdInDb.NgayKetThuc = CurrentHD.NgayKetThuc;
                            hdInDb.TienCoc = CurrentHD.TienCoc;
                            hdInDb.TienThueThang = CurrentHD.TienThueThang;
                            db.SaveChanges();
                            MessageBox.Show("Cập nhật hợp đồng thành công!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                        }
                    }

                    window?.Close();
                }
                catch (Exception ex)
                {
                    string realErrorMessage = "Lỗi hệ thống: " + ex.Message;

                    // Đào sâu vào Exception gốc để lấy SqlException từ SQL Server
                    if (ex.GetBaseException() is SqlException sqlException)
                    {
                     
                        if (sqlException.Errors.Count > 0)
                        {
                            realErrorMessage = sqlException.Errors[0].Message;
                        }
                    }
                    else if (ex.InnerException != null)
                    {
                        realErrorMessage = ex.InnerException.Message;
                    }

                    // Hiển thị chính xác thông báo từ Trigger
                    MessageBox.Show(realErrorMessage, "Từ chối thực hiện", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            
            }
        }
    }
}
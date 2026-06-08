using KTX_Management.Models;
using KTX_Management.Views;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace KTX_Management.ViewModels
{
    public class MainViewModel : BaseViewModel
    {
        private TAI_KHOAN _currentUser;

        // 1. THÔNG TIN NGƯỜI DÙNG TRÊN GIAO DIỆN
        private string _userName;
        public string UserName { get => _userName; set { _userName = value; OnPropertyChanged(); } }

        private string _userRole;
        public string UserRole { get => _userRole; set { _userRole = value; OnPropertyChanged(); } }

        // 2. BIẾN QUẢN LÝ MÀN HÌNH HIỂN THỊ (ContentControl)
        private object _currentView;
        public object CurrentView { get => _currentView; set { _currentView = value; OnPropertyChanged(); } }

        // 3. PHÂN QUYỀN ẨN/HIỆN MENU
        public Visibility MenuSinhVienVisibility => _currentUser.VaiTro == "SinhVien" ? Visibility.Collapsed : Visibility.Visible;
        public Visibility MenuPhongVisibility => _currentUser.VaiTro == "SinhVien" ? Visibility.Collapsed : Visibility.Visible;
        public Visibility MenuBaoCaoVisibility => (_currentUser.VaiTro == "SinhVien" || _currentUser.VaiTro == "NhanVien") ? Visibility.Collapsed : Visibility.Visible;

        // 4. KHAI BÁO CÁC LỆNH CHUYỂN TRANG
        public ICommand NavDashboardCommand { get; set; }
        public ICommand NavSinhVienCommand { get; set; }
        public ICommand NavPhongCommand { get; set; }
        public ICommand NavHopDongCommand { get; set; }
        public ICommand NavHoaDonCommand { get; set; }
        public ICommand NavBaoCaoCommand { get; set; }
        public ICommand DangXuatCommand { get; set; }

        // Hàm khởi tạo nhận dữ liệu User từ Login truyền sang
        public MainViewModel(TAI_KHOAN user)
        {
            _currentUser = user;
            UserName = user.TenDangNhap;
            UserRole = user.VaiTro;

            // Mặc định khi mở lên sẽ load trang chủ
            CurrentView = new DashboardView();

            // Gán lệnh chuyển trang (Instantiate các UserControl trong thư mục Views)
            NavDashboardCommand = new RelayCommand<object>((p) => CurrentView = new DashboardView());
            NavSinhVienCommand = new RelayCommand<object>((p) => CurrentView = new SinhVienView());
            NavPhongCommand = new RelayCommand<object>((p) => CurrentView = new PhongView());
            NavHopDongCommand = new RelayCommand<object>((p) => CurrentView = new HopDongView());
            NavHoaDonCommand = new RelayCommand<object>((p) => CurrentView = new HoaDonView());
            NavBaoCaoCommand = new RelayCommand<object>((p) => CurrentView = new ReportView());

            DangXuatCommand = new RelayCommand<object>(ActionDangXuat);
        }

        private void ActionDangXuat(object obj)
        {
            if (MessageBox.Show("Bạn có muốn đăng xuất?", "Xác nhận", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                // Mở lại form Login
                LoginWindow login = new LoginWindow();
                login.Show();

                // Đóng MainWindow hiện tại
                Window currentWindow = Application.Current.Windows.OfType<MainWindow>().FirstOrDefault();
                currentWindow?.Close();
            }
        }
    }
    
}

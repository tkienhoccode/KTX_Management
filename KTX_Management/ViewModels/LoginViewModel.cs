using KTX_Management.Models;
using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Windows;
using System.Windows.Controls;

namespace KTX_Management.ViewModels
{
    // -------------------------------------------------------------------------
    // THÊM CLASS NÀY ĐỂ LƯU PHIÊN ĐĂNG NHẬP XUYÊN SUỐT ỨNG DỤNG
    // -------------------------------------------------------------------------
    public static class HeThongSession
    {
        public static string VaiTroDangNhap { get; set; }
    }

    public class LoginViewModel : BaseViewModel
    {
        private string _username;
        public string Username
        {
            get => _username;
            set { _username = value; OnPropertyChanged("Username"); }
        }

        // Lệnh đăng nhập
        public RelayCommand<PasswordBox> LoginCommand { get; set; }

        public LoginViewModel()
        {
            // Khởi tạo lệnh đăng nhập, truyền PasswordBox từ giao diện xuống
            LoginCommand = new RelayCommand<PasswordBox>(ActionLogin);
        }

        private void ActionLogin(PasswordBox p)
        {
            string password = p.Password;

            if (string.IsNullOrEmpty(Username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu!", "Cảnh báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string hashPass = HashSHA256(password);

            // Kết nối Database kiểm tra
            using (var db = new DB_QuanLyKyTucXaEntities2())
            {
                var acc = db.TAI_KHOAN.FirstOrDefault(x => x.TenDangNhap == Username && x.MatKhau == hashPass && x.TrangThai == true);

                if (acc != null)
                {
                    MessageBox.Show($"Đăng nhập thành công!\nVai trò: {acc.VaiTro}", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);

                    
                    HeThongSession.VaiTroDangNhap = acc.VaiTro;

                    // 1. Tạo MainWindow
                    MainWindow main = new MainWindow();

                    // 2. Gắn MainViewModel vào giao diện và truyền tài khoản (acc) sang
                    main.DataContext = new MainViewModel(acc);

                    // 3. Mở MainWindow lên trước (để đảm bảo app không bị tắt)
                    main.Show();

                    // 4. Tìm đích danh form Login đang mở và đóng nó lại
                    var loginWindow = Application.Current.Windows.OfType<Views.LoginWindow>().FirstOrDefault();
                    if (loginWindow != null)
                    {
                        loginWindow.Close();
                    }
                }
                else
                {
                    MessageBox.Show("Sai tên đăng nhập hoặc mật khẩu!", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        // Hàm hỗ trợ mã hóa SHA-256
        private string HashSHA256(string input)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(input));
                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    builder.Append(bytes[i].ToString("X2"));
                }
                return builder.ToString();
            }
        }
    }
}
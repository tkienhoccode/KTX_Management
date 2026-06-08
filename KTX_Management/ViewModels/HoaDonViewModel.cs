using KTX_Management.Models;
using System;
using System.Collections.ObjectModel;
using System.Data.Entity.Core.Objects;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace KTX_Management.ViewModels
{
    public class HoaDonViewModel : BaseViewModel
    {
        private ObservableCollection<HOA_DON> _danhSachHoaDon;
        public ObservableCollection<HOA_DON> DanhSachHoaDon
        {
            get => _danhSachHoaDon;
            set { _danhSachHoaDon = value; OnPropertyChanged(); }
        }

        private HOA_DON _selectedHoaDon;
        public HOA_DON SelectedHoaDon
        {
            get => _selectedHoaDon;
            set { _selectedHoaDon = value; OnPropertyChanged(); }
        }

        private string _searchText;
        public string SearchText
        {
            get => _searchText;
            set { _searchText = value; OnPropertyChanged(); }
        }

        // Biến lưu trạng thái lọc: 0=Tất cả, 1=Chưa TT (Dùng View), 2=Đã TT
        private int _currentFilter = 0;

        public ICommand SearchCommand { get; set; }
        public ICommand FilterAllCommand { get; set; }
        public ICommand FilterUnpaidCommand { get; set; }
        public ICommand PayCommand { get; set; }
        public ICommand ViewDetailCommand { get; set; }
        public ICommand CreateInvoicesCommand { get; set; }
        public ICommand ScanOverdueCommand { get; set; }

        // CONSTRUCTOR
        public HoaDonViewModel()
        {
            LoadData();

            SearchCommand = new RelayCommand<object>((p) => LoadData());

            FilterAllCommand = new RelayCommand<object>((p) => { _currentFilter = 0; LoadData(); });

            FilterUnpaidCommand = new RelayCommand<object>((p) => { _currentFilter = 1; LoadData(); });

            // Lệnh thanh toán (Chỉ chạy được khi đã chọn 1 dòng VÀ dòng đó chưa thanh toán hoặc trễ hạn)
            PayCommand = new RelayCommand<object>(ActionPay, (p) => SelectedHoaDon != null && SelectedHoaDon.TrangThaiThanhToan != 2);

            // Gán lệnh xem chi tiết ở trong Constructor
            ViewDetailCommand = new RelayCommand<object>((p) => ActionViewDetail(), (p) => SelectedHoaDon != null);

            CreateInvoicesCommand = new RelayCommand<object>((p) => ActionCreateInvoices());
            ScanOverdueCommand = new RelayCommand<object>((p) => ActionScanOverdue());
        }

        private void ActionViewDetail()
        {
            // Tạo Window và gắn ViewModel
            Views.HoaDonDetailForm detailForm = new Views.HoaDonDetailForm();
            detailForm.DataContext = new HoaDonDetailViewModel(SelectedHoaDon);
            detailForm.ShowDialog();
        }

        private void LoadData()
        {
            using (var db = new DB_QuanLyKyTucXaEntities2())
            {
                var query = db.HOA_DON.AsQueryable();

                // Lọc theo thanh tìm kiếm
                if (!string.IsNullOrEmpty(SearchText))
                {
                    query = query.Where(x => x.MaHoaDon.Contains(SearchText) || x.MaHopDong.Contains(SearchText));
                }

                // NHÚNG VIEW CƠ SỞ DỮ LIỆU Ở ĐÂY
                if (_currentFilter == 1) // Nút "Chưa thanh toán"
                {
                    // Truy vấn vào View vw_HoaDonChuaThanhToan để lấy danh sách các Mã hóa đơn đang nợ (bao gồm trạng thái 1 và 3)
                    var danhSachMaNoTuView = db.vw_HoaDonChuaThanhToan.Select(v => v.MaHoaDon).ToList();

                    // Lọc bảng HOA_DON trên giao diện chỉ hiển thị những mã có trong View
                    query = query.Where(x => danhSachMaNoTuView.Contains(x.MaHoaDon));
                }
                else if (_currentFilter != 0)
                {
                    // Lọc bình thường cho các trạng thái khác (ví dụ trạng thái 2: Đã thanh toán)
                    query = query.Where(x => x.TrangThaiThanhToan == _currentFilter);
                }

                DanhSachHoaDon = new ObservableCollection<HOA_DON>(query.ToList());
            }
        }

        private void ActionPay(object obj)
        {
            if (MessageBox.Show("Bạn có xác nhận thanh toán hóa đơn này?", "Xác nhận", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                using (var db = new DB_QuanLyKyTucXaEntities2())
                {
                    try
                    {
                        // Tạo một ObjectParameter hứng kết quả chữ trả về từ Stored Procedure
                        ObjectParameter ketQua = new ObjectParameter("KetQua", typeof(string));

                        // Gọi SP Thanh toán (Truyền vào Mã HĐ)
                        db.sp_ThanhToanHoaDon(SelectedHoaDon.MaHoaDon, ketQua);

                        MessageBox.Show(ketQua.Value.ToString(), "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                        LoadData(); // Load lại DS sau khi thanh toán
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi khi thanh toán: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }
        private void ActionCreateInvoices()
        {
            if (MessageBox.Show("Bạn có muốn phát hành hóa đơn cho toàn bộ hợp đồng đang hiệu lực trong tháng này?", "Xác nhận", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                using (var db = new DB_QuanLyKyTucXaEntities2())
                {
                    int currentMonth = DateTime.Now.Month;
                    int currentYear = DateTime.Now.Year;

                    // Gọi thủ tục dùng CURSOR của bạn
                    db.sp_LapHoaDonHangLoat(currentMonth, currentYear);

                    MessageBox.Show($"Đã chạy trình tạo hóa đơn tự động cho tháng {currentMonth}/{currentYear}!", "Thành công", MessageBoxButton.OK, MessageBoxImage.Information);
                    LoadData(); // Load lại lưới để thấy các hóa đơn mới
                }
            }
        }

        private void ActionScanOverdue()
        {
            using (var db = new DB_QuanLyKyTucXaEntities2())
            {
                // Gọi thủ tục dùng CURSOR quét hóa đơn trễ hạn
                db.sp_XuLyHoaDonQuaHan();
                MessageBox.Show("Đã quét và cập nhật trạng thái các hóa đơn quá hạn!", "Thành công", MessageBoxButton.OK, MessageBoxImage.Information);
                LoadData();
            }
        }
    }
}
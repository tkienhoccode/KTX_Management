using KTX_Management.Models;
using KTX_Management.Views;
using System;
using System.Collections.ObjectModel;
using System.Data.Entity;
using System.Data.Entity.Core.Objects;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace KTX_Management.ViewModels
{
    public class HopDongViewModel : BaseViewModel
    {
        private ObservableCollection<HOP_DONG> _listHopDong;
        public ObservableCollection<HOP_DONG> ListHopDong
        {
            get => _listHopDong;
            set { _listHopDong = value; OnPropertyChanged(); }
        }

        private HOP_DONG _selectedHD;
        public HOP_DONG SelectedHD
        {
            get => _selectedHD;
            set { _selectedHD = value; OnPropertyChanged(); }
        }

        private string _searchKeyword;
        public string SearchKeyword
        {
            get => _searchKeyword;
            set { _searchKeyword = value; OnPropertyChanged(); }
        }

        public ICommand SearchCommand { get; set; }
        public ICommand AddCommand { get; set; }
        public ICommand DeleteCommand { get; set; }

        public ICommand LiquidateCommand { get; set; }

        public HopDongViewModel()
        {
            LoadData();

            // Xóa các dòng cũ và thay bằng:

            // Vì canExecute mặc định là null (luôn chạy được), ta chỉ cần truyền hàm execute
            SearchCommand = new RelayCommand<object>((p) => SearchData());

            AddCommand = new RelayCommand<object>((p) => OpenAddForm());

            // Hàm Delete có điều kiện: execute TRƯỚC, canExecute SAU
            DeleteCommand = new RelayCommand<object>((p) => DeleteHopDong(), (p) => SelectedHD != null);

            LiquidateCommand = new RelayCommand<object>((p) => ActionLiquidate(), (p) => SelectedHD != null && SelectedHD.TrangThai == 1);
        }

        private void LoadData()
        {
            using (var db = new DB_QuanLyKyTucXaEntities2())
            {
                // Gọi Include để lấy luôn thông tin tên SV và Tên phòng hiển thị lên DataGrid
                ListHopDong = new ObservableCollection<HOP_DONG>(db.HOP_DONG.Include("SINH_VIEN").Include("PHONG").ToList());
            }
        }

        private void SearchData()
        {
            using (var db = new DB_QuanLyKyTucXaEntities2())
            {
                if (string.IsNullOrEmpty(SearchKeyword))
                {
                    LoadData();
                }
                else
                {
                    var result = db.HOP_DONG.Include("SINH_VIEN").Include("PHONG")
                                   .Where(x => x.MaHopDong.Contains(SearchKeyword) || x.MaSV.Contains(SearchKeyword))
                                   .ToList();
                    ListHopDong = new ObservableCollection<HOP_DONG>(result);
                }
            }
        }

        private void OpenAddForm()
        {
            var newHD = new HOP_DONG() { NgayBatDau = System.DateTime.Now, NgayKetThuc = System.DateTime.Now.AddYears(1) };
            HopDongForm form = new HopDongForm();
            form.DataContext = new HopDongFormViewModel(newHD, true);
            form.ShowDialog();

            // Tải lại dữ liệu sau khi tắt form
            LoadData();
        }


        private void DeleteHopDong()
        {
            var result = MessageBox.Show($"Bạn có chắc muốn hủy hợp đồng {SelectedHD.MaHopDong}?", "Xác nhận", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (result == MessageBoxResult.Yes)
            {
                using (var db = new DB_QuanLyKyTucXaEntities2())
                {
                    try
                    {
                        // 1. Khai báo tham số hứng kết quả trả về
                        System.Data.Entity.Core.Objects.ObjectParameter ketQua = new System.Data.Entity.Core.Objects.ObjectParameter("KetQua", typeof(string));

                        // 2. Gọi thẳng Stored Procedure Hủy Hợp Đồng
                        db.sp_HuyHopDong(SelectedHD.MaHopDong, ketQua);

                        string message = ketQua.Value.ToString();

                        // 3. Xử lý thông báo
                        if (message.Contains("Lỗi"))
                        {
                            MessageBox.Show(message, "Thông báo từ Cơ sở dữ liệu", MessageBoxButton.OK, MessageBoxImage.Warning);
                        }
                        else
                        {
                            MessageBox.Show(message, "Thành công", MessageBoxButton.OK, MessageBoxImage.Information);
                            LoadData(); // Load lại DataGrid sau khi hủy thành công
                        }
                    }
                    catch (System.Exception ex)
                    {
                        MessageBox.Show("Lỗi hệ thống: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }
        private void ActionLiquidate()
        {
            var result = MessageBox.Show($"Bạn có chắc muốn THANH LÝ hợp đồng {SelectedHD.MaHopDong}?\nHệ thống sẽ tự động đối trừ tiền cọc và nợ của sinh viên.", "Xác nhận", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result == MessageBoxResult.Yes)
            {
                using (var db = new DB_QuanLyKyTucXaEntities2())
                {
                    try
                    {
                        // Dùng ObjectParameter để hứng biến @KetQua OUTPUT
                        ObjectParameter ketQua = new ObjectParameter("KetQua", typeof(string));

                        // Gọi SP Thanh lý
                        db.sp_ThanhLyHopDong(SelectedHD.MaHopDong, ketQua);

                        string message = ketQua.Value.ToString();

                        if (message.Contains("Lỗi"))
                        {
                            MessageBox.Show(message, "Cảnh báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                        }
                        else
                        {
                            // Báo cáo số tiền thối lại/đóng thêm
                            MessageBox.Show(message, "Kết quả thanh lý", MessageBoxButton.OK, MessageBoxImage.Information);
                            LoadData();
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi hệ thống: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }
    }
}

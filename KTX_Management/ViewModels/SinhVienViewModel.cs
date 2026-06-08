using KTX_Management.Models;
using KTX_Management.Views;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace KTX_Management.ViewModels
{
    public class SinhVienViewModel : BaseViewModel
    {
        private ObservableCollection<SINH_VIEN> _danhSachSV;
        public ObservableCollection<SINH_VIEN> DanhSachSV
        {
            get => _danhSachSV;
            set { _danhSachSV = value; OnPropertyChanged(); }
        }

        private SINH_VIEN _selectedSV;
        public SINH_VIEN SelectedSV
        {
            get => _selectedSV;
            set { _selectedSV = value; OnPropertyChanged(); }
        }

        private string _searchText;
        public string SearchText
        {
            get => _searchText;
            set { _searchText = value; OnPropertyChanged(); }
        }

        public ICommand SearchCommand { get; set; }
        public ICommand AddCommand { get; set; }
        public ICommand EditCommand { get; set; }
        public ICommand DeleteCommand { get; set; }

        public SinhVienViewModel()
        {
            LoadData();

            SearchCommand = new RelayCommand<object>((p) => LoadData());
            AddCommand = new RelayCommand<object>(ActionAdd);
            EditCommand = new RelayCommand<object>(ActionEdit, (p) => SelectedSV != null);
            DeleteCommand = new RelayCommand<object>(ActionDelete, (p) => SelectedSV != null);
        }

        private void LoadData()
        {
            using (var db = new DB_QuanLyKyTucXaEntities2())
            {
                var query = db.SINH_VIEN.AsQueryable();

                if (!string.IsNullOrEmpty(SearchText))
                {
                    query = query.Where(x => x.HoTen.Contains(SearchText) || x.MaSV.Contains(SearchText));
                }

                DanhSachSV = new ObservableCollection<SINH_VIEN>(query.ToList());
            }
        }

        private void ActionAdd(object obj)
        {
            SinhVienForm form = new SinhVienForm();
            form.DataContext = new SinhVienFormViewModel(new SINH_VIEN(), true);
            form.ShowDialog();
            LoadData();
        }

        private void ActionEdit(object obj)
        {
            SinhVienForm form = new SinhVienForm();
            form.DataContext = new SinhVienFormViewModel(SelectedSV, false);
            form.ShowDialog();
            LoadData();
        }

        private void ActionDelete(object obj)
        {
            // -------------------------------------------------------------------------
            // LẤY QUYỀN TỪ PHIÊN ĐĂNG NHẬP THẬT
            // -------------------------------------------------------------------------
            string vaiTroHienTai = HeThongSession.VaiTroDangNhap;

            // Nếu người đang dùng máy có vai trò là "NhanVien" -> Chặn lại
            if (vaiTroHienTai == "NhanVien")
            {
                MessageBox.Show("Từ chối truy cập: Tài khoản Nhân viên không được cấp quyền xóa dữ liệu!",
                                "Cảnh báo phân quyền",
                                MessageBoxButton.OK,
                                MessageBoxImage.Warning);
                return; // Kết thúc lệnh tại đây
            }

            // Nếu lọt qua được if ở trên (nghĩa là Admin) -> Thực hiện xóa
            if (MessageBox.Show("Bạn có chắc chắn muốn xóa sinh viên này?", "Xác nhận", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                using (var db = new DB_QuanLyKyTucXaEntities2())
                {
                    try
                    {
                        var sv = db.SINH_VIEN.Find(SelectedSV.MaSV);
                        if (sv != null)
                        {
                            db.SINH_VIEN.Remove(sv);
                            db.SaveChanges();
                            MessageBox.Show("Xóa thành công!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                            LoadData();
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi ràng buộc CSDL: Không thể xóa sinh viên này vì đang có hợp đồng hoặc lỗi vi phạm.\nChi tiết: " + ex.Message, "Lỗi toàn vẹn dữ liệu", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }
    }
}
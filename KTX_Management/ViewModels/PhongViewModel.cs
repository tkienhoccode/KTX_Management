using KTX_Management.Models;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using System.Data.Entity;

namespace KTX_Management.ViewModels
{
    public class PhongViewModel : BaseViewModel
    {
        private ObservableCollection<PHONG> _danhSachPhong;
        public ObservableCollection<PHONG> DanhSachPhong
        {
            get => _danhSachPhong;
            set { _danhSachPhong = value; OnPropertyChanged(); }
        }

        // 1. Thêm biến lưu phòng đang được click chọn
        private PHONG _selectedPhong;
        public PHONG SelectedPhong
        {
            get => _selectedPhong;
            set
            {
                _selectedPhong = value;
                OnPropertyChanged();
                LoadSinhVienTrongPhong(); // Mỗi khi click phòng khác, tự gọi hàm lấy sinh viên
            }
        }

        // 2. Thêm List chứa sinh viên của phòng đó
        private ObservableCollection<vw_DanhSachSVDangO> _danhSachSinhVienPhong;
        public ObservableCollection<vw_DanhSachSVDangO> DanhSachSinhVienPhong
        {
            get => _danhSachSinhVienPhong;
            set { _danhSachSinhVienPhong = value; OnPropertyChanged(); }
        }

        private string _searchText;
        public string SearchText
        {
            get => _searchText;
            set { _searchText = value; OnPropertyChanged(); }
        }

        public ICommand SearchCommand { get; set; }

        public PhongViewModel()
        {
            LoadData();
            SearchCommand = new RelayCommand<object>((p) => LoadData());
        }

        private void LoadData()
        {
            using (var db = new DB_QuanLyKyTucXaEntities2())
            {
                var query = db.PHONGs.Include("TOA_NHA").AsQueryable();

                if (!string.IsNullOrEmpty(SearchText))
                {
                    query = query.Where(x => x.TenPhong.Contains(SearchText) || x.MaPhong.Contains(SearchText));
                }

                DanhSachPhong = new ObservableCollection<PHONG>(query.ToList());
            }
        }

        // 3. Hàm tải danh sách sinh viên dựa trên Hợp Đồng đang hiệu lực
        private void LoadSinhVienTrongPhong()
        {
            if (SelectedPhong == null)
            {
                DanhSachSinhVienPhong = null;
                return;
            }

            using (var db = new DB_QuanLyKyTucXaEntities2())
            {
                // Gọi thẳng vào View trong SQL Server, lọc theo Mã Phòng
                var sinhViens = db.vw_DanhSachSVDangO
                                  .Where(v => v.MaPhong == SelectedPhong.MaPhong)
                                  .ToList();

                DanhSachSinhVienPhong = new ObservableCollection<vw_DanhSachSVDangO>(sinhViens);
            }
        }
    }
}
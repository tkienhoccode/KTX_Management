using KTX_Management.Models;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace KTX_Management.ViewModels
{
    public class ReportViewModel : BaseViewModel
    {
        private ObservableCollection<LICH_SU_HOAT_DONG> _danhSachLichSu;
        public ObservableCollection<LICH_SU_HOAT_DONG> DanhSachLichSu
        {
            get => _danhSachLichSu;
            set { _danhSachLichSu = value; OnPropertyChanged(); }
        }
        // 1. Doanh thu đã thu
        private decimal _tongDoanhThu;
        public decimal TongDoanhThu { get => _tongDoanhThu; set { _tongDoanhThu = value; OnPropertyChanged(); } }

        private int _soHoaDonDaThanhToan;
        public int SoHoaDonDaThanhToan { get => _soHoaDonDaThanhToan; set { _soHoaDonDaThanhToan = value; OnPropertyChanged(); } }

        // 2. Tiền nợ trong hạn (Trạng thái = 1)
        private decimal _tongNoChuaThu;
        public decimal TongNoChuaThu { get => _tongNoChuaThu; set { _tongNoChuaThu = value; OnPropertyChanged(); } }

        // 3. Tiền nợ quá hạn (Trạng thái = 3)
        private decimal _tongNoQuaHan;
        public decimal TongNoQuaHan { get => _tongNoQuaHan; set { _tongNoQuaHan = value; OnPropertyChanged(); } }

        private int _soHoaDonQuaHan;
        public int SoHoaDonQuaHan { get => _soHoaDonQuaHan; set { _soHoaDonQuaHan = value; OnPropertyChanged(); } }

        // 4. Tiền phạt vi phạm
        private decimal _tongTienPhat;
        public decimal TongTienPhat { get => _tongTienPhat; set { _tongTienPhat = value; OnPropertyChanged(); } }

        // Các lệnh (Commands)
        public ICommand RefreshCommand { get; set; }
        public ICommand BackupCommand { get; set; }

        public ReportViewModel()
        {
            LoadData();
            RefreshCommand = new RelayCommand<object>((p) => LoadData());
            BackupCommand = new RelayCommand<object>((p) => ActionBackup());
        }

        private void LoadData()
        {
            using (var db = new DB_QuanLyKyTucXaEntities2())
            {
                // Tiền đã thu (Trạng thái 2)
                var paidInvoices = db.HOA_DON.Where(x => x.TrangThaiThanhToan == 2).ToList();
                SoHoaDonDaThanhToan = paidInvoices.Count;
                TongDoanhThu = paidInvoices.Sum(x => (decimal?)x.TongTien) ?? 0;

                // Tiền nợ trong hạn (Trạng thái 1)
                TongNoChuaThu = db.HOA_DON.Where(x => x.TrangThaiThanhToan == 1)
                                          .Sum(x => (decimal?)x.TongTien) ?? 0;

                // Tiền nợ quá hạn (Trạng thái 3)
                var overdueInvoices = db.HOA_DON.Where(x => x.TrangThaiThanhToan == 3).ToList();
                SoHoaDonQuaHan = overdueInvoices.Count;
                TongNoQuaHan = overdueInvoices.Sum(x => (decimal?)x.TongTien) ?? 0;

                // Tiền phạt vi phạm
                TongTienPhat = db.VI_PHAM.Sum(x => (decimal?)x.MucPhat) ?? 0;
                DanhSachLichSu = new ObservableCollection<LICH_SU_HOAT_DONG>(db.LICH_SU_HOAT_DONG.OrderByDescending(x => x.NgayThucHien).ToList()
);
            }
        }

        private void ActionBackup()
        {
            string backupPath = @"C:\Backup_KTX\KTX_Full.bak";

            var result = MessageBox.Show($"Hệ thống sẽ sao lưu toàn bộ cơ sở dữ liệu vào đường dẫn:\n{backupPath}\n\nBạn có muốn tiếp tục?", "Xác nhận Sao lưu", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                using (var db = new DB_QuanLyKyTucXaEntities2())
                {
                    try
                    {
                        string sqlCommand = $@"
                            BACKUP DATABASE DB_QuanLyKyTucXa 
                            TO DISK = '{backupPath}' 
                            WITH FORMAT, INIT, 
                            NAME = 'Full Backup KTX', SKIP, NOREWIND, NOUNLOAD, STATS = 10";

                        db.Database.ExecuteSqlCommand(System.Data.Entity.TransactionalBehavior.DoNotEnsureTransaction, sqlCommand);

                        MessageBox.Show("Sao lưu cơ sở dữ liệu thành công!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    catch (System.Exception ex)
                    {
                        MessageBox.Show("Lỗi sao lưu (Hãy đảm bảo ổ C:\\ có thư mục Backup_KTX): \n" + ex.Message, "Lỗi SQL", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }
    }
}
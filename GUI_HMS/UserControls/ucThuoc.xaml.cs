using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using DTO_HMS;
using BUS_HMS;

namespace GUI_HMS.UserControls
{
    /// <summary>
    /// Interaction logic for ucThuoc.xaml
    /// </summary>
    public partial class ucThuoc : UserControl
    {
        private BUS_Thuoc BUS = new BUS_Thuoc();
        private int selectedThuocID = -1; // Lưu ID thuốc được chọn

        public ucThuoc()
        {
            InitializeComponent();
            LoadData();
            SetDefaultState();
        }
        private void SetDefaultState()
        {
            btnSave.IsEnabled = false;
            btnEdit.IsEnabled = false;
            btnDelete.IsEnabled = false;
            btnThem.IsEnabled = true;
        }

        private void LoadData()
        {
            dgThuoc.ItemsSource = BUS.GetList();
            ClearFields();
        }

        private void ClearFields()
        {
            txtNhaCungCap.Clear();
            txtTen.Clear();
            txtSoLuong.Clear();
            dtpNgayHetHan.SelectedDate = null;
            selectedThuocID = -1;
            SetDefaultState();
        }
        private bool ValidateInput(out int soLuong)
        {
            soLuong = 0;
            if (string.IsNullOrWhiteSpace(txtTen.Text) ||
                string.IsNullOrWhiteSpace(txtNhaCungCap.Text) ||
                string.IsNullOrWhiteSpace(txtSoLuong.Text) ||
                !dtpNgayHetHan.SelectedDate.HasValue)
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin thuốc!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (!int.TryParse(txtSoLuong.Text, out soLuong) || soLuong < 0)
            {
                MessageBox.Show("Số lượng phải là một số nguyên dương hợp lệ!", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }

            if (dtpNgayHetHan.SelectedDate.Value < DateTime.Today)
            {
                MessageBox.Show("Ngày hết hạn phải lớn hơn hoặc bằng ngày hôm nay!", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }
            return true;
        }
        private void btnThem_Click(object sender, RoutedEventArgs e)
        {
            //ClearForm();
            btnSave.IsEnabled = true;
            btnEdit.IsEnabled = false;
            btnDelete.IsEnabled = false;
           
        }

        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (selectedThuocID == -1)
            {
                MessageBox.Show("Vui lòng chọn thuốc cần sửa!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!ValidateInput(out int soLuong)) return;

            var thuoc = new DTO_Thuoc(selectedThuocID, txtNhaCungCap.Text.Trim(), txtTen.Text.Trim(), soLuong, dtpNgayHetHan.SelectedDate.Value);

            if (BUS.Update(thuoc))
            {
                MessageBox.Show("Cập nhật thuốc thành công!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                LoadData();
            }
            else
            {
                MessageBox.Show("Cập nhật thất bại!", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (selectedThuocID == -1)
            {
                MessageBox.Show("Vui lòng chọn thuốc cần xóa!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show("Bạn có chắc muốn xóa thuốc này?", "Xác nhận", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result == MessageBoxResult.Yes)
            {
                if (BUS.Delete(selectedThuocID))
                {
                    MessageBox.Show("Xóa thuốc thành công!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                    LoadData();
                }
                else
                {
                    MessageBox.Show("Xóa thất bại!", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {

            if (!ValidateInput(out int soLuong)) return;

            var thuoc = new DTO_Thuoc(0, txtNhaCungCap.Text.Trim(), txtTen.Text.Trim(), soLuong, dtpNgayHetHan.SelectedDate.Value);

            if (BUS.Insert(thuoc))
            {
                MessageBox.Show("Thêm thuốc thành công!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                LoadData();
            }
            else
            {
                MessageBox.Show("Thêm thuốc thất bại!", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void dgThuoc_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgThuoc.SelectedItem is DTO_Thuoc selectedThuoc)
            {
                selectedThuocID = selectedThuoc.IDThuoc;
                txtNhaCungCap.Text = selectedThuoc.NhaCungCap;
                txtTen.Text = selectedThuoc.TenThuoc;
                txtSoLuong.Text = selectedThuoc.SoLuong.ToString();
                dtpNgayHetHan.SelectedDate = selectedThuoc.NgayHetHan;

                btnEdit.IsEnabled = true;
                btnDelete.IsEnabled = true;
                btnSave.IsEnabled = true;
            }
            else
            {
                ClearFields();
            }
        }
    }
}

using System;
using System.Windows;
using System.Windows.Controls;
using DTO_HMS;
using BUS_HMS;

namespace GUI_HMS.UserControls
{
    /// <summary>
    /// Interaction logic for ucDungCu.xaml
    /// </summary>
    public partial class ucDungCu : UserControl
    {
        private BUS_DungCu BUS = new BUS_DungCu();
        private int selectedDungCuID = -1;

        public ucDungCu()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            dgDungCu.ItemsSource = BUS.GetList();
            ResetForm();
        }

        private void ResetForm()
        {
            txtNhaCungCap.Text = "";
            txtTen.Text = "";
            txtSoLuong.Text = "";
            rbDSD.IsChecked = false;
            rbCSD.IsChecked = false;
            rbH.IsChecked = false;
            selectedDungCuID = -1;
        }

        private void btnThem_Click(object sender, RoutedEventArgs e)
        {
            ResetForm();
        }

        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (selectedDungCuID == -1)
            {
                MessageBox.Show("Vui lòng chọn dụng cụ cần sửa!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtNhaCungCap.Text) || string.IsNullOrWhiteSpace(txtTen.Text) || string.IsNullOrWhiteSpace(txtSoLuong.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(txtSoLuong.Text, out int soLuong) || soLuong < 0)
            {
                MessageBox.Show("Số lượng không hợp lệ!", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            string tinhTrang = rbDSD.IsChecked == true ? "Đã sử dụng" : rbCSD.IsChecked == true ? "Chưa sử dụng" : rbH.IsChecked == true ? "Hỏng" : "Không xác định";

            var dungCu = new DTO_DungCu(selectedDungCuID, txtNhaCungCap.Text.Trim(), txtTen.Text.Trim(), soLuong, DateTime.Now, tinhTrang);

            if (BUS.Update(dungCu))
            {
                MessageBox.Show("Cập nhật dụng cụ thành công!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                LoadData();
            }
            else
            {
                MessageBox.Show("Cập nhật thất bại!", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (selectedDungCuID == -1)
            {
                MessageBox.Show("Vui lòng chọn dụng cụ cần xóa!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show("Bạn có chắc muốn xóa dụng cụ này?", "Xác nhận", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result == MessageBoxResult.Yes)
            {
                if (BUS.Delete(selectedDungCuID))
                {
                    MessageBox.Show("Xóa dụng cụ thành công!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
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
            if (selectedDungCuID == -1)
            {
                btnThem_Click(sender, e);
            }
            else
            {
                btnEdit_Click(sender, e);
            }
        }

        private void dgDungCu_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgDungCu.SelectedItem is DTO_DungCu selectedDungCu)
            {
                selectedDungCuID = selectedDungCu.IDDungCu;
                txtNhaCungCap.Text = selectedDungCu.NhaCungCap;
                txtTen.Text = selectedDungCu.TenDungCu;
                txtSoLuong.Text = selectedDungCu.SoLuong.ToString();

                if (selectedDungCu.TinhTrang == "Đã sử dụng")
                    rbDSD.IsChecked = true;
                else if (selectedDungCu.TinhTrang == "Chưa sử dụng")
                    rbCSD.IsChecked = true;
                else if (selectedDungCu.TinhTrang == "Hỏng")
                    rbH.IsChecked = true;
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Data;
using System.Windows.Shapes;
using DTO_HMS;
using BUS_HMS;

namespace GUI_HMS.UserControls
{
    /// <summary>
    /// Interaction logic for ucBenhNhan.xaml
    /// </summary>
    public partial class ucBenhNhan : UserControl
    {
        BUS_BenhNhan busbn = new BUS_BenhNhan();
        DTO_BenhNhan bn = new DTO_BenhNhan();
        public ucBenhNhan()
        {
            InitializeComponent();
            Loaddata();
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {

        }

        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            int ID = Convert.ToInt32(lblID.Content);
            string gt = "";
            if (rbNam.IsChecked == true)
                gt = "Nam";
            else if (rbNu.IsChecked == true)
                gt = "Nữ";
            TextRange DiaChi = new TextRange(rtbDiaChi.Document.ContentStart, rtbDiaChi.Document.ContentEnd);
            bn = new DTO_BenhNhan(
                ID,
                txtHoTen.Text,
                gt,
                dtpNgaySinh.SelectedDate.Value,
                txtSDT.Text,
                txtEmail.Text,
                DiaChi.Text.Trim()
                );
            busbn.Update(bn);
            Loaddata();
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            int ID = Convert.ToInt32(lblID.Content);
            busbn.Delete(ID);
            Loaddata();
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            string gt = "";
            if (rbNam.IsChecked == true)
                gt = "Nam";
            else if (rbNu.IsChecked == true)
                gt = "Nữ";
            TextRange DiaChi = new TextRange(rtbDiaChi.Document.ContentStart, rtbDiaChi.Document.ContentEnd);
            bn = new DTO_BenhNhan(
                0,
                txtHoTen.Text,
                gt,
                dtpNgaySinh.SelectedDate.Value,
                txtSDT.Text,
                txtEmail.Text,
                DiaChi.Text.Trim()
                );
            busbn.Insert(bn);
            Loaddata();
        }
        private void btnKham_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            if (button != null)
            {
                var row = DataGridRow.GetRowContainingElement(button);
                if (row != null)
                {
                    var selected = row.Item as DTO_BenhNhan;
                    if (selected != null)
                    {
                        ucHoSoBenhAn.bn = selected;
                        Window parentWindow = Window.GetWindow(this);

                        // Ép kiểu về FMain để gọi phương thức KhamBenh()
                        if (parentWindow is FMain fMain)
                        {
                            fMain.KhamBenh();
                        }
                        else
                        {
                            MessageBox.Show("Không thể tìm thấy cửa sổ chính hoặc không đúng kiểu!");
                        }

                    }
                }
            }
        }

        private void Loaddata()
        {
            busbn.GetList();
            dgBenhNhan.ItemsSource = busbn.GetList();
        }
        private void dgBenhNhan_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if(dgBenhNhan.SelectedItem is DTO_BenhNhan selected)
            {
                txtHoTen.Text = selected.HoTen;
                txtEmail.Text = selected.Email;
                txtSDT.Text = selected.SoDienThoai;
                dtpNgaySinh.SelectedDate = selected.NgaySinh;
                if (selected.GioiTinh == "Nam")
                    rbNam.IsChecked = true;
                else if (selected.GioiTinh == "Nữ")
                    rbNu.IsChecked = true;
                rtbDiaChi.Document.Blocks.Clear();
                rtbDiaChi.Document.Blocks.Add(new Paragraph(new Run(selected.DiaChi)));
                lblID.Content = selected.ID;
            }

        }
    }
}

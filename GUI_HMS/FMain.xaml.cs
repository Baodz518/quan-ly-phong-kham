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
using System.Windows.Shapes;
using System.ComponentModel;
using DTO_HMS;


namespace GUI_HMS
{
    /// <summary>
    /// Interaction logic for FMain.xaml
    /// </summary>
    public partial class FMain : Window
    {
        public FMain()
        {
            InitializeComponent();
        }

        private void LoadView(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            switch (button?.Tag.ToString())
            {
                case "FPatient":
                    MainContent.Content = new UserControls.ucBenhNhan();
                    break;
                case "FMedicalRecord":
                    UserControls.ucHoSoBenhAn.bn = new DTO_BenhNhan();
                    MainContent.Content = new UserControls.ucHoSoBenhAn();

                    break;
                case "FQLThuoc":
                    MainContent.Content = new UserControls.ucThuoc();
                    break;
                case "FQLDungCu":
                    MainContent.Content = new UserControls.ucNhapThuoc();
                    break;
                case "FBill":
                    MainContent.Content = new UserControls.ucXuatKho();
                    break;
                case "FQLNhanVien":
                    MainContent.Content = new UserControls.ucNhanVien();
                    break;
            }
        }
        public void KhamBenh()
        {
            MainContent.Content = new UserControls.ucHoSoBenhAn();
        }
        private void miDoiMatKhau_Click(object sender, RoutedEventArgs e)
        {
            FDoiMatKhau fDoiMatKhau = new FDoiMatKhau();
            fDoiMatKhau.ShowDialog();
        }
        private void miexit_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}

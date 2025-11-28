using BUS_HMS;
using DTO_HMS;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;

namespace GUI_HMS.UserControls
{
    /// <summary>
    /// Interaction logic for ucHoSoBenhAn.xaml
    /// </summary>
    public partial class ucHoSoBenhAn : UserControl
    {
        BUS_KhamBenh KhamBenh = new BUS_KhamBenh();
        BUS_BenhNhan benhNhan = new BUS_BenhNhan();
        public static DTO_BenhNhan bn = new DTO_BenhNhan();
        public ucHoSoBenhAn()
        {
            InitializeComponent();
            LoadData();
        }
        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {

        }

        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            TextRange TrieuChung = new TextRange(rtbTrieuChung.Document.ContentStart, rtbTrieuChung.Document.ContentEnd);

            TextRange ChanDoan = new TextRange(rtbChanDoan.Document.ContentStart, rtbChanDoan.Document.ContentEnd);
            DateTime dtn = DateTime.Now;
            var bn1 = new DTO_KhamBenh(
                Convert.ToInt32(lblID.Content),
                Convert.ToInt32(cbbBenhNhan.SelectedValue),
                6,
                dtn,
                TrieuChung.Text.Trim(),
                ChanDoan.Text.Trim()
                );
            KhamBenh.Update(bn1);
            LoadData();
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            int ID = Convert.ToInt32(lblID.Content);
            KhamBenh.Delete(ID);
            LoadData();
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            DateTime dtn = DateTime.Now;
            TextRange TrieuChung = new TextRange(rtbTrieuChung.Document.ContentStart, rtbTrieuChung.Document.ContentEnd);

            TextRange ChanDoan = new TextRange(rtbChanDoan.Document.ContentStart, rtbChanDoan.Document.ContentEnd);

            var bn1 = new DTO_KhamBenh(
                0,
                Convert.ToInt32(cbbBenhNhan.SelectedValue),
                6,
                dtn,
                TrieuChung.Text.Trim(),
                ChanDoan.Text.Trim()
                );
            KhamBenh.Insert(bn1);
            LoadData();
        }
        private void LoadData()
        {
            var dsBenhNhan = benhNhan.GetList();
            cbbBenhNhan.ItemsSource = dsBenhNhan;
            cbbBenhNhan.DisplayMemberPath = "HoTen";
            cbbBenhNhan.SelectedValuePath = "ID";

            cbbBenhNhan.SelectedItem = dsBenhNhan.FirstOrDefault(b => b.ID == bn.ID);

            dgHoSo.ItemsSource = KhamBenh.GetList();
        }
       
        private void dgHoSo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgHoSo.SelectedItem is DTO_KhamBenh selected)
            {
                var dsKhamBenh = benhNhan.GetList();
                cbbBenhNhan.ItemsSource = dsKhamBenh;
                cbbBenhNhan.SelectedItem = dsKhamBenh.FirstOrDefault(b => b.ID == selected.IDBenhNhan);
                rtbChanDoan.Document.Blocks.Clear();
                rtbChanDoan.Document.Blocks.Add(new Paragraph(new Run(selected.ChanDoan)));
                rtbTrieuChung.Document.Blocks.Clear();
                rtbTrieuChung.Document.Blocks.Add(new Paragraph(new Run(selected.TrieuChung)));
                lblID.Content = selected.IDHoSo;
            }
        }
    }
}

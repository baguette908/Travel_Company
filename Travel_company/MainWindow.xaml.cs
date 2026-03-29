using System.Text;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Controls;
using System.Windows;
using Travel_company.Data;
using Travel_company.Models;
using Travel_company.Services;
using Travel_company;

namespace Travel_company
{
    public partial class MainWindow : Window
    {
        private readonly TravelVoucherService _voucherService;
        private List<TravelVouchers> _allVouchers;

        public MainWindow()
        {
            InitializeComponent();
            var context = new AppDbContext();
            _voucherService = new TravelVoucherService(context);
            LoadVouchers();
        }

        private void LoadVouchers()
        {
            _allVouchers = _voucherService.GetAll();
            dgVouchers.ItemsSource = _allVouchers;
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            var window = new VoucherEditWindow();
            if (window.ShowDialog() == true) LoadVouchers();
        }

        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (dgVouchers.SelectedItem is TravelVouchers selected)
            {
                var window = new VoucherEditWindow(selected);
                if (window.ShowDialog() == true) LoadVouchers();
            }
            else MessageBox.Show("Оберіть путівку для редагування.");
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (dgVouchers.SelectedItem is TravelVouchers selected)
            {
                var result = MessageBox.Show("Видалити цю путівку?", "Підтвердження",
                                 MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (result == MessageBoxResult.Yes)
                {
                    _voucherService.Delete(selected.Id);
                    LoadVouchers();
                }
            }
            else MessageBox.Show("Оберіть путівку для видалення.");
        }

        private void txtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            var query = txtSearch.Text.ToLower();

            if (string.IsNullOrWhiteSpace(query))
                dgVouchers.ItemsSource = _allVouchers;
            else
                dgVouchers.ItemsSource = _allVouchers
                    .Where(v =>
                        (v.Destination?.Name?.ToLower().Contains(query) == true) ||
                        (v.Description?.ToLower().Contains(query) == true))
                    .ToList();
        }
        private void btnAnalytics_Click(object sender, RoutedEventArgs e)
        {
             new AnalyticsWindow().ShowDialog();
        }
    }
}
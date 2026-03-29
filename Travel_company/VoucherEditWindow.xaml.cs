using System.Windows;
using Travel_company.Data;
using Travel_company.Models;
using Travel_company.Services;

namespace Travel_company
{
    public partial class VoucherEditWindow : Window
    {
        private TravelVoucherService _voucherService;
        private DestinationService _destinationService;
        private TravelVouchers _voucher;

        // Режим додавання
        public VoucherEditWindow()
        {
            InitializeComponent();
            Init();
        }

        // Режим редагування
        public VoucherEditWindow(TravelVouchers voucher)
        {
            InitializeComponent();
            _voucher = voucher;
            txtWindowTitle.Text = "Редагувати путівку";
            Init();
            FillForm();
        }

        private void Init()
        {
            var context = new AppDbContext();
            _voucherService = new TravelVoucherService(context);
            _destinationService = new DestinationService(context);
            cmbDestination.ItemsSource = _destinationService.GetAll();
        }

        private void FillForm()
        {
            cmbDestination.SelectedValue = _voucher.DestinationId;
            txtDescription.Text = _voucher.Description;
            txtPrice.Text = _voucher.Price.ToString();
            dpDepartureDate.SelectedDate = _voucher.DepartureDate;
            txtDuration.Text = _voucher.DurationDays.ToString();
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (cmbDestination.SelectedValue == null ||
                string.IsNullOrWhiteSpace(txtPrice.Text) ||
                dpDepartureDate.SelectedDate == null)
            {
                MessageBox.Show("Заповніть всі обов'язкові поля.");
                return;
            }

            if (_voucher == null) _voucher = new TravelVouchers();

            _voucher.DestinationId = (int)cmbDestination.SelectedValue;
            _voucher.Description = txtDescription.Text;
            _voucher.Price = decimal.Parse(txtPrice.Text);
            _voucher.DepartureDate = dpDepartureDate.SelectedDate.Value;
            _voucher.DurationDays = int.TryParse(txtDuration.Text, out var d) ? d : 0;

            if (_voucher.Id == 0) _voucherService.Add(_voucher);
            else _voucherService.Update(_voucher);

            DialogResult = true;
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}
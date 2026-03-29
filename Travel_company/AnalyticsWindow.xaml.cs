using Microsoft.EntityFrameworkCore;
using System.Windows;
using Travel_company.Data;
using Travel_company.Services;

namespace Travel_company
{
    public partial class AnalyticsWindow : Window
    {
        public AnalyticsWindow()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
            optionsBuilder.UseSqlServer(
                "Server=localhost;Database=Travel_company;UID=sa;PWD=19334225Aa;TrustServerCertificate=True"
            );
            var context = new AppDbContext(optionsBuilder.Options);

            var voucherService = new TravelVoucherService(context);
            var destinationService = new DestinationService(context);

            dgCheapest.ItemsSource = voucherService.GetCheapest();
            dgSoonest.ItemsSource = voucherService.GetSoonest();
            lbPopular.ItemsSource = destinationService.GetMostPopularDestinations();
            lbExpensive.ItemsSource = destinationService.GetMostExpensiveDestinations();
        }
    }
}
using System;
using System.Windows;
using IT_t4_v8.ViewModels;

namespace IT_t4_v8.Views
{
    public partial class MainWindow : Window
    {
        private readonly Random _random = new Random();

        public MainWindow()
        {
            try
            {
                InitializeComponent();
                var vm = new MainWindowViewModel();
                this.DataContext = vm;

                // Добавляем два стартовых магазина
                vm.AddStore("Супермаркет", 5, 20, 150, 200);
                vm.AddStore("Минимаркет", 3, 15, 500, 400);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при запуске: {ex.Message}\n{ex.StackTrace}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                Environment.Exit(1);
            }
        }

        private void AddStore_Click(object sender, RoutedEventArgs e)
        {
            var vm = (MainWindowViewModel)DataContext;
            if (vm == null) return;
            double x = _random.Next(50, (int)SimulationCanvas.ActualWidth - 50);
            double y = _random.Next(50, (int)SimulationCanvas.ActualHeight - 50);
            vm.AddStore($"Магазин {vm.Stores.Count + 1}", _random.Next(3, 10), 20, x, y);
        }

        private void AddCustomer_Click(object sender, RoutedEventArgs e)
        {
            var vm = (MainWindowViewModel)DataContext;
            if (vm == null) return;
            if (vm.Stores.Count == 0)
            {
                MessageBox.Show("Сначала добавьте хотя бы один магазин!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            double startX = _random.Next(20, (int)SimulationCanvas.ActualWidth - 20);
            double startY = _random.Next(20, (int)SimulationCanvas.ActualHeight - 20);
            var targetStore = vm.Stores[_random.Next(vm.Stores.Count)];
            double speed = _random.Next(50, 150);
            vm.AddCustomer($"Покупатель {vm.Customers.Count + 1}", speed, startX, startY, targetStore);
        }

        private void ClearLog_Click(object sender, RoutedEventArgs e)
        {
            var vm = (MainWindowViewModel)DataContext;
            if (vm != null) vm.LogMessage = string.Empty;
        }
    }
}
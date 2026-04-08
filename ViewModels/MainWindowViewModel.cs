using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Threading;
using IT_t4_v8.Models;

namespace IT_t4_v8.ViewModels
{
    public class MainWindowViewModel : INotifyPropertyChanged
    {
        private readonly Dispatcher _uiDispatcher;
        private readonly IDeliveryService? _deliveryService; // допускаем null
        private readonly Random _random = new Random();

        public ObservableCollection<StoreViewModel> Stores { get; }
        public ObservableCollection<CustomerViewModel> Customers { get; }

        private string _logMessage = string.Empty;
        public string LogMessage
        {
            get => _logMessage;
            set { _logMessage = value; OnPropertyChanged(); }
        }

        public MainWindowViewModel()
        {
            _uiDispatcher = Application.Current.Dispatcher;
            Stores = new ObservableCollection<StoreViewModel>();
            Customers = new ObservableCollection<CustomerViewModel>();

            string deliveryTypeName = "IT_t4_v8.Models.DeliveryService";
            Type? deliveryType = Assembly.GetExecutingAssembly().GetType(deliveryTypeName);
            if (deliveryType == null){
                Log($"Ошибка: тип '{deliveryTypeName}' не найден. Использую прямое создание DeliveryService.");
                _deliveryService = new DeliveryService();
            }
            else{
                _deliveryService = (IDeliveryService)Activator.CreateInstance(deliveryType)!;
                Log($"Служба доставки создана через рефлексию: {deliveryTypeName}");
            }
        }

        public void AddStore(string name, int initialStock, int maxStock, double x, double y)
        {
            var store = new Store(name, initialStock, maxStock);
            var storeVm = new StoreViewModel(store, x, y);
            if (_deliveryService != null)
                store.OutOfStock += (s, e) => _deliveryService.Restock(store);
            Stores.Add(storeVm);
            Log($"Добавлен магазин '{name}' на позиции ({x:F0},{y:F0})");
        }

        public void AddCustomer(string name, double speed, double startX, double startY, StoreViewModel targetStore)
        {
            var customer = new Customer(name, speed, _uiDispatcher);
            var customerVm = new CustomerViewModel(customer, startX, startY, _uiDispatcher);
            customer.CustomerPurchased += (s, e) =>
            {
                Log($"Покупатель '{name}' купил товар в магазине '{e.Store.Name}'");
            };
            Customers.Add(customerVm);

            Task.Run(async () =>
            {
                await customer.StartShoppingCycle(
                    targetStore.Model,
                    async () => await customerVm.MoveToAsync(targetStore.X, targetStore.Y, speed),
                    async () => await customerVm.MoveToAsync(startX, startY, speed)
                );
            });
            Log($"Добавлен покупатель '{name}' со стартовой позицией ({startX:F0},{startY:F0})");
        }

        private void Log(string message)
        {
            _uiDispatcher.Invoke(() =>
            {
                LogMessage = $"[{DateTime.Now:T}] {message}\n{LogMessage}";
            });
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
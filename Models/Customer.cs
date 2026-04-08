using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows.Threading;

namespace IT_t4_v8.Models
{
    public class Customer : INotifyPropertyChanged
    {
        private readonly Random _random = new Random();
        private bool _isRunning = true;
        private readonly Dispatcher _uiDispatcher;

        public string Name { get; }
        public double Speed { get; }

        public event EventHandler<CustomerPurchasedEventArgs>? CustomerPurchased;
        public event PropertyChangedEventHandler? PropertyChanged;

        public Customer(string name, double speed, Dispatcher uiDispatcher)
        {
            Name = name;
            Speed = speed;
            _uiDispatcher = uiDispatcher;
        }

        public void Stop() => _isRunning = false;

        public async Task StartShoppingCycle(Store targetStore, Func<Task> goToStoreAsync, Func<Task> leaveStoreAsync)
        {
            while (_isRunning)
            {
                await goToStoreAsync();
                await Task.Delay(_random.Next(500, 1500));
                bool success = targetStore.Sell(1);
                if (success)
                    OnCustomerPurchased(targetStore);
                await leaveStoreAsync();
                await Task.Delay(_random.Next(2000, 5000));
            }
        }

        protected virtual void OnCustomerPurchased(Store store)
        {
            CustomerPurchased?.Invoke(this, new CustomerPurchasedEventArgs(store));
        }

        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    public class CustomerPurchasedEventArgs : EventArgs
    {
        public Store Store { get; }
        public CustomerPurchasedEventArgs(Store store) => Store = store;
    }
}
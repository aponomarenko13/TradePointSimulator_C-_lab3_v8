using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace IT_t4_v8.Models
{
    public class Store : INotifyPropertyChanged
    {
        private int _stockCount;
        private readonly object _stockLock = new object();

        public string Name { get; }
        public int MaxStock { get; }

        public event EventHandler? OutOfStock;
        public event PropertyChangedEventHandler? PropertyChanged;

        public Store(string name, int initialStock, int maxStock)
        {
            Name = name;
            _stockCount = initialStock;
            MaxStock = maxStock;
        }

        public int StockCount
        {
            get => _stockCount;
            private set
            {
                if (_stockCount != value)
                {
                    _stockCount = value;
                    OnPropertyChanged();
                }
            }
        }

        public bool Sell(int quantity)
        {
            lock (_stockLock)
            {
                if (StockCount >= quantity)
                {
                    StockCount -= quantity;
                    return true;
                }
                else
                {
                    OnOutOfStock();
                    return false;
                }
            }
        }

        public void Restock(int amount)
        {
            lock (_stockLock)
            {
                StockCount = Math.Min(StockCount + amount, MaxStock);
            }
        }

        protected virtual void OnOutOfStock() => OutOfStock?.Invoke(this, EventArgs.Empty);
        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
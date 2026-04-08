using System.ComponentModel;
using System.Runtime.CompilerServices;
using IT_t4_v8.Models;

namespace IT_t4_v8.ViewModels
{
    public class StoreViewModel : INotifyPropertyChanged
    {
        public Store Model { get; }
        public string Name => Model.Name;
        public int StockCount => Model.StockCount;

        private double _x;
        private double _y;
        public double X { get => _x; set { _x = value; OnPropertyChanged(); } }
        public double Y { get => _y; set { _y = value; OnPropertyChanged(); } }

        public StoreViewModel(Store store, double x, double y)
        {
            Model = store;
            X = x;
            Y = y;
            Model.PropertyChanged += (s, e) => OnPropertyChanged(nameof(StockCount));
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
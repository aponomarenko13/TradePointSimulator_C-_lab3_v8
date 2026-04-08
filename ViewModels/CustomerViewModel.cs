using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Threading;
using IT_t4_v8.Models;

namespace IT_t4_v8.ViewModels
{
    public class CustomerViewModel : INotifyPropertyChanged, IDisposable
    {
        private readonly Dispatcher _uiDispatcher;
        private bool _isMoving = false;
        private CancellationTokenSource? _moveCts;

        public Customer Model { get; }
        public string Name => Model.Name;

        private double _x;
        private double _y;
        public double X { get => _x; set { _x = value; OnPropertyChanged(); } }
        public double Y { get => _y; set { _y = value; OnPropertyChanged(); } }

        public CustomerViewModel(Customer customer, double startX, double startY, Dispatcher uiDispatcher)
        {
            Model = customer;
            X = startX;
            Y = startY;
            _uiDispatcher = uiDispatcher;
        }

        public async Task MoveToAsync(double targetX, double targetY, double speed)
        {
            if (_isMoving) return;
            _isMoving = true;
            _moveCts = new CancellationTokenSource();

            double dx = targetX - X;
            double dy = targetY - Y;
            double distance = Math.Sqrt(dx * dx + dy * dy);
            if (distance < 1) return;

            double step = speed / 10.0;
            double stepsCount = distance / step;
            double stepX = dx / stepsCount;
            double stepY = dy / stepsCount;

            for (int i = 0; i < stepsCount; i++)
            {
                if (_moveCts.Token.IsCancellationRequested) break;
                await _uiDispatcher.InvokeAsync(() => { X += stepX; Y += stepY; });
                await Task.Delay(100);
            }

            await _uiDispatcher.InvokeAsync(() => { X = targetX; Y = targetY; });
            _isMoving = false;
        }

        public void CancelMove() => _moveCts?.Cancel();

        public void Dispose()
        {
            CancelMove();
            Model.Stop();
            _moveCts?.Dispose();
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using static System.Windows.Point;
namespace exam
{
    public class ViewModel : INotifyPropertyChanged
    {
        private readonly DbHelper _dbService;
        private string _currentColor = "Blue";

        public ObservableCollection<Elips> Ellipses { get; } = new ObservableCollection<Elips>();

        public string CurrentColor
        {
            get => _currentColor;
            set
            {
                if (_currentColor != value)
                {
                    _currentColor = value;
                    OnPropertyChanged();
                }
            }
        }

        public RelayCommand ChangeColorCommand { get; }

        public ViewModel()
        {
            _dbService = new DbHelper();

            ChangeColorCommand = new RelayCommand(param =>
            {
                if (param is string colorName)
                {
                    CurrentColor = colorName;
                }
            });

            _ = LoadEllipsesFromDbAsync();
        }

        public async Task AddEllipseAsync(System.Windows.Point clickPoint)
        {
            double width = 60;
            double height = 40;

            var newEllipse = new Elips
            {
                X = clickPoint.X - (width / 2),
                Y = clickPoint.Y - (height / 2),
                Width = width,
                Height = height,
                Color = CurrentColor
            };

            Ellipses.Add(newEllipse);

            try
            {
                await _dbService.SaveEllipseAsync(newEllipse);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка БД: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async Task LoadEllipsesFromDbAsync()
        {
            try
            {
                var dbEllipses = await _dbService.LoadEllipsesAsync();
                foreach (var ellipse in dbEllipses)
                {
                    Ellipses.Add(ellipse);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}



using BookingApp.Model;
using BookingApp.Model.Enums;
using BookingApp.Repository;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;

namespace BookingApp.View
{
   
    public partial class SignInForm : Window, INotifyPropertyChanged
    {
        private readonly UserRepository _repository;

        private string _username;
        public string Username
        {
            get => _username;
            set
            {
                if (value != _username)
                {
                    _username = value;
                    OnPropertyChanged();
                }
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;


        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public SignInForm()
        {
            InitializeComponent();
            DataContext = this;
            _repository = new UserRepository();
        }

        private void SignIn(object sender, RoutedEventArgs e)
        {
            User user = _repository.GetByUsername(Username);

            if (user != null)
            {
                if (user.Password == txtPassword.Password)
                {
                    switch (user.Type)
                    {
                        case UserType.OWNER:
                            OwnerDashboard owner = new OwnerDashboard(user);
                            owner.Show();
                            break;

                        case UserType.GUEST:
                        case UserType.GUIDE:
                        case UserType.TOURIST:

                            MainWindow mainWindow = new MainWindow(user);  // Napravite dashboard za svoje uloge
                                mainWindow.Show();
                                break;
                            
                       

                        default:
                            MessageBox.Show("Nepoznata uloga korisnika.", "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
                            return;
                    }
                }
                else
                {
                    MessageBox.Show("Wrong password!", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
            else
            {
                MessageBox.Show("Wrong username!", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }
}

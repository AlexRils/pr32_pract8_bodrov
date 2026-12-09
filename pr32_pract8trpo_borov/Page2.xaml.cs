using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace pr32_pract8trpo_borov
{
    /// <summary>
    /// Логика взаимодействия для Page2.xaml
    /// </summary>
    public partial class Page2 : Page
    {

        private Trening trening = new Trening();

        private Trening _user;

        private ObservableCollection<Trening> _userList;

        private Trening? _originalUser;



        public Page2(ObservableCollection<Trening> UserList, Trening? user = null)
        {
             _originalUser = user;

            _user = user == null ? new Trening() : new Trening
            {
                Time = user.Time,
                Tip = user.Tip,
                Minute = user.Minute,
                Gruz = user.Gruz,
                Opisanie = user.Opisanie,
            };

            _userList = UserList;
            InitializeComponent();
            DataContext = _user;
        }



        private void AppButton_Click(object sender, RoutedEventArgs e)
        {
            //добавить


            if (_originalUser == null)
            {
                _userList.Add(_user);
                Button_Click(sender, e);
                return;
            }

            _originalUser.Time = _user.Time;
            _originalUser.Tip = _user.Tip;
            _originalUser.Minute = _user.Minute;
            _originalUser.Gruz = _user.Gruz;
            _originalUser.Opisanie = _user.Opisanie;

            Button_Click(sender, e);
        }



        private void Button_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

    }
}

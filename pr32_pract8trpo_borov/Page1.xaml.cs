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
    /// Логика взаимодействия для Page1.xaml
    /// </summary>
    public partial class Page1 : Page
    {

        public ObservableCollection<Trening> trenings { get; set; } = new();

        public Trening? SelectedUser { get; set; }


        public Page1()
        {
            InitializeComponent();

            DataContext = this;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            //добавить

            MainWindow main = (MainWindow)Application.Current.MainWindow;

            main.MyFrame.Navigate(new Page2(trenings));

        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            //изменить
            if (SelectedUser == null)
            {
                MessageBox.Show("Не выбран элемент списка");
                return;
            }
            NavigationService.Navigate(new Page2(trenings, SelectedUser));


        }

        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            //удалить

            if(SelectedUser == null)
            {
                MessageBox.Show("Пользователь не выбран");
                return;
            }

            bool confirm = MessageBox.Show("Вы действительно хотите удалить запись?", "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes;

            if (confirm)
            {
                trenings.Remove(SelectedUser);
            }


        }
    }
}

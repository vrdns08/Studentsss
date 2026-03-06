using System;
using System.Collections.Generic;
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
using Students.Classes;
using Students.DBModel;
using Students.Pages;

namespace Students.Pages
{
    /// <summary>
    /// Логика взаимодействия для StudentsPage.xaml
    /// </summary>
    public partial class StudentsPage : Page
    {
        public StudentsPage()
        {
            InitializeComponent();
            LvStud.ItemsSource = ConnectionClass.connect.Students.ToList();
            Refresh();
        }
          
        public void Refresh()
        {
            LvStud.ItemsSource = null;
            LvStud.ItemsSource=ConnectionClass.connect.Students.ToList();
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Удалить?", "Удаление", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.No)
            {
                return;
            }
            else
            {
                var d = (sender as Button).DataContext as DBModel.Students;
                if (d != null)
                {
                    ConnectionClass.connect.Students.Remove(d);
                    ConnectionClass.connect.SaveChanges();
                    Refresh();
                    MessageBox.Show($"Студент {d.Surname} {d.Name} {d.Patronymic} отчислен", "Отчисление", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
        }

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            var a = (sender as Button).DataContext as DBModel.Students;
            NavigationService.Navigate(new EditPage(a));
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AddPage());
        }
    }
}

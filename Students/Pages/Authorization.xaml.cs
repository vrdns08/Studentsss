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
    /// Логика взаимодействия для Authorization.xaml
    /// </summary>
    public partial class Authorization : Page
    {
        public Authorization()
        {
            InitializeComponent();
        }

        private void BtnAuth_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if(string.IsNullOrEmpty(TxtLogin.Text) || string.IsNullOrEmpty(PsPassword.Text))
                {
                    MessageBox.Show("Заполните все поля", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                else
                {
                    var a = ConnectionClass.connect.Login_Password_Stud.Where(d => d.Login == TxtLogin.Text && d.Password==PsPassword.Password).FirstOfDefault();
                    if (a!=null)
                    {
                        var z = a.Students.FirstOrDefault();
                        if (a.ID_Log_Pass_Stud == a.ID_Log_Pass_Stud)
                        {
                            MessageBox.Show($"Добро пожаловать! {z.Surname} {z.Name} {z.Patronymic}", "Авторизация прошла успешно", MessageBoxButton.OK, MessageBoxImage.Information);
                            NavigationService.Navigate(new StudentsPage());
                        }
                        else
                        {
                            MessageBox.Show("Логин или пароль неверный", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Information);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"{ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            App.Current.MainWindow.Close();
        }
    }
}

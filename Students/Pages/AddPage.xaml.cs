using Students.DBModel;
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
using Students.Pages;
using System.IO;
using Microsoft.Win32;

namespace Students.Pages
{
    /// <summary>
    /// Логика взаимодействия для AddPage.xaml
    /// </summary>
    public partial class AddPage : Page
    {
        DBModel.Students stud;
        DBModel.Login_Password_Stud Lg;
        public AddPage(DBModel.Students _stud, DBModel.Login_Password_Stud _lg)
        {
            InitializeComponent();
            this.stud = _stud;
            Lg = _lg;
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            stud.Surname = TxtSurname.Text;
            stud.Name   = TxtName.Text;
            stud.Patronymic = TxtPatronymic.Text;
            stud.Date_Birthday=Convert.ToDateTime(DpBirtday.Text);
            stud.ID_Group = ((Group)CmbxGroup.SelectedItem).ID_Group;
            Lg.Login = TxtLogin.Text;
            Lg.Password = TxtPassword.Text;
            stud.ID_Log_Pass_Stud = Lg.ID_Log_Pass_Stud;
            ConnectionClass.connect.Login_Password_Stud.Add(Lg);
            ConnectionClass.connect.Students.Add(stud);
            ConnectionClass.connect.SaveChanges();
            MessageBox.Show($"Студент {TxtSurname.Text} {TxtName.Text} {TxtPatronymic.Text} добавлен", "Добавление записи", MessageBoxButton.OK, MessageBoxImage.Information);
            NavigationService.Navigate(new StudentsPage());
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        private void CmbxGroup_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var x = CmbxGroup.SelectedItem as Group;
            if (x != null)
            {
                TxtSpec.Text = ConnectionClass.connect.Speciality.Where(z => z.ID_Speciality == z.ID_Speciality).FirstOrDefault().Name_Speciality;
            }
        }

        private void BtnAddImage_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "JPEG Files (*.jpeg|PNG Files (*.png)|*.png|JPG Files (*.jpg)|*.jpg|GIF Files (*.gif)|*.gif";
            if (openFileDialog.ShowDialog().GetValueOrDefault())
            {
                stud.Photo = File.ReadAllBytes(openFileDialog.FileName);
                MemoryStream byteStream = new MemoryStream(stud.Photo);
                BitmapImage image = new BitmapImage();
                image.BeginInit();
                image.StreamSource = byteStream;
                image.EndInit();
                IPicture.Source= image;
            }
                
        }

        private string GenerationLoginPassword(int lenght)
        {
            Random rnd = new Random();
            for (int i = 0; i < 3; i++)
            {
                TxtLogin.Text=rnd.Next(100,1000).ToString();
            }
            return TxtLogin.Text;
        }
        private string GenerationLPassword(int length)
        {
            Random r = new Random();
            for (int i = 0; i < 3; i++)
            {
                TxtPassword.Text = r.Next(0,1000).ToString();
            }
            return TxtPassword.Text;
        }
        private void CmbxGroup_SelectionChanged(object sender, SelectedCellsChangedEventArgs e)
        {
            var g = CmbxGroup.SelectedItem as Group;
            if (g != null)
            {
                TxtSpec.Text = ConnectionClass.connect.Speciality.Where(z => z.ID_Speciality == g.ID_Speciality).FirstOrDefault().Name_Speciality;
            }
        }
    }
}

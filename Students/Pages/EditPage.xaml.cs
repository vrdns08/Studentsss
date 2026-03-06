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


namespace Students.Pages
{
    /// <summary>
    /// Логика взаимодействия для EditPage.xaml
    /// </summary>
    public partial class EditPage : Page
    {
        DBModel.Students stud;
        public EditPage(DBModel.Students _stud)
        {
            InitializeComponent();
            stud = _stud;
            this.DataContext = stud;
            CmbxGroup.ItemsSource = ConnectionClass.connect.Group.ToList();
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            var a = ConnectionClass.connect.Students.Where(z=> z.ID_Stud==stud.ID_Stud).FirstOrDefault();
            a.Surname = TxtSurname.Text;
            a.Name = TxtName.Text;
            a.Patronymic = TxtPatronymic.Text;
            a.ID_Group = ((Group)CmbxGroup.SelectedItem).ID_Group;
            ConnectionClass.connect.SaveChanges();
            MessageBox.Show("Измнения сохранены", "Изменение данных", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        private void CmbxGroup_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var g = CmbxGroup.SelectedItem as Group;
            if (g != null)
            {
                TxtNumber.Text = g.Number;
                TxtSpec.Text=ConnectionClass.connect.Speciality.Where(g=>g.ID_Speciality==g.ID_Speciality).FirstOrDefault().Name_Speciality;
            }
        }
    }
}

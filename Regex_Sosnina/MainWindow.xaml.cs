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

namespace Regex_Sosnina
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public List<Classes.Passport> Passports = new List<Classes.Passport>();
        public static MainWindow init;
        public MainWindow()
        {
            InitializeComponent();
            init = this;


            Passports.Add(new Classes.Passport
            {
                Name = "Иван",
                FirstName = "Иванов",
                LastName = "Иванович",
                Issued = "ОВД города Москвы",
                DateOfIssued = "01.01.2015",
                DepartmentCode = "770-001",
                SeriesAndNumber = "1234 567890",
                DateOfBirth = "15.05.1990",
                PlaceOfBirth = "г. Москва",
                Image = "Images\\cat.jpg"
            });

            Passports.Add(new Classes.Passport
            {
                Name = "Мария",
                FirstName = "Петрова",
                LastName = "Сергеевна",
                Issued = "ОВД города Санкт-Петербурга",
                DateOfIssued = "10.10.2018",
                DepartmentCode = "780-002",
                SeriesAndNumber = "4321 098765",
                DateOfBirth = "20.08.1995",
                PlaceOfBirth = "г. Санкт-Петербург",
                Image = "Images\\cat2.jpg"
            });

            Passports.Add(new Classes.Passport
            {
                Name = "Алексей",
                FirstName = "Сидоров",
                LastName = "Петрович",
                Issued = "ОВД города Казани",
                DateOfIssued = "05.05.2016",
                DepartmentCode = "160-003",
                SeriesAndNumber = "5678 112233",
                DateOfBirth = "03.03.1985",
                PlaceOfBirth = "г. Казань",
                Image = ""
            });

            LoadPassports();

        }

        private void Add(object sender, RoutedEventArgs e)
        {
            new Windows.Add(null).ShowDialog();
        }

        private void Update(object sender, RoutedEventArgs e)
        {
            if (lv_passport.SelectedIndex > -1)
                new Windows.Add(lv_passport.SelectedItem as Classes.Passport).ShowDialog();
            else
                MessageBox.Show("Выберите паспорт");
        }

        private void Delete(object sender, RoutedEventArgs e)
        {
            if (lv_passport.SelectedIndex > -1)
            {
                Passports.Remove(lv_passport.SelectedItem as Classes.Passport);
                LoadPassports();
            }
            else
                MessageBox.Show("Выберите паспорт");
        }

        public void LoadPassports()
        {
            lv_passport.Items.Clear();
            foreach (Classes.Passport Passport in Passports)
                lv_passport.Items.Add(Passport);
        }

        private void Search(object sender, TextChangedEventArgs e)
        {
            if (tbSearch.Text.Trim() == "")
            {
                LoadPassports();
                return;
            }

            string find = tbSearch.Text.ToLower();
            lv_passport.Items.Clear();
            foreach (Classes.Passport Passport in Passports)
            {
                string fio = (Passport.Name + " " + Passport.FirstName + " " + Passport.LastName).ToLower();

                if (fio.Contains(find))
                    lv_passport.Items.Add(Passport);
            }

        }
    }
}

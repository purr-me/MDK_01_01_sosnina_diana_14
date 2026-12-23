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
using System.Windows.Shapes;

namespace Regex_Sosnina.Windows
{
    /// <summary>
    /// Логика взаимодействия для Add.xaml
    /// </summary>
    public partial class Add : Window
    {
        Classes.Passport EditPassport;

        public Add(Classes.Passport EditPassport)
        {
            InitializeComponent();
            if(EditPassport != null)
            {
                Name.Text = EditPassport.Name;
                FirstName.Text = EditPassport.FirstName;
                LastName.Text = EditPassport.LastName;
                Issued.Text = EditPassport.Issued;
                DateOfIssued.Text = EditPassport.DateOfIssued;
                DepartmentCode.Text = EditPassport.DepartmentCode;
                SeriesAndNumber.Text = EditPassport.SeriesAndNumber;
                DateOfBirth.Text = EditPassport.DateOfBirth;
                PlaceOfBirth.Text = EditPassport.PlaceOfBirth;

                BthAdd.Content = "Сохранить";

                this.EditPassport = EditPassport;
            }
        }

        private void AddPassport(object sender, RoutedEventArgs e)
        {
            if(String.IsNullOrEmpty(Name.Text) || !Classes.Common.CheckRegex.Match("^[А-Яа-яЁё]*$", Name.Text))
            {
                MessageBox.Show("Неправильно указано имя");
                return;
            }
            if (String.IsNullOrEmpty(FirstName.Text) || !Classes.Common.CheckRegex.Match("^[А-Яа-яЁё]*$", FirstName.Text))
            {
                MessageBox.Show("Неправильно указана фамилия");
                return;
            }
            if (String.IsNullOrEmpty(LastName.Text) || !Classes.Common.CheckRegex.Match("^[А-Яа-яЁё]*$", LastName.Text))
            {
                MessageBox.Show("Неправильно указано отчество");
                return;
            }

            if (EditPassport == null)
            {
                EditPassport = new Classes.Passport();
                MainWindow.init.Passports.Add(EditPassport);
            }
            EditPassport.Name = Name.Text;
            EditPassport.FirstName = FirstName.Text;
            EditPassport.LastName = LastName.Text;
            EditPassport.Issued = Issued.Text;
            EditPassport.DateOfIssued = DateOfIssued.Text;
            EditPassport.DepartmentCode = DepartmentCode.Text;
            EditPassport.SeriesAndNumber = SeriesAndNumber.Text;
            EditPassport.DateOfBirth = DateOfBirth.Text;
            EditPassport.PlaceOfBirth = PlaceOfBirth.Text;

            MainWindow.init.LoadPassports();
            this.Close();
        }
    }
}

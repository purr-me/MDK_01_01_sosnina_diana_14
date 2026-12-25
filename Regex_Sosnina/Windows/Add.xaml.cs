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


                ImagePath = EditPassport.Image;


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

            //буквы/цифры/пробелы/знаки, 3–200
            if (String.IsNullOrEmpty(Issued.Text) || !Classes.Common.CheckRegex.Match(@"^[А-Яа-яЁё0-9\s\-\.\,]{3,200}$", Issued.Text))
            {
                MessageBox.Show("Неправильно указано кем выдан паспорт");
                return;
            }
            //дд.мм.гггг
            if (String.IsNullOrEmpty(DateOfIssued.Text) || !Classes.Common.CheckRegex.Match(@"^\d{2}\.\d{2}\.\d{4}$", DateOfIssued.Text))
            {
                MessageBox.Show("Неправильно указана дата выдачи");
                return;
            }
            //000−000
            if (String.IsNullOrEmpty(DepartmentCode.Text) || !Classes.Common.CheckRegex.Match(@"^\d{3}-\d{3}$", DepartmentCode.Text))
            {
                MessageBox.Show("Неправильно указан код подразделения");
                return;
            }
            //0000 000000
            if (String.IsNullOrEmpty(SeriesAndNumber.Text) || !Classes.Common.CheckRegex.Match(@"^\d{4}\s\d{6}$", SeriesAndNumber.Text))
            {
                MessageBox.Show("Неправильно указаны серия и номер");
                return;
            }
            //дд.мм.гггг
            if (String.IsNullOrEmpty(DateOfBirth.Text) || !Classes.Common.CheckRegex.Match(@"^\d{2}\.\d{2}\.\d{4}$", DateOfBirth.Text))
            {
                MessageBox.Show("Неправильно указана дата рождения");
                return;
            }
            //буквы/пробелы/знаки, 3–200
            if (String.IsNullOrEmpty(PlaceOfBirth.Text) || !Classes.Common.CheckRegex.Match(@"^[А-Яа-яЁё\s\.\,\-]{3,200}$", PlaceOfBirth.Text))
            {
                MessageBox.Show("Неправильно указано место рождения");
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


            EditPassport.Image = ImagePath;


            MainWindow.init.LoadPassports();
            this.Close();
        }



        public string ImagePath = "";
        private void AddImg(object sender, RoutedEventArgs e)
        {
            Microsoft.Win32.OpenFileDialog dlg = new Microsoft.Win32.OpenFileDialog();
            dlg.Filter = "Картинки (*.png;*.jpg;*.jpeg)|*.png;*.jpg;*.jpeg";

            if (dlg.ShowDialog() == true)
            {
                ImagePath = dlg.FileName;
            }
        }
    }
}

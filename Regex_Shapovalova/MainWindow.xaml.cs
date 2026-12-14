using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

namespace Regex_Shapovalova
{
    public partial class MainWindow : Window
    {
        public ObservableCollection<Classes.Passport> Passports { get; set; }
            = new ObservableCollection<Classes.Passport>();

        public static MainWindow init;

        public MainWindow()
        {
            InitializeComponent();
            init = this;
            DataContext = this;
        }


        private void Add(object sender, RoutedEventArgs e)
            => new Windows.Add(null).ShowDialog();

        private void Update(object sender, RoutedEventArgs e)
        {
            if (lv_passport.SelectedIndex > -1)
                new Windows.Add(lv_passport.SelectedItem as Classes.Passport).ShowDialog();
            else MessageBox.Show("Выберите элемент для изменения");
        }

        private void Delete(object sender, RoutedEventArgs e)
        {
            if (lv_passport.SelectedIndex > -1)
                Passports.Remove(lv_passport.SelectedItem as Classes.Passport);
            else MessageBox.Show("Выберите элемент для удаления");
        }

        private void Search2(object sender, RoutedEventArgs e)
        {
            ICollectionView view = CollectionViewSource.GetDefaultView(Passports);

            string query = Search.Text.Trim().ToLower();

            if (string.IsNullOrEmpty(query))
            {
                view.Filter = null;
                return;
            }

            view.Filter = item =>
            {
                var p = item as Classes.Passport;
                if (p == null) return false;

                string fullName = $"{p.FirstName} {p.Name} {p.LastName}".ToLower();

                return fullName.Contains(query)
                    || (p.Name?.ToLower().Contains(query) == true)
                    || (p.FirstName?.ToLower().Contains(query) == true)
                    || (p.LastName?.ToLower().Contains(query) == true);
            };
        }
    }
}
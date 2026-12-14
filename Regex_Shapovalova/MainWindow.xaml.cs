using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;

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
    }
}
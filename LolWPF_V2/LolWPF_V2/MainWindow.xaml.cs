using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows;

namespace LolWPF_V2
{
    public partial class MainWindow : Window
    {
        private List<Hos> osszeHos = new List<Hos>();
        private List<Hos> szurtHos = new List<Hos>();
        private string utolsoKereses = "";

        public MainWindow()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                string[] sorok = File.ReadAllLines("champions2017_V2.txt", System.Text.Encoding.UTF8);
                foreach (string sor in sorok.Skip(1))
                {
                    if (!string.IsNullOrWhiteSpace(sor))
                        osszeHos.Add(new Hos(sor));
                }
                szurtHos = new List<Hos>(osszeHos);
                dgHosok.ItemsSource = szurtHos;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hiba", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnKereses_Click(object sender, RoutedEventArgs e)
        {
            string kereses = txtKereses.Text.Trim();
            utolsoKereses = kereses;

            if (string.IsNullOrEmpty(kereses))
            {
                szurtHos = new List<Hos>(osszeHos);
            }
            else
            {
                szurtHos = osszeHos
                    .Where(h => h.Name.Contains(kereses))
                    .ToList();
            }

            dgHosok.ItemsSource = null;
            dgHosok.ItemsSource = szurtHos;
            txtKereses.Text = "";
        }

        private void btnMentes_Click(object sender, RoutedEventArgs e)
        {
            string fajlNev = string.IsNullOrEmpty(utolsoKereses) ? "teljes.txt" : utolsoKereses + ".txt";

            try
            {
                using (StreamWriter sw = new StreamWriter(fajlNev, false, System.Text.Encoding.UTF8))
                {
                    foreach (Hos h in szurtHos)
                    {
                        sw.WriteLine(h.Name + ";" + h.Hp.ToString(CultureInfo.InvariantCulture));
                    }
                }
                MessageBox.Show("Sikeres mentés", "Mentés", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hiba", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
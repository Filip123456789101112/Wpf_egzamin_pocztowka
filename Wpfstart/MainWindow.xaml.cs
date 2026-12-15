using System.Security.Cryptography;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Wpfstart
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void sprawdz_cene_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                new BitmapImage(new Uri("pocztowka.png",UriKind.Relative));
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
            if (pocztowka.IsChecked == true)
            {
                zdjecie.Source = new BitmapImage(new Uri("pocztowka.png", UriKind.Relative));
                cena.Content = "Cena: 1.5zl";
            }
            if (list.IsChecked == true)
            {
                zdjecie.Source = new BitmapImage(new Uri("list.png", UriKind.Relative));
                cena.Content = "Cena: 2zl";
            }
            if (paczka.IsChecked == true)
            {
                zdjecie.Source = new BitmapImage(new Uri("paczka.png",UriKind.Relative));
                cena.Content = "Cena: 10zl";

            }
        }

        private void zatwierdz_Click(object sender, RoutedEventArgs e)
        {
            string kod_pocztowy = kod.Text;
            if (kod_pocztowy.Length !=5) {
             MessageBox.Show("Nie prawidlowa dlugosc kodu pocztowego"); 
            }
           else if(!Int32.TryParse(kod_pocztowy,out int liczba)) {
                MessageBox.Show("Nie sklada sie z samych liter");

            }
            else{
                MessageBox.Show("Wszystko ok");

            }
        }

        
    }
}
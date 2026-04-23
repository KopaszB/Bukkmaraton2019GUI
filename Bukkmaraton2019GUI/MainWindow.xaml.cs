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

namespace Bukkmaraton2019GUI
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        Dictionary<int, string> kategoriak = new Dictionary<int, string>() 
        {
            { 16, "Mini - 16km" },
            { 38, "Rövid - 38km" },
            { 54, "Pedelec - 54km" },
            { 57, "Közép - 57km" },
            { 94, "Hosszú - 94km" }
        };
        public MainWindow()
        {
            InitializeComponent();
            kategoriaFeltölt();
        }

        private void kategoriaFeltölt()
        {
            cb_tav.Items.Clear();
            cb_tav.ItemsSource = kategoriak.Values.ToList();
            cb_tav.SelectedIndex = 3;
        }

        private void btn_szamol_Click(object sender, RoutedEventArgs e)
        {
            var kivalasztottKat = cb_tav.SelectedItem.ToString();
            var kivalasztottKm = kategoriak.FirstOrDefault(x => x.Value == kivalasztottKat).Key;
            var ido = TimeSpan.Parse(tbx_ido.Text);
            var sebesseg = kivalasztottKm / ido.TotalHours;
            tbl_sebessegKmpH.Text = $"Átlagsebesség [km/h]: {sebesseg:0.00} km/h";
            tbl_sebessegMpS.Text = $"Átlagsebesség [m/s]: {kivalasztottKm*1000/ido.TotalSeconds:0.00} m/s";
        }
    }
}

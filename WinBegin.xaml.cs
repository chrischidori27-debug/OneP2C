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

namespace AppWpfLogin2P2C
{
    /// <summary>
    /// Lógica de interacción para WinBegin.xaml
    /// </summary>
    public partial class WinBegin : Window
    {
        public WinBegin()
        {
            InitializeComponent();
        }

        private void btnRegresar_Click(object sender, RoutedEventArgs e)
        {
            WinPrincipal winP = new WinPrincipal();
            winP.Show();
            this.Close();
        }
    }
}

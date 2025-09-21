using System.Collections.Generic;
using System.Windows;

namespace RozpisKurty
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void BtnGenerate_Click(object sender, RoutedEventArgs e)
        {
            lstRozpis.Items.Clear();

            int[,] kola = new int[,]
            {
                {1,6, 2,5, 3,4},
                {6,4, 5,3, 1,2},
                {2,6, 3,1, 4,5},
                {6,5, 1,4, 2,3},
                {3,6, 4,2, 5,1}
            };

            for (int kolo = 0; kolo < 5; kolo++)
            {
                lstRozpis.Items.Add($"--- Kolo {kolo + 1} ---");
                for (int kurt = 0; kurt < 3; kurt++)
                {
                    int t1 = kola[kolo, kurt * 2];
                    int t2 = kola[kolo, kurt * 2 + 1];
                    lstRozpis.Items.Add($"Kurt {kurt + 1}: Tým {t1} - Tým {t2}");
                }
                lstRozpis.Items.Add("");
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using BookstoreApp.Models;
using Microsoft.EntityFrameworkCore;

namespace BookstoreApp
{
    /// <summary>
    /// Interaction logic for StockWindow.xaml
    /// </summary>
    public partial class StockWindow : Window
    {
        public StockWindow()
        {
            InitializeComponent();

            Loaded += StockWindow_Loaded;
        }

        private async void StockWindow_Loaded(object sender, RoutedEventArgs e)
        {
            using var context = new BokhandelContext();

            var butiker = await context.Butikers
                .OrderBy(b => b.Namn)
                .ToListAsync();

            StoreComboBox.ItemsSource = butiker;
            StoreComboBox.DisplayMemberPath = "Namn";
            StoreComboBox.SelectedValuePath = "Id";

        }
        private async void StoreComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (StoreComboBox.SelectedValue == null)
                return;

            int butikId = (int)StoreComboBox.SelectedValue;

            await LoadStockAsync(butikId);

        }
        private async Task LoadStockAsync(int butikId)
        {

                    using var context = new BokhandelContext();

                var lager = await context.LagerSaldos
                        .Where(l => l.ButikId == butikId)
                        .Select(l => new
                        {
                             l.Isbn,
                             Titel = l.IsbnNavigation.Titel,
                             l.Antal
                        })
                        .ToListAsync();

                    StockDataGrid.ItemsSource = lager;
        }


        private async void AddBookToStockButton_Click(object sender, RoutedEventArgs e)
        {
            if (StoreComboBox.SelectedValue == null)
            {
                MessageBox.Show("Välj en butik först.");
                return;
            }

            using var context = new BokhandelContext();

            var böcker = await context.Böckers
                .OrderBy(b => b.Titel)
                .Select(b => new { b.Isbn13, b.Titel })
                .ToListAsync();

            BookComboBox.ItemsSource = böcker;
            BookComboBox.DisplayMemberPath = "Titel";
            BookComboBox.SelectedValuePath = "Isbn13";

            QuantityTextBox.Clear();
            AddBookPopup.IsOpen = true;
        }

        private async void DeleteBookFromStockButton_Click(object sender, RoutedEventArgs e)
        {
            if (StoreComboBox.SelectedValue == null)
            {
                MessageBox.Show("Välj en butik först.");
                return;
            }

            if (StockDataGrid.SelectedItem == null)
            {
                MessageBox.Show("Markera en bok först.");
                return;
            }

            string isbn = ((dynamic)StockDataGrid.SelectedItem).Isbn;

            int butikId = (int)StoreComboBox.SelectedValue;

            using var context = new BokhandelContext();

            var lagerPost = await context.LagerSaldos
                 .FirstOrDefaultAsync(l => l.ButikId == butikId && l.Isbn == isbn);

            if (lagerPost == null)
            {
                MessageBox.Show("Lagerposten kunde inte hittas.");
                return;
            }

            context.LagerSaldos.Remove(lagerPost);
            await context.SaveChangesAsync();

            await LoadStockAsync(butikId);
        }


        private void CancelStockButton_Click(object sender, RoutedEventArgs e)
        {
            AddBookPopup.IsOpen = false;
        }



        private async void SaveStockButton_Click(object sender, RoutedEventArgs e)
        {
            if (BookComboBox.SelectedValue == null)
            {
                MessageBox.Show("Välj en bok först.");
                return;
            }

            if (!int.TryParse(QuantityTextBox.Text, out int antal) || antal <= 0)
            {
                MessageBox.Show("Ange ett giltigt antal som är större än 0.");
                return;
            }

            int butikId = (int)StoreComboBox.SelectedValue;
            string isbn = BookComboBox.SelectedValue.ToString()!;

            using var context = new BokhandelContext();

            var befintligtLager = await context.LagerSaldos
                .FirstOrDefaultAsync(l => l.ButikId == butikId && l.Isbn == isbn);

            if (befintligtLager != null)
            {
                befintligtLager.Antal += antal;
            }
            else
            {
                var nyttLager = new LagerSaldo
                {
                    ButikId = butikId,
                    Isbn = isbn,
                    Antal = antal
                };

                context.LagerSaldos.Add(nyttLager);
            }

            await context.SaveChangesAsync();

            AddBookPopup.IsOpen = false;
            await LoadStockAsync(butikId);
        }
    }
}

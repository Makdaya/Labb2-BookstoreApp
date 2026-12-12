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
    /// Interaction logic for Editbookwindow.xaml
    /// </summary>
    public partial class Editbookwindow : Window
    {
        private readonly string _isbn;

        public Editbookwindow(string isbn)
        {
            InitializeComponent();
            _isbn = isbn;
            Loaded += Editbookwindow_Loaded;
        }

        private async void Editbookwindow_Loaded(object sender, RoutedEventArgs e)
        {
            using var context = new BokhandelContext();

            var bok = await context.Böckers
                .FirstOrDefaultAsync(b => b.Isbn13 == _isbn);

            if (bok == null)
            {
                MessageBox.Show("Boken hittades inte.");
                Close();
                return;
            }

                IsbnTextBox.Text = bok.Isbn13;
                TitleTextBox.Text = bok.Titel;
                LanguageTextBox.Text = bok.Språk;
                PriceTextBox.Text = bok.Pris.ToString();
                PagesTextBox.Text = bok.AntalSidor?.ToString() ?? "";

            PublicationDatePicker.SelectedDate =
                    bok.Utgivningsdatum.ToDateTime(TimeOnly.MinValue);

                var kategorier = await context.Kategoriers.ToListAsync();
                    CategoryComboBox.ItemsSource = kategorier;

                CategoryComboBox.SelectedItem =
                        kategorier.FirstOrDefault(k => k.Id == bok.KategoriId);


                    var förlag = await context.Förlags.ToListAsync();
                        PublisherComboBox.ItemsSource = förlag;

                    PublisherComboBox.SelectedItem =
                        förlag.FirstOrDefault(f => f.Id == bok.FörlagId);
        }

        private async void SaveChangesButton_Click(object sender, RoutedEventArgs e)
        {
            string titel = TitleTextBox.Text;
            string språk = LanguageTextBox.Text;
            string prisText = PriceTextBox.Text;
            string antalSidorText = PagesTextBox.Text;


            if (!int.TryParse(antalSidorText, out int antalSidor) || antalSidor <= 0)
            {
                MessageBox.Show("Ange ett giltigt antal sidor.");
                return;
            }

            if (!decimal.TryParse(prisText, out decimal pris))
            {
                MessageBox.Show("Ange ett giltigt pris.");
                return;
            }

            using var context = new BokhandelContext();

            var bok = await context.Böckers
                .FirstOrDefaultAsync(b => b.Isbn13 == _isbn);

            if (bok == null)
            {
                MessageBox.Show("Boken hittades inte.");
                return;
            }

            bok.Titel = titel;
            bok.Språk = språk;
            bok.Pris = pris;
            bok.AntalSidor = antalSidor;

            if (PublicationDatePicker.SelectedDate == null)
            {
                MessageBox.Show("Välj ett utgivningsdatum.");
                return;
            }

            bok.Utgivningsdatum = DateOnly.FromDateTime(
                PublicationDatePicker.SelectedDate.Value);


            var valdKategori = CategoryComboBox.SelectedItem as Kategorier;
            var valtFörlag = PublisherComboBox.SelectedItem as Förlag;

            if (valdKategori == null || valtFörlag == null)
            {
                MessageBox.Show("Välj en kategori och ett förlag.");
                return;
            }

            bok.KategoriId = valdKategori.Id;
            bok.FörlagId = valtFörlag.Id;


            await context.SaveChangesAsync();

            MessageBox.Show("Boken har uppdaterats!");
            Close();
        }
    }
}

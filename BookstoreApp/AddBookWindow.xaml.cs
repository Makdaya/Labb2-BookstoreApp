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
using System.Threading.Tasks;

namespace BookstoreApp
{
    /// <summary>
    /// Interaction logic for AddBookWindow.xaml
    /// </summary>
    public partial class AddBookWindow : Window
    {
        private readonly HashSet<int> _selectedAuthorIds = new HashSet<int>();
        public AddBookWindow()
        {
            InitializeComponent();
            Loaded += AddBookWindow_Loaded;
        }

        private async Task LoadOptionsAsync()
        {
            using var context = new BokhandelContext();

            var kategorier = await context.Kategoriers.ToListAsync();
            CategoryComboBox.ItemsSource = kategorier;

            var förlag = await context.Förlags.ToListAsync();
            PublisherComboBox.ItemsSource = förlag;

            var författare = await context.Författares.ToListAsync();

            AuthorsItemsControl.ItemsSource = författare;
        }

        private async void AddBookWindow_Loaded(object sender, RoutedEventArgs e)
        {
            await LoadOptionsAsync();

        }


        private void AuthorCheckBox_Checked(object sender, RoutedEventArgs e)
        {
            if (sender is CheckBox checkBox && checkBox.Tag is int authorId)
            {
                _selectedAuthorIds.Add(authorId);
            }
        }

        private void AuthorCheckBox_Unchecked(object sender, RoutedEventArgs e)
        {
            if (sender is CheckBox checkBox && checkBox.Tag is int authorId)
            {
                _selectedAuthorIds.Remove(authorId);
            }
        }


        private async void SaveBookButton_Click(object sender, RoutedEventArgs e)
        {
            string isbn = IsbnTextBox.Text;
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

            if (PublicationDatePicker.SelectedDate == null)
            {
                MessageBox.Show("Välj ett utgivningsdatum");
                return;
            }

            DateOnly utgivningsdatum = DateOnly.FromDateTime(
                PublicationDatePicker.SelectedDate.Value);

            var valdKategori = CategoryComboBox.SelectedItem as Kategorier;
            var valtFörlag = PublisherComboBox.SelectedItem as Förlag;

            if (valdKategori == null || valtFörlag == null)
            {
                MessageBox.Show("Välj en kategori och ett förlag.");
                return;
            }

            using var context = new BokhandelContext();

            var nyBok = new Böcker
            {
                Isbn13 = isbn,
                Titel = titel,
                Språk = språk,
                Pris = pris,
                AntalSidor = antalSidor,
                Utgivningsdatum = utgivningsdatum,
                KategoriId = valdKategori.Id,
                FörlagId = valtFörlag.Id
            };

            var valdaFörfattare = await context.Författares
                .Where(f => _selectedAuthorIds.Contains(f.Id))
                .ToListAsync();

                nyBok.Författares = valdaFörfattare;

                context.Böckers.Add(nyBok);

                await context.SaveChangesAsync();

                MessageBox.Show("Boken har sparats!");


        }

    }
}

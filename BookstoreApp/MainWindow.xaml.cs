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
using BookstoreApp.Models;
using Microsoft.EntityFrameworkCore;

namespace BookstoreApp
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

        private async void LoadBooksButton_Click(object sender, RoutedEventArgs e)
        {
            await LoadBooksAsync();
        }

        private async Task LoadBooksAsync()
{
    using var context = new BokhandelContext();

    var böcker = await context.Böckers
        .Select(b => new
        {
            b.Isbn13,
            b.Titel,
            b.Språk,
            b.Pris,
            b.AntalSidor,
            b.Utgivningsdatum
        })
        .ToListAsync();

    BooksDataGrid.ItemsSource = böcker;
}




        private void AddBookButton_Click(object sender, RoutedEventArgs e)
        {
            var window = new AddBookWindow();
            window.ShowDialog();
        }


        private void EditBookButton_Click(object sender, RoutedEventArgs e)
        {
            if (BooksDataGrid.SelectedItem == null)
            {
                MessageBox.Show("Välj en bok att redigera.");
                return;
            }

            string isbn = BooksDataGrid.SelectedValue.ToString();

            var window = new Editbookwindow(isbn);
            window.ShowDialog();
        }

        private async void DeleteBookButton_Click(object sender, RoutedEventArgs e)
        {
            if (BooksDataGrid.SelectedItem == null)
            {
                MessageBox.Show("Välj en bok att ta bort.");
                return;
            }

            string isbn = BooksDataGrid.SelectedValue.ToString();

            var resultat = MessageBox.Show(
                   "Är du säker på att du vill ta bort boken?",
                    "Bekräfta borttagning",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);

            if (resultat != MessageBoxResult.Yes)
                return;

            using var context = new BokhandelContext();

            var bok = await context.Böckers
                      .Include(b => b.Författares)
                      .Include(b => b.Målgrupps)
                      .Include(b => b.LagerSaldos)
                      .FirstOrDefaultAsync(b => b.Isbn13 == isbn);

            if (bok == null)
            {
                MessageBox.Show("Boken hittades inte.");
                return;
            }

            bok.Författares.Clear();
            bok.Målgrupps.Clear();
            context.LagerSaldos.RemoveRange(bok.LagerSaldos);

            context.Böckers.Remove(bok);
            await context.SaveChangesAsync();

            MessageBox.Show("Boken har tagits bort!");

            await LoadBooksAsync();
        }


        private void OpenAuthorsButton_Click(object sender, RoutedEventArgs e)
        {
            var window = new AuthorsWindow();
            window.ShowDialog();
        }

        private void OpenStockButton_Click(object sender, RoutedEventArgs e)
        {
            var window = new StockWindow();
            window.ShowDialog();
        }
    }

}
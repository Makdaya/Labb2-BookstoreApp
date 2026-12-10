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
            using var context = new BokhandelContext();

            var böcker = await context.Böckers
            .Select(b => new
            {
                b.Isbn13,
                b.Titel,
                b.Språk,
                b.Pris,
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

        private void OpenAuthorsButton_Click(object sender, RoutedEventArgs e)
        {
            var window = new AuthorsWindow();
            window.ShowDialog();
        }
    }

}
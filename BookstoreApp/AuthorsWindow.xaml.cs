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
    /// Interaction logic for AuthorsWindow.xaml
    /// </summary>
    public partial class AuthorsWindow : Window
    {
        public AuthorsWindow()
        {
            InitializeComponent();
            Loaded += AuthorsWindow_Loaded;
        }

        private async void AuthorsWindow_Loaded(object sender, RoutedEventArgs e)
        {
            await LoadAuthorsAsync();
        }

        private async void SaveAuthorButton_Click(object sender, RoutedEventArgs e)
        {

            string förnamn = FirstNameTextBox.Text;
            string efternamn = LastNameTextBox.Text;

            if (BirthDatePicker.SelectedDate == null)
            {
                MessageBox.Show("Välj författarens födelsedatum.");
                return;
            }

            DateOnly födelsedatum = DateOnly.FromDateTime(
                BirthDatePicker.SelectedDate.Value);

            var nyFörfattare = new Författare
            {
                Förnamn = förnamn,
                Efternamn = efternamn,
                Födelsedatum = födelsedatum
            };

            using var context = new BokhandelContext();

            context.Författares.Add(nyFörfattare);

            await context.SaveChangesAsync();

            MessageBox.Show("Författaren har sparats!");

            await LoadAuthorsAsync();

            FirstNameTextBox.Clear();
            LastNameTextBox.Clear();
            BirthDatePicker.SelectedDate = null;
        }

        private async Task LoadAuthorsAsync()
        {
            using var context = new BokhandelContext();

            var författare = await context.Författares
                .ToListAsync();

            AuthorsDataGrid.ItemsSource = författare;
        }
    }
}

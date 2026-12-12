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
        private int? _editingAuthorId;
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

            using var context = new BokhandelContext();

            if (_editingAuthorId != null)
            {
                var författare = await context.Författares
                    .FirstOrDefaultAsync(f => f.Id == _editingAuthorId.Value);

                if (författare == null)
                {
                    MessageBox.Show("Författaren hittades inte.");
                    return;
                }
                     författare.Förnamn = förnamn;
                     författare.Efternamn = efternamn;
                     författare.Födelsedatum = födelsedatum;

                await context.SaveChangesAsync();

                MessageBox.Show("Författaren har uppdaterats!");

                _editingAuthorId = null;

                await LoadAuthorsAsync();

                FirstNameTextBox.Clear();
                LastNameTextBox.Clear();
                BirthDatePicker.SelectedDate = null;

                return;
            }


            var nyFörfattare = new Författare
            {
                Förnamn = förnamn,
                Efternamn = efternamn,
                Födelsedatum = födelsedatum
            };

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

        private async void EditAuthorButton_Click(object sender, RoutedEventArgs e)
        {
            if (AuthorsDataGrid.SelectedItem == null)
            {
                MessageBox.Show("Välj en författare att redigera.");
                return;
            }
            var valdFörfattare = (Författare)AuthorsDataGrid.SelectedItem;
            int författarId = valdFörfattare.Id;

            _editingAuthorId = författarId;

            using var context = new BokhandelContext();

            var författare = await context.Författares
                .FirstOrDefaultAsync(f => f.Id == författarId);

            if (författare == null)
            {
                MessageBox.Show("Författaren hittades inte.");
                return;
            }

            FirstNameTextBox.Text = författare.Förnamn;
            LastNameTextBox.Text = författare.Efternamn;

            BirthDatePicker.SelectedDate =
                författare.Födelsedatum.ToDateTime(TimeOnly.MinValue);

        }

        private async void DeleteAuthorButton_Click(object sender, RoutedEventArgs e)
        {
            if (AuthorsDataGrid.SelectedItem == null)
            {
                MessageBox.Show("Välj en författare att ta bort.");
                return;
            }

            var valdFörfattare = (Författare)AuthorsDataGrid.SelectedItem;

            int författarId = valdFörfattare.Id;
            using var context = new BokhandelContext();

            var författare = await context.Författares
                .FirstOrDefaultAsync(f => f.Id == författarId);

            if (författare == null)
            {
                MessageBox.Show("Författaren hittades inte.");
                return;
            }

            bool harBöcker = await context.Författares
                            .Where(f => f.Id == författarId)
                            .Select(f => f.BokIsbns.Any())
                            .FirstOrDefaultAsync();

            if (harBöcker)
            {
                MessageBox.Show(
                    "Författaren kan inte tas bort eftersom hen är kopplad till en eller flera böcker.");

                return;
            }


            var resultat = MessageBox.Show(
                "Är du säker på att du vill ta bort författaren?",
                "Bekräfta borttagningen",
                 MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (resultat != MessageBoxResult.Yes)
            {
                return;
            }

            context.Författares.Remove(författare);

            await context.SaveChangesAsync();
            MessageBox.Show("Författaren har tagits bort!");

            await LoadAuthorsAsync();
        }

}

}

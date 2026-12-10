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
    /// Interaction logic for AddBookWindow.xaml
    /// </summary>
    public partial class AddBookWindow : Window
    {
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
    }
}

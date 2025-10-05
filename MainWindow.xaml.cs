using System;
using System.Windows;
using System.Windows.Controls;
using J1ffTweaks.Pages; // Make sure your pages (MemoryPage, NetworkPage, etc.) are under this namespace

namespace J1ffTweaks
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            // Load default page (e.g., MemoryPage)
            MainFrame.Navigate(new MemoryPage());
        }

        private void Memory_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new MemoryPage());
        }

        private void Network_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new NetworkPage());
        }

        private void Services_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new ServicePage());
        }

        private void Privacy_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new PrivacyPage());
        }

        private void Gameplay_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new GameplayPage());
        }

        private void Cleanup_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new CleanupPage());
        }

        private void Restore_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new RestorePage());
        }

        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
    }
}

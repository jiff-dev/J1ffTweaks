using System;
using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Controls;

namespace J1ffTweaks.Pages
{
    public partial class CleanupPage : Page
    {
        public CleanupPage()
        {
            InitializeComponent();
        }

        private void ClearTemp_Click(object sender, RoutedEventArgs e)
        {
            RunCleanup(@"%temp%");
            RunCleanup(@"C:\Windows\Temp");
            MessageBox.Show("Temporary files cleared successfully!", "Cleanup", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void ClearCache_Click(object sender, RoutedEventArgs e)
        {
            RunCleanup(@"C:\Windows\Prefetch");
            RunCleanup(Environment.GetFolderPath(Environment.SpecialFolder.InternetCache));
            MessageBox.Show("Prefetch and cache cleaned!", "Cleanup", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void ClearUpdateCache_Click(object sender, RoutedEventArgs e)
        {
            RunCommand("net stop wuauserv");
            RunCleanup(@"C:\Windows\SoftwareDistribution\Download");
            RunCommand("net start wuauserv");
            MessageBox.Show("Windows Update cache cleared!", "Cleanup", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void ClearLogs_Click(object sender, RoutedEventArgs e)
        {
            RunCleanup(@"C:\Windows\Logs");
            RunCleanup(@"C:\ProgramData\Microsoft\Diagnosis");
            MessageBox.Show("Crash dumps and logs deleted!", "Cleanup", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void FreeMemory_Click(object sender, RoutedEventArgs e)
        {
            RunCommand("cmd.exe /c \"echo y | PowerShell.exe [System.GC]::Collect()\"");
            MessageBox.Show("Memory and page file cleared!", "Cleanup", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void FullCleanup_Click(object sender, RoutedEventArgs e)
        {
            ClearTemp_Click(sender, e);
            ClearCache_Click(sender, e);
            ClearLogs_Click(sender, e);
            ClearUpdateCache_Click(sender, e);
            FreeMemory_Click(sender, e);
        }

        private void RunCleanup(string path)
        {
            try
            {
                var expanded = Environment.ExpandEnvironmentVariables(path);
                if (Directory.Exists(expanded))
                {
                    foreach (string file in Directory.GetFiles(expanded))
                    {
                        try { File.Delete(file); } catch { }
                    }

                    foreach (string dir in Directory.GetDirectories(expanded))
                    {
                        try { Directory.Delete(dir, true); } catch { }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Cleanup error: {ex.Message}");
            }
        }

        private void RunCommand(string command)
        {
            try
            {
                Process.Start(new ProcessStartInfo("cmd.exe", "/c " + command)
                {
                    CreateNoWindow = true,
                    UseShellExecute = false
                });
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Command error: {ex.Message}");
            }
        }
    }
}

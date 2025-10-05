using System;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace J1ffTweaks.Pages
{
    public partial class RestorePage : Page
    {
        public RestorePage()
        {
            InitializeComponent();
        }

        // Utility to run a command and show its output in the OutputBox
        private async Task RunCommandAsync(string command, string args)
        {
            try
            {
                OutputBox.Text += $"▶ Running {command} {args}\n";
                OutputBox.ScrollToEnd();

                var psi = new ProcessStartInfo
                {
                    FileName = "cmd.exe",
                    Arguments = $"/c {command} {args}",
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    CreateNoWindow = true
                };

                using (var process = new Process { StartInfo = psi })
                {
                    process.Start();

                    string output = await process.StandardOutput.ReadToEndAsync();
                    string error = await process.StandardError.ReadToEndAsync();

                    OutputBox.Text += output;
                    if (!string.IsNullOrWhiteSpace(error))
                        OutputBox.Text += $"\n⚠ ERROR: {error}\n";

                    process.WaitForExit();
                }

                OutputBox.Text += "✅ Done.\n\n";
                OutputBox.ScrollToEnd();
            }
            catch (Exception ex)
            {
                OutputBox.Text += $"❌ Exception: {ex.Message}\n";
            }
        }

        // 1️⃣ Create System Restore Point
        private async void CreateRestorePoint_Click(object sender, RoutedEventArgs e)
        {
            await RunCommandAsync("powershell",
                "Checkpoint-Computer -Description \"J1ff Tweaks Restore Point\" -RestorePointType \"MODIFY_SETTINGS\"");
        }

        // 2️⃣ Restore Last Restore Point
        private async void RestoreLastPoint_Click(object sender, RoutedEventArgs e)
        {
            await RunCommandAsync("powershell",
                "Start-Process rstrui.exe -ArgumentList '/RestoreLastPoint' -Verb RunAs");
        }

        // 3️⃣ Run SFC (System File Checker)
        private async void RunSFC_Click(object sender, RoutedEventArgs e)
        {
            await RunCommandAsync("sfc", "/scannow");
        }

        // 4️⃣ Run DISM (Windows Health Restore)
        private async void RunDISM_Click(object sender, RoutedEventArgs e)
        {
            await RunCommandAsync("dism",
                "/Online /Cleanup-Image /RestoreHealth");
        }

        // 5️⃣ Run CHKDSK (Disk Check)
        private async void RunCHKDSK_Click(object sender, RoutedEventArgs e)
        {
            await RunCommandAsync("chkdsk", "C: /f /r /x");
        }
    }
}

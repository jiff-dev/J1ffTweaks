using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;

namespace J1ffTweaks.Pages
{
    public partial class PerformancePage : Page
    {
        public PerformancePage()
        {
            InitializeComponent();
        }

        private void RunCommand(string command)
        {
            try
            {
                ProcessStartInfo psi = new ProcessStartInfo("cmd.exe", "/c " + command)
                {
                    CreateNoWindow = true,
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    Verb = "runas"
                };
                Process p = Process.Start(psi);
                p.WaitForExit();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error executing tweak:\n" + ex.Message, "J1ffTweaks", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CPUScheduler_Click(object sender, RoutedEventArgs e)
        {
            RunCommand("powercfg -setacvalueindex SCHEME_CURRENT SUB_PROCESSOR PROCTHROTTLEMIN 100");
            RunCommand("powercfg -setactive SCHEME_CURRENT");
            MessageBox.Show("✅ CPU Scheduler optimized!", "J1ffTweaks");
        }

        private void GameOptimizations_Click(object sender, RoutedEventArgs e)
        {
            RunCommand("reg add \"HKCU\\Software\\Microsoft\\GameBar\" /v AllowAutoGameMode /t REG_DWORD /d 1 /f");
            RunCommand("reg add \"HKCU\\System\\GameConfigStore\" /v GameDVR_FSEBehaviorMode /t REG_DWORD /d 2 /f");
            MessageBox.Show("🎮 Game optimizations applied!", "J1ffTweaks");
        }

        private void GPUPriority_Click(object sender, RoutedEventArgs e)
        {
            RunCommand("reg add \"HKLM\\SOFTWARE\\Microsoft\\Windows NT\\CurrentVersion\\Multimedia\\SystemProfile\" /v GPU Priority /t REG_DWORD /d 8 /f");
            RunCommand("reg add \"HKLM\\SOFTWARE\\Microsoft\\Windows NT\\CurrentVersion\\Multimedia\\SystemProfile\" /v NetworkThrottlingIndex /t REG_DWORD /d ffffffff /f");
            MessageBox.Show("💻 GPU Priority boosted!", "J1ffTweaks");
        }

        private void MemoryBoost_Click(object sender, RoutedEventArgs e)
        {
            RunCommand("bcdedit /set disabledynamictick yes");
            RunCommand("bcdedit /set useplatformtick yes");
            MessageBox.Show("🚀 Memory and latency improved!", "J1ffTweaks");
        }

        private void RestoreDefaults_Click(object sender, RoutedEventArgs e)
        {
            RunCommand("powercfg -restoredefaultschemes");
            MessageBox.Show("♻️ Power settings restored to default.", "J1ffTweaks");
        }

        private void UltimatePerformance_Click(object sender, RoutedEventArgs e)
        {
            RunCommand("powercfg -duplicatescheme e9a42b02-d5df-448d-aa00-03f14749eb61");
            RunCommand("powercfg -setactive e9a42b02-d5df-448d-aa00-03f14749eb61");
            MessageBox.Show("🔥 Ultimate Performance mode activated!", "J1ffTweaks");
        }
    }
}

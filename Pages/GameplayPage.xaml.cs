using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;

namespace J1ffTweaks.Pages
{
    public partial class GameplayPage : Page
    {
        public GameplayPage()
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
                MessageBox.Show("Error: " + ex.Message, "J1ffTweaks", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void EnableGameMode_Click(object sender, RoutedEventArgs e)
        {
            RunCommand("reg add \"HKCU\\Software\\Microsoft\\GameBar\" /v AllowAutoGameMode /t REG_DWORD /d 1 /f");
            RunCommand("reg add \"HKCU\\Software\\Microsoft\\GameBar\" /v AutoGameModeEnabled /t REG_DWORD /d 1 /f");
            MessageBox.Show("⚡ Game Mode Enabled!", "J1ffTweaks");
        }

        private void DisableGameDVR_Click(object sender, RoutedEventArgs e)
        {
            RunCommand("reg add \"HKLM\\SOFTWARE\\Policies\\Microsoft\\Windows\\GameDVR\" /v AllowGameDVR /t REG_DWORD /d 0 /f");
            RunCommand("reg add \"HKCU\\System\\GameConfigStore\" /v GameDVR_Enabled /t REG_DWORD /d 0 /f");
            RunCommand("reg add \"HKCU\\Software\\Microsoft\\Windows\\CurrentVersion\\GameDVR\" /v AppCaptureEnabled /t REG_DWORD /d 0 /f");
            MessageBox.Show("🧹 Game DVR & Xbox Bar disabled!", "J1ffTweaks");
        }

        private void OptimizeLatency_Click(object sender, RoutedEventArgs e)
        {
            RunCommand("reg add \"HKLM\\SYSTEM\\CurrentControlSet\\Control\\PriorityControl\" /v Win32PrioritySeparation /t REG_DWORD /d 26 /f");
            RunCommand("reg add \"HKCU\\Control Panel\\Mouse\" /v MouseThreshold1 /t REG_SZ /d 0 /f");
            RunCommand("reg add \"HKCU\\Control Panel\\Mouse\" /v MouseThreshold2 /t REG_SZ /d 0 /f");
            RunCommand("reg add \"HKCU\\Control Panel\\Mouse\" /v MouseSpeed /t REG_SZ /d 0 /f");
            MessageBox.Show("🧠 Input latency minimized!", "J1ffTweaks");
        }

        private void BoostGPUScheduling_Click(object sender, RoutedEventArgs e)
        {
            RunCommand("reg add \"HKLM\\SYSTEM\\CurrentControlSet\\Control\\GraphicsDrivers\" /v HwSchMode /t REG_DWORD /d 2 /f");
            RunCommand("reg add \"HKLM\\SYSTEM\\CurrentControlSet\\Control\\GraphicsDrivers\" /v TdrDelay /t REG_DWORD /d 10 /f");
            MessageBox.Show("🚀 Hardware-Accelerated GPU Scheduling enabled!", "J1ffTweaks");
        }

        private void MaximizeFPS_Click(object sender, RoutedEventArgs e)
        {
            RunCommand("reg add \"HKCU\\System\\GameConfigStore\" /v GameDVR_FSEBehaviorMode /t REG_DWORD /d 2 /f");
            RunCommand("reg add \"HKCU\\System\\GameConfigStore\" /v GameDVR_HonorUserFSEBehaviorMode /t REG_DWORD /d 1 /f");
            RunCommand("reg add \"HKCU\\System\\GameConfigStore\" /v GameDVR_DXGIHonorFSEWindowsCompatible /t REG_DWORD /d 1 /f");
            MessageBox.Show("🎯 FPS stability and smoothness maximized!", "J1ffTweaks");
        }

        private void RestoreGameplayDefaults_Click(object sender, RoutedEventArgs e)
        {
            RunCommand("reg delete \"HKCU\\Software\\Microsoft\\GameBar\" /f");
            RunCommand("reg delete \"HKCU\\System\\GameConfigStore\" /f");
            MessageBox.Show("🔁 Gameplay settings restored to default.", "J1ffTweaks");
        }
    }
}

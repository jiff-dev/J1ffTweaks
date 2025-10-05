using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;

namespace J1ffTweaks.Pages
{
    public partial class NetworkPage : Page
    {
        public NetworkPage()
        {
            InitializeComponent();
        }

        private void RunPowerShell(string command)
        {
            try
            {
                ProcessStartInfo psi = new ProcessStartInfo()
                {
                    FileName = "powershell.exe",
                    Arguments = $"-NoProfile -ExecutionPolicy Bypass -Command \"{command}\"",
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    CreateNoWindow = true,
                };

                using (Process process = Process.Start(psi))
                {
                    process.WaitForExit();
                    string output = process.StandardOutput.ReadToEnd();
                    string error = process.StandardError.ReadToEnd();

                    if (!string.IsNullOrWhiteSpace(error))
                        MessageBox.Show(error, "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                    else
                        MessageBox.Show("✅ Command executed successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"⚠️ Error executing PowerShell: {ex.Message}");
            }
        }

        // 🚀 Advanced TCP Optimizations
        private void ApplyTcp_Click(object sender, RoutedEventArgs e)
        {
            string cmd = @"
                netsh int tcp set global autotuninglevel=disabled;
                netsh int tcp set global rss=enabled;
                netsh int tcp set global chimney=enabled;
                netsh int tcp set global dca=enabled;
                netsh int tcp set global ecncapability=disabled;
                netsh int tcp set global timestamps=disabled;
                netsh int tcp set supplemental template=internet congestionprovider=ctcp;
            ";
            RunPowerShell(cmd);
        }

        // 🧹 Flush DNS + Reset Winsock
        private void FlushDns_Click(object sender, RoutedEventArgs e)
        {
            string cmd = @"
                ipconfig /flushdns;
                ipconfig /release;
                ipconfig /renew;
                netsh winsock reset;
                netsh int ip reset;
            ";
            RunPowerShell(cmd);
        }

        // 🕹️ Optimize Gaming Latency
        private void OptimizeGaming_Click(object sender, RoutedEventArgs e)
        {
            string cmd = @"
                reg add 'HKLM\SYSTEM\CurrentControlSet\Services\Tcpip\Parameters' /v TcpNoDelay /t REG_DWORD /d 1 /f;
                reg add 'HKLM\SYSTEM\CurrentControlSet\Services\Tcpip\Parameters' /v TcpAckFrequency /t REG_DWORD /d 1 /f;
                reg add 'HKLM\SYSTEM\CurrentControlSet\Services\Tcpip\Parameters' /v TCPMaxDataRetransmissions /t REG_DWORD /d 5 /f;
                reg add 'HKLM\SYSTEM\CurrentControlSet\Services\LanmanWorkstation\Parameters' /v DisableBandwidthThrottling /t REG_DWORD /d 1 /f;
                reg add 'HKLM\SOFTWARE\Microsoft\MSMQ\Parameters' /v TCPNoDelay /t REG_DWORD /d 1 /f;
            ";
            RunPowerShell(cmd);
        }

        // 📡 Restore Default Network Settings
        private void RestoreNetwork_Click(object sender, RoutedEventArgs e)
        {
            string cmd = @"
                netsh int tcp reset;
                netsh int ip reset;
                netsh winsock reset;
                reg delete 'HKLM\SYSTEM\CurrentControlSet\Services\Tcpip\Parameters' /v TcpNoDelay /f;
                reg delete 'HKLM\SYSTEM\CurrentControlSet\Services\Tcpip\Parameters' /v TcpAckFrequency /f;
            ";
            RunPowerShell(cmd);
        }
    }
}

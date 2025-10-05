using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;

namespace J1ffTweaks.Pages
{
    public partial class ServicePage : Page
    {
        public ServicePage()
        {
            InitializeComponent();
        }

        // Helper function to run PowerShell or CMD commands
        private void RunCommand(string command)
        {
            try
            {
                ProcessStartInfo psi = new ProcessStartInfo
                {
                    FileName = "cmd.exe",
                    Arguments = "/c " + command,
                    Verb = "runas", // admin
                    CreateNoWindow = true,
                    UseShellExecute = true
                };
                Process.Start(psi);
                MessageBox.Show("✅ Command executed successfully:\n" + command, "J1ff Tweaks", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("❌ Error executing command:\n" + ex.Message, "J1ff Tweaks", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // 🚀 Performance Tweaks
        private void Performance_Click(object sender, RoutedEventArgs e)
        {
            string cmds = @"
                sc config SysMain start= disabled
                sc config DiagTrack start= disabled
                sc config WSearch start= disabled
                sc config BITS start= disabled
                sc config RetailDemo start= disabled
                sc stop SysMain
                sc stop DiagTrack
                sc stop WSearch
                sc stop BITS
            ";
            RunCommand(cmds);
        }

        // ⚡ Extreme Speed Mode
        private void SpeedMode_Click(object sender, RoutedEventArgs e)
        {
            string cmds = @"
                powercfg -setactive SCHEME_MIN
                sc config WinRM start= disabled
                sc config Spooler start= disabled
                sc config Fax start= disabled
                sc config RemoteRegistry start= disabled
                sc config SharedAccess start= disabled
            ";
            RunCommand(cmds);
        }

        // 🧰 Optimize Startup
        private void OptimizeStartup_Click(object sender, RoutedEventArgs e)
        {
            string cmds = @"
                reg add HKLM\SOFTWARE\Microsoft\Windows\CurrentVersion\Explorer\StartupApproved\Run /v OneDrive /t REG_BINARY /d 030000000000000000000000 /f
                reg add HKLM\SOFTWARE\Microsoft\Windows\CurrentVersion\Policies\System /v EnableLUA /t REG_DWORD /d 0 /f
                sc config TabletInputService start= disabled
                sc config RemoteAccess start= disabled
            ";
            RunCommand(cmds);
        }

        // 🌈 Smooth Experience (Latency + visual boost)
        private void Smooth_Click(object sender, RoutedEventArgs e)
        {
            string cmds = @"
                reg add HKCU\Control Panel\Desktop /v MenuShowDelay /t REG_SZ /d 0 /f
                reg add HKCU\Control Panel\Mouse /v MouseHoverTime /t REG_SZ /d 10 /f
                reg add HKCU\Control Panel\Desktop /v AutoEndTasks /t REG_SZ /d 1 /f
                reg add HKCU\Control Panel\Desktop /v WaitToKillAppTimeout /t REG_SZ /d 1000 /f
            ";
            RunCommand(cmds);
        }

        // 🔒 Privacy Enhancer
        private void Privacy_Click(object sender, RoutedEventArgs e)
        {
            string cmds = @"
                sc config DiagTrack start= disabled
                sc config dmwappushservice start= disabled
                reg add HKLM\SOFTWARE\Policies\Microsoft\Windows\DataCollection /v AllowTelemetry /t REG_DWORD /d 0 /f
                reg add HKLM\SOFTWARE\Policies\Microsoft\Windows\LocationAndSensors /v DisableLocation /t REG_DWORD /d 1 /f
            ";
            RunCommand(cmds);
        }

        // ♻️ Restore Defaults
        private void Restore_Click(object sender, RoutedEventArgs e)
        {
            string cmds = @"
                sc config SysMain start= auto
                sc config WSearch start= auto
                sc config BITS start= auto
                sc config DiagTrack start= auto
                powercfg -setactive SCHEME_BALANCED
            ";
            RunCommand(cmds);
        }
    }
}

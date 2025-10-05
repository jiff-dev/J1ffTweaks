using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;

namespace J1ffTweaks.Pages
{
    public partial class PrivacyPage : Page
    {
        public PrivacyPage()
        {
            InitializeComponent();
        }

        private void RunCmd(string command)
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
                Process.Start(psi);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Execution Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // 🕵️ Disable Telemetry & Tracking
        private void DisableTelemetry_Click(object sender, RoutedEventArgs e)
        {
            string tweaks = @"
sc stop DiagTrack
sc stop dmwappushservice
sc config DiagTrack start= disabled
sc config dmwappushservice start= disabled
reg add ""HKLM\SOFTWARE\Policies\Microsoft\Windows\DataCollection"" /v AllowTelemetry /t REG_DWORD /d 0 /f
reg add ""HKLM\SOFTWARE\Policies\Microsoft\Windows\System"" /v UploadUserActivities /t REG_DWORD /d 0 /f
reg add ""HKCU\SOFTWARE\Microsoft\Siuf\Rules"" /v NumberOfSIUFInPeriod /t REG_DWORD /d 0 /f
reg add ""HKCU\SOFTWARE\Microsoft\Siuf\Rules"" /v PeriodInNanoSeconds /t REG_DWORD /d 0 /f
";
            RunCmd(tweaks);
            MessageBox.Show("Telemetry & Tracking Disabled Successfully!", "J1ff Privacy Tweaks");
        }

        // 📡 Disable Ads & Diagnostics
        private void DisableAds_Click(object sender, RoutedEventArgs e)
        {
            string tweaks = @"
reg add ""HKCU\Software\Microsoft\Windows\CurrentVersion\AdvertisingInfo"" /v Enabled /t REG_DWORD /d 0 /f
reg add ""HKCU\Software\Microsoft\Windows\CurrentVersion\Privacy"" /v TailoredExperiencesWithDiagnosticDataEnabled /t REG_DWORD /d 0 /f
reg add ""HKCU\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager"" /v SilentInstalledAppsEnabled /t REG_DWORD /d 0 /f
reg add ""HKCU\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager"" /v SubscribedContent-338388Enabled /t REG_DWORD /d 0 /f
";
            RunCmd(tweaks);
            MessageBox.Show("Ads and Diagnostics Disabled Successfully!", "J1ff Privacy Tweaks");
        }

        // 💬 Disable Cortana & Voice
        private void DisableCortana_Click(object sender, RoutedEventArgs e)
        {
            string tweaks = @"
reg add ""HKLM\SOFTWARE\Policies\Microsoft\Windows\Windows Search"" /v AllowCortana /t REG_DWORD /d 0 /f
reg add ""HKCU\SOFTWARE\Microsoft\Speech_OneCore\Settings\OnlineSpeechPrivacy"" /v HasAccepted /t REG_DWORD /d 0 /f
reg add ""HKCU\SOFTWARE\Microsoft\InputPersonalization"" /v RestrictImplicitTextCollection /t REG_DWORD /d 1 /f
reg add ""HKCU\SOFTWARE\Microsoft\InputPersonalization"" /v RestrictImplicitInkCollection /t REG_DWORD /d 1 /f
";
            RunCmd(tweaks);
            MessageBox.Show("Cortana & Voice Services Disabled!", "J1ff Privacy Tweaks");
        }

        // 🚫 Block Background Logging
        private void BlockLogging_Click(object sender, RoutedEventArgs e)
        {
            string tweaks = @"
sc config diagnosticshub.standardcollector.service start= disabled
sc config Wecsvc start= disabled
reg add ""HKLM\SYSTEM\CurrentControlSet\Services\EventLog"" /v Start /t REG_DWORD /d 4 /f
";
            RunCmd(tweaks);
            MessageBox.Show("Background Logging Disabled!", "J1ff Privacy Tweaks");
        }

        // 🔓 Restore Defaults
        private void RestorePrivacy_Click(object sender, RoutedEventArgs e)
        {
            string restore = @"
sc config DiagTrack start= auto
sc config dmwappushservice start= auto
reg delete ""HKLM\SOFTWARE\Policies\Microsoft\Windows\DataCollection"" /v AllowTelemetry /f
reg delete ""HKLM\SOFTWARE\Policies\Microsoft\Windows\Windows Search"" /v AllowCortana /f
";
            RunCmd(restore);
            MessageBox.Show("Privacy Settings Restored to Default.", "J1ff Privacy Tweaks");
        }
    }
}


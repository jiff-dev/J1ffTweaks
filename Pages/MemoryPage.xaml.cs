using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;

namespace J1ffTweaks.Pages
{
    public partial class MemoryPage : Page
    {
        public MemoryPage()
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
                    CreateNoWindow = true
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

        // 🧠 Clear Standby Memory
        private void ClearStandbyMemory_Click(object sender, RoutedEventArgs e)
        {
            string cmd = @"
                if (Get-Command Clear-MemoryCache -ErrorAction SilentlyContinue) {
                    Clear-MemoryCache
                } else {
                    $path = ""$env:TEMP\empty.exe""
                    (New-Object Net.WebClient).DownloadFile('https://download.sysinternals.com/files/EmptyStandbyList.zip', ""$env:TEMP\EmptyStandbyList.zip"")
                    Expand-Archive ""$env:TEMP\EmptyStandbyList.zip"" -DestinationPath ""$env:TEMP"" -Force
                    Start-Process -FilePath ""$env:TEMP\EmptyStandbyList.exe"" -ArgumentList workingsets
                }
            ";
            RunPowerShell(cmd);
        }

        // 🚀 Optimize Paging File
        private void OptimizePaging_Click(object sender, RoutedEventArgs e)
        {
            string cmd = @"
                wmic computersystem where name='%computername%' set AutomaticManagedPagefile=True;
                reg add 'HKLM\SYSTEM\CurrentControlSet\Control\Session Manager\Memory Management' /v LargeSystemCache /t REG_DWORD /d 1 /f;
                reg add 'HKLM\SYSTEM\CurrentControlSet\Control\Session Manager\Memory Management' /v ClearPageFileAtShutdown /t REG_DWORD /d 1 /f;
            ";
            RunPowerShell(cmd);
        }

        // ⚙️ Flush System Cache
        private void ClearSystemCache_Click(object sender, RoutedEventArgs e)
        {
            string cmd = @"
                Clear-RecycleBin -Force -ErrorAction SilentlyContinue;
                Remove-Item 'C:\Windows\Temp\*' -Force -Recurse -ErrorAction SilentlyContinue;
                Remove-Item 'C:\Users\*\AppData\Local\Temp\*' -Force -Recurse -ErrorAction SilentlyContinue;
                Clear-EventLog -LogName * -ErrorAction SilentlyContinue;
            ";
            RunPowerShell(cmd);
        }

        // 🔧 Enable Extreme Memory Optimization Mode
        private void ExtremeMemoryMode_Click(object sender, RoutedEventArgs e)
        {
            string cmd = @"
                reg add 'HKLM\SYSTEM\CurrentControlSet\Control\Session Manager\Memory Management' /v SecondLevelDataCache /t REG_DWORD /d 1024 /f;
                reg add 'HKLM\SYSTEM\CurrentControlSet\Control\Session Manager\Memory Management' /v DisablePagingExecutive /t REG_DWORD /d 1 /f;
                reg add 'HKLM\SYSTEM\CurrentControlSet\Control\Session Manager\Memory Management' /v LargeSystemCache /t REG_DWORD /d 1 /f;
                reg add 'HKLM\SYSTEM\CurrentControlSet\Control\Session Manager\Memory Management' /v IoPageLockLimit /t REG_DWORD /d 512000 /f;
                reg add 'HKLM\SYSTEM\CurrentControlSet\Services\Ndu' /v Start /t REG_DWORD /d 4 /f;
            ";
            RunPowerShell(cmd);
        }

        // 🔁 Restore Memory Defaults
        private void RestoreMemory_Click(object sender, RoutedEventArgs e)
        {
            string cmd = @"
                reg delete 'HKLM\SYSTEM\CurrentControlSet\Control\Session Manager\Memory Management' /v DisablePagingExecutive /f;
                reg delete 'HKLM\SYSTEM\CurrentControlSet\Control\Session Manager\Memory Management' /v LargeSystemCache /f;
                reg delete 'HKLM\SYSTEM\CurrentControlSet\Control\Session Manager\Memory Management' /v IoPageLockLimit /f;
                reg delete 'HKLM\SYSTEM\CurrentControlSet\Services\Ndu' /v Start /f;
                wmic computersystem where name='%computername%' set AutomaticManagedPagefile=True;
            ";
            RunPowerShell(cmd);
        }
    }
}

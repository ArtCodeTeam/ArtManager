using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using Microsoft.Win32;

namespace ArtManager
{
    public partial class MainWindow : Window
    {
        private bool isFullScreen = false;
        private DispatcherTimer monitorTimer;

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
        private class MEMORYSTATUSEX { public uint dwLength = (uint)Marshal.SizeOf(typeof(MEMORYSTATUSEX)), dwMemoryLoad; public ulong ullTotalPhys, ullAvailPhys, ullTotalPageFile, ullAvailPageFile, ullTotalVirtual, ullAvailVirtual, ullAvailExtendedVirtual; }
        [DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool GlobalMemoryStatusEx([In, Out] MEMORYSTATUSEX lpBuffer);

        public MainWindow()
        {
            InitializeComponent();
            UpdateHardwareStats();
            monitorTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(2) };
            monitorTimer.Tick += (s, e) => UpdateHardwareStats();
            monitorTimer.Start();
            LoadStartupPrograms();
        }

        private void UpdateHardwareStats()
        {
            try {
                MEMORYSTATUSEX mem = new MEMORYSTATUSEX();
                if (GlobalMemoryStatusEx(mem)) { double t = mem.ullTotalPhys / 1073741824.0, f = mem.ullAvailPhys / 1073741824.0; RamInfoText.Text = $"ОЗУ: {(t - f):F1} / {t:F1} ГБ ({mem.dwMemoryLoad}%)"; }
                DriveInfo c = new DriveInfo("C");
                if (c.IsReady) DiskInfoText.Text = $"Диск C: {c.AvailableFreeSpace / 1073741824.0:F0} / {c.TotalSize / 1073741824.0:F0} ГБ";
            } catch { }
        }

        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.F11) {
                if (!isFullScreen) { WindowState = WindowState.Normal; Topmost = true; Left = 0; Top = 0; Width = SystemParameters.PrimaryScreenWidth; Height = SystemParameters.PrimaryScreenHeight; isFullScreen = true; StatusText.Text = "Полноэкранный режим (F11 для выхода)"; }
                else { Topmost = false; WindowState = WindowState.Maximized; isFullScreen = false; StatusText.Text = "Обычный развёрнутый режим"; }
            }
        }

        private void TitleBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e) { if (e.ChangedButton == MouseButton.Left && WindowState == WindowState.Normal && !isFullScreen) DragMove(); }
        private void BtnMinimize_Click(object sender, RoutedEventArgs e) => WindowState = WindowState.Minimized;
        private void BtnClose_Click(object sender, RoutedEventArgs e) => Close();

        private void BtnMaxRestore_Click(object sender, RoutedEventArgs e)
        {
            if (isFullScreen) { Topmost = false; isFullScreen = false; }
            if (WindowState == WindowState.Maximized) {
                WindowState = WindowState.Normal; Width = 920; Height = 660;
                Left = (SystemParameters.WorkArea.Width - Width) / 2;
                Top = (SystemParameters.WorkArea.Height - Height) / 2;
            } else { WindowState = WindowState.Maximized; }
        }

        private void Nav_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not Button btn || btn.Tag == null) return;
            string tab = btn.Tag.ToString()!;
            foreach (var b in new[] { NavSystem, NavClean, NavUwp, NavTweaks, NavOpt, NavSpeed, NavServices, NavSoft }) { b.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#14121D")); b.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#A8A4C4")); }
            btn.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#2A1F4D")); btn.Foreground = Brushes.White;

            TabSystem.Visibility = tab == "System" ? Visibility.Visible : Visibility.Collapsed;
            TabClean.Visibility = tab == "Clean" ? Visibility.Visible : Visibility.Collapsed;
            TabUwp.Visibility = tab == "Uwp" ? Visibility.Visible : Visibility.Collapsed;
            TabTweaks.Visibility = tab == "Tweaks" ? Visibility.Visible : Visibility.Collapsed;
            TabOpt.Visibility = tab == "Opt" ? Visibility.Visible : Visibility.Collapsed;
            TabSpeed.Visibility = tab == "Speed" ? Visibility.Visible : Visibility.Collapsed;
            TabServices.Visibility = tab == "Services" ? Visibility.Visible : Visibility.Collapsed;
            TabSoft.Visibility = tab == "Soft" ? Visibility.Visible : Visibility.Collapsed;
        }

        private void RunProc(string file, string args = "", bool hidden = false) { try { Process.Start(new ProcessStartInfo { FileName = file, Arguments = args, UseShellExecute = !hidden, WindowStyle = hidden ? ProcessWindowStyle.Hidden : ProcessWindowStyle.Normal, CreateNoWindow = hidden }); } catch (Exception ex) { StatusText.Text = "Ошибка: " + ex.Message; } }
        private void BtnCmd_Click(object sender, RoutedEventArgs e) { if (sender is Button b && b.Tag != null) { RunProc(b.Tag.ToString()!); StatusText.Text = $"Открыто: {b.Tag}"; } }
        private void BtnPerfOptions_Click(object sender, RoutedEventArgs e) { RunProc("SystemPropertiesPerformance.exe"); StatusText.Text = "Открыты параметры быстродействия"; }
        private void BtnRestorePoint_Click(object sender, RoutedEventArgs e) { RunProc("powershell.exe", "-NoProfile -ExecutionPolicy Bypass -Command Enable-ComputerRestore -Drive C:\\; Checkpoint-Computer -Description ArtManager_Backup -RestorePointType MODIFY_SETTINGS", true); StatusText.Text = "Создание точки восстановления запущено..."; }

        private async void




_Click(object sender, RoutedEventArgs e)
        {
        }
        private async void BtnStartSpeed_Click(object sender, RoutedEventArgs e)
        {
            BtnStartSpeed.IsEnabled = false; SpeedFinalResult.Text = "Замер..."; DownloadSpeedText.Text = "Измеряем..."; UploadSpeedText.Text = "Ожидание..."; StatusText.Text = "Идёт тестирование скорости соединения...";
            try
            {
                using HttpClient client = new HttpClient { Timeout = TimeSpan.FromSeconds(25) };
                client.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0");
                SpeedStatusTitle.Text = "Шаг 1 из 2: Измерение входящей скорости (Download)...";
                string dlUrl = Encoding.UTF8.GetString(Convert.FromBase64String("aHR0cDovL3NwZWVkdGVzdC50ZWxlMi5uZXQvMTBNQi56aXA="));
                var swDown = Stopwatch.StartNew(); byte[] data = await client.GetByteArrayAsync(dlUrl); swDown.Stop();
                double downMbps = (data.Length * 8.0) / (swDown.Elapsed.TotalSeconds * 1_000_000.0);
                DownloadSpeedText.Text = $"{downMbps:F1} Мбит/с"; SpeedFinalResult.Text = $"{downMbps:F1} Мбит/с";

                SpeedStatusTitle.Text = "Шаг 2 из 2: Измерение исходящей скорости (Upload)..."; UploadSpeedText.Text = "Измеряем...";
                string ulUrl = Encoding.UTF8.GetString(Convert.FromBase64String("aHR0cDovL3NwZWVkdGVzdC50ZWxlMi5uZXQvdXBsb2FkLnBocA=="));
                byte[] uploadPayload = new byte[5_000_000]; new Random().NextBytes(uploadPayload);
                var swUp = Stopwatch.StartNew(); using var content = new ByteArrayContent(uploadPayload); await client.PostAsync(ulUrl, content); swUp.Stop();
                double upMbps = (uploadPayload.Length * 8.0) / (swUp.Elapsed.TotalSeconds * 1_000_000.0);
                UploadSpeedText.Text = $"{upMbps:F1} Мбит/с";

                SpeedStatusTitle.Text = "Текущая скорость вашего интернета (Входящая / Исходящая):";
                SpeedFinalResult.Text = $"⬇️ {downMbps:F1}  /  ⬆️ {upMbps:F1} Мбит/с";
                StatusText.Text = $"Замер завершён! Входящая: {downMbps:F1} Мбит/с, Исходящая: {upMbps:F1} Мбит/с";
            }
            catch (Exception ex) { SpeedStatusTitle.Text = "Ошибка сети (проверьте интернет или VPN)"; SpeedFinalResult.Text = "Ошибка сети"; StatusText.Text = "Ошибка: " + ex.Message; }
            finally { BtnStartSpeed.IsEnabled = true; }
        }

        private long CleanDir(string path) { long f = 0; if (!Directory.Exists(path)) return 0; foreach (string file in Directory.GetFiles(path)) { try { long l = new FileInfo(file).Length; File.Delete(file); f += l; } catch { } } foreach (string d in Directory.GetDirectories(path)) { try { f += CleanDir(d); Directory.Delete(d, true); } catch { } } return f; }
        private void BtnDeepClean_Click(object sender, RoutedEventArgs e)
        {
            long freed = 0; string loc = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), roam = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            if (ChkUserTemp.IsChecked == true) freed += CleanDir(Path.GetTempPath());
            if (ChkWinTemp.IsChecked == true) { freed += CleanDir(@"C:\Windows\Temp"); freed += CleanDir(@"C:\Windows\Prefetch"); }
            if (ChkWinUpdate.IsChecked == true) freed += CleanDir(@"C:\Windows\SoftwareDistribution\Download");
            if (ChkBrowserCache.IsChecked == true) { freed += CleanDir(Path.Combine(loc, @"Google\Chrome\User Data\Default\Cache")); freed += CleanDir(Path.Combine(loc, @"Microsoft\Edge\User Data\Default\Cache")); freed += CleanDir(Path.Combine(loc, @"Yandex\YandexBrowser\User Data\Default\Cache")); freed += CleanDir(Path.Combine(roam, @"discord\Cache")); }
            if (ChkRecycleBin.IsChecked == true) RunProc("powershell.exe", "-NoProfile -Command Clear-RecycleBin -Force -ErrorAction SilentlyContinue", true);
            StatusText.Text = $"Очистка завершена! Освобождено: {freed / 1048576.0:F1} МБ"; UpdateHardwareStats();
        }
private void BtnDisableHibernate_Click(object sender, RoutedEventArgs e) { RunProc("powercfg.exe", "-h off", true); StatusText.Text = "Файл гибернации отключён!"; UpdateHardwareStats(); }
private void BtnRemoveUwp_Click(object sender, RoutedEventArgs e) { var cmds = new System.Collections.ArrayList(); foreach (var c in UwpListPanel.Children) if (c is CheckBox cb && cb.IsChecked == true && cb.Tag != null) cmds.Add("Get-AppxPackage '" + cb.Tag + "' | Remove-AppxPackage"); if (cmds.Count > 0) { RunProc("powershell.exe", "-NoProfile -ExecutionPolicy Bypass -Command " + string.Join("; ", cmds.ToArray()), true); StatusText.Text = $"Запущено удаление {cmds.Count} UWP-приложений..."; } }
private void BtnBoostVisuals_Click(object sender, RoutedEventArgs e) { try { Registry.SetValue(@"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Explorer\VisualEffects", "VisualFXSetting", 2, RegistryValueKind.DWord); Registry.SetValue(@"HKEY_CURRENT_USER\Control Panel\Desktop", "UserPreferencesMask", new byte[] { 0x90, 0x12, 0x03, 0x80, 0x10, 0x00, 0x00, 0x00 }, RegistryValueKind.Binary); foreach (var p in Process.GetProcessesByName("explorer")) p.Kill(); StatusText.Text = "Режим наилучшего быстродействия включён!"; } catch (Exception ex) { StatusText.Text = ex.Message; } }
private void BtnDisableBgApps_Click(object sender, RoutedEventArgs e) { try { Registry.SetValue(@"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\BackgroundAccessApplications", "GlobalUserDisabled", 1, RegistryValueKind.DWord); StatusText.Text = "Фоновая работа UWP отключена!"; } catch { } }
private void BtnDisableGameDvr_Click(object sender, RoutedEventArgs e) { try { Registry.SetValue(@"HKEY_CURRENT_USER\System\GameConfigStore", "GameDVR_Enabled", 0, RegistryValueKind.DWord); Registry.SetValue(@"HKEY_LOCAL_MACHINE\SOFTWARE\Policies\Microsoft\Windows\GameDVR", "AllowGameDVR", 0, RegistryValueKind.DWord); StatusText.Text = "Game DVR отключён!"; } catch { } }
private void BtnUltimatePower_Click(object sender, RoutedEventArgs e) { RunProc("powercfg.exe", "-duplicatescheme e9a42b02-d5df-448d-aa00-03f14749eb61", true); RunProc("powercfg.exe", "-setactive e9a42b02-d5df-448d-aa00-03f14749eb61", true); StatusText.Text = "Схема «Максимальная производительность» активирована!"; }
private void BtnDisableTelemetry_Click(object sender, RoutedEventArgs e) { try { Registry.SetValue(@"HKEY_LOCAL_MACHINE\SOFTWARE\Policies\Microsoft\Windows\DataCollection", "AllowTelemetry", 0, RegistryValueKind.DWord); StatusText.Text = "Телеметрия Windows отключена!"; } catch { } }
private void BtnShowExtensions_Click(object sender, RoutedEventArgs e) { try { Registry.SetValue(@"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced", "HideFileExt", 0, RegistryValueKind.DWord); Registry.SetValue(@"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced", "Hidden", 1, RegistryValueKind.DWord); StatusText.Text = "Расширения файлов и скрытые папки показаны!"; } catch { } }
private void BtnFlushDns_Click(object sender, RoutedEventArgs e) { RunProc("ipconfig.exe", "/flushdns", true); StatusText.Text = "DNS-кэш очищен!"; }
private void BtnRollbackTweaks_Click(object sender, RoutedEventArgs e) { try { Registry.SetValue(@"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Explorer\VisualEffects", "VisualFXSetting", 0, RegistryValueKind.DWord); Registry.SetValue(@"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\BackgroundAccessApplications", "GlobalUserDisabled", 0, RegistryValueKind.DWord); Registry.SetValue(@"HKEY_CURRENT_USER\System\GameConfigStore", "GameDVR_Enabled", 1, RegistryValueKind.DWord); Registry.SetValue(@"HKEY_LOCAL_MACHINE\SOFTWARE\Policies\Microsoft\Windows\GameDVR", "AllowGameDVR", 1, RegistryValueKind.DWord); Registry.SetValue(@"HKEY_LOCAL_MACHINE\SOFTWARE\Policies\Microsoft\Windows\DataCollection", "AllowTelemetry", 1, RegistryValueKind.DWord); foreach (var p in Process.GetProcessesByName("explorer")) p.Kill(); StatusText.Text = "Все твики возвращены к стандарту!"; } catch { } }
private void BtnDisableServices_Click(object sender, RoutedEventArgs e) { foreach (var c in ServicesPanel.Children) if (c is CheckBox cb && cb.IsChecked == true && cb.Tag != null) { RunProc("sc.exe", "stop " + cb.Tag, true); RunProc("sc.exe", "config " + cb.Tag + " start= disabled", true); } StatusText.Text = "Выбранные службы отключены!"; }
private void BtnEnableServices_Click(object sender, RoutedEventArgs e) { foreach (var c in ServicesPanel.Children) if (c is CheckBox cb && cb.IsChecked == true && cb.Tag != null) { RunProc("sc.exe", "config " + cb.Tag + " start= auto", true); RunProc("sc.exe", "start " + cb.Tag, true); } StatusText.Text = "Выбранные службы включены!"; }
private void LoadStartupPrograms() { StartupListBox.Items.Clear(); try { using var k = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Run", false); if (k != null) foreach (string n in k.GetValueNames()) StartupListBox.Items.Add(n); } catch { } }
private void BtnRefreshStartup_Click(object sender, RoutedEventArgs e) { LoadStartupPrograms(); StatusText.Text = "Список автозагрузки обновлён"; }
private void BtnRemoveStartup_Click(object sender, RoutedEventArgs e) { if (StartupListBox.SelectedItem == null) return; string n = StartupListBox.SelectedItem.ToString()!; try { using var k = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Run", true); k?.DeleteValue(n, false); LoadStartupPrograms(); StatusText.Text = $"Удалено из автозагрузки: {n}"; } catch { } }
private void BtnSoftUrl_Click(object sender, RoutedEventArgs e)
{
if (sender is not Button b || b.Tag == null) return;
string enc = b.Tag.ToString() switch { "discord" => "aHR0cHM6Ly9kaXNjb3JkLmNvbS9kb3dubG9hZA==", "telegram" => "aHR0cHM6Ly9kZXNrdG9wLnRlbGVncmFtLm9yZy8=", "zapret" => "aHR0cHM6Ly9naXRodWIuY29tL0Zsb3dzZWFsL3phcHJldC1kaXNjb3JkLXlvdXR1YmUvcmVsZWFzZXM=", "happ" => "aHR0cHM6Ly9naXRodWIuY29tL0hhcHAtcHJveHkvaGFwcC1kZXNrdG9wL3JlbGVhc2Vz", "tgws" => "aHR0cHM6Ly9naXRodWIuY29tL0Zsb3dzZWFsL3RnLXdzLXByb3h5L3JlbGVhc2Vz", _ => "" };
if (!string.IsNullOrEmpty(enc)) { RunProc(Encoding.UTF8.GetString(Convert.FromBase64String(enc))); StatusText.Text = "Официальная ссылка открыта!"; }
}
private void BtnWinget_Click(object sender, RoutedEventArgs e) { if (sender is Button b && b.Tag != null) { RunProc("cmd.exe", $"/c winget install --id {b.Tag} -e --accept-package-agreements --accept-source-agreements && pause"); StatusText.Text = $"Запущена установка {b.Tag}..."; } }
}
}



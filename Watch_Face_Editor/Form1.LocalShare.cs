using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Watch_Face_Editor
{
    // Раздача циферблата по локальной сети без файлообменников
    public partial class Form1
    {
        /// <summary>Через это время раздача прекращается, даже если QR-код остался на экране</summary>
        private const int LocalShareLifetime = 60 * 60 * 1000;

        private LocalFileServer localServer;
        private Timer localShareTimer;

        // на темном фоне обычные красный и зеленый плохо читаются
        private static Color LocalErrorColor => ProgramSettings.DarkMode ? Color.Salmon : Color.Red;
        private static Color LocalSuccessColor => ProgramSettings.DarkMode ? Color.LightGreen : Color.Green;

        private async void btnShareLocal_Click(object sender, EventArgs e)
        {
            btnShareLocal.Enabled = false;
            try
            {
                UpdateLocalAddresses();
                LocalAddress address = comboBox_LocalIP.SelectedItem as LocalAddress;
                if (address == null)
                {
                    MessageBox.Show(Properties.FormStrings.LocalShare_NoNetwork, Properties.FormStrings.Message_Warning_Caption,
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                bool fromProject = ProjectDir != null && Watch_Face != null;
                string zpkName = fromProject ? await GetProjectZpk() : SelectZpkForUpload();
                progressBar1.Visible = false;
                if (string.IsNullOrEmpty(zpkName) || !File.Exists(zpkName)) return;

                resetQRCode();
                // файл держим в памяти, чтобы его можно было пересобрать или удалить во время раздачи
                byte[] zpk = File.ReadAllBytes(zpkName);
                StartLocalShare(address, zpk);
                checkBox_AddPreviewQR.Enabled = fromProject;

#if !DEBUG
                // в режиме отладки временная папка остается
                string tempDir = Path.Combine(Application.StartupPath, "Temp");
                if (Directory.Exists(tempDir)) DeleteDirectory(tempDir);
#endif
            }
            catch (Exception ex)
            {
                resetQRCode();
                MessageBox.Show(ex.Message, Properties.FormStrings.Message_Error_Caption, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                progressBar1.Visible = false;
                btnShareLocal.Enabled = true;
            }
        }

        /// <summary>Собирает zpk открытого проекта. Если файл уже есть, спрашивает, нужно ли его пересобрать</summary>
        /// <returns>Путь к zpk файлу или null, если пользователь отказался</returns>
        private async Task<string> GetProjectZpk()
        {
            string name = Path.GetFileNameWithoutExtension(FileName);
            if (!string.IsNullOrEmpty(Watch_Face.WatchFace_Info?.WatchFaceName)) name = Watch_Face.WatchFace_Info.WatchFaceName;
            string zpkName = Path.Combine(ProjectDir, name + ".zpk");

            if (File.Exists(zpkName))
            {
                DialogResult dr = MessageBox.Show(Properties.FormStrings.Message_Warning_OverwriteFile_Text,
                    Properties.FormStrings.Message_Warning_Caption, MessageBoxButtons.YesNoCancel, MessageBoxIcon.Information);
                if (dr == DialogResult.Cancel) return null;
                if (dr == DialogResult.No) return zpkName;
            }

            string zipName = await CreateWatchFace(Path.Combine(ProjectDir, name + ".zip"));
            return File.Exists(zipName) ? CreateZPK(zipName) : null;
        }

        private void StartLocalShare(LocalAddress address, byte[] zpk)
        {
            HashSet<int> devices = GetPackageDevices(zpk);
            LocalFileServer server = new LocalFileServer(address.Address, zpk, ".zpk");
            localServer = server;
            server.Downloaded += deviceSource => OnLocalServer(server, () => ShowDownloaded(deviceSource, devices));
            server.HttpsRequested += () => OnLocalServer(server, () =>
                SetLocalStatus(Properties.FormStrings.LocalShare_WantsHttps, LocalErrorColor));

            if (localShareTimer == null)
            {
                localShareTimer = new Timer { Interval = LocalShareLifetime };
                localShareTimer.Tick += (s, args) =>
                {
                    resetQRCode();
                    SetLocalStatus(Properties.FormStrings.LocalShare_Expired, LocalErrorColor);
                };
            }
            localShareTimer.Start();

            textBox_FileSharingURL.Text = server.Url.Replace("http://", "");
            pictureBoxQRCode.Image = GenerateQRCodeWithLogo(CorrectUrl(server.Url));
            pictureBoxQRCode.Visible = true;
            button_saveQR.Enabled = true;
            SetLocalStatus(Properties.FormStrings.LocalShare_Waiting, label_LocalInfo.ForeColor);
        }

        private void StopLocalShare()
        {
            localShareTimer?.Stop();
            localServer?.Dispose();
            localServer = null;
            label_LocalStatus.Text = "";
        }

        /// <summary>Выполняет действие в потоке интерфейса, если этот сервер еще работает</summary>
        private void OnLocalServer(LocalFileServer server, Action action)
        {
            try
            {
                BeginInvoke(new Action(() =>
                {
                    if (localServer == server) action();
                }));
            }
            catch (InvalidOperationException) { } // форма уже закрыта
        }

        private void ShowDownloaded(int? deviceSource, HashSet<int> devices)
        {
            if (deviceSource == null || devices.Count == 0 || devices.Contains(deviceSource.Value))
            {
                SetLocalStatus(Properties.FormStrings.LocalShare_Downloaded, LocalSuccessColor);
                return;
            }
            string model = AvailableConfigurations.FirstOrDefault(c =>
                c.Value.deviceSource_ids != null && c.Value.deviceSource_ids.Contains(deviceSource.Value)).Key;
            SetLocalStatus(string.Format(Properties.FormStrings.LocalShare_WrongModel, model ?? deviceSource.ToString()), LocalErrorColor);
        }

        private void SetLocalStatus(string text, Color color)
        {
            label_LocalStatus.ForeColor = color;
            label_LocalStatus.Text = text;
        }

        /// <summary>Номера моделей часов (deviceSource), для которых собран пакет</summary>
        private static HashSet<int> GetPackageDevices(byte[] zpk)
        {
            HashSet<int> devices = new HashSet<int>();
            try
            {
                byte[] appJson = ReadZipEntry(ReadZipEntry(zpk, "device.zip") ?? zpk, "app.json");
                if (appJson == null) return devices;
                JObject app = JObject.Parse(Encoding.UTF8.GetString(appJson).TrimStart('\uFEFF'));
                foreach (JToken id in app.SelectTokens("platforms[*].deviceSource")) devices.Add((int)id);
            }
            catch (Exception ex)
            {
                // без списка моделей просто не будет предупреждения о чужих часах
                Debug.WriteLine("GetPackageDevices: " + ex.Message);
                devices.Clear();
            }
            return devices;
        }

        private static byte[] ReadZipEntry(byte[] zip, string name)
        {
            using (MemoryStream input = new MemoryStream(zip))
            using (Ionic.Zip.ZipFile file = Ionic.Zip.ZipFile.Read(input))
            {
                Ionic.Zip.ZipEntry entry = file[name];
                if (entry == null) return null;
                using (MemoryStream output = new MemoryStream())
                {
                    entry.Extract(output);
                    return output.ToArray();
                }
            }
        }

        private void comboBox_LocalIP_DropDown(object sender, EventArgs e)
        {
            UpdateLocalAddresses();
        }

        /// <summary>Обновляет список адресов компьютера, сохраняя выбранный</summary>
        private void UpdateLocalAddresses()
        {
            LocalAddress selected = comboBox_LocalIP.SelectedItem as LocalAddress;
            List<LocalAddress> addresses = LocalFileServer.GetLocalAddresses();
            comboBox_LocalIP.BeginUpdate();
            comboBox_LocalIP.Items.Clear();
            comboBox_LocalIP.Items.AddRange(addresses.ToArray());
            int index = selected == null ? -1 : addresses.FindIndex(a => a.Address.Equals(selected.Address));
            if (addresses.Count > 0) comboBox_LocalIP.SelectedIndex = Math.Max(index, 0);
            comboBox_LocalIP.EndUpdate();
        }
    }
}

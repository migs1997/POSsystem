using Newtonsoft.Json;
using QRCoder;
using System;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Windows.Forms;
using System.Runtime.InteropServices;

namespace POS
{
    public partial class PrintSettings_SingleFile : Form
    {
        private readonly string settingsPath;

        public PrintSettings_SingleFile()
        {
            InitializeComponent(); // Designer loads correctly because this is FIRST CLASS
            settingsPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "POS",
                "printsettings.json"
            );

            LoadPrinters();
            LoadSettings();
        }

        // ========================== PRINTER LIST ==========================
        private void LoadPrinters()
        {
            comboPrinters.Items.Clear();
            foreach (string printer in PrinterSettings.InstalledPrinters)
            {
                comboPrinters.Items.Add(printer);
            }

            if (comboPrinters.Items.Count > 0)
                comboPrinters.SelectedIndex = 0;
        }

        // ========================== LOAD SETTINGS ==========================
        private void LoadSettings()
        {
            if (!File.Exists(settingsPath)) return;

            var json = File.ReadAllText(settingsPath);
            var set = JsonConvert.DeserializeObject<PrintSettings>(json);

            comboPrinters.SelectedItem = set.PrinterName;
            comboPaper.SelectedItem = set.PaperSize;
            txtStoreName.Text = set.StoreName;
            txtHeader.Text = set.Header;
            txtFooter.Text = set.Footer;
            chkShowLogo.Checked = set.ShowLogo;
            chkShowQR.Checked = set.ShowQR;
            txtQRValue.Text = set.QRValue;
            chkAutoCut.Checked = set.AutoCut;
            chkOpenDrawer.Checked = set.OpenDrawer;
            numericCopies.Value = set.Copies;

            comboLogoAlign.SelectedItem = set.LogoAlign;

            if (!string.IsNullOrEmpty(set.LogoBase64))
            {
                picLogo.Image = Base64ToImage(set.LogoBase64);
            }
        }

        // ========================== SAVE SETTINGS ==========================
        private void btnSave_Click(object sender, EventArgs e)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(settingsPath));

            var set = new PrintSettings
            {
                PrinterName = comboPrinters.SelectedItem?.ToString(),
                PaperSize = comboPaper.SelectedItem?.ToString(),
                StoreName = txtStoreName.Text,
                Header = txtHeader.Text,
                Footer = txtFooter.Text,
                ShowLogo = chkShowLogo.Checked,
                LogoAlign = comboLogoAlign.SelectedItem?.ToString(),
                ShowQR = chkShowQR.Checked,
                QRValue = txtQRValue.Text,
                AutoCut = chkAutoCut.Checked,
                OpenDrawer = chkOpenDrawer.Checked,
                Copies = (int)numericCopies.Value,
                LogoBase64 = picLogo.Image != null ? ImageToBase64(picLogo.Image) : null
            };

            var json = JsonConvert.SerializeObject(set, Formatting.Indented);
            File.WriteAllText(settingsPath, json);

            MessageBox.Show("Settings saved!");
        }

        // ========================== UPLOAD LOGO ==========================
        private void btnUploadLogo_Click(object sender, EventArgs e)
        {
            using var dlg = new OpenFileDialog
            {
                Filter = "Images|*.png;*.jpg;*.jpeg;*.bmp"
            };

            if (dlg.ShowDialog() == DialogResult.OK)
            {
                picLogo.Image = Image.FromFile(dlg.FileName);
            }
        }

        // ========================== TEST PRINT ==========================
        private void btnTestPrint_Click(object sender, EventArgs e)
        {
            PrintDocument pd = new PrintDocument();
            pd.PrinterSettings.PrinterName = comboPrinters.SelectedItem?.ToString();
            pd.PrintPage += Pd_PrintPage;
            pd.Print();
        }

        private void Pd_PrintPage(object sender, PrintPageEventArgs e)
        {
            int y = 10;

            // Paper width based on dropdown
            int width = comboPaper.SelectedItem?.ToString() == "58mm" ? 220 : 280;

            // Store name (big bold)
            using (Font font = new Font("Arial", 12, FontStyle.Bold))
            {
                e.Graphics.DrawString(txtStoreName.Text, font, Brushes.Black, 0, y);
                y += 30;
            }

            // Header
            using (Font font = new Font("Arial", 9))
            {
                e.Graphics.DrawString(txtHeader.Text, font, Brushes.Black, 0, y);
                y += 40;
            }

            // Logo
            if (chkShowLogo.Checked && picLogo.Image != null)
            {
                int x = comboLogoAlign.SelectedItem?.ToString() switch
                {
                    "Center" => (width - 150) / 2,
                    "Right" => (width - 150),
                    _ => 0
                };

                e.Graphics.DrawImage(picLogo.Image, x, y, 150, 80);
                y += 90;
            }

            // Footer
            using (Font font = new Font("Arial", 8))
            {
                e.Graphics.DrawString(txtFooter.Text, font, Brushes.Black, 0, y);
                y += 40;
            }

            // QR Code
            if (chkShowQR.Checked && !string.IsNullOrWhiteSpace(txtQRValue.Text))
            {
                var qrGenerator = new QRCodeGenerator();
                var qrData = qrGenerator.CreateQrCode(txtQRValue.Text, QRCodeGenerator.ECCLevel.Q);
                var qr = new QRCode(qrData);
                var img = qr.GetGraphic(4);

                e.Graphics.DrawImage(img, (width - 150) / 2, y, 150, 150);
                y += 160;
            }

            // ESC/POS Auto cut
            if (chkAutoCut.Checked)
            {
                RawPrinterHelper.SendStringToPrinter(
                    comboPrinters.SelectedItem?.ToString(),
                    "\x1B\x69"
                );
            }

            // Open drawer
            if (chkOpenDrawer.Checked)
            {
                RawPrinterHelper.SendStringToPrinter(
                    comboPrinters.SelectedItem?.ToString(),
                    "\x1B\x70\x00\x19\xFA"
                );
            }
        }

        // ========================== IMAGE HELPERS ==========================
        private string ImageToBase64(Image img)
        {
            using MemoryStream ms = new MemoryStream();
            img.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
            return Convert.ToBase64String(ms.ToArray());
        }

        private Image Base64ToImage(string b64)
        {
            byte[] bytes = Convert.FromBase64String(b64);
            using MemoryStream ms = new MemoryStream(bytes);
            return Image.FromStream(ms);
        }
    }

    // ========================== HELPER CLASSES BELOW FORM ==========================

    public class PrintSettings
    {
        public string PrinterName { get; set; }
        public string PaperSize { get; set; }
        public string StoreName { get; set; }
        public string Header { get; set; }
        public string Footer { get; set; }
        public bool ShowLogo { get; set; }
        public string LogoAlign { get; set; }
        public bool ShowQR { get; set; }
        public string QRValue { get; set; }
        public bool AutoCut { get; set; }
        public bool OpenDrawer { get; set; }
        public int Copies { get; set; }
        public string LogoBase64 { get; set; }
    }

    public static class RawPrinterHelper
    {
        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Ansi)]
        public class DOCINFOA
        {
            [MarshalAs(UnmanagedType.LPStr)] public string pDocName;
            [MarshalAs(UnmanagedType.LPStr)] public string pOutputFile;
            [MarshalAs(UnmanagedType.LPStr)] public string pDataType;
        }

        [DllImport("winspool.Drv", EntryPoint = "OpenPrinterA", SetLastError = true)]
        public static extern bool OpenPrinter(string pPrinterName, out IntPtr phPrinter, IntPtr pDefault);

        [DllImport("winspool.Drv", SetLastError = true)]
        public static extern bool ClosePrinter(IntPtr hPrinter);

        [DllImport("winspool.Drv", SetLastError = true)]
        public static extern bool StartDocPrinter(IntPtr hPrinter, int Level, [In] DOCINFOA pDocInfo);

        [DllImport("winspool.Drv", SetLastError = true)]
        public static extern bool EndDocPrinter(IntPtr hPrinter);

        [DllImport("winspool.Drv", SetLastError = true)]
        public static extern bool StartPagePrinter(IntPtr hPrinter);

        [DllImport("winspool.Drv", SetLastError = true)]
        public static extern bool EndPagePrinter(IntPtr hPrinter);

        [DllImport("winspool.Drv", SetLastError = true)]
        public static extern bool WritePrinter(IntPtr hPrinter, IntPtr pBytes, int dwCount, out int dwWritten);

        public static bool SendStringToPrinter(string printerName, string command)
        {
            IntPtr hPrinter = IntPtr.Zero;
            DOCINFOA di = new DOCINFOA
            {
                pDocName = "POS Print",
                pDataType = "RAW"
            };

            if (!OpenPrinter(printerName, out hPrinter, IntPtr.Zero))
                return false;

            if (!StartDocPrinter(hPrinter, 1, di))
            {
                ClosePrinter(hPrinter);
                return false;
            }

            StartPagePrinter(hPrinter);

            byte[] bytes = System.Text.Encoding.ASCII.GetBytes(command);
            IntPtr unmanagedBytes = Marshal.AllocHGlobal(bytes.Length);
            Marshal.Copy(bytes, 0, unmanagedBytes, bytes.Length);

            WritePrinter(hPrinter, unmanagedBytes, bytes.Length, out int written);

            Marshal.FreeHGlobal(unmanagedBytes);

            EndPagePrinter(hPrinter);
            EndDocPrinter(hPrinter);
            ClosePrinter(hPrinter);

            return true;
        }
    }
}

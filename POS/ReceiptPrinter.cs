using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using Newtonsoft.Json;
using QRCoder;

namespace POS
{
    public class ReceiptPrinter
    {
        private PrintSettings settings;

        public ReceiptPrinter()
        {
            LoadSettings();
        }

        private void LoadSettings()
        {
            string settingsPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "POS",
                "printsettings.json"
            );

            if (!File.Exists(settingsPath)) return;

            var json = File.ReadAllText(settingsPath);
            settings = JsonConvert.DeserializeObject<PrintSettings>(json);
        }

        public void PrintReceipt(
            string transactionNumber,
            string cashier,
            List<(string Name, int Quantity, decimal Price)> items,
            decimal deliveryFee = 0,
            decimal totalAmount = 0,
            decimal tendered = 0,
            bool onlinePayment = false)
        {
            if (settings == null) return;

            PrintDocument pd = new PrintDocument();
            pd.PrinterSettings.PrinterName = settings.PrinterName ?? "";

            pd.PrintPage += (sender, e) =>
            {
                int y = 10;
                int width = settings.PaperSize == "58mm" ? 220 : 280;

                using (Font fontTitle = new Font("Arial", 12, FontStyle.Bold))
                using (Font fontNormal = new Font("Consolas", 10))
                {
                    // Store name
                    e.Graphics.DrawString(settings.StoreName, fontTitle, Brushes.Black, 0, y);
                    y += 30;

                    // Header
                    e.Graphics.DrawString(settings.Header, fontNormal, Brushes.Black, 0, y);
                    y += 25;

                    // Logo
                    if (settings.ShowLogo && settings.LogoBase64 != null)
                    {
                        Image logo = Base64ToImage(settings.LogoBase64);
                        int x = settings.LogoAlign switch
                        {
                            "Center" => (width - 150) / 2,
                            "Right" => width - 150,
                            _ => 0
                        };
                        e.Graphics.DrawImage(logo, x, y, 150, 80);
                        y += 90;
                    }

                    // Transaction info
                    e.Graphics.DrawString($"Transaction #: {transactionNumber}", fontNormal, Brushes.Black, 0, y); y += 20;
                    e.Graphics.DrawString($"Cashier: {cashier}", fontNormal, Brushes.Black, 0, y); y += 20;
                    e.Graphics.DrawString($"Date: {DateTime.Now:yyyy-MM-dd HH:mm}", fontNormal, Brushes.Black, 0, y); y += 20;
                    e.Graphics.DrawString(new string('-', 32), fontNormal, Brushes.Black, 0, y); y += 15;

                    // Items header
                    e.Graphics.DrawString("Item           Qty  Price  Total", fontNormal, Brushes.Black, 0, y); y += 20;
                    e.Graphics.DrawString(new string('-', 32), fontNormal, Brushes.Black, 0, y); y += 15;

                    foreach (var item in items)
                    {
                        List<string> lines = SplitText(item.Name, 16);
                        string qty = item.Quantity.ToString();
                        string price = item.Price.ToString("N2");
                        string total = (item.Price * item.Quantity).ToString("N2");

                        for (int i = 0; i < lines.Count; i++)
                        {
                            if (i == 0)
                                e.Graphics.DrawString($"{lines[i],-16}{qty,3}{price,6}{total,7}", fontNormal, Brushes.Black, 0, y);
                            else
                                e.Graphics.DrawString(lines[i], fontNormal, Brushes.Black, 0, y);

                            y += 15;
                        }
                    }

                    e.Graphics.DrawString(new string('-', 32), fontNormal, Brushes.Black, 0, y); y += 15;

                    // Delivery fee and total
                    if (deliveryFee > 0)
                        e.Graphics.DrawString($"Delivery Fee: {deliveryFee:N2}", fontNormal, Brushes.Black, 0, y += 5);

                    e.Graphics.DrawString($"TOTAL: {totalAmount:N2}", fontNormal, Brushes.Black, 0, y += 20);

                    if (onlinePayment)
                        e.Graphics.DrawString("PAID ONLINE", fontNormal, Brushes.Black, 0, y += 20);
                    else
                    {
                        e.Graphics.DrawString($"Tendered: ₱{tendered:N2}", fontNormal, Brushes.Black, 0, y += 20);
                        e.Graphics.DrawString($"Change: ₱{(tendered - totalAmount):N2}", fontNormal, Brushes.Black, 0, y += 15);
                    }

                    // Footer
                    e.Graphics.DrawString(settings.Footer, fontNormal, Brushes.Black, 0, y += 20);
                }

                // QR Code
                if (settings.ShowQR && !string.IsNullOrEmpty(settings.QRValue))
                {
                    var qrGen = new QRCodeGenerator();
                    var qrData = qrGen.CreateQrCode(settings.QRValue, QRCodeGenerator.ECCLevel.Q);
                    var qr = new QRCode(qrData);
                    var qrImg = qr.GetGraphic(4);

                    e.Graphics.DrawImage(qrImg, (width - 150) / 2, y, 150, 150);
                }

                // Auto-cut & open drawer
                if (settings.AutoCut)
                    RawPrinterHelper.SendStringToPrinter(settings.PrinterName, "\x1B\x69");
                if (settings.OpenDrawer)
                    RawPrinterHelper.SendStringToPrinter(settings.PrinterName, "\x1B\x70\x00\x19\xFA");
            };

            for (int i = 0; i < settings.Copies; i++)
                pd.Print();
        }

        private List<string> SplitText(string text, int maxLength)
        {
            List<string> lines = new List<string>();
            while (text.Length > maxLength)
            {
                lines.Add(text.Substring(0, maxLength));
                text = text.Substring(maxLength);
            }
            lines.Add(text);
            return lines;
        }

        private Image Base64ToImage(string b64)
        {
            byte[] bytes = Convert.FromBase64String(b64);
            using MemoryStream ms = new MemoryStream(bytes);
            return Image.FromStream(ms);
        }
    }
}

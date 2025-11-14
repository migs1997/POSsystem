namespace POS
{
    partial class PrintSettings_SingleFile
    {
        private System.ComponentModel.IContainer components = null;

        // Guna2 controls
        private Guna.UI2.WinForms.Guna2ComboBox comboPrinters;
        private Guna.UI2.WinForms.Guna2ComboBox comboPaper;
        private Guna.UI2.WinForms.Guna2TextBox txtStoreName;
        private Guna.UI2.WinForms.Guna2TextBox txtHeader;
        private Guna.UI2.WinForms.Guna2TextBox txtFooter;
        private Guna.UI2.WinForms.Guna2PictureBox picLogo;
        private Guna.UI2.WinForms.Guna2CheckBox chkShowLogo;
        private Guna.UI2.WinForms.Guna2Button btnUploadLogo;
        private Guna.UI2.WinForms.Guna2ComboBox comboLogoAlign;
        private Guna.UI2.WinForms.Guna2CheckBox chkShowQR;
        private Guna.UI2.WinForms.Guna2TextBox txtQRValue;
        private Guna.UI2.WinForms.Guna2CheckBox chkAutoCut;
        private Guna.UI2.WinForms.Guna2CheckBox chkOpenDrawer;
        private Guna.UI2.WinForms.Guna2NumericUpDown numericCopies;
        private Guna.UI2.WinForms.Guna2Button btnSave;
        private Guna.UI2.WinForms.Guna2Button btnTestPrint;
        private System.Windows.Forms.Label lblPrinters;
        private System.Windows.Forms.Label lblPaper;
        private System.Windows.Forms.Label lblStore;
        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.Label lblFooter;
        private System.Windows.Forms.Label lblLogoAlign;
        private System.Windows.Forms.Label lblCopies;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.comboPrinters = new Guna.UI2.WinForms.Guna2ComboBox();
            this.comboPaper = new Guna.UI2.WinForms.Guna2ComboBox();
            this.txtStoreName = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtHeader = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtFooter = new Guna.UI2.WinForms.Guna2TextBox();
            this.picLogo = new Guna.UI2.WinForms.Guna2PictureBox();
            this.chkShowLogo = new Guna.UI2.WinForms.Guna2CheckBox();
            this.btnUploadLogo = new Guna.UI2.WinForms.Guna2Button();
            this.comboLogoAlign = new Guna.UI2.WinForms.Guna2ComboBox();
            this.chkShowQR = new Guna.UI2.WinForms.Guna2CheckBox();
            this.txtQRValue = new Guna.UI2.WinForms.Guna2TextBox();
            this.chkAutoCut = new Guna.UI2.WinForms.Guna2CheckBox();
            this.chkOpenDrawer = new Guna.UI2.WinForms.Guna2CheckBox();
            this.numericCopies = new Guna.UI2.WinForms.Guna2NumericUpDown();
            this.btnSave = new Guna.UI2.WinForms.Guna2Button();
            this.btnTestPrint = new Guna.UI2.WinForms.Guna2Button();
            this.lblPrinters = new System.Windows.Forms.Label();
            this.lblPaper = new System.Windows.Forms.Label();
            this.lblStore = new System.Windows.Forms.Label();
            this.lblHeader = new System.Windows.Forms.Label();
            this.lblFooter = new System.Windows.Forms.Label();
            this.lblLogoAlign = new System.Windows.Forms.Label();
            this.lblCopies = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericCopies)).BeginInit();
            this.SuspendLayout();
            // 
            // comboPrinters
            // 
            this.comboPrinters.BackColor = System.Drawing.Color.Transparent;
            this.comboPrinters.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.comboPrinters.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboPrinters.FocusedColor = System.Drawing.Color.Empty;
            this.comboPrinters.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.comboPrinters.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.comboPrinters.ItemHeight = 30;
            this.comboPrinters.Location = new System.Drawing.Point(111, 56);
            this.comboPrinters.Name = "comboPrinters";
            this.comboPrinters.Size = new System.Drawing.Size(360, 36);
            this.comboPrinters.TabIndex = 0;
            // 
            // comboPaper
            // 
            this.comboPaper.BackColor = System.Drawing.Color.Transparent;
            this.comboPaper.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.comboPaper.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboPaper.FocusedColor = System.Drawing.Color.Empty;
            this.comboPaper.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.comboPaper.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.comboPaper.ItemHeight = 30;
            this.comboPaper.Items.AddRange(new object[] {
            "80mm",
            "58mm"});
            this.comboPaper.Location = new System.Drawing.Point(111, 98);
            this.comboPaper.Name = "comboPaper";
            this.comboPaper.Size = new System.Drawing.Size(121, 36);
            this.comboPaper.TabIndex = 1;
            // 
            // txtStoreName
            // 
            this.txtStoreName.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtStoreName.DefaultText = "";
            this.txtStoreName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtStoreName.Location = new System.Drawing.Point(111, 140);
            this.txtStoreName.Name = "txtStoreName";
            this.txtStoreName.PlaceholderText = "";
            this.txtStoreName.SelectedText = "";
            this.txtStoreName.Size = new System.Drawing.Size(360, 36);
            this.txtStoreName.TabIndex = 2;
            // 
            // txtHeader
            // 
            this.txtHeader.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtHeader.DefaultText = "";
            this.txtHeader.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtHeader.Location = new System.Drawing.Point(111, 182);
            this.txtHeader.Multiline = true;
            this.txtHeader.Name = "txtHeader";
            this.txtHeader.PlaceholderText = "";
            this.txtHeader.SelectedText = "";
            this.txtHeader.Size = new System.Drawing.Size(360, 50);
            this.txtHeader.TabIndex = 3;
            // 
            // txtFooter
            // 
            this.txtFooter.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtFooter.DefaultText = "";
            this.txtFooter.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtFooter.Location = new System.Drawing.Point(111, 238);
            this.txtFooter.Multiline = true;
            this.txtFooter.Name = "txtFooter";
            this.txtFooter.PlaceholderText = "";
            this.txtFooter.SelectedText = "";
            this.txtFooter.Size = new System.Drawing.Size(360, 50);
            this.txtFooter.TabIndex = 4;
            // 
            // picLogo
            // 
            this.picLogo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picLogo.ImageRotate = 0F;
            this.picLogo.Location = new System.Drawing.Point(528, 92);
            this.picLogo.Name = "picLogo";
            this.picLogo.Size = new System.Drawing.Size(150, 80);
            this.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLogo.TabIndex = 5;
            this.picLogo.TabStop = false;
            // 
            // chkShowLogo
            // 
            this.chkShowLogo.CheckedState.BorderRadius = 0;
            this.chkShowLogo.CheckedState.BorderThickness = 0;
            this.chkShowLogo.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkShowLogo.Location = new System.Drawing.Point(528, 67);
            this.chkShowLogo.Name = "chkShowLogo";
            this.chkShowLogo.Size = new System.Drawing.Size(104, 24);
            this.chkShowLogo.TabIndex = 6;
            this.chkShowLogo.Text = "Show Logo";
            this.chkShowLogo.UncheckedState.BorderRadius = 0;
            this.chkShowLogo.UncheckedState.BorderThickness = 0;
            // 
            // btnUploadLogo
            // 
            this.btnUploadLogo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnUploadLogo.ForeColor = System.Drawing.Color.White;
            this.btnUploadLogo.Location = new System.Drawing.Point(698, 126);
            this.btnUploadLogo.Name = "btnUploadLogo";
            this.btnUploadLogo.Size = new System.Drawing.Size(75, 25);
            this.btnUploadLogo.TabIndex = 7;
            this.btnUploadLogo.Text = "Upload";
            this.btnUploadLogo.Click += new System.EventHandler(this.btnUploadLogo_Click);
            // 
            // comboLogoAlign
            // 
            this.comboLogoAlign.BackColor = System.Drawing.Color.Transparent;
            this.comboLogoAlign.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.comboLogoAlign.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboLogoAlign.FocusedColor = System.Drawing.Color.Empty;
            this.comboLogoAlign.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.comboLogoAlign.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.comboLogoAlign.ItemHeight = 30;
            this.comboLogoAlign.Items.AddRange(new object[] {
            "Left",
            "Center",
            "Right"});
            this.comboLogoAlign.Location = new System.Drawing.Point(111, 294);
            this.comboLogoAlign.Name = "comboLogoAlign";
            this.comboLogoAlign.Size = new System.Drawing.Size(121, 36);
            this.comboLogoAlign.TabIndex = 8;
            // 
            // chkShowQR
            // 
            this.chkShowQR.CheckedState.BorderRadius = 0;
            this.chkShowQR.CheckedState.BorderThickness = 0;
            this.chkShowQR.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkShowQR.Location = new System.Drawing.Point(528, 179);
            this.chkShowQR.Name = "chkShowQR";
            this.chkShowQR.Size = new System.Drawing.Size(104, 24);
            this.chkShowQR.TabIndex = 9;
            this.chkShowQR.Text = "Show QR";
            this.chkShowQR.UncheckedState.BorderRadius = 0;
            this.chkShowQR.UncheckedState.BorderThickness = 0;
            // 
            // txtQRValue
            // 
            this.txtQRValue.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtQRValue.DefaultText = "";
            this.txtQRValue.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtQRValue.Location = new System.Drawing.Point(528, 209);
            this.txtQRValue.Name = "txtQRValue";
            this.txtQRValue.PlaceholderText = "QR link";
            this.txtQRValue.SelectedText = "";
            this.txtQRValue.Size = new System.Drawing.Size(264, 36);
            this.txtQRValue.TabIndex = 10;
            // 
            // chkAutoCut
            // 
            this.chkAutoCut.CheckedState.BorderRadius = 0;
            this.chkAutoCut.CheckedState.BorderThickness = 0;
            this.chkAutoCut.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkAutoCut.Location = new System.Drawing.Point(688, 67);
            this.chkAutoCut.Name = "chkAutoCut";
            this.chkAutoCut.Size = new System.Drawing.Size(104, 24);
            this.chkAutoCut.TabIndex = 11;
            this.chkAutoCut.Text = "Auto cut (ESC/POS)";
            this.chkAutoCut.UncheckedState.BorderRadius = 0;
            this.chkAutoCut.UncheckedState.BorderThickness = 0;
            // 
            // chkOpenDrawer
            // 
            this.chkOpenDrawer.CheckedState.BorderRadius = 0;
            this.chkOpenDrawer.CheckedState.BorderThickness = 0;
            this.chkOpenDrawer.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkOpenDrawer.Location = new System.Drawing.Point(688, 92);
            this.chkOpenDrawer.Name = "chkOpenDrawer";
            this.chkOpenDrawer.Size = new System.Drawing.Size(104, 24);
            this.chkOpenDrawer.TabIndex = 12;
            this.chkOpenDrawer.Text = "Open cash drawer";
            this.chkOpenDrawer.UncheckedState.BorderRadius = 0;
            this.chkOpenDrawer.UncheckedState.BorderThickness = 0;
            // 
            // numericCopies
            // 
            this.numericCopies.BackColor = System.Drawing.Color.Transparent;
            this.numericCopies.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.numericCopies.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.numericCopies.Location = new System.Drawing.Point(111, 399);
            this.numericCopies.Maximum = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.numericCopies.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericCopies.Name = "numericCopies";
            this.numericCopies.Size = new System.Drawing.Size(100, 36);
            this.numericCopies.TabIndex = 13;
            this.numericCopies.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // btnSave
            // 
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(598, 290);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(80, 30);
            this.btnSave.TabIndex = 14;
            this.btnSave.Text = "Save";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnTestPrint
            // 
            this.btnTestPrint.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnTestPrint.ForeColor = System.Drawing.Color.White;
            this.btnTestPrint.Location = new System.Drawing.Point(688, 290);
            this.btnTestPrint.Name = "btnTestPrint";
            this.btnTestPrint.Size = new System.Drawing.Size(100, 30);
            this.btnTestPrint.TabIndex = 15;
            this.btnTestPrint.Text = "Test Print";
            this.btnTestPrint.Click += new System.EventHandler(this.btnTestPrint_Click);
            // 
            // lblPrinters
            // 
            this.lblPrinters.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPrinters.Location = new System.Drawing.Point(13, 59);
            this.lblPrinters.Name = "lblPrinters";
            this.lblPrinters.Size = new System.Drawing.Size(100, 23);
            this.lblPrinters.TabIndex = 16;
            this.lblPrinters.Text = "Printer:";
            // 
            // lblPaper
            // 
            this.lblPaper.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPaper.Location = new System.Drawing.Point(13, 101);
            this.lblPaper.Name = "lblPaper";
            this.lblPaper.Size = new System.Drawing.Size(100, 23);
            this.lblPaper.TabIndex = 17;
            this.lblPaper.Text = "Paper:";
            // 
            // lblStore
            // 
            this.lblStore.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStore.Location = new System.Drawing.Point(13, 143);
            this.lblStore.Name = "lblStore";
            this.lblStore.Size = new System.Drawing.Size(100, 23);
            this.lblStore.TabIndex = 18;
            this.lblStore.Text = "Store name:";
            // 
            // lblHeader
            // 
            this.lblHeader.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHeader.Location = new System.Drawing.Point(13, 185);
            this.lblHeader.Name = "lblHeader";
            this.lblHeader.Size = new System.Drawing.Size(100, 23);
            this.lblHeader.TabIndex = 19;
            this.lblHeader.Text = "Header:";
            // 
            // lblFooter
            // 
            this.lblFooter.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFooter.Location = new System.Drawing.Point(13, 241);
            this.lblFooter.Name = "lblFooter";
            this.lblFooter.Size = new System.Drawing.Size(100, 23);
            this.lblFooter.TabIndex = 20;
            this.lblFooter.Text = "Footer:";
            // 
            // lblLogoAlign
            // 
            this.lblLogoAlign.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLogoAlign.Location = new System.Drawing.Point(13, 297);
            this.lblLogoAlign.Name = "lblLogoAlign";
            this.lblLogoAlign.Size = new System.Drawing.Size(100, 23);
            this.lblLogoAlign.TabIndex = 21;
            this.lblLogoAlign.Text = "Logo align:";
            // 
            // lblCopies
            // 
            this.lblCopies.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCopies.Location = new System.Drawing.Point(13, 401);
            this.lblCopies.Name = "lblCopies";
            this.lblCopies.Size = new System.Drawing.Size(100, 23);
            this.lblCopies.TabIndex = 22;
            this.lblCopies.Text = "Copies:";
            // 
            // PrintSettings_SingleFile
            // 
            this.ClientSize = new System.Drawing.Size(1007, 520);
            this.Controls.Add(this.comboPrinters);
            this.Controls.Add(this.comboPaper);
            this.Controls.Add(this.txtStoreName);
            this.Controls.Add(this.txtHeader);
            this.Controls.Add(this.txtFooter);
            this.Controls.Add(this.picLogo);
            this.Controls.Add(this.chkShowLogo);
            this.Controls.Add(this.btnUploadLogo);
            this.Controls.Add(this.comboLogoAlign);
            this.Controls.Add(this.chkShowQR);
            this.Controls.Add(this.txtQRValue);
            this.Controls.Add(this.chkAutoCut);
            this.Controls.Add(this.chkOpenDrawer);
            this.Controls.Add(this.numericCopies);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnTestPrint);
            this.Controls.Add(this.lblPrinters);
            this.Controls.Add(this.lblPaper);
            this.Controls.Add(this.lblStore);
            this.Controls.Add(this.lblHeader);
            this.Controls.Add(this.lblFooter);
            this.Controls.Add(this.lblLogoAlign);
            this.Controls.Add(this.lblCopies);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "PrintSettings_SingleFile";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Print Settings";
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericCopies)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
    }
}

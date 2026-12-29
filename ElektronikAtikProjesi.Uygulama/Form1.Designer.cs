namespace ElektronikAtikProjesi.Uygulama
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabKullanicilar = new System.Windows.Forms.TabPage();
            this.tabAtiklar = new System.Windows.Forms.TabPage();
            this.tabRapor = new System.Windows.Forms.TabPage();
            this.grpKullanici = new System.Windows.Forms.GroupBox();
            this.lblKullaniciTuru = new System.Windows.Forms.Label();
            this.cmbKullaniciTuru = new System.Windows.Forms.ComboBox();
            this.lblAdSoyad = new System.Windows.Forms.Label();
            this.txtAdSoyad = new System.Windows.Forms.TextBox();
            this.lblEposta = new System.Windows.Forms.Label();
            this.txtEposta = new System.Windows.Forms.TextBox();
            this.lblEkBilgi = new System.Windows.Forms.Label();
            this.txtEkBilgi = new System.Windows.Forms.TextBox();
            this.lblVergiNo = new System.Windows.Forms.Label();
            this.txtVergiNo = new System.Windows.Forms.TextBox();
            this.btnKullaniciEkle = new System.Windows.Forms.Button();
            this.colKullaniciID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAdSoyad = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colKullaniciTuru = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEposta = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colKullaniciPuan = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvKullanicilar = new System.Windows.Forms.DataGridView();
            this.grpAtik = new System.Windows.Forms.GroupBox();
            this.lblSahip = new System.Windows.Forms.Label();
            this.cmbSahip = new System.Windows.Forms.ComboBox();
            this.lblKategori = new System.Windows.Forms.Label();
            this.cmbKategori = new System.Windows.Forms.ComboBox();
            this.lblAtikAdi = new System.Windows.Forms.Label();
            this.txtAtikAdi = new System.Windows.Forms.TextBox();
            this.lblAgirlik = new System.Windows.Forms.Label();
            this.txtAgirlik = new System.Windows.Forms.TextBox();
            this.lblOzellik = new System.Windows.Forms.Label();
            this.txtOzellik = new System.Windows.Forms.TextBox();
            this.btnAtikEkle = new System.Windows.Forms.Button();
            this.lblFiltre = new System.Windows.Forms.Label();
            this.cmbFiltre = new System.Windows.Forms.ComboBox();
            this.colKayitNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSahip = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAtikAdi = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colKategori = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAgirlik = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDeger = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPuan = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDurum = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvAtiklar = new System.Windows.Forms.DataGridView();
            this.btnTeslimEt = new System.Windows.Forms.Button();
            this.lblToplamKayit = new System.Windows.Forms.Label();
            this.lblToplamKayitDeger = new System.Windows.Forms.Label();
            this.lblTeslimEdilen = new System.Windows.Forms.Label();
            this.lblTeslimEdilenDeger = new System.Windows.Forms.Label();
            this.lblToplamAgirlik = new System.Windows.Forms.Label();
            this.lblToplamAgirlikDeger = new System.Windows.Forms.Label();
            this.lblKullaniciSayisi = new System.Windows.Forms.Label();
            this.lblKullaniciSayisiDeger = new System.Windows.Forms.Label();
            this.tabControl1.SuspendLayout();
            this.tabKullanicilar.SuspendLayout();
            this.tabAtiklar.SuspendLayout();
            this.tabRapor.SuspendLayout();
            this.grpKullanici.SuspendLayout();
            this.grpAtik.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKullanicilar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAtiklar)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabKullanicilar);
            this.tabControl1.Controls.Add(this.tabAtiklar);
            this.tabControl1.Controls.Add(this.tabRapor);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(984, 561);
            this.tabControl1.TabIndex = 0;
            // 
            // tabKullanicilar
            // 
            this.tabKullanicilar.Controls.Add(this.grpKullanici);
            this.tabKullanicilar.Controls.Add(this.dgvKullanicilar);
            this.tabKullanicilar.Location = new System.Drawing.Point(4, 24);
            this.tabKullanicilar.Name = "tabKullanicilar";
            this.tabKullanicilar.Size = new System.Drawing.Size(976, 533);
            this.tabKullanicilar.TabIndex = 0;
            this.tabKullanicilar.Text = "Kullanıcılar";
            this.tabKullanicilar.UseVisualStyleBackColor = true;
            // 
            // tabAtiklar
            // 
            this.tabAtiklar.Controls.Add(this.grpAtik);
            this.tabAtiklar.Controls.Add(this.lblFiltre);
            this.tabAtiklar.Controls.Add(this.cmbFiltre);
            this.tabAtiklar.Controls.Add(this.dgvAtiklar);
            this.tabAtiklar.Controls.Add(this.btnTeslimEt);
            this.tabAtiklar.Location = new System.Drawing.Point(4, 24);
            this.tabAtiklar.Name = "tabAtiklar";
            this.tabAtiklar.Size = new System.Drawing.Size(976, 533);
            this.tabAtiklar.TabIndex = 1;
            this.tabAtiklar.Text = "Elektronik Atıklar";
            this.tabAtiklar.UseVisualStyleBackColor = true;
            // 
            // tabRapor
            // 
            this.tabRapor.Controls.Add(this.lblToplamKayit);
            this.tabRapor.Controls.Add(this.lblToplamKayitDeger);
            this.tabRapor.Controls.Add(this.lblTeslimEdilen);
            this.tabRapor.Controls.Add(this.lblTeslimEdilenDeger);
            this.tabRapor.Controls.Add(this.lblToplamAgirlik);
            this.tabRapor.Controls.Add(this.lblToplamAgirlikDeger);
            this.tabRapor.Controls.Add(this.lblKullaniciSayisi);
            this.tabRapor.Controls.Add(this.lblKullaniciSayisiDeger);
            this.tabRapor.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.tabRapor.Location = new System.Drawing.Point(4, 24);
            this.tabRapor.Name = "tabRapor";
            this.tabRapor.Size = new System.Drawing.Size(976, 533);
            this.tabRapor.TabIndex = 2;
            this.tabRapor.Text = "Sistem Raporu";
            this.tabRapor.UseVisualStyleBackColor = true;
            // 
            // grpKullanici
            // 
            this.grpKullanici.Controls.Add(this.lblKullaniciTuru);
            this.grpKullanici.Controls.Add(this.cmbKullaniciTuru);
            this.grpKullanici.Controls.Add(this.lblAdSoyad);
            this.grpKullanici.Controls.Add(this.txtAdSoyad);
            this.grpKullanici.Controls.Add(this.lblEposta);
            this.grpKullanici.Controls.Add(this.txtEposta);
            this.grpKullanici.Controls.Add(this.lblEkBilgi);
            this.grpKullanici.Controls.Add(this.txtEkBilgi);
            this.grpKullanici.Controls.Add(this.lblVergiNo);
            this.grpKullanici.Controls.Add(this.txtVergiNo);
            this.grpKullanici.Controls.Add(this.btnKullaniciEkle);
            this.grpKullanici.Location = new System.Drawing.Point(12, 12);
            this.grpKullanici.Name = "grpKullanici";
            this.grpKullanici.Size = new System.Drawing.Size(280, 400);
            this.grpKullanici.TabIndex = 0;
            this.grpKullanici.Text = "Yeni Kullanıcı";
            this.grpKullanici.TabStop = false;
            // 
            // lblKullaniciTuru
            // 
            this.lblKullaniciTuru.AutoSize = true;
            this.lblKullaniciTuru.Location = new System.Drawing.Point(16, 28);
            this.lblKullaniciTuru.Name = "lblKullaniciTuru";
            this.lblKullaniciTuru.Size = new System.Drawing.Size(60, 15);
            this.lblKullaniciTuru.TabIndex = 0;
            this.lblKullaniciTuru.Text = "Kullanıcı Türü:";
            // 
            // cmbKullaniciTuru
            // 
            this.cmbKullaniciTuru.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbKullaniciTuru.Location = new System.Drawing.Point(16, 48);
            this.cmbKullaniciTuru.Name = "cmbKullaniciTuru";
            this.cmbKullaniciTuru.Size = new System.Drawing.Size(248, 23);
            this.cmbKullaniciTuru.TabIndex = 1;
            this.cmbKullaniciTuru.FormattingEnabled = true;
            this.cmbKullaniciTuru.Items.AddRange(new object[] {
                        "Bireysel Kullanıcı",
                        "İşletme Kullanıcısı"});
            this.cmbKullaniciTuru.SelectedIndexChanged += new System.EventHandler(this.cmbKullaniciTuru_SelectedIndexChanged);
            // 
            // lblAdSoyad
            // 
            this.lblAdSoyad.AutoSize = true;
            this.lblAdSoyad.Location = new System.Drawing.Point(16, 84);
            this.lblAdSoyad.Name = "lblAdSoyad";
            this.lblAdSoyad.Size = new System.Drawing.Size(60, 15);
            this.lblAdSoyad.TabIndex = 2;
            this.lblAdSoyad.Text = "Ad Soyad:";
            // 
            // txtAdSoyad
            // 
            this.txtAdSoyad.Location = new System.Drawing.Point(16, 104);
            this.txtAdSoyad.Name = "txtAdSoyad";
            this.txtAdSoyad.Size = new System.Drawing.Size(248, 23);
            this.txtAdSoyad.TabIndex = 3;
            // 
            // lblEposta
            // 
            this.lblEposta.AutoSize = true;
            this.lblEposta.Location = new System.Drawing.Point(16, 140);
            this.lblEposta.Name = "lblEposta";
            this.lblEposta.Size = new System.Drawing.Size(60, 15);
            this.lblEposta.TabIndex = 4;
            this.lblEposta.Text = "E-posta:";
            // 
            // txtEposta
            // 
            this.txtEposta.Location = new System.Drawing.Point(16, 160);
            this.txtEposta.Name = "txtEposta";
            this.txtEposta.Size = new System.Drawing.Size(248, 23);
            this.txtEposta.TabIndex = 5;
            // 
            // lblEkBilgi
            // 
            this.lblEkBilgi.AutoSize = true;
            this.lblEkBilgi.Location = new System.Drawing.Point(16, 196);
            this.lblEkBilgi.Name = "lblEkBilgi";
            this.lblEkBilgi.Size = new System.Drawing.Size(60, 15);
            this.lblEkBilgi.TabIndex = 6;
            this.lblEkBilgi.Text = "Telefon Numarası:";
            // 
            // txtEkBilgi
            // 
            this.txtEkBilgi.Location = new System.Drawing.Point(16, 216);
            this.txtEkBilgi.Name = "txtEkBilgi";
            this.txtEkBilgi.Size = new System.Drawing.Size(248, 23);
            this.txtEkBilgi.TabIndex = 7;
            // 
            // lblVergiNo
            // 
            this.lblVergiNo.AutoSize = true;
            this.lblVergiNo.Location = new System.Drawing.Point(16, 252);
            this.lblVergiNo.Name = "lblVergiNo";
            this.lblVergiNo.Size = new System.Drawing.Size(60, 15);
            this.lblVergiNo.TabIndex = 8;
            this.lblVergiNo.Text = "Vergi Numarası:";
            // 
            // txtVergiNo
            // 
            this.txtVergiNo.Location = new System.Drawing.Point(16, 272);
            this.txtVergiNo.Name = "txtVergiNo";
            this.txtVergiNo.Size = new System.Drawing.Size(248, 23);
            this.txtVergiNo.TabIndex = 9;
            // 
            // btnKullaniciEkle
            // 
            this.btnKullaniciEkle.Location = new System.Drawing.Point(16, 320);
            this.btnKullaniciEkle.Name = "btnKullaniciEkle";
            this.btnKullaniciEkle.Size = new System.Drawing.Size(248, 34);
            this.btnKullaniciEkle.TabIndex = 10;
            this.btnKullaniciEkle.Text = "Kullanıcı Ekle";
            this.btnKullaniciEkle.UseVisualStyleBackColor = true;
            this.btnKullaniciEkle.Click += new System.EventHandler(this.btnKullaniciEkle_Click);
            // 
            // dgvKullanicilar
            // 
            this.dgvKullanicilar.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.dgvKullanicilar.Location = new System.Drawing.Point(304, 20);
            this.dgvKullanicilar.Name = "dgvKullanicilar";
            this.dgvKullanicilar.Size = new System.Drawing.Size(660, 501);
            this.dgvKullanicilar.TabIndex = 1;
            this.dgvKullanicilar.AllowUserToAddRows = false;
            this.dgvKullanicilar.AllowUserToDeleteRows = false;
            this.dgvKullanicilar.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvKullanicilar.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgvKullanicilar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvKullanicilar.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                        this.colKullaniciID,
                        this.colAdSoyad,
                        this.colKullaniciTuru,
                        this.colEposta,
                        this.colKullaniciPuan});
            this.dgvKullanicilar.MultiSelect = false;
            this.dgvKullanicilar.ReadOnly = true;
            this.dgvKullanicilar.RowHeadersVisible = false;
            this.dgvKullanicilar.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            // 
            // grpAtik
            // 
            this.grpAtik.Controls.Add(this.lblSahip);
            this.grpAtik.Controls.Add(this.cmbSahip);
            this.grpAtik.Controls.Add(this.lblKategori);
            this.grpAtik.Controls.Add(this.cmbKategori);
            this.grpAtik.Controls.Add(this.lblAtikAdi);
            this.grpAtik.Controls.Add(this.txtAtikAdi);
            this.grpAtik.Controls.Add(this.lblAgirlik);
            this.grpAtik.Controls.Add(this.txtAgirlik);
            this.grpAtik.Controls.Add(this.lblOzellik);
            this.grpAtik.Controls.Add(this.txtOzellik);
            this.grpAtik.Controls.Add(this.btnAtikEkle);
            this.grpAtik.Location = new System.Drawing.Point(12, 12);
            this.grpAtik.Name = "grpAtik";
            this.grpAtik.Size = new System.Drawing.Size(280, 400);
            this.grpAtik.TabIndex = 0;
            this.grpAtik.Text = "Yeni Elektronik Atık";
            this.grpAtik.TabStop = false;
            // 
            // lblSahip
            // 
            this.lblSahip.AutoSize = true;
            this.lblSahip.Location = new System.Drawing.Point(16, 28);
            this.lblSahip.Name = "lblSahip";
            this.lblSahip.Size = new System.Drawing.Size(60, 15);
            this.lblSahip.TabIndex = 0;
            this.lblSahip.Text = "Kullanıcı:";
            // 
            // cmbSahip
            // 
            this.cmbSahip.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSahip.Location = new System.Drawing.Point(16, 48);
            this.cmbSahip.Name = "cmbSahip";
            this.cmbSahip.Size = new System.Drawing.Size(248, 23);
            this.cmbSahip.TabIndex = 1;
            this.cmbSahip.FormattingEnabled = true;
            // 
            // lblKategori
            // 
            this.lblKategori.AutoSize = true;
            this.lblKategori.Location = new System.Drawing.Point(16, 84);
            this.lblKategori.Name = "lblKategori";
            this.lblKategori.Size = new System.Drawing.Size(60, 15);
            this.lblKategori.TabIndex = 2;
            this.lblKategori.Text = "Kategori:";
            // 
            // cmbKategori
            // 
            this.cmbKategori.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbKategori.Location = new System.Drawing.Point(16, 104);
            this.cmbKategori.Name = "cmbKategori";
            this.cmbKategori.Size = new System.Drawing.Size(248, 23);
            this.cmbKategori.TabIndex = 3;
            this.cmbKategori.FormattingEnabled = true;
            this.cmbKategori.Items.AddRange(new object[] {
                        "Telefon",
                        "Bilgisayar",
                        "Pil",
                        "Beyaz Eşya"});
            this.cmbKategori.SelectedIndexChanged += new System.EventHandler(this.cmbKategori_SelectedIndexChanged);
            // 
            // lblAtikAdi
            // 
            this.lblAtikAdi.AutoSize = true;
            this.lblAtikAdi.Location = new System.Drawing.Point(16, 140);
            this.lblAtikAdi.Name = "lblAtikAdi";
            this.lblAtikAdi.Size = new System.Drawing.Size(60, 15);
            this.lblAtikAdi.TabIndex = 4;
            this.lblAtikAdi.Text = "Atık Adı:";
            // 
            // txtAtikAdi
            // 
            this.txtAtikAdi.Location = new System.Drawing.Point(16, 160);
            this.txtAtikAdi.Name = "txtAtikAdi";
            this.txtAtikAdi.Size = new System.Drawing.Size(248, 23);
            this.txtAtikAdi.TabIndex = 5;
            // 
            // lblAgirlik
            // 
            this.lblAgirlik.AutoSize = true;
            this.lblAgirlik.Location = new System.Drawing.Point(16, 196);
            this.lblAgirlik.Name = "lblAgirlik";
            this.lblAgirlik.Size = new System.Drawing.Size(60, 15);
            this.lblAgirlik.TabIndex = 6;
            this.lblAgirlik.Text = "Ağırlık (kg):";
            // 
            // txtAgirlik
            // 
            this.txtAgirlik.Location = new System.Drawing.Point(16, 216);
            this.txtAgirlik.Name = "txtAgirlik";
            this.txtAgirlik.Size = new System.Drawing.Size(248, 23);
            this.txtAgirlik.TabIndex = 7;
            // 
            // lblOzellik
            // 
            this.lblOzellik.AutoSize = true;
            this.lblOzellik.Location = new System.Drawing.Point(16, 252);
            this.lblOzellik.Name = "lblOzellik";
            this.lblOzellik.Size = new System.Drawing.Size(60, 15);
            this.lblOzellik.TabIndex = 8;
            this.lblOzellik.Text = "Telefon Markası:";
            // 
            // txtOzellik
            // 
            this.txtOzellik.Location = new System.Drawing.Point(16, 272);
            this.txtOzellik.Name = "txtOzellik";
            this.txtOzellik.Size = new System.Drawing.Size(248, 23);
            this.txtOzellik.TabIndex = 9;
            // 
            // btnAtikEkle
            // 
            this.btnAtikEkle.Location = new System.Drawing.Point(16, 320);
            this.btnAtikEkle.Name = "btnAtikEkle";
            this.btnAtikEkle.Size = new System.Drawing.Size(248, 34);
            this.btnAtikEkle.TabIndex = 10;
            this.btnAtikEkle.Text = "Atık Ekle";
            this.btnAtikEkle.UseVisualStyleBackColor = true;
            this.btnAtikEkle.Click += new System.EventHandler(this.btnAtikEkle_Click);
            // 
            // lblFiltre
            // 
            this.lblFiltre.AutoSize = true;
            this.lblFiltre.Location = new System.Drawing.Point(304, 23);
            this.lblFiltre.Name = "lblFiltre";
            this.lblFiltre.Size = new System.Drawing.Size(60, 15);
            this.lblFiltre.TabIndex = 1;
            this.lblFiltre.Text = "Kategoriye göre filtrele:";
            // 
            // cmbFiltre
            // 
            this.cmbFiltre.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFiltre.Location = new System.Drawing.Point(460, 20);
            this.cmbFiltre.Name = "cmbFiltre";
            this.cmbFiltre.Size = new System.Drawing.Size(180, 23);
            this.cmbFiltre.TabIndex = 2;
            this.cmbFiltre.FormattingEnabled = true;
            this.cmbFiltre.Items.AddRange(new object[] {
                        "Tümü",
                        "Telefon",
                        "Bilgisayar",
                        "Pil",
                        "Beyaz Eşya"});
            this.cmbFiltre.SelectedIndexChanged += new System.EventHandler(this.cmbFiltre_SelectedIndexChanged);
            // 
            // dgvAtiklar
            // 
            this.dgvAtiklar.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.dgvAtiklar.Location = new System.Drawing.Point(304, 56);
            this.dgvAtiklar.Name = "dgvAtiklar";
            this.dgvAtiklar.Size = new System.Drawing.Size(660, 421);
            this.dgvAtiklar.TabIndex = 3;
            this.dgvAtiklar.AllowUserToAddRows = false;
            this.dgvAtiklar.AllowUserToDeleteRows = false;
            this.dgvAtiklar.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAtiklar.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgvAtiklar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAtiklar.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                        this.colKayitNo,
                        this.colSahip,
                        this.colAtikAdi,
                        this.colKategori,
                        this.colAgirlik,
                        this.colDeger,
                        this.colPuan,
                        this.colDurum});
            this.dgvAtiklar.MultiSelect = false;
            this.dgvAtiklar.ReadOnly = true;
            this.dgvAtiklar.RowHeadersVisible = false;
            this.dgvAtiklar.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            // 
            // btnTeslimEt
            // 
            this.btnTeslimEt.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right));
            this.btnTeslimEt.Location = new System.Drawing.Point(764, 487);
            this.btnTeslimEt.Name = "btnTeslimEt";
            this.btnTeslimEt.Size = new System.Drawing.Size(200, 34);
            this.btnTeslimEt.TabIndex = 4;
            this.btnTeslimEt.Text = "Seçili Atığı Teslim Et";
            this.btnTeslimEt.UseVisualStyleBackColor = true;
            this.btnTeslimEt.Click += new System.EventHandler(this.btnTeslimEt_Click);
            // 
            // lblToplamKayit
            // 
            this.lblToplamKayit.AutoSize = true;
            this.lblToplamKayit.Location = new System.Drawing.Point(30, 30);
            this.lblToplamKayit.Name = "lblToplamKayit";
            this.lblToplamKayit.Size = new System.Drawing.Size(60, 20);
            this.lblToplamKayit.TabIndex = 0;
            this.lblToplamKayit.Text = "Toplam Atık Kaydı:";
            // 
            // lblToplamKayitDeger
            // 
            this.lblToplamKayitDeger.AutoSize = true;
            this.lblToplamKayitDeger.Location = new System.Drawing.Point(320, 30);
            this.lblToplamKayitDeger.Name = "lblToplamKayitDeger";
            this.lblToplamKayitDeger.Size = new System.Drawing.Size(20, 20);
            this.lblToplamKayitDeger.TabIndex = 1;
            this.lblToplamKayitDeger.Text = "0";
            // 
            // lblTeslimEdilen
            // 
            this.lblTeslimEdilen.AutoSize = true;
            this.lblTeslimEdilen.Location = new System.Drawing.Point(30, 70);
            this.lblTeslimEdilen.Name = "lblTeslimEdilen";
            this.lblTeslimEdilen.Size = new System.Drawing.Size(60, 20);
            this.lblTeslimEdilen.TabIndex = 2;
            this.lblTeslimEdilen.Text = "Teslim Edilen Kayıt:";
            // 
            // lblTeslimEdilenDeger
            // 
            this.lblTeslimEdilenDeger.AutoSize = true;
            this.lblTeslimEdilenDeger.Location = new System.Drawing.Point(320, 70);
            this.lblTeslimEdilenDeger.Name = "lblTeslimEdilenDeger";
            this.lblTeslimEdilenDeger.Size = new System.Drawing.Size(20, 20);
            this.lblTeslimEdilenDeger.TabIndex = 3;
            this.lblTeslimEdilenDeger.Text = "0";
            // 
            // lblToplamAgirlik
            // 
            this.lblToplamAgirlik.AutoSize = true;
            this.lblToplamAgirlik.Location = new System.Drawing.Point(30, 110);
            this.lblToplamAgirlik.Name = "lblToplamAgirlik";
            this.lblToplamAgirlik.Size = new System.Drawing.Size(60, 20);
            this.lblToplamAgirlik.TabIndex = 4;
            this.lblToplamAgirlik.Text = "Toplam Geri Dönüştürülen Atık:";
            // 
            // lblToplamAgirlikDeger
            // 
            this.lblToplamAgirlikDeger.AutoSize = true;
            this.lblToplamAgirlikDeger.Location = new System.Drawing.Point(320, 110);
            this.lblToplamAgirlikDeger.Name = "lblToplamAgirlikDeger";
            this.lblToplamAgirlikDeger.Size = new System.Drawing.Size(20, 20);
            this.lblToplamAgirlikDeger.TabIndex = 5;
            this.lblToplamAgirlikDeger.Text = "0";
            // 
            // lblKullaniciSayisi
            // 
            this.lblKullaniciSayisi.AutoSize = true;
            this.lblKullaniciSayisi.Location = new System.Drawing.Point(30, 150);
            this.lblKullaniciSayisi.Name = "lblKullaniciSayisi";
            this.lblKullaniciSayisi.Size = new System.Drawing.Size(60, 20);
            this.lblKullaniciSayisi.TabIndex = 6;
            this.lblKullaniciSayisi.Text = "Sistemdeki Kullanıcı Sayısı:";
            // 
            // lblKullaniciSayisiDeger
            // 
            this.lblKullaniciSayisiDeger.AutoSize = true;
            this.lblKullaniciSayisiDeger.Location = new System.Drawing.Point(320, 150);
            this.lblKullaniciSayisiDeger.Name = "lblKullaniciSayisiDeger";
            this.lblKullaniciSayisiDeger.Size = new System.Drawing.Size(20, 20);
            this.lblKullaniciSayisiDeger.TabIndex = 7;
            this.lblKullaniciSayisiDeger.Text = "0";
            // 
            // colKullaniciID
            // 
            this.colKullaniciID.FillWeight = 35F;
            this.colKullaniciID.HeaderText = "ID";
            this.colKullaniciID.Name = "colKullaniciID";
            this.colKullaniciID.ReadOnly = true;
            // 
            // colAdSoyad
            // 
            this.colAdSoyad.FillWeight = 110F;
            this.colAdSoyad.HeaderText = "Ad Soyad";
            this.colAdSoyad.Name = "colAdSoyad";
            this.colAdSoyad.ReadOnly = true;
            // 
            // colKullaniciTuru
            // 
            this.colKullaniciTuru.FillWeight = 110F;
            this.colKullaniciTuru.HeaderText = "Kullanıcı Türü";
            this.colKullaniciTuru.Name = "colKullaniciTuru";
            this.colKullaniciTuru.ReadOnly = true;
            // 
            // colEposta
            // 
            this.colEposta.FillWeight = 130F;
            this.colEposta.HeaderText = "E-posta";
            this.colEposta.Name = "colEposta";
            this.colEposta.ReadOnly = true;
            // 
            // colKullaniciPuan
            // 
            this.colKullaniciPuan.FillWeight = 50F;
            this.colKullaniciPuan.HeaderText = "Puan";
            this.colKullaniciPuan.Name = "colKullaniciPuan";
            this.colKullaniciPuan.ReadOnly = true;
            // 
            // colKayitNo
            // 
            this.colKayitNo.FillWeight = 55F;
            this.colKayitNo.HeaderText = "Kayıt No";
            this.colKayitNo.Name = "colKayitNo";
            this.colKayitNo.ReadOnly = true;
            // 
            // colSahip
            // 
            this.colSahip.FillWeight = 100F;
            this.colSahip.HeaderText = "Kullanıcı";
            this.colSahip.Name = "colSahip";
            this.colSahip.ReadOnly = true;
            // 
            // colAtikAdi
            // 
            this.colAtikAdi.FillWeight = 110F;
            this.colAtikAdi.HeaderText = "Atık Adı";
            this.colAtikAdi.Name = "colAtikAdi";
            this.colAtikAdi.ReadOnly = true;
            // 
            // colKategori
            // 
            this.colKategori.FillWeight = 75F;
            this.colKategori.HeaderText = "Kategori";
            this.colKategori.Name = "colKategori";
            this.colKategori.ReadOnly = true;
            // 
            // colAgirlik
            // 
            this.colAgirlik.FillWeight = 70F;
            this.colAgirlik.HeaderText = "Ağırlık (kg)";
            this.colAgirlik.Name = "colAgirlik";
            this.colAgirlik.ReadOnly = true;
            // 
            // colDeger
            // 
            this.colDeger.FillWeight = 70F;
            this.colDeger.HeaderText = "Değer (TL)";
            this.colDeger.Name = "colDeger";
            this.colDeger.ReadOnly = true;
            // 
            // colPuan
            // 
            this.colPuan.FillWeight = 45F;
            this.colPuan.HeaderText = "Puan";
            this.colPuan.Name = "colPuan";
            this.colPuan.ReadOnly = true;
            // 
            // colDurum
            // 
            this.colDurum.FillWeight = 90F;
            this.colDurum.HeaderText = "Teslim Durumu";
            this.colDurum.Name = "colDurum";
            this.colDurum.ReadOnly = true;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(984, 561);
            this.Controls.Add(this.tabControl1);
            this.MinimumSize = new System.Drawing.Size(900, 540);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Elektronik Atık Toplama ve Geri Dönüşüm Yönetim Sistemi";
            this.tabControl1.ResumeLayout(false);
            this.tabKullanicilar.ResumeLayout(false);
            this.tabAtiklar.ResumeLayout(false);
            this.tabAtiklar.PerformLayout();
            this.tabRapor.ResumeLayout(false);
            this.tabRapor.PerformLayout();
            this.grpKullanici.ResumeLayout(false);
            this.grpKullanici.PerformLayout();
            this.grpAtik.ResumeLayout(false);
            this.grpAtik.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKullanicilar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAtiklar)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabKullanicilar;
        private System.Windows.Forms.TabPage tabAtiklar;
        private System.Windows.Forms.TabPage tabRapor;
        private System.Windows.Forms.GroupBox grpKullanici;
        private System.Windows.Forms.Label lblKullaniciTuru;
        private System.Windows.Forms.ComboBox cmbKullaniciTuru;
        private System.Windows.Forms.Label lblAdSoyad;
        private System.Windows.Forms.TextBox txtAdSoyad;
        private System.Windows.Forms.Label lblEposta;
        private System.Windows.Forms.TextBox txtEposta;
        private System.Windows.Forms.Label lblEkBilgi;
        private System.Windows.Forms.TextBox txtEkBilgi;
        private System.Windows.Forms.Label lblVergiNo;
        private System.Windows.Forms.TextBox txtVergiNo;
        private System.Windows.Forms.Button btnKullaniciEkle;
        private System.Windows.Forms.DataGridViewTextBoxColumn colKullaniciID;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAdSoyad;
        private System.Windows.Forms.DataGridViewTextBoxColumn colKullaniciTuru;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEposta;
        private System.Windows.Forms.DataGridViewTextBoxColumn colKullaniciPuan;
        private System.Windows.Forms.DataGridView dgvKullanicilar;
        private System.Windows.Forms.GroupBox grpAtik;
        private System.Windows.Forms.Label lblSahip;
        private System.Windows.Forms.ComboBox cmbSahip;
        private System.Windows.Forms.Label lblKategori;
        private System.Windows.Forms.ComboBox cmbKategori;
        private System.Windows.Forms.Label lblAtikAdi;
        private System.Windows.Forms.TextBox txtAtikAdi;
        private System.Windows.Forms.Label lblAgirlik;
        private System.Windows.Forms.TextBox txtAgirlik;
        private System.Windows.Forms.Label lblOzellik;
        private System.Windows.Forms.TextBox txtOzellik;
        private System.Windows.Forms.Button btnAtikEkle;
        private System.Windows.Forms.Label lblFiltre;
        private System.Windows.Forms.ComboBox cmbFiltre;
        private System.Windows.Forms.DataGridViewTextBoxColumn colKayitNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSahip;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAtikAdi;
        private System.Windows.Forms.DataGridViewTextBoxColumn colKategori;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAgirlik;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDeger;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPuan;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDurum;
        private System.Windows.Forms.DataGridView dgvAtiklar;
        private System.Windows.Forms.Button btnTeslimEt;
        private System.Windows.Forms.Label lblToplamKayit;
        private System.Windows.Forms.Label lblToplamKayitDeger;
        private System.Windows.Forms.Label lblTeslimEdilen;
        private System.Windows.Forms.Label lblTeslimEdilenDeger;
        private System.Windows.Forms.Label lblToplamAgirlik;
        private System.Windows.Forms.Label lblToplamAgirlikDeger;
        private System.Windows.Forms.Label lblKullaniciSayisi;
        private System.Windows.Forms.Label lblKullaniciSayisiDeger;
    }
}

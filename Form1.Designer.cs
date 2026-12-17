using System.Drawing;
using System.Windows.Forms;

namespace AptekIdareetme
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private Panel panelHeader;
        private Label lblBasliq;
        private Label lblAltBasliq;
        private Panel panelDermanElave;
        private Label lblDermanElaveBasliq;
        private Label lblDermanAdi;
        private TextBox txtDermanAdi;
        private Label lblQiymet;
        private TextBox txtQiymet;
        private Label lblStok;
        private TextBox txtStok;
        private Button btnDermanElaveEt;
        private Panel panelSatis;
        private Label lblSatisBasliq;
        private Label lblDermanSec;
        private ComboBox cmbDermanSec;
        private Label lblSatisSayi;
        private TextBox txtSatisSayi;
        private Button btnSatisEt;
        private Label lblSatisQeyd;
        private Panel panelStok;
        private Label lblStokBasliq;
        private DataGridView dgvDermanlar;
        private DataGridViewTextBoxColumn colDermanAdi;
        private DataGridViewTextBoxColumn colQiymet;
        private DataGridViewTextBoxColumn colStok;
        private Panel panelTarixce;
        private Label lblTarixceBasliq;
        private ListBox lstSatislar;
        private Label lblCemiBasliq;
        private Label lblUmumiMebleg;
        private Button btnSecileniSil;
        private Button btnHesabatYaddaSaxla;
        private Button btnCixis;
        private Label lblAltMelumat;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();

            this.panelHeader = new Panel();
            this.lblBasliq = new Label();
            this.lblAltBasliq = new Label();

            this.panelDermanElave = new Panel();
            this.lblDermanElaveBasliq = new Label();
            this.lblDermanAdi = new Label();
            this.txtDermanAdi = new TextBox();
            this.lblQiymet = new Label();
            this.txtQiymet = new TextBox();
            this.lblStok = new Label();
            this.txtStok = new TextBox();
            this.btnDermanElaveEt = new Button();

            this.panelSatis = new Panel();
            this.lblSatisBasliq = new Label();
            this.lblDermanSec = new Label();
            this.cmbDermanSec = new ComboBox();
            this.lblSatisSayi = new Label();
            this.txtSatisSayi = new TextBox();
            this.btnSatisEt = new Button();
            this.lblSatisQeyd = new Label();

            this.panelStok = new Panel();
            this.lblStokBasliq = new Label();
            this.dgvDermanlar = new DataGridView();
            this.colDermanAdi = new DataGridViewTextBoxColumn();
            this.colQiymet = new DataGridViewTextBoxColumn();
            this.colStok = new DataGridViewTextBoxColumn();

            this.panelTarixce = new Panel();
            this.lblTarixceBasliq = new Label();
            this.lstSatislar = new ListBox();
            this.lblCemiBasliq = new Label();
            this.lblUmumiMebleg = new Label();

            this.btnSecileniSil = new Button();
            this.btnHesabatYaddaSaxla = new Button();
            this.btnCixis = new Button();
            this.lblAltMelumat = new Label();

            ((System.ComponentModel.ISupportInitialize)(this.dgvDermanlar)).BeginInit();
            this.SuspendLayout();

            // Header
            this.panelHeader.BackColor = Color.FromArgb(31, 48, 72);
            this.panelHeader.Controls.Add(this.lblBasliq);
            this.panelHeader.Controls.Add(this.lblAltBasliq);
            this.panelHeader.Location = new Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new Size(1160, 75);

            this.lblBasliq.AutoSize = true;
            this.lblBasliq.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            this.lblBasliq.ForeColor = Color.White;
            this.lblBasliq.Location = new Point(22, 8);
            this.lblBasliq.Name = "lblBasliq";
            this.lblBasliq.Text = "APTEK İDARƏETMƏ SİSTEMİ";

            this.lblAltBasliq.AutoSize = true;
            this.lblAltBasliq.Font = new Font("Segoe UI", 9F);
            this.lblAltBasliq.ForeColor = Color.FromArgb(215, 225, 238);
            this.lblAltBasliq.Location = new Point(26, 48);
            this.lblAltBasliq.Name = "lblAltBasliq";
            this.lblAltBasliq.Text = "Dərman stoku və satışların sadə idarə olunması";

            // Add medicine panel
            this.panelDermanElave.BackColor = Color.White;
            this.panelDermanElave.Controls.Add(this.lblDermanElaveBasliq);
            this.panelDermanElave.Controls.Add(this.lblDermanAdi);
            this.panelDermanElave.Controls.Add(this.txtDermanAdi);
            this.panelDermanElave.Controls.Add(this.lblQiymet);
            this.panelDermanElave.Controls.Add(this.txtQiymet);
            this.panelDermanElave.Controls.Add(this.lblStok);
            this.panelDermanElave.Controls.Add(this.txtStok);
            this.panelDermanElave.Controls.Add(this.btnDermanElaveEt);
            this.panelDermanElave.Location = new Point(20, 95);
            this.panelDermanElave.Name = "panelDermanElave";
            this.panelDermanElave.Size = new Size(480, 180);

            this.lblDermanElaveBasliq.AutoSize = true;
            this.lblDermanElaveBasliq.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.lblDermanElaveBasliq.ForeColor = Color.FromArgb(31, 48, 72);
            this.lblDermanElaveBasliq.Location = new Point(15, 12);
            this.lblDermanElaveBasliq.Text = "DƏRMAN ƏLAVƏ ET";

            this.lblDermanAdi.AutoSize = true;
            this.lblDermanAdi.Location = new Point(18, 48);
            this.lblDermanAdi.Text = "Dərmanın adı";
            this.txtDermanAdi.Location = new Point(18, 69);
            this.txtDermanAdi.Size = new Size(205, 27);
            this.txtDermanAdi.Font = new Font("Segoe UI", 10F);

            this.lblQiymet.AutoSize = true;
            this.lblQiymet.Location = new Point(245, 48);
            this.lblQiymet.Text = "Qiymət (AZN)";
            this.txtQiymet.Location = new Point(245, 69);
            this.txtQiymet.Size = new Size(205, 27);
            this.txtQiymet.Font = new Font("Segoe UI", 10F);

            this.lblStok.AutoSize = true;
            this.lblStok.Location = new Point(18, 108);
            this.lblStok.Text = "Stok sayı";
            this.txtStok.Location = new Point(18, 129);
            this.txtStok.Size = new Size(205, 27);
            this.txtStok.Font = new Font("Segoe UI", 10F);

            this.btnDermanElaveEt.BackColor = Color.FromArgb(39, 145, 112);
            this.btnDermanElaveEt.FlatStyle = FlatStyle.Flat;
            this.btnDermanElaveEt.FlatAppearance.BorderSize = 0;
            this.btnDermanElaveEt.ForeColor = Color.White;
            this.btnDermanElaveEt.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnDermanElaveEt.Location = new Point(245, 125);
            this.btnDermanElaveEt.Size = new Size(205, 34);
            this.btnDermanElaveEt.Text = "Dərmanı əlavə et";
            this.btnDermanElaveEt.UseVisualStyleBackColor = false;
            this.btnDermanElaveEt.Click += new System.EventHandler(this.btnDermanElaveEt_Click);

            // Sales panel
            this.panelSatis.BackColor = Color.White;
            this.panelSatis.Controls.Add(this.lblSatisBasliq);
            this.panelSatis.Controls.Add(this.lblDermanSec);
            this.panelSatis.Controls.Add(this.cmbDermanSec);
            this.panelSatis.Controls.Add(this.lblSatisSayi);
            this.panelSatis.Controls.Add(this.txtSatisSayi);
            this.panelSatis.Controls.Add(this.btnSatisEt);
            this.panelSatis.Controls.Add(this.lblSatisQeyd);
            this.panelSatis.Location = new Point(515, 95);
            this.panelSatis.Name = "panelSatis";
            this.panelSatis.Size = new Size(625, 180);

            this.lblSatisBasliq.AutoSize = true;
            this.lblSatisBasliq.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.lblSatisBasliq.ForeColor = Color.FromArgb(31, 48, 72);
            this.lblSatisBasliq.Location = new Point(15, 12);
            this.lblSatisBasliq.Text = "SATIŞ ET";

            this.lblDermanSec.AutoSize = true;
            this.lblDermanSec.Location = new Point(18, 48);
            this.lblDermanSec.Text = "Dərman seçin";
            this.cmbDermanSec.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbDermanSec.Font = new Font("Segoe UI", 10F);
            this.cmbDermanSec.Location = new Point(18, 70);
            this.cmbDermanSec.Size = new Size(280, 28);

            this.lblSatisSayi.AutoSize = true;
            this.lblSatisSayi.Location = new Point(315, 48);
            this.lblSatisSayi.Text = "Satış sayı";
            this.txtSatisSayi.Font = new Font("Segoe UI", 10F);
            this.txtSatisSayi.Location = new Point(315, 70);
            this.txtSatisSayi.Size = new Size(105, 27);

            this.btnSatisEt.BackColor = Color.FromArgb(47, 110, 170);
            this.btnSatisEt.FlatStyle = FlatStyle.Flat;
            this.btnSatisEt.FlatAppearance.BorderSize = 0;
            this.btnSatisEt.ForeColor = Color.White;
            this.btnSatisEt.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnSatisEt.Location = new Point(440, 68);
            this.btnSatisEt.Size = new Size(165, 34);
            this.btnSatisEt.Text = "Satışı təsdiqlə";
            this.btnSatisEt.UseVisualStyleBackColor = false;
            this.btnSatisEt.Click += new System.EventHandler(this.btnSatisEt_Click);

            this.lblSatisQeyd.AutoSize = true;
            this.lblSatisQeyd.ForeColor = Color.FromArgb(105, 115, 128);
            this.lblSatisQeyd.Location = new Point(18, 122);
            this.lblSatisQeyd.Text = "Satış zamanı dərmanın stok sayı avtomatik azalır.";

            // Stock panel
            this.panelStok.BackColor = Color.White;
            this.panelStok.Controls.Add(this.lblStokBasliq);
            this.panelStok.Controls.Add(this.dgvDermanlar);
            this.panelStok.Location = new Point(20, 295);
            this.panelStok.Name = "panelStok";
            this.panelStok.Size = new Size(700, 400);

            this.lblStokBasliq.AutoSize = true;
            this.lblStokBasliq.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.lblStokBasliq.ForeColor = Color.FromArgb(31, 48, 72);
            this.lblStokBasliq.Location = new Point(15, 12);
            this.lblStokBasliq.Text = "DƏRMAN STOKU";

            this.dgvDermanlar.AllowUserToAddRows = false;
            this.dgvDermanlar.AllowUserToDeleteRows = false;
            this.dgvDermanlar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDermanlar.BackgroundColor = Color.White;
            this.dgvDermanlar.BorderStyle = BorderStyle.None;
            this.dgvDermanlar.ColumnHeadersHeight = 36;
            this.dgvDermanlar.Columns.AddRange(new DataGridViewColumn[] {
                this.colDermanAdi,
                this.colQiymet,
                this.colStok
            });
            this.dgvDermanlar.Location = new Point(15, 48);
            this.dgvDermanlar.MultiSelect = false;
            this.dgvDermanlar.Name = "dgvDermanlar";
            this.dgvDermanlar.ReadOnly = true;
            this.dgvDermanlar.RowHeadersVisible = false;
            this.dgvDermanlar.RowTemplate.Height = 30;
            this.dgvDermanlar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvDermanlar.Size = new Size(670, 335);

            this.colDermanAdi.HeaderText = "Dərmanın adı";
            this.colDermanAdi.Name = "colDermanAdi";
            this.colDermanAdi.ReadOnly = true;

            this.colQiymet.HeaderText = "Qiymət (AZN)";
            this.colQiymet.Name = "colQiymet";
            this.colQiymet.ReadOnly = true;

            this.colStok.HeaderText = "Stok sayı";
            this.colStok.Name = "colStok";
            this.colStok.ReadOnly = true;

            // Sales history panel
            this.panelTarixce.BackColor = Color.White;
            this.panelTarixce.Controls.Add(this.lblTarixceBasliq);
            this.panelTarixce.Controls.Add(this.lstSatislar);
            this.panelTarixce.Controls.Add(this.lblCemiBasliq);
            this.panelTarixce.Controls.Add(this.lblUmumiMebleg);
            this.panelTarixce.Location = new Point(735, 295);
            this.panelTarixce.Name = "panelTarixce";
            this.panelTarixce.Size = new Size(405, 400);

            this.lblTarixceBasliq.AutoSize = true;
            this.lblTarixceBasliq.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.lblTarixceBasliq.ForeColor = Color.FromArgb(31, 48, 72);
            this.lblTarixceBasliq.Location = new Point(15, 12);
            this.lblTarixceBasliq.Text = "SATIŞ TARİXÇƏSİ";

            this.lstSatislar.Font = new Font("Segoe UI", 9F);
            this.lstSatislar.HorizontalScrollbar = true;
            this.lstSatislar.Location = new Point(15, 48);
            this.lstSatislar.Size = new Size(375, 290);

            this.lblCemiBasliq.AutoSize = true;
            this.lblCemiBasliq.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblCemiBasliq.Location = new Point(15, 350);
            this.lblCemiBasliq.Text = "Ümumi satış:";

            this.lblUmumiMebleg.AutoSize = true;
            this.lblUmumiMebleg.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.lblUmumiMebleg.ForeColor = Color.FromArgb(39, 145, 112);
            this.lblUmumiMebleg.Location = new Point(125, 348);
            this.lblUmumiMebleg.Text = "0.00 AZN";

            // Bottom buttons
            this.btnSecileniSil.BackColor = Color.FromArgb(220, 230, 240);
            this.btnSecileniSil.FlatStyle = FlatStyle.Flat;
            this.btnSecileniSil.FlatAppearance.BorderSize = 0;
            this.btnSecileniSil.ForeColor = Color.FromArgb(31, 48, 72);
            this.btnSecileniSil.Location = new Point(20, 710);
            this.btnSecileniSil.Size = new Size(185, 34);
            this.btnSecileniSil.Text = "Seçilmiş dərmanı sil";
            this.btnSecileniSil.UseVisualStyleBackColor = false;
            this.btnSecileniSil.Click += new System.EventHandler(this.btnSecileniSil_Click);

            this.btnHesabatYaddaSaxla.BackColor = Color.FromArgb(31, 48, 72);
            this.btnHesabatYaddaSaxla.FlatStyle = FlatStyle.Flat;
            this.btnHesabatYaddaSaxla.FlatAppearance.BorderSize = 0;
            this.btnHesabatYaddaSaxla.ForeColor = Color.White;
            this.btnHesabatYaddaSaxla.Location = new Point(215, 710);
            this.btnHesabatYaddaSaxla.Size = new Size(215, 34);
            this.btnHesabatYaddaSaxla.Text = "Hesabatı TXT kimi saxla";
            this.btnHesabatYaddaSaxla.UseVisualStyleBackColor = false;
            this.btnHesabatYaddaSaxla.Click += new System.EventHandler(this.btnHesabatYaddaSaxla_Click);

            this.btnCixis.BackColor = Color.FromArgb(175, 66, 66);
            this.btnCixis.FlatStyle = FlatStyle.Flat;
            this.btnCixis.FlatAppearance.BorderSize = 0;
            this.btnCixis.ForeColor = Color.White;
            this.btnCixis.Location = new Point(1030, 710);
            this.btnCixis.Size = new Size(110, 34);
            this.btnCixis.Text = "Çıxış";
            this.btnCixis.UseVisualStyleBackColor = false;
            this.btnCixis.Click += new System.EventHandler(this.btnCixis_Click);

            this.lblAltMelumat.AutoSize = true;
            this.lblAltMelumat.ForeColor = Color.FromArgb(105, 115, 128);
            this.lblAltMelumat.Location = new Point(455, 719);
            this.lblAltMelumat.Text = "Sadə tədris layihəsi | Məlumatları hesabat kimi yadda saxlayın";

            // Form
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(241, 244, 248);
            this.ClientSize = new Size(1160, 760);
            this.Controls.Add(this.panelHeader);
            this.Controls.Add(this.panelDermanElave);
            this.Controls.Add(this.panelSatis);
            this.Controls.Add(this.panelStok);
            this.Controls.Add(this.panelTarixce);
            this.Controls.Add(this.btnSecileniSil);
            this.Controls.Add(this.btnHesabatYaddaSaxla);
            this.Controls.Add(this.lblAltMelumat);
            this.Controls.Add(this.btnCixis);
            this.Font = new Font("Segoe UI", 9F);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Aptek İdarəetmə Sistemi";

            ((System.ComponentModel.ISupportInitialize)(this.dgvDermanlar)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}

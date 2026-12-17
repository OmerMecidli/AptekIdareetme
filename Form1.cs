using System;
using System.Globalization;
using System.IO;
using System.Windows.Forms;

namespace AptekIdareetme
{
    public partial class Form1 : Form
    {
        int satisNomresi = 0;
        double umumiMebleg = 0;

        public Form1()
        {
            InitializeComponent();
        }

        private void btnDermanElaveEt_Click(object sender, EventArgs e)
        {
            string dermanAdi = txtDermanAdi.Text.Trim();
            double qiymet;
            int say;

            if (string.IsNullOrEmpty(dermanAdi) ||
                string.IsNullOrEmpty(txtQiymet.Text) ||
                string.IsNullOrEmpty(txtStok.Text))
            {
                MessageBox.Show("Bütün xanaları doldurun!", "Xəbərdarlıq",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else if (!double.TryParse(txtQiymet.Text, NumberStyles.Number,
                CultureInfo.CurrentCulture, out qiymet) ||
                !int.TryParse(txtStok.Text, out say))
            {
                MessageBox.Show("Qiymət və stok üçün düzgün rəqəm daxil edin!",
                    "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else if (qiymet <= 0 || say <= 0)
            {
                MessageBox.Show("Qiymət və stok sayı sıfırdan böyük olmalıdır!",
                    "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                bool movcuddur = false;

                for (int i = 0; i < dgvDermanlar.Rows.Count; i++)
                {
                    string ad = dgvDermanlar.Rows[i].Cells[0].Value.ToString();

                    if (string.Equals(ad, dermanAdi, StringComparison.OrdinalIgnoreCase))
                    {
                        movcuddur = true;
                        break;
                    }
                }

                if (movcuddur)
                {
                    MessageBox.Show("Bu dərman artıq siyahıdadır!",
                        "Məlumat", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    dgvDermanlar.Rows.Add(dermanAdi, qiymet.ToString("F2"), say);
                    cmbDermanSec.Items.Add(dermanAdi);

                    txtDermanAdi.Clear();
                    txtQiymet.Clear();
                    txtStok.Clear();

                    MessageBox.Show("Dərman uğurla əlavə edildi!", "Məlumat",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void btnSatisEt_Click(object sender, EventArgs e)
        {
            int satilacaqSay;

            if (string.IsNullOrEmpty(cmbDermanSec.Text) ||
                string.IsNullOrEmpty(txtSatisSayi.Text))
            {
                MessageBox.Show("Dərmanı seçin və satış sayını daxil edin!",
                    "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else if (!int.TryParse(txtSatisSayi.Text, out satilacaqSay))
            {
                MessageBox.Show("Satış sayı tam ədəd olmalıdır!",
                    "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else if (satilacaqSay <= 0)
            {
                MessageBox.Show("Satış sayı sıfırdan böyük olmalıdır!",
                    "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                bool tapildi = false;

                for (int i = 0; i < dgvDermanlar.Rows.Count; i++)
                {
                    string ad = dgvDermanlar.Rows[i].Cells[0].Value.ToString();

                    if (ad == cmbDermanSec.Text)
                    {
                        tapildi = true;

                        int stok = Convert.ToInt32(dgvDermanlar.Rows[i].Cells[2].Value);
                        double qiymet = Convert.ToDouble(dgvDermanlar.Rows[i].Cells[1].Value);

                        if (satilacaqSay > stok)
                        {
                            MessageBox.Show("Stokda kifayət qədər dərman yoxdur! Mövcud say: " + stok,
                                "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                        else
                        {
                            stok = stok - satilacaqSay;
                            dgvDermanlar.Rows[i].Cells[2].Value = stok;

                            double mebleg = qiymet * satilacaqSay;
                            umumiMebleg = umumiMebleg + mebleg;
                            satisNomresi++;

                            lstSatislar.Items.Add(satisNomresi.ToString() + ") " +
                                cmbDermanSec.Text + " | Say: " + satilacaqSay +
                                " | Məbləğ: " + mebleg.ToString("F2") + " AZN");

                            lblUmumiMebleg.Text = umumiMebleg.ToString("F2") + " AZN";
                            txtSatisSayi.Clear();

                            MessageBox.Show("Satış uğurla qeydə alındı!",
                                "Məlumat", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }

                        break;
                    }
                }

                if (!tapildi)
                {
                    MessageBox.Show("Seçilmiş dərman tapılmadı!", "Xəta",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnSecileniSil_Click(object sender, EventArgs e)
        {
            if (dgvDermanlar.SelectedRows.Count == 0)
            {
                MessageBox.Show("Silmək üçün cədvəldən dərman seçin!", "Məlumat",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                int index = dgvDermanlar.SelectedRows[0].Index;
                string dermanAdi = dgvDermanlar.Rows[index].Cells[0].Value.ToString();

                DialogResult cavab = MessageBox.Show(
                    "'" + dermanAdi + "' dərmanını silmək istəyirsiniz?",
                    "Təsdiq", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (cavab == DialogResult.Yes)
                {
                    for (int i = 0; i < cmbDermanSec.Items.Count; i++)
                    {
                        if (cmbDermanSec.Items[i].ToString() == dermanAdi)
                        {
                            cmbDermanSec.Items.RemoveAt(i);
                            break;
                        }
                    }

                    dgvDermanlar.Rows.RemoveAt(index);

                    MessageBox.Show("Dərman siyahıdan silindi!", "Məlumat",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void btnHesabatYaddaSaxla_Click(object sender, EventArgs e)
        {
            SaveFileDialog sd = new SaveFileDialog();
            sd.Filter = "Text Files (*.txt)|*.txt";
            sd.FileName = "Aptek_Hesabati";

            if (sd.ShowDialog() == DialogResult.OK)
            {
                string hesabat = "APTEK İDARƏETMƏ SİSTEMİ\n";
                hesabat = hesabat + "========================\n\n";
                hesabat = hesabat + "DƏRMAN STOKU\n";
                hesabat = hesabat + "Dərman | Qiymət (AZN) | Say\n";

                for (int i = 0; i < dgvDermanlar.Rows.Count; i++)
                {
                    hesabat = hesabat +
                        dgvDermanlar.Rows[i].Cells[0].Value.ToString() + " | " +
                        dgvDermanlar.Rows[i].Cells[1].Value.ToString() + " | " +
                        dgvDermanlar.Rows[i].Cells[2].Value.ToString() + "\n";
                }

                hesabat = hesabat + "\nSATIŞ TARİXÇƏSİ\n";

                foreach (object item in lstSatislar.Items)
                {
                    hesabat = hesabat + item.ToString() + "\n";
                }

                hesabat = hesabat + "\nÜmumi satış məbləği: " +
                    umumiMebleg.ToString("F2") + " AZN\n";

                File.WriteAllText(sd.FileName, hesabat);

                MessageBox.Show("Hesabat uğurla yadda saxlanıldı!", "Məlumat",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnCixis_Click(object sender, EventArgs e)
        {
            DialogResult cavab = MessageBox.Show("Proqramdan çıxmaq istəyirsiniz?",
                "Çıxış", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (cavab == DialogResult.Yes)
            {
                Close();
            }
        }
    }
}

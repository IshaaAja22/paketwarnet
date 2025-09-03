using System;
using System.Globalization;
using System.Windows.Forms;

namespace paketwarnet
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            // Tambah kolom ke DataGridView
            dataGridView1.ColumnCount = 9;
            dataGridView1.Columns[0].Name = "Nama";
            dataGridView1.Columns[1].Name = "No. Meja";
            dataGridView1.Columns[2].Name = "Harga Per Jam";
            dataGridView1.Columns[3].Name = "Jam Mulai";
            dataGridView1.Columns[4].Name = "Total Harga";
            dataGridView1.Columns[5].Name = "No. Telepon";
            dataGridView1.Columns[6].Name = "Tanggal";
            dataGridView1.Columns[7].Name = "Durasi";
            dataGridView1.Columns[8].Name = "Status";

            // Isi combobox No. Meja (contoh 1-10)
            for (int i = 1; i <= 10; i++)
            {
                comboBoxNoMeja.Items.Add("Meja " + i);
            }

            // Isi combobox Status
            comboBoxStatus.Items.Add("Booking");
            comboBoxStatus.Items.Add("Selesai");
            comboBoxStatus.Items.Add("Batal");
        }

        private void buttonSimpan_Click(object sender, EventArgs e)
        {
            try
            {
                // Validasi input sederhana
                if (string.IsNullOrWhiteSpace(textBoxNama.Text) ||
                    string.IsNullOrWhiteSpace(textBoxTelp.Text) ||
                    string.IsNullOrWhiteSpace(textBoxHargaJam.Text) ||
                    string.IsNullOrWhiteSpace(textBoxJamMulai.Text) ||
                    string.IsNullOrWhiteSpace(textBoxDurasi.Text) ||
                    comboBoxNoMeja.SelectedIndex == -1 ||
                    comboBoxStatus.SelectedIndex == -1)
                {
                    MessageBox.Show("Harap isi semua data terlebih dahulu!");
                    return;
                }

                // Ambil data dari form
                string nama = textBoxNama.Text;
                string noTelp = textBoxTelp.Text;
                string noMeja = comboBoxNoMeja.Text;
                string tanggal = dateTimePickerTanggal.Value.ToShortDateString();
                string jamMulai = textBoxJamMulai.Text;
                string durasi = textBoxDurasi.Text;
                string hargaPerJam = textBoxHargaJam.Text;
                string status = comboBoxStatus.Text;

                // Hitung total harga
                int harga = int.Parse(hargaPerJam.Replace(".", "").Replace(",", ""));
                int lama = int.Parse(durasi.Replace(" jam", "").Trim());
                int total = harga * lama;

                // Format total harga pakai titik ribuan
                textBoxTotalHarga.Text = total.ToString("N0", new CultureInfo("id-ID"));

                // Masukkan ke DataGridView
                dataGridView1.Rows.Add(
                    nama,
                    noMeja,
                    harga.ToString("N0", new CultureInfo("id-ID")),
                    jamMulai,
                    total.ToString("N0", new CultureInfo("id-ID")),
                    noTelp,
                    tanggal,
                    durasi + " jam",
                    status
                );

                // Reset form setelah simpan
                textBoxNama.Clear();
                textBoxTelp.Clear();
                comboBoxNoMeja.SelectedIndex = -1;
                textBoxHargaJam.Clear();
                textBoxJamMulai.Clear();
                textBoxDurasi.Clear();
                textBoxTotalHarga.Clear();
                comboBoxStatus.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Terjadi kesalahan: " + ex.Message);
            }
        }
    }
}

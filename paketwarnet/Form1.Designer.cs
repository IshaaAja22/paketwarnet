namespace paketwarnet
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            textBoxNama = new TextBox();
            label3 = new Label();
            comboBoxNoMeja = new ComboBox();
            label4 = new Label();
            textBoxHargaJam = new TextBox();
            label5 = new Label();
            textBoxJamMulai = new TextBox();
            label6 = new Label();
            textBoxTotalHarga = new TextBox();
            label7 = new Label();
            textBoxTelp = new TextBox();
            label8 = new Label();
            dateTimePickerTanggal = new DateTimePicker();
            label9 = new Label();
            textBoxDurasi = new TextBox();
            label10 = new Label();
            comboBoxStatus = new ComboBox();
            buttonSimpan = new Button();
            dataGridView1 = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label1.Location = new Point(281, 9);
            label1.Name = "label1";
            label1.Size = new Size(165, 28);
            label1.TabIndex = 20;
            label1.Text = "Booking Warnet";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(40, 60);
            label2.Name = "label2";
            label2.Size = new Size(56, 20);
            label2.TabIndex = 19;
            label2.Text = "Nama :";
            // 
            // textBoxNama
            // 
            textBoxNama.Location = new Point(150, 57);
            textBoxNama.Name = "textBoxNama";
            textBoxNama.Size = new Size(150, 27);
            textBoxNama.TabIndex = 18;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(40, 100);
            label3.Name = "label3";
            label3.Size = new Size(76, 20);
            label3.TabIndex = 17;
            label3.Text = "No. Meja :";
            // 
            // comboBoxNoMeja
            // 
            comboBoxNoMeja.Location = new Point(150, 97);
            comboBoxNoMeja.Name = "comboBoxNoMeja";
            comboBoxNoMeja.Size = new Size(150, 28);
            comboBoxNoMeja.TabIndex = 16;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(40, 140);
            label4.Name = "label4";
            label4.Size = new Size(111, 20);
            label4.TabIndex = 15;
            label4.Text = "Harga Per Jam :";
            // 
            // textBoxHargaJam
            // 
            textBoxHargaJam.Location = new Point(150, 137);
            textBoxHargaJam.Name = "textBoxHargaJam";
            textBoxHargaJam.Size = new Size(150, 27);
            textBoxHargaJam.TabIndex = 14;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(40, 180);
            label5.Name = "label5";
            label5.Size = new Size(83, 20);
            label5.TabIndex = 13;
            label5.Text = "Jam Mulai :";
            // 
            // textBoxJamMulai
            // 
            textBoxJamMulai.Location = new Point(150, 177);
            textBoxJamMulai.Name = "textBoxJamMulai";
            textBoxJamMulai.Size = new Size(150, 27);
            textBoxJamMulai.TabIndex = 12;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(40, 220);
            label6.Name = "label6";
            label6.Size = new Size(94, 20);
            label6.TabIndex = 11;
            label6.Text = "Total Harga :";
            // 
            // textBoxTotalHarga
            // 
            textBoxTotalHarga.Location = new Point(150, 217);
            textBoxTotalHarga.Name = "textBoxTotalHarga";
            textBoxTotalHarga.ReadOnly = true;
            textBoxTotalHarga.Size = new Size(150, 27);
            textBoxTotalHarga.TabIndex = 10;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(350, 60);
            label7.Name = "label7";
            label7.Size = new Size(96, 20);
            label7.TabIndex = 9;
            label7.Text = "No. Telepon :";
            // 
            // textBoxTelp
            // 
            textBoxTelp.Location = new Point(460, 57);
            textBoxTelp.Name = "textBoxTelp";
            textBoxTelp.Size = new Size(150, 27);
            textBoxTelp.TabIndex = 8;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(350, 100);
            label8.Name = "label8";
            label8.Size = new Size(68, 20);
            label8.TabIndex = 7;
            label8.Text = "Tanggal :";
            // 
            // dateTimePickerTanggal
            // 
            dateTimePickerTanggal.Location = new Point(460, 97);
            dateTimePickerTanggal.Name = "dateTimePickerTanggal";
            dateTimePickerTanggal.Size = new Size(150, 27);
            dateTimePickerTanggal.TabIndex = 6;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(350, 140);
            label9.Name = "label9";
            label9.Size = new Size(97, 20);
            label9.TabIndex = 5;
            label9.Text = "Durasi (jam) :";
            // 
            // textBoxDurasi
            // 
            textBoxDurasi.Location = new Point(460, 137);
            textBoxDurasi.Name = "textBoxDurasi";
            textBoxDurasi.Size = new Size(150, 27);
            textBoxDurasi.TabIndex = 4;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(350, 180);
            label10.Name = "label10";
            label10.Size = new Size(56, 20);
            label10.TabIndex = 3;
            label10.Text = "Status :";
            // 
            // comboBoxStatus
            // 
            comboBoxStatus.Location = new Point(460, 177);
            comboBoxStatus.Name = "comboBoxStatus";
            comboBoxStatus.Size = new Size(150, 28);
            comboBoxStatus.TabIndex = 2;
            // 
            // buttonSimpan
            // 
            buttonSimpan.BackColor = Color.White;
            buttonSimpan.Location = new Point(460, 217);
            buttonSimpan.Name = "buttonSimpan";
            buttonSimpan.Size = new Size(94, 29);
            buttonSimpan.TabIndex = 1;
            buttonSimpan.Text = "Simpan";
            buttonSimpan.UseVisualStyleBackColor = false;
            buttonSimpan.Click += buttonSimpan_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.BackgroundColor = Color.MediumTurquoise;
            dataGridView1.ColumnHeadersHeight = 29;
            dataGridView1.Location = new Point(40, 270);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(570, 200);
            dataGridView1.TabIndex = 0;
            // 
            // Form1
            // 
            BackColor = Color.LightSeaGreen;
            ClientSize = new Size(700, 500);
            Controls.Add(dataGridView1);
            Controls.Add(buttonSimpan);
            Controls.Add(comboBoxStatus);
            Controls.Add(label10);
            Controls.Add(textBoxDurasi);
            Controls.Add(label9);
            Controls.Add(dateTimePickerTanggal);
            Controls.Add(label8);
            Controls.Add(textBoxTelp);
            Controls.Add(label7);
            Controls.Add(textBoxTotalHarga);
            Controls.Add(label6);
            Controls.Add(textBoxJamMulai);
            Controls.Add(label5);
            Controls.Add(textBoxHargaJam);
            Controls.Add(label4);
            Controls.Add(comboBoxNoMeja);
            Controls.Add(label3);
            Controls.Add(textBoxNama);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox textBoxNama;
        private Label label3;
        private ComboBox comboBoxNoMeja;
        private Label label4;
        private TextBox textBoxHargaJam;
        private Label label5;
        private TextBox textBoxJamMulai;
        private Label label6;
        private TextBox textBoxTotalHarga;
        private Label label7;
        private TextBox textBoxTelp;
        private Label label8;
        private DateTimePicker dateTimePickerTanggal;
        private Label label9;
        private TextBox textBoxDurasi;
        private Label label10;
        private ComboBox comboBoxStatus;
        private Button buttonSimpan;
        private DataGridView dataGridView1;
    }
}

namespace Responsi
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblNama = new Label();
            lblProyek = new Label();
            lblStatus = new Label();
            lblFitur = new Label();
            lblBug = new Label();
            lblGaji = new Label();
            tbNama = new TextBox();
            cbProyek = new ComboBox();
            cbStatus = new ComboBox();
            numFitur = new NumericUpDown();
            numBug = new NumericUpDown();
            btnInsert = new Button();
            btnEdit = new Button();
            btnDelete = new Button();
            dgvData = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)numFitur).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numBug).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvData).BeginInit();
            SuspendLayout();
            lblNama.AutoSize = true;
            lblNama.Location = new Point(20, 23);
            lblNama.Name = "lblNama";
            lblNama.Text = "Nama :";
            lblProyek.AutoSize = true;
            lblProyek.Location = new Point(20, 58);
            lblProyek.Name = "lblProyek";
            lblProyek.Text = "Proyek :";
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(20, 93);
            lblStatus.Name = "lblStatus";
            lblStatus.Text = "Status :";
            lblFitur.AutoSize = true;
            lblFitur.Location = new Point(20, 128);
            lblFitur.Name = "lblFitur";
            lblFitur.Text = "Fitur Selesai :";
            lblBug.AutoSize = true;
            lblBug.Location = new Point(20, 163);
            lblBug.Name = "lblBug";
            lblBug.Text = "Jumlah Bug :";
            lblGaji.AutoSize = true;
            lblGaji.Location = new Point(360, 23);
            lblGaji.Name = "lblGaji";
            lblGaji.Text = "Gaji: -";
            tbNama.Location = new Point(130, 20);
            tbNama.Name = "tbNama";
            tbNama.Size = new Size(200, 27);
            cbProyek.Location = new Point(130, 55);
            cbProyek.Name = "cbProyek";
            cbProyek.Size = new Size(200, 27);
            cbProyek.DropDownStyle = ComboBoxStyle.DropDownList;
            cbStatus.Location = new Point(130, 90);
            cbStatus.Name = "cbStatus";
            cbStatus.Size = new Size(200, 27);
            cbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cbStatus.Items.AddRange(new object[] { "Fulltime", "Freelance" });
            numFitur.Location = new Point(130, 125);
            numFitur.Name = "numFitur";
            numFitur.Size = new Size(200, 27);
            numBug.Location = new Point(130, 160);
            numBug.Name = "numBug";
            numBug.Size = new Size(200, 27);
            btnInsert.Location = new Point(20, 200);
            btnInsert.Name = "btnInsert";
            btnInsert.Size = new Size(100, 32);
            btnInsert.Text = "Insert";
            btnInsert.Click += btnInsert_Click;
            btnEdit.Location = new Point(130, 200);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(100, 32);
            btnEdit.Text = "Edit";
            btnEdit.Click += btnEdit_Click;
            btnDelete.Location = new Point(240, 200);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(100, 32);
            btnDelete.Text = "Delete";
            btnDelete.Click += btnDelete_Click;
            dgvData.AllowUserToAddRows = false;
            dgvData.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvData.Location = new Point(20, 245);
            dgvData.Name = "dgvData";
            dgvData.ReadOnly = true;
            dgvData.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvData.Size = new Size(720, 260);
            dgvData.CellClick += dgvData_CellClick;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(760, 525);
            Controls.Add(lblNama);
            Controls.Add(lblProyek);
            Controls.Add(lblStatus);
            Controls.Add(lblFitur);
            Controls.Add(lblBug);
            Controls.Add(lblGaji);
            Controls.Add(tbNama);
            Controls.Add(cbProyek);
            Controls.Add(cbStatus);
            Controls.Add(numFitur);
            Controls.Add(numBug);
            Controls.Add(btnInsert);
            Controls.Add(btnEdit);
            Controls.Add(btnDelete);
            Controls.Add(dgvData);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Responsi Junior Project";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)numFitur).EndInit();
            ((System.ComponentModel.ISupportInitialize)numBug).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvData).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblNama;
        private Label lblProyek;
        private Label lblStatus;
        private Label lblFitur;
        private Label lblBug;
        private Label lblGaji;
        private TextBox tbNama;
        private ComboBox cbProyek;
        private ComboBox cbStatus;
        private NumericUpDown numFitur;
        private NumericUpDown numBug;
        private Button btnInsert;
        private Button btnEdit;
        private Button btnDelete;
        private DataGridView dgvData;
    }
}

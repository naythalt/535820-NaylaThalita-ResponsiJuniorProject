using Npgsql;
using System.Data;

namespace Responsi
{
    public partial class Form1 : Form
    {
        string connStr = "Host=localhost;Port=5434;Username=postgres;Password=Thalitanayla123;Database=responsi";
        int id = 0;

        public Form1()
        {
            InitializeComponent();
        }

        DataTable Ambil(string sql)
        {
            using var conn = new NpgsqlConnection(connStr);
            conn.Open();
            var cmd = new NpgsqlCommand(sql, conn);
            DataTable dt = new DataTable();
            dt.Load(cmd.ExecuteReader());
            return dt;
        }

        Developer Buat()
        {
            Developer d;
            if (cbStatus.Text == "Fulltime") d = new Fulltime();
            else d = new Freelance();
            d.Nama = tbNama.Text;
            d.Fitur = (int)numFitur.Value;
            d.Bug = (int)numBug.Value;
            return d;
        }

        void Jalankan(string sql)
        {
            try
            {
                Developer d = Buat();
                using var conn = new NpgsqlConnection(connStr);
                conn.Open();
                var cmd = new NpgsqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("_id", id);
                cmd.Parameters.AddWithValue("_nama", d.Nama);
                cmd.Parameters.AddWithValue("_proyek", cbProyek.SelectedValue);
                cmd.Parameters.AddWithValue("_status", cbStatus.Text);
                cmd.Parameters.AddWithValue("_fitur", d.Fitur);
                cmd.Parameters.AddWithValue("_bug", d.Bug);
                if ((int)cmd.ExecuteScalar() == 1) MessageBox.Show("Berhasil!");
                dgvData.DataSource = Ambil("SELECT * FROM dev_select()");
                id = 0;
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                cbProyek.DataSource = Ambil("SELECT * FROM proyek");
                cbProyek.DisplayMember = "nama_proyek";
                cbProyek.ValueMember = "id_proyek";
                dgvData.DataSource = Ambil("SELECT * FROM dev_select()");
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            Jalankan("SELECT dev_insert(:_nama, :_proyek, :_status, :_fitur, :_bug)");
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (id == 0) { MessageBox.Show("Pilih baris dulu"); return; }
            Jalankan("SELECT dev_update(:_id, :_nama, :_proyek, :_status, :_fitur, :_bug)");
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (id == 0) { MessageBox.Show("Pilih baris dulu"); return; }
            if (MessageBox.Show("Yakin hapus?", "Hapus", MessageBoxButtons.YesNo) == DialogResult.Yes)
                Jalankan("SELECT dev_delete(:_id)");
        }

        private void dgvData_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvData.Rows[e.RowIndex];
            id = Convert.ToInt32(row.Cells[0].Value);
            tbNama.Text = row.Cells[1].Value.ToString();
            cbProyek.SelectedValue = row.Cells[2].Value;
            cbStatus.Text = row.Cells[4].Value.ToString();
            numFitur.Value = Convert.ToInt32(row.Cells[5].Value);
            numBug.Value = Convert.ToInt32(row.Cells[6].Value);
            lblGaji.Text = "Gaji: Rp " + Buat().HitungGaji();
        }
    }
}

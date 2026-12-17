using Responsi;
using System.Runtime;
using System.Data;

namespace Responsi
{
    public partial class Form1 : Form
    {
        private Database db = new Database();
        private int selectedId = -1;

        private void CekKoneksi()
        {
            try
            {
                db.TestConnection();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Koneksi database gagal : " + ex.Message);
            }
        }
        public Form1()
        {
            InitializeComponent();
            cmbStatus.Items.AddRange(new string[]
                    { "Fulltime" , "Freelance" });
            cmbStatus.SelectedIndex = 0;
            CekKoneksi();
            LoadProyek();
            LoadData();
        }

        private bool ValidasiInput()
        {
            if (string.IsNullOrWhiteSpace(txtNama.Text)
                || cmbProyek.SelectedIndex == -1
                || cmbStatus.SelectedIndex == -1)
            {
                MessageBox.Show("Lengkapi semua input!");
                return false;
            }

            if (!int.TryParse(txtFitur.Text, out int fitur)
                || !int.TryParse(txtBug.Text, out int bug)
                || fitur < 0 || bug < 0)
            {
                MessageBox.Show(
                    "Fitur dan bug harus angka nonnegatif!");

                return false;
            }

            return true;
        }

        private void ResetForm()
        {
            txtNama.Clear();
            txtFitur.Clear();
            txtBug.Clear();
            cmbStatus.SelectedIndex = 0;
            cmbProyek.SelectedIndex = 0;
            dgvData.ClearSelection();
        }

        private void LoadProyek()
        {
            try
            {
                cmbProyek.DataSource = db.LoadProyek();
                cmbProyek.DisplayMember = "nama_proyek";
                cmbProyek.ValueMember = "id_proyek";
                cmbProyek.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Gagal memuat proyek: " + ex.Message);
            }
        }
        private void LoadData()
        {
            try
            {
                dgvData.DataSource = db.LoadDeveloper();
                dgvData.Columns["id_proyek"].Visible = false;
                dgvData.Columns["id_dev"].HeaderText = "ID";
                dgvData.Columns["nama_developer"].HeaderText = "Nama";
                dgvData.Columns["nama_proyek"].HeaderText = "Proyek";
                dgvData.Columns["status_kontrak"].HeaderText = "status";
                dgvData.Columns["fitur_selesai"].HeaderText = "Fitur";
                dgvData.Columns["jumlah_bug"].HeaderText = "Bug";
  
            }
            catch (Exception ex)
            {
                MessageBox.Show("gagal memuat data : " + ex.Message);
            }
            
        }
    }
}

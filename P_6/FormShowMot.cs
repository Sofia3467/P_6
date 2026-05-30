using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using P_6.ModelEF;

namespace P_6
{
    public partial class FormShowMot : Form
    {
        public FormShowMot()
        {
            InitializeComponent();
        }

        public static ModelDB DB = new ModelDB();
        private void FormShowMot_Load(object sender, EventArgs e)
        {
          motorbikesBindingSource.DataSource = DB.Motorbikes.ToList();

            if (DB.Motorbikes.ToList().Count == 0) return;
            int ID = (int)dataGridView1.CurrentRow.Cells[0].Value;
            pictureBox1.Image = Image.FromFile($@"Pictures\{DB.Motorbikes.Find(ID).Picture}");
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (DB.Motorbikes.ToList().Count == 0) return;
            int ID = (int)dataGridView1.CurrentRow.Cells[0].Value;
            pictureBox1.Image = Image.FromFile($@"Pictures\{DB.Motorbikes.Find(ID).Picture}");
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            FormAddUPDMD form = new FormAddUPDMD();  
            this.Visible = false;
            form.Show();    
        }

        private void buttonBack_Click(object sender, EventArgs e)
        {
            if (DB.Motorbikes.ToList().Count == 0)
            {
                MessageBox.Show("Данные отсутствуют!");
                return;
            }

            Motorbikes CurrentMoto = DB.Motorbikes.Find((int)dataGridView1.CurrentRow.Cells[0].Value);
            DialogResult result = MessageBox.Show(
                $"Вы действительно хотите удалить объект с ID - {CurrentMoto.ID}",
                "Сообщение",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    DB.Motorbikes.Remove(CurrentMoto);
                    DB.SaveChanges();
                    File.Delete($@"Pictures\{CurrentMoto.Picture}");
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
                finally
                {
                    motorbikesBindingSource.DataSource = DB.Motorbikes.ToList();
                    pictureBox1.Image = null;
                }
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click_1(object sender, EventArgs e)
        {

        }
    }
}

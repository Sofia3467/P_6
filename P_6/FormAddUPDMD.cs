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
    public partial class FormAddUPDMD : Form
    {
        public int FLplus1()
        {
            int max = 0;
            foreach (Motorbikes TB in vsMotorbike)
                if (max < TB.ID) max = TB.ID;
            return max + 1;
        }
        public FormAddUPDMD()
        {
            InitializeComponent();
        }

        private string Pic_Name;
        private List<Motorbikes> vsMotorbike = FormShowMot.DB.Motorbikes.ToList();

        private void FormAddUPDMD_Load(object sender, EventArgs e)
        {
            // Загружаем список марок из БД (объекты Brands, а не строки)
            var brands = FormShowMot.DB.Brands.ToList();

            // Привязываем к ComboBox
            comboBoxBrand.DataSource = brands;
            comboBoxBrand.DisplayMember = "BrandName";  // Что показываем
            comboBoxBrand.ValueMember = "ID";           // Что храним (ID)

            // Опционально: выбрать первый элемент по умолчанию
            if (comboBoxBrand.Items.Count > 0)
                comboBoxBrand.SelectedIndex = 0;
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
           if (String.IsNullOrEmpty(comboBoxBrand.Text) || String.IsNullOrEmpty(textBox1.Text))
            {
                MessageBox.Show("Заполните все поля Модель и Марка!");
                return;
            }

            // В свойстве Text элемента textbox относящихся к полям Л/С и Пробега должны содержаться целочисленные данные.
            try
            {
                Convert.ToInt32(textBox4.Text);
                Convert.ToInt32(textBox3.Text);
            }
            catch (Exception)
            {
                MessageBox.Show("В полях Л/С и Пробега, могут быть только целочисленные данные");
                return;
            }

            // В свойстве Text элемента textbox относящихся к полю Цена должны содержаться данные с плавающей точкой данные.
            try
            {
                Convert.ToSingle(textBox2.Text);
            }
            catch (Exception)
            {
                MessageBox.Show("В поле Цена, могут быть только числа с плавающей точкой");
                return;
            }

            if (!File.Exists(Pic_Name))
            {
                MessageBox.Show("Невозможно найти файл!");
                return;
            }

           // File.Copy(Pic_Name, $@"Pictures\{FLplus1()}{Path.GetExtension(Pic_Name)}");

            Motorbikes NMotorbike = new Motorbikes();
           
            int newID = FLplus1();
            NMotorbike.ID = newID; 

            NMotorbike.ID = FLplus1();
            NMotorbike.BrandID = (int)comboBoxBrand.SelectedValue;
            NMotorbike.Model = textBox1.Text;
            NMotorbike.Price = Convert.ToSingle(textBox2.Text);
            NMotorbike.Horsepower = Convert.ToInt32(textBox3.Text);
            NMotorbike.Mileage = Convert.ToInt32(textBox4.Text);
            NMotorbike.Picture = $@"{FLplus1()}{Path.GetExtension(Pic_Name)}";

            
            try
            {
                FormShowMot.DB.Motorbikes.Add(NMotorbike);
                FormShowMot.DB.SaveChanges();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return;
            }

            MessageBox.Show("Данные успешно добавлены!");
            FormShowMot form = new FormShowMot();
            form.Visible = true;
            this.Close();

            foreach (TextBox textBox in this.Controls.OfType<TextBox>())
                textBox.Text = null;
            comboBoxBrand.SelectedIndex = 0;
            pictureBox1.Image = null;
            Pic_Name = null;

        }
       
        private void buttonBack_Click(object sender, EventArgs e)
        {
            FormShowMot form = new FormShowMot();
            form.Visible = true;
            this.Close();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Файлы изображений (*.bmp, *.jpg, *.png)|*.bmp;*.jpg;*.png";
            DialogResult result = openFileDialog.ShowDialog();
            if (DialogResult.OK == result)
            {
                Pic_Name = openFileDialog.FileName;
                pictureBox1.Image = Image.FromFile(openFileDialog.FileName);
            }
        }

        private void textBox3_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != '8' && e.KeyChar != '6')
                e.Handled = true;
        }

        private void textBox4_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != '8' && e.KeyChar != '6')
                e.Handled = true;
        }

        private void textBox5_KeyPress(object sender, KeyPressEventArgs e)
        {
            //
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            //
        }

        private void textBox2_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != '8' && e.KeyChar != ',')
                e.Handled = true;
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {
            //
        }


        private void comboBoxBrand_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}

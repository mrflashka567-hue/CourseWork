using StoreSmartphone.Model;
using StoreSmartphone.View;
using System;
using System.Windows.Forms;
namespace StoreSmartphone
{
    public partial class FormEdit : Form
    {
        public FormEdit()
        {
            InitializeComponent();

            this.Text = "➕ Добавление смартфона";

            // Подписка на закрытие 
            this.FormClosed += FormEdit_FormClosed;
            this.FormClosing += FormEdit_FormClosing;

            btnAdd.Click += btnAdd_Click;
            btnBack.Click += btnBack_Click;
        }
        //КНОПКА "ДОБАВИТЬ"
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCompany.Text) ||
                string.IsNullOrWhiteSpace(txtModel.Text) ||
                string.IsNullOrWhiteSpace(txtRam.Text) ||
                string.IsNullOrWhiteSpace(txtColor.Text) ||
                string.IsNullOrWhiteSpace(txtPrice.Text))
            {
                MessageBox.Show("Заполните все поля!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int ram = int.Parse(txtRam.Text);
                double price = double.Parse(txtPrice.Text);

                TSmartphone newPhone = new TSmartphone(
                    txtCompany.Text,
                    txtModel.Text,
                    ram,
                    txtColor.Text,
                    price
                );

                Program.Catalog.AddSmartphone(newPhone);

                MessageBox.Show("Смартфон успешно добавлен!", "Успех",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Очищаем поля
                txtCompany.Clear();
                txtModel.Clear();
                txtRam.Clear();
                txtColor.Clear();
                txtPrice.Clear();
            }
            catch (FormatException)
            {
                MessageBox.Show("ОЗУ должно быть целым числом, цена – числом.\n" +
                    "Используйте запятую как разделитель (например: 2,5).",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //КНОПКА "НАЗАД"
        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        //ЗАКРЫТИЕ ФОРМЫ
        private void FormEdit_FormClosed(object sender, FormClosedEventArgs e)
        {
            FormMain main = null;
            foreach (Form f in Application.OpenForms)
            {
                if (f is FormMain)
                {
                    main = (FormMain)f;
                    break;
                }
            }
            if (main != null) main.Show();
        }

        //ПОДТВЕРЖДЕНИЕ ВЫХОДА ПРИ КРЕСТИКЕ
        private void FormEdit_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (Program.IsAppClosing) return;

            if (e.CloseReason == CloseReason.UserClosing)
            {
                bool hasData = !string.IsNullOrWhiteSpace(txtCompany.Text) ||
                               !string.IsNullOrWhiteSpace(txtModel.Text) ||
                               !string.IsNullOrWhiteSpace(txtRam.Text) ||
                               !string.IsNullOrWhiteSpace(txtColor.Text) ||
                               !string.IsNullOrWhiteSpace(txtPrice.Text);
                if (hasData)
                {
                    DialogResult result = MessageBox.Show(
                        "Вы действительно хотите закрыть форму?\nВведенные данные будут потеряны.",
                        "Подтверждение",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question
                    );

                    if (result == DialogResult.No)
                    {
                        e.Cancel = true;
                    }
                }
            }
        }
        //ОГРАНИЧЕНИЯ ВВОДА
        private void txtRam_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
                e.Handled = true;
        }
        private void txtPrice_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back && e.KeyChar != ',')
                e.Handled = true;

            if (e.KeyChar == ',' && (sender as TextBox).Text.Contains(","))
                e.Handled = true;
        }
        private void FormEdit_Load(object sender, EventArgs e){}
        private void lblCompany_Click(object sender, EventArgs e){}
    }
}

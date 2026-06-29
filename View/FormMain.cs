using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using StoreSmartphone.Model;

namespace StoreSmartphone.View
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();

            this.Text = "📱 Каталог смартфонов";

            // Подтверждение выхода
            this.FormClosing += FormMain_FormClosing;

            // Подписка кнопок
            btnView.Click += btnView_Click;
            btnAdd.Click += btnAdd_Click;
            btnLoad.Click += btnLoad_Click;
            btnSave.Click += btnSave_Click;
            txtCatalogName.TextChanged += txtCatalogName_TextChanged;

            // Настройка внешнего вида кнопок
            SetupButton(btnView);
            SetupButton(btnAdd);
            SetupButton(btnLoad);
            SetupButton(btnSave);

            // Подписка на события наведения мыши
            btnView.MouseEnter += Button_MouseEnter;
            btnView.MouseLeave += Button_MouseLeave;
            btnAdd.MouseEnter += Button_MouseEnter;
            btnAdd.MouseLeave += Button_MouseLeave;
            btnLoad.MouseEnter += Button_MouseEnter;
            btnLoad.MouseLeave += Button_MouseLeave;
            btnSave.MouseEnter += Button_MouseEnter;
            btnSave.MouseLeave += Button_MouseLeave;

        }
       
        private void txtCatalogName_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtCatalogName.Text))
            {
                Program.Catalog.Name = txtCatalogName.Text;
                lblCurrentName.Text = $"Текущее название: {Program.Catalog.Name}";
            }
        }
        //НАСТРОЙКА КНОПКИ
        private void SetupButton(Button btn)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = Color.Transparent;
            btn.FlatAppearance.MouseDownBackColor = Color.Transparent;
            btn.BackColor = Color.Transparent;
            btn.ForeColor = Color.White;
            btn.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            btn.TextAlign = ContentAlignment.MiddleCenter;
            btn.Cursor = Cursors.Hand;
        }

        //ЭФФЕКТ ПРИ НАВЕДЕНИИ
        private void Button_MouseEnter(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            btn.BackColor = Color.FromArgb(40, 255, 255, 255);
            btn.ForeColor = Color.FromArgb(200, 255, 255, 255);
            btn.FlatAppearance.BorderSize = 2;
            btn.FlatAppearance.BorderColor = Color.FromArgb(100, 200, 255);

        }

        //СБРОС ЭФФЕКТА ПРИ УХОДЕ КУРСОРА
        private void Button_MouseLeave(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            btn.BackColor = Color.Transparent;
            btn.ForeColor = Color.White;
            btn.FlatAppearance.BorderSize = 0;
        }

        //КНОПКА "ПРОСМОТРЕТЬ КАТАЛОГ"
        private void btnView_Click(object sender, EventArgs e)
        {
            FormView formView = new FormView();
            formView.Show();
            this.Hide();
        }

        //КНОПКА "ДОБАВИТЬ СМАРТФОН"
        private void btnAdd_Click(object sender, EventArgs e)
        {
            FormEdit formEdit = new FormEdit();
            formEdit.Show();
            this.Hide();
        }

        //ЗАГРУЗИТЬ ИЗ ФАЙЛА
        private void btnLoad_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Бинарные файлы (*.dat)|*.dat|Все файлы (*.*)|*.*";
                ofd.Title = "Выберите файл каталога";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        Program.Catalog = TCatalog.LoadFromFile(ofd.FileName);
                        MessageBox.Show("Каталог успешно загружен!", "Успех",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);

                        //  ОБНОВЛЯЕМ ОТОБРАЖЕНИЕ НАЗВАНИЯ
                        lblCurrentName.Text = $"Текущее название: {Program.Catalog.Name}";
                        txtCatalogName.Text = Program.Catalog.Name;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка загрузки: {ex.Message}", "Ошибка",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        //СОХРАНИТЬ В ФАЙЛ 
        private void btnSave_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Бинарные файлы (*.dat)|*.dat|Все файлы (*.*)|*.*";
                sfd.Title = "Сохранить каталог";
                sfd.FileName = "catalog.dat";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        Program.Catalog.SaveToFile(sfd.FileName);
                        MessageBox.Show(
                            "Каталог успешно сохранён!",
                            "Успех",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information
                        );
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(
                            $"Ошибка сохранения: {ex.Message}",
                            "Ошибка",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error
                        );
                    }
                }
            }
        }
        private static bool _isClosingDialogActive = false;
        // ДОБАВЛЯЕМ ПОДТВЕРЖДЕНИЕ ВЫХОДА 
        private void FormMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (Program.IsAppClosing) return;

            if (_isClosingDialogActive) return;

            _isClosingDialogActive = true;

            DialogResult result = MessageBox.Show(
                "Ты точно хочешь выйти?",
                "Выход из приложения",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.No)
            {
                e.Cancel = true;
                _isClosingDialogActive = false;
            }
            else
            {
                Program.IsAppClosing = true;
                Application.Exit();
            }
        }

        private void FormMain_Load(object sender, EventArgs e)
        {
            lblCurrentName.Text = $"Текущее название: {Program.Catalog.Name}";
        }
        private void panel1_Paint(object sender, PaintEventArgs e){}  
    }
}

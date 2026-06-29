using StoreSmartphone.Model;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms;

namespace StoreSmartphone.View
{
    public partial class FormView : Form
    {
        public FormView()
        {
            InitializeComponent();

            // Заголовок окна
            this.Text = "📋 Список смартфонов";

            // Подписываем закрытие формы
            this.FormClosed += FormView_FormClosed;

            btnSortRAM.Click += btnSortRAM_Click;
            btnSortModel.Click += btnSortModel_Click;
            btnExpensiveCheap.Click += btnExpensiveCheap_Click;
            btnRefresh.Click += btnRefresh_Click;
            btnBack.Click += btnBack_Click;
            btnSearch.Click += btnSearch_Click;
            btnResetSearch.Click += btnResetSearch_Click;

            dataGridView1.RowHeadersVisible = false;

            dataGridView1.DataBindingComplete += DataGridView1_DataBindingComplete;
            // Загружаем данные в DataGridView
            LoadData();
            UpdateCatalogInfo();
        }
        private void DataGridView1_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            AddNumberColumn();
            UpdateRowNumbers();
        }
        private void UpdateCatalogInfo()
        {
            lblCatalogName.Text = $"📁 Название: {Program.Catalog.Name}";
            lblCatalogDate.Text = $"📅 Дата: {Program.Catalog.Date.ToShortDateString()}";
            lblCatalogCount.Text = $"📱 Количество: {Program.Catalog.PhoneCount} шт.";
        }
        private void AddNumberColumn()
        {
            if (dataGridView1.Columns["RowNumber"] == null)
            {
                DataGridViewTextBoxColumn col = new DataGridViewTextBoxColumn();
                col.Name = "RowNumber";
                col.HeaderText = "№";
                col.Width = 40;
                col.ReadOnly = true;
                col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dataGridView1.Columns.Insert(0, col);
            }
        }
        private void UpdateRowNumbers()
        {
            if (dataGridView1.Rows.Count == 0) return;
            for (int i = 0; i < dataGridView1.Rows.Count; i++)
            {
                dataGridView1.Rows[i].Cells["RowNumber"].Value = (i + 1).ToString();
            }
        }
        //ЗАГРУЗКА ДАННЫХ
        private void LoadData()
        {
            if (Program.Catalog.PhoneCount == 0)
            {
                dataGridView1.DataSource = null;
                return;
            }
         
            AddNumberColumn();

            // Получаем список смартфонов из каталога
            List<TSmartphone> list = Program.Catalog.GetSmartphones();

            // Привязываем к DataGridView
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = list;

            

            // Подгоняем ширину столбцов
            dataGridView1.AutoResizeColumns();

            // Настраиваем заголовки столбцов (по желанию)
            dataGridView1.Columns["NameCompany"].HeaderText = "Компания";
            dataGridView1.Columns["Model"].HeaderText = "Модель";
            dataGridView1.Columns["VRAM"].HeaderText = "ОЗУ (ГБ)";
            dataGridView1.Columns["Color"].HeaderText = "Цвет";
            dataGridView1.Columns["Price"].HeaderText = "Цена (руб)";
        }

        //ОБНОВЛЕНИЕ СПИСКА
        private void RefreshData()
        {
            LoadData();
        }

        //СОРТИРОВКА ПО ОЗУ
        private void btnSortRAM_Click(object sender, EventArgs e)
        {
            if (Program.Catalog.PhoneCount == 0)
            {
                MessageBox.Show("Нет смартфонов для сортировки.", "Информация",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Создаём копию списка и сортируем
            List<TSmartphone> sorted = Program.Catalog.GetSmartphones();
            sorted.Sort((a, b) => a.VRAM.CompareTo(b.VRAM));

            // Отображаем отсортированный список
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = sorted;
            AddNumberColumn();
            UpdateRowNumbers();
        }

        //СОРТИРОВКА ПО МОДЕЛИ
        private void btnSortModel_Click(object sender, EventArgs e)
        {
            if (Program.Catalog.PhoneCount == 0)
            {
                MessageBox.Show("Нет смартфонов для сортировки.", "Информация",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            List<TSmartphone> sorted = Program.Catalog.GetSmartphones();
            sorted.Sort((a, b) => string.Compare(a.Model, b.Model, StringComparison.OrdinalIgnoreCase));

            dataGridView1.DataSource = null;
            dataGridView1.DataSource = sorted;

            AddNumberColumn();
            UpdateRowNumbers();
        }

        //САМЫЙ ДОРОГОЙ И ДЕШЁВЫЙ
        private void btnExpensiveCheap_Click(object sender, EventArgs e)
        {
            if (Program.Catalog.PhoneCount == 0)
            {
                MessageBox.Show("Каталог пуст. Сначала добавьте смартфоны.", "Информация",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string result = Program.Catalog.GetExpensiveAndCheapText();

            if (string.IsNullOrWhiteSpace(result))
            {
                MessageBox.Show("Не удалось определить самый дорогой/дешевый смартфон.", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show(result, "Самый дорогой и дешёвый",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        //ОБНОВИТЬ СПИСОК
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            RefreshData();
            UpdateCatalogInfo();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        //ЗАКРЫТИЕ ФОРМЫ
        private void FormView_FormClosed(object sender, FormClosedEventArgs e)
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
        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (Program.Catalog.PhoneCount == 0) return;

            string searchQuery = txtSearch.Text.ToLower();

            // Фильтруем список
            List<TSmartphone> filtered = Program.Catalog.GetSmartphones()
                .Where(p => p.Model.ToLower().Contains(searchQuery) ||
                            p.NameCompany.ToLower().Contains(searchQuery))
                .ToList();

            dataGridView1.DataSource = null;
            dataGridView1.DataSource = filtered;

            AddNumberColumn();
            UpdateRowNumbers();
        }
       
        // Кнопка "Сбросить поиск"
        private void btnResetSearch_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            LoadData();
        }

        private void FormView_Load(object sender, EventArgs e){}
        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e){}

        private void groupBox1_Enter(object sender, EventArgs e){}
    }
}

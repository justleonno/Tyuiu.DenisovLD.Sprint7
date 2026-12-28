using Microsoft.VisualBasic.Devices;
using Project.V2.Lib;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using System.Windows.Forms.DataVisualization.Charting;

namespace Project.V2
{
    public partial class FormSort : Form
    {
        public FormSort()
        {
            InitializeComponent();
        }

        DataService ds = new DataService();
        string openfilepath;
        BindingList<Shop> shop;
        BindingList<Shop> filshops;
        private void UpdateChart()
        {
            chartSort_DLD.Series[0].Points.Clear();

            if (radioButtonPie_DLD.Checked)
            {
                chartSort_DLD.Series[0].IsXValueIndexed = false;
            }
            else
            {
                chartSort_DLD.Series[0].IsXValueIndexed = true;
            }

            if (shop == null || shop.Count == 0) return;


            Dictionary<string, double> money = shop
                .GroupBy(s => s.name)
                .ToDictionary(
                    group => group.Key,
                    group => group.Sum(s => double.TryParse(s.money, out double m) ? m : 0)
                );
            foreach (var i in money)
            {
                chartSort_DLD.Series[0].Points.AddXY(i.Key, i.Value);
            }
            if (radioButtonPie_DLD.Checked)
            {

                chartSort_DLD.Series[0].ChartType = SeriesChartType.Pie;
                chartSort_DLD.Legends[0].Enabled = true;

                chartSort_DLD.Legends[0].IsTextAutoFit = false;
                chartSort_DLD.Legends[0].Font = new Font("Segoe UI", 10f, FontStyle.Bold);
                chartSort_DLD.Series[0].Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);

                chartSort_DLD.Series[0].IsValueShownAsLabel = true;
                chartSort_DLD.Series[0].Label = "#PERCENT{P1}";
                chartSort_DLD.Series[0].LegendText = "#AXISLABEL";
                chartSort_DLD.Series[0]["PieLabelStyle"] = "Outside";
                chartSort_DLD.Series[0]["PieLineColor"] = "Gray";
            }
            else
            {
                chartSort_DLD.ChartAreas[0].AxisX.MajorGrid.LineColor = Color.LightGray;
                chartSort_DLD.ChartAreas[0].AxisY.MajorGrid.LineColor = Color.LightGray;
                chartSort_DLD.Series[0].ChartType = SeriesChartType.Column;
                chartSort_DLD.Legends[0].Enabled = false;

                chartSort_DLD.ChartAreas[0].AxisX.Title = "Сеть магазинов";
                chartSort_DLD.ChartAreas[0].AxisX.Interval = 1;
                chartSort_DLD.ChartAreas[0].AxisX.IsLabelAutoFit = false;
                chartSort_DLD.ChartAreas[0].AxisX.LabelStyle.Font = new Font("Segoe UI", 9f, FontStyle.Bold);


                // Над столбиками показываем точную сумму с пробелами
                chartSort_DLD.Series[0].IsValueShownAsLabel = true;
                chartSort_DLD.Series[0].Label = "#VALY{N0}"; 
            }
        }
        private void radioButtonPie_DLD_CheckedChanged(object sender, EventArgs e)
        {
            UpdateChart();
        }
        private void buttonOpenFile_DLD_Click(object sender, EventArgs e)
        {
            try
            {
                openFileDialogSort_DLD.ShowDialog();
                openfilepath = openFileDialogSort_DLD.FileName;
                shop = new BindingList<Shop>(ds.LoadFromFile(openfilepath));

                filshops = new BindingList<Shop>(ds.LoadFromFile(openfilepath));
                comboBoxFilter_DLD.Items.Clear();
                comboBoxFilter_DLD.Items.Add("Все магазины");
                var unique = filshops.Select(s => s.name).Distinct().ToList();
                foreach (string n in unique)
                {
                    comboBoxFilter_DLD.Items.Add(n);
                }
                comboBoxFilter_DLD.SelectedIndex = 0;

                dataGridViewSort_DLD.DataSource = shop;
                dataGridViewSort_DLD.Columns["num"].HeaderText = "Номер";
                dataGridViewSort_DLD.Columns["name"].HeaderText = "Название сети";
                dataGridViewSort_DLD.Columns["address"].HeaderText = "Адрес";
                dataGridViewSort_DLD.Columns["phone"].HeaderText = "Телефон";
                dataGridViewSort_DLD.Columns["money"].HeaderText = "Выручка (руб.)";
                dataGridViewSort_DLD.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                comboBoxSort_DLD.Enabled = true;
                comboBoxFilter_DLD.Enabled = true;
                buttonSaveFile_DLD.Enabled = true;
                buttonSaveOld_DLD.Enabled = true;
                buttonRemoveRow_DLD.Enabled = true;
                buttonAddRow_DLD.Enabled = true;
                radioButtonCol_DLD.Enabled = true;
                radioButtonPie_DLD.Enabled = true;

                textBoxAmount_DLD.Text = "Кол-во: " + ds.CountShops(shop.ToList()).ToString();
                textBoxSum_DLD.Text = "Сумма: " + ds.SumShops(shop.ToList()).ToString() + " руб.";
                textBoxAvg_DLD.Text = "Среднее: " + ds.AverageShops(shop.ToList()).ToString() + " руб.";
                textBoxMin_DLD.Text = "Мин: " + ds.MinShops(shop.ToList()).ToString() + " руб.";
                textBoxMax_DLD.Text = "Макс: " + ds.MaxShops(shop.ToList()).ToString() + " руб.";

                UpdateChart();
            }
            catch
            {
                MessageBox.Show("Не был выбран файл или файл используется другой программой.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void comboBoxSort_DLD_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBoxSort_DLD.SelectedIndex != -1)
            {
                buttonSort_DLD.Enabled = true;
            }
        }
        private void comboBoxFilter_DLD_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBoxFilter_DLD.SelectedIndex != 0)
            {
                buttonFilter_DLD.Enabled = true;
            }
        }
        private void buttonFilter_Click(object sender, EventArgs e)
        {
            if (filshops == null || filshops.Count == 0)
            {
                return;
            }
            if (comboBoxFilter_DLD.SelectedIndex == 0)
            {

                chartSort_DLD.Legends[0].Enabled = false;
                shop = new BindingList<Shop>(filshops.ToList());
                dataGridViewSort_DLD.DataSource = shop;
                textBoxAmount_DLD.Text = "Кол-во: " + ds.CountShops(shop.ToList()).ToString();
                textBoxSum_DLD.Text = "Сумма: " + ds.SumShops(shop.ToList()).ToString() + " руб.";
                textBoxAvg_DLD.Text = "Среднее: " + ds.AverageShops(shop.ToList()).ToString() + " руб.";
                textBoxMin_DLD.Text = "Мин: " + ds.MinShops(shop.ToList()).ToString() + " руб.";
                textBoxMax_DLD.Text = "Макс: " + ds.MaxShops(shop.ToList()).ToString() + " руб.";
                UpdateChart();

                return;
            }
            string selname = comboBoxFilter_DLD.SelectedItem.ToString();
            List<Shop> filteredshop = new List<Shop>();
            for (int i = 0; i < filshops.Count; i++)
            {
                if (filshops[i].name == selname)
                {
                    filteredshop.Add(filshops[i]);
                }

                chartSort_DLD.Legends[0].Enabled = false;
                textBoxAmount_DLD.Text = "Кол-во: " + ds.CountShops(filteredshop.ToList()).ToString();
                textBoxSum_DLD.Text = "Сумма: " + ds.SumShops(filteredshop.ToList()).ToString() + " руб.";
                textBoxAvg_DLD.Text = "Среднее: " + Math.Round(ds.AverageShops(filteredshop.ToList()), 3).ToString() + " руб.";
                textBoxMin_DLD.Text = "Мин: " + ds.MinShops(filteredshop.ToList()).ToString() + " руб.";
                textBoxMax_DLD.Text = "Макс: " + ds.MaxShops(filteredshop.ToList()).ToString() + " руб.";

            }
            shop = new BindingList<Shop>(filteredshop);
            UpdateChart();
            dataGridViewSort_DLD.DataSource = shop;
            dataGridViewSort_DLD.Columns["num"].HeaderText = "Номер";
            dataGridViewSort_DLD.Columns["name"].HeaderText = "Название сети";
            dataGridViewSort_DLD.Columns["address"].HeaderText = "Адрес";
            dataGridViewSort_DLD.Columns["phone"].HeaderText = "Телефон";
            dataGridViewSort_DLD.Columns["money"].HeaderText = "Выручка (руб.)";

        }
        private void buttonSort_Click(object sender, EventArgs e)
        {
            if (shop == null || shop.Count == 0)
            {
                return;
            }

            List<Shop> sortshop = new List<Shop>();
            switch (comboBoxSort_DLD.SelectedIndex)
            {
                case 0:
                    sortshop = shop.OrderBy(x =>
                    {
                        if (int.TryParse(x.num, out int n))
                        {
                            return n;
                        }
                        else { return int.MaxValue; }
                    }).ToList();
                    break;

                case 1:
                    sortshop = shop.OrderBy(x => x.name).ToList();
                    break;
                case 2:
                    sortshop = shop.OrderByDescending(x => x.name).ToList();
                    break;

                case 3:
                    sortshop = shop.OrderBy(x =>
                    {
                        if (int.TryParse(x.money, out int n))
                        {
                            return n;
                        }
                        else { return int.MaxValue; }

                    }).ToList();
                    break;
                case 4:
                    sortshop = shop.OrderByDescending(x =>
                    {
                        if (int.TryParse(x.money, out int n))
                        {
                            return n;
                        }
                        else { return -1; }

                    }).ToList();
                    break;
            }
            shop = new BindingList<Shop>(sortshop);
            dataGridViewSort_DLD.DataSource = shop;
            dataGridViewSort_DLD.Columns["num"].HeaderText = "Номер";
            dataGridViewSort_DLD.Columns["name"].HeaderText = "Название сети";
            dataGridViewSort_DLD.Columns["address"].HeaderText = "Адрес";
            dataGridViewSort_DLD.Columns["phone"].HeaderText = "Телефон";
            dataGridViewSort_DLD.Columns["money"].HeaderText = "Выручка (руб.)";

        }
        private void buttonSaveOld_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Вы уверены, что хотите перезаписать исходный файл? Данное действие будет невозможно отменить.", "Перезаписать файл", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                try
                {
                    int rows = dataGridViewSort_DLD.RowCount;
                    int cols = dataGridViewSort_DLD.ColumnCount;
                    string str = "";
                    File.WriteAllText(openfilepath, "");
                    for (int i = 0; i < rows; i++)
                    {
                        for (int j = 0; j < cols; j++)
                        {
                            if (j != cols - 1)
                            {
                                str = str + dataGridViewSort_DLD.Rows[i].Cells[j].Value + ";";
                            }
                            else
                            {
                                str = str + dataGridViewSort_DLD.Rows[i].Cells[j].Value;
                            }
                        }
                        File.AppendAllText(openfilepath, str + Environment.NewLine, Encoding.UTF8);
                        str = "";

                        List<Shop> shopout;
                        shopout = ds.LoadFromFile(openfilepath);

                        dataGridViewOutput_DLD.DataSource = shopout;
                        dataGridViewOutput_DLD.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                        dataGridViewOutput_DLD.Columns["num"].HeaderText = "Номер";
                        dataGridViewOutput_DLD.Columns["name"].HeaderText = "Название сети";
                        dataGridViewOutput_DLD.Columns["address"].HeaderText = "Адрес";
                        dataGridViewOutput_DLD.Columns["phone"].HeaderText = "Телефон";
                        dataGridViewOutput_DLD.Columns["money"].HeaderText = "Выручка (руб.)";

                        textBoxAmount_DLD.Text = "Кол-во: " + ds.CountShops(shop.ToList()).ToString();
                        textBoxSum_DLD.Text = "Сумма: " + ds.SumShops(shop.ToList()).ToString() + " руб.";
                        textBoxAvg_DLD.Text = "Среднее: " + Math.Round(ds.AverageShops(shop.ToList()), 3).ToString() + " руб.";
                        textBoxMin_DLD.Text = "Мин: " + ds.MinShops(shop.ToList()).ToString() + " руб.";
                        textBoxMax_DLD.Text = "Макс: " + ds.MaxShops(shop.ToList()).ToString() + " руб.";
                        chartSort_DLD.Series[0].Points.Clear();
                        UpdateChart();
                    }
                }
                catch
                {
                    MessageBox.Show("Файл не сохранен, так как исходный файл используется другой программой. Закройте программу.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                return;
            }
        }
        private void buttonSaveNew_Click(object sender, EventArgs e)
        {
            try
            {
                dataGridViewSort_DLD.EndEdit();

                saveFileDialogSort_DLD.FileName = "NewSortedFile_Sprint7";
                saveFileDialogSort_DLD.InitialDirectory = Directory.GetCurrentDirectory();
                saveFileDialogSort_DLD.Filter = "CSV файлы (*.csv)|*.csv|Все файлы|*.*";
                saveFileDialogSort_DLD.AddExtension = true;

                if (saveFileDialogSort_DLD.ShowDialog() != DialogResult.OK)
                {
                    return;
                }

                string savefilepath = saveFileDialogSort_DLD.FileName;
                FileInfo fileinfo = new FileInfo(savefilepath);
                bool fexists = fileinfo.Exists;

                if (fexists) { File.Delete(savefilepath); }

                int rows = dataGridViewSort_DLD.RowCount;
                int cols = dataGridViewSort_DLD.ColumnCount;
                string str = "";

                for (int i = 0; i < rows; i++)
                {
                    for (int j = 0; j < cols; j++)
                    {
                        if (j != cols - 1)
                        {
                            str = str + dataGridViewSort_DLD.Rows[i].Cells[j].Value + ";";
                        }
                        else
                        {
                            str = str + dataGridViewSort_DLD.Rows[i].Cells[j].Value;
                        }
                    }
                    File.AppendAllText(savefilepath, str + Environment.NewLine, Encoding.UTF8);
                    str = "";
                    List<Shop> shopout;
                    shopout = ds.LoadFromFile(savefilepath);

                    dataGridViewOutput_DLD.DataSource = shopout;
                    dataGridViewOutput_DLD.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                    dataGridViewOutput_DLD.Columns["num"].HeaderText = "Номер";
                    dataGridViewOutput_DLD.Columns["name"].HeaderText = "Название сети";
                    dataGridViewOutput_DLD.Columns["address"].HeaderText = "Адрес";
                    dataGridViewOutput_DLD.Columns["phone"].HeaderText = "Телефон";
                    dataGridViewOutput_DLD.Columns["money"].HeaderText = "Выручка (руб.)";
                    UpdateChart();

                }
            }
            catch
            {
                MessageBox.Show("Файл не сохранен, так как файл с таким же именем используется другой программой. Закройте программу.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


        }
        private void buttonAddRow_Click(object sender, EventArgs e)
        {
            int currentIndex = -1;
            if (dataGridViewSort_DLD.CurrentRow != null && !dataGridViewSort_DLD.CurrentRow.IsNewRow)
            {
                currentIndex = dataGridViewSort_DLD.CurrentRow.Index;
            }
            using (FormAdd addForm = new FormAdd())
            {
                if (addForm.ShowDialog() == DialogResult.OK)
                {
                    if (addForm.InsertMode == 0 || currentIndex == -1)
                    {
                        shop.Add(addForm.NewShop);
                    }
                    else if (addForm.InsertMode == 1)
                    {
                        shop.Insert(currentIndex, addForm.NewShop);
                    }
                    else if (addForm.InsertMode == 2)
                    {
                        shop.Insert(currentIndex + 1, addForm.NewShop);
                    }
                    textBoxAmount_DLD.Text = "Кол-во: " + ds.CountShops(shop.ToList()).ToString();
                    textBoxSum_DLD.Text = "Сумма: " + ds.SumShops(shop.ToList()).ToString() + " руб.";
                    textBoxAvg_DLD.Text = "Среднее: " + Math.Round(ds.AverageShops(shop.ToList()), 3).ToString() + " руб.";
                    textBoxMin_DLD.Text = "Мин: " + ds.MinShops(shop.ToList()).ToString() + " руб.";
                    textBoxMax_DLD.Text = "Макс: " + ds.MaxShops(shop.ToList()).ToString() + " руб.";

                    UpdateChart();

                    filshops = new BindingList<Shop>(shop.ToList());
                    comboBoxFilter_DLD.Items.Clear();
                    comboBoxFilter_DLD.Items.Add("Все магазины");
                    var unique = filshops.Select(s => s.name).Distinct().ToList();
                    foreach (string n in unique)
                    {
                        comboBoxFilter_DLD.Items.Add(n);
                    }
                    comboBoxFilter_DLD.SelectedIndex = 0;
                }

            }

        }
        private void buttonRemoveRow_Click(object sender, EventArgs e)
        {
            int inindex = 0;
            if (dataGridViewSort_DLD.CurrentCell != null)
            {
                int rowindex = dataGridViewSort_DLD.CurrentCell.RowIndex;
                if (rowindex >= 0 && rowindex < shop.Count)
                {
                    shop.RemoveAt(rowindex);
                    textBoxAmount_DLD.Text = "Кол-во: " + ds.CountShops(shop.ToList()).ToString();
                    textBoxSum_DLD.Text = "Сумма: " + ds.SumShops(shop.ToList()).ToString() + " руб.";
                    textBoxAvg_DLD.Text = "Среднее: " + Math.Round(ds.AverageShops(shop.ToList()), 3).ToString() + " руб.";
                    textBoxMin_DLD.Text = "Мин: " + ds.MinShops(shop.ToList()).ToString() + " руб.";
                    textBoxMax_DLD.Text = "Макс: " + ds.MaxShops(shop.ToList()).ToString() + " руб.";

                    UpdateChart();
                }

                filshops = new BindingList<Shop>(shop.ToList());
                comboBoxFilter_DLD.Items.Clear();
                comboBoxFilter_DLD.Items.Add("Все магазины");
                var unique = filshops.Select(s => s.name).Distinct().ToList();
                foreach (string n in unique)
                {
                    comboBoxFilter_DLD.Items.Add(n);
                }
                comboBoxFilter_DLD.SelectedIndex = 0;
            }
        }

        private void buttonFind_Click(object sender, EventArgs e)
        {
            string searchText = textBoxFind_DLD.Text.Trim();
            if (string.IsNullOrEmpty(searchText)) return;

            foreach (DataGridViewRow row in dataGridViewSort_DLD.Rows)
            {
                foreach (DataGridViewCell cell in row.Cells)
                {
                    cell.Style.BackColor = Color.White;
                }
            }
            foreach (DataGridViewRow row in dataGridViewOutput_DLD.Rows)
            {
                foreach (DataGridViewCell cell in row.Cells)
                {
                    cell.Style.BackColor = Color.White;
                }
            }

            int matchCount = 0;
            bool isFirst = true;
            bool found = false;
            int selectedCol = comboBoxFind_DLD.SelectedIndex;

            foreach (DataGridViewRow row in dataGridViewSort_DLD.Rows)
            {
                if (row.IsNewRow) continue;

                for (int j = 0; j < row.Cells.Count; j++)
                {
                    if (selectedCol > 0 && j != selectedCol - 1) continue;

                    var cell = row.Cells[j];
                    if (cell.Value != null && cell.Value.ToString().Contains(searchText, StringComparison.OrdinalIgnoreCase))
                    {
                        cell.Style.BackColor = Color.LightYellow;
                        matchCount++;
                        found = true;

                        if (isFirst)
                        {
                            dataGridViewSort_DLD.CurrentCell = cell;
                            isFirst = false;
                        }
                    }
                }
            }
            foreach (DataGridViewRow row in dataGridViewOutput_DLD.Rows)
            {
                if (row.IsNewRow) continue;

                for (int j = 0; j < row.Cells.Count; j++)
                {
                    if (selectedCol > 0 && j != selectedCol - 1) continue;

                    var cell = row.Cells[j];
                    if (cell.Value != null && cell.Value.ToString().Contains(searchText, StringComparison.OrdinalIgnoreCase))
                    {
                        cell.Style.BackColor = Color.LightYellow;
                        found = true;

                        if (isFirst)
                        {
                            dataGridViewOutput_DLD.CurrentCell = cell;
                            isFirst = false;
                        }
                    }
                }
            }
            labelSearchResult_DLD.Text = $"Совпадения: {matchCount}";

            if (found == false)
            {
                MessageBox.Show("По вашему запросу ничего не найдено.", "Поиск", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void buttonSortInfo_DLD_Click(object sender, EventArgs e)
        {
            MessageBox.Show("В данном окне вы можете отсортировать или отфильтровать файл различными способами и посмотреть краткую статистику его данных. Также, вы можете сохранить изменения в новый файл." + Environment.NewLine + Environment.NewLine +
                "Инструкция:" + Environment.NewLine +
                "> Выбираете файл для изменения кнопкой \"Выбрать файл\". " + Environment.NewLine +
                "> Выбираете способ отсортировки файла под кнопкой \"Отсортировать\" " + Environment.NewLine +
                "> Сортируете файл кнопкой \"Отсортировать\". " + Environment.NewLine +
                "> Выбираете способ фильтрации под кнопкой \"Отфильтровать\" " + Environment.NewLine +
                "> Фильтруете файкл кнопкой \"Отфильтровать\". ", "Инструкция", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void dataGridViewSort_DLD_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {
            if (dataGridViewSort_DLD.Rows[e.RowIndex].IsNewRow) return;

            string columnName = dataGridViewSort_DLD.Columns[e.ColumnIndex].Name;
            string newValue = e.FormattedValue?.ToString().Trim() ?? "";

            if (newValue.Contains(";"))
            {
                MessageBox.Show("Использование символа «;» запрещено!", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                e.Cancel = true; 
                return;
            }
            if (columnName == "num")
            {
                if (!int.TryParse(newValue, out int num) || num <= 0)
                {
                    MessageBox.Show("Номер должен быть положительным целым числом.", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    e.Cancel = true;
                }
            }
            else if (columnName == "name")
            {
                if (string.IsNullOrEmpty(newValue) || !newValue.Any(char.IsLetter))
                {
                    MessageBox.Show("Поле «Название» должно быть текстом.", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    e.Cancel = true;
                }
            }
            else if (columnName == "address" || columnName == "phone")
            {
                if (string.IsNullOrEmpty(newValue))
                {
                    MessageBox.Show("Это поле не может быть пустым!", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    e.Cancel = true;
                }
            }
            else if (columnName == "money")
            {
                if (!double.TryParse(newValue, out double money) || money < 0)
                {
                    MessageBox.Show("Поле «Выручка» должно содержать корректное число!", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    e.Cancel = true;
                }
            }
            UpdateChart();
            textBoxAmount_DLD.Text = "Кол-во: " + ds.CountShops(shop.ToList()).ToString();
            textBoxSum_DLD.Text = "Сумма: " + ds.SumShops(shop.ToList()).ToString() + " руб.";
            textBoxAvg_DLD.Text = "Среднее: " + Math.Round(ds.AverageShops(shop.ToList()), 3).ToString() + " руб.";
            textBoxMin_DLD.Text = "Мин: " + ds.MinShops(shop.ToList()).ToString() + " руб.";
            textBoxMax_DLD.Text = "Макс: " + ds.MaxShops(shop.ToList()).ToString() + " руб.";

        }

    }
}

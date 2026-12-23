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
                var unique = filshops.Skip(1).Select(s => s.name).Distinct().ToList();
                foreach (string n in unique)
                {
                    comboBoxFilter_DLD.Items.Add(n);
                }
                comboBoxFilter_DLD.SelectedIndex = 0;

                dataGridViewSort_DLD.DataSource = shop;
                dataGridViewSort_DLD.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                comboBoxSort_DLD.Enabled = true;
                comboBoxFilter_DLD.Enabled = true;
                buttonSaveFile_DLD.Enabled = true;

                textBoxAmount_DLD.Text = "Кол-во: " + ds.CountShops(shop.ToList()).ToString();
                textBoxSum_DLD.Text = "Сумма: " + ds.SumShops (shop.ToList()).ToString() + " руб.";
                textBoxAvg_DLD.Text = "Среднее: " + ds.AverageShops(shop.ToList()).ToString() + " руб.";
                textBoxMin_DLD.Text = "Мин: " + ds.MinShops(shop.ToList()).ToString() + " руб.";
                textBoxMax_DLD.Text = "Макс: " + ds.MaxShops(shop.ToList()).ToString() + " руб.";


                chartSort_DLD.Series[0].Points.Clear();
                this.chartSort_DLD.ChartAreas[0].AxisX.Title = "Сеть магазинов";
                this.chartSort_DLD.ChartAreas[0].AxisY.Title = "Выручка";
                this.chartSort_DLD.ChartAreas[0].AxisX.Interval = 1;
                chartSort_DLD.Series[0].IsXValueIndexed = true;


                Dictionary<string, double> momey = shop.GroupBy(s => s.name)
                    .ToDictionary(group => group.Key,
                    group => group.Sum(s => double.TryParse(s.money, out double m) ? m : 0));
                foreach (var i in momey)
                {
                    chartSort_DLD.Series[0].Points.AddXY(i.Key, i.Value);
                }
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
                shop = new BindingList<Shop>(filshops.ToList());
                dataGridViewSort_DLD.DataSource = shop;
                textBoxAmount_DLD.Text = "Кол-во: " + ds.CountShops(shop.ToList()).ToString();
                textBoxSum_DLD.Text = "Сумма: " + ds.SumShops(shop.ToList()).ToString() + " руб.";
                textBoxAvg_DLD.Text = "Среднее: " + ds.AverageShops(shop.ToList()).ToString() + " руб.";
                textBoxMin_DLD.Text = "Мин: " + ds.MinShops(shop.ToList()).ToString() + " руб.";
                textBoxMax_DLD.Text = "Макс: " + ds.MaxShops(shop.ToList()).ToString() + " руб.";
                return;
            }
            string selname = comboBoxFilter_DLD.SelectedItem.ToString();
            List<Shop> filteredshop = new List<Shop>();
            filteredshop.Add(filshops[0]);
            for (int i = 1; i < filshops.Count; i++ )
            {
                if (filshops[i].name == selname)
                {
                    filteredshop.Add(filshops[i]);
                }
                textBoxAmount_DLD.Text = "Кол-во: " + ds.CountShops(filteredshop.ToList()).ToString();
                textBoxSum_DLD.Text = "Сумма: " + ds.SumShops(filteredshop.ToList()).ToString() + " руб.";
                textBoxAvg_DLD.Text = "Среднее: " + Math.Round(ds.AverageShops(filteredshop.ToList()), 3).ToString() + " руб.";
                textBoxMin_DLD.Text = "Мин: " + ds.MinShops(filteredshop.ToList()).ToString() + " руб.";
                textBoxMax_DLD.Text = "Макс: " + ds.MaxShops(filteredshop.ToList()).ToString() + " руб.";
            }
            shop = new BindingList<Shop>(filteredshop);
            dataGridViewSort_DLD.DataSource = shop;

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

                }
            }
            catch
            {
                MessageBox.Show("Файл не сохранен, так как файл с таким же именем используется другой программой. Закройте программу.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


        }

        private void buttonFind_Click(object sender, EventArgs e)
        {
            string search = textBoxFind_DLD.Text.Trim();
            if (string.IsNullOrEmpty(search)) return;
            dataGridViewSort_DLD.ClearSelection();
            bool found = false;
            foreach (DataGridViewRow row in dataGridViewSort_DLD.Rows)
            {
                if (row.IsNewRow) continue;
                foreach (DataGridViewCell cell in row.Cells)
                {
                    if ((cell.Value != null) && (cell.Value.ToString().Contains(search, StringComparison.OrdinalIgnoreCase)))
                    {
                        cell.Selected = true;
                        if (!found)
                        {
                            dataGridViewSort_DLD.CurrentCell = cell;
                            found = true;
                        }

                    }

                }
            }
            if (!found)
            {
                MessageBox.Show("Ничего не найдено.", "Поиск", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
    }
}

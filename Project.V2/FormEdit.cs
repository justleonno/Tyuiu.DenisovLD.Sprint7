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
    public partial class FormEdit : Form
    {
        public FormEdit()
        {
            InitializeComponent();
        }

        private void dataGridViewEdit_DLD_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }


        static string openfilepath;
        DataService ds = new DataService();

        BindingList<Shop> shop;


        private void buttonOpenFile_DLD_Click(object sender, EventArgs e)
        {
            try
            {
                openFileDialogEdit_DLD.ShowDialog();
                openfilepath = openFileDialogEdit_DLD.FileName;
                shop = new BindingList<Shop>(ds.LoadFromFile(openfilepath));

                dataGridViewEdit_DLD.DataSource = shop;
                dataGridViewEdit_DLD.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

                buttonSaveOld_DLD.Enabled = true;
                buttonSaveNew_DLD.Enabled = true;
                buttonAddRow_DLD.Enabled = true;
                buttonRemoveRow_DLD.Enabled = true;
            }
            catch
            {
                MessageBox.Show("Не был выбран файл или файл используется другой программой.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
        private void buttonAddRow_Click(object sender, EventArgs e)
        {
            int inindex = 0;
            if (dataGridViewEdit_DLD.CurrentCell != null)
            {
                inindex = dataGridViewEdit_DLD.CurrentCell.RowIndex + 1;
            }
            else
            {
                inindex = shop.Count;
            }
            if (inindex > shop.Count)
            {
                inindex = shop.Count;
            }
            shop.Insert(inindex, new Shop());
        }
        private void buttonRemoveRow_Click(object sender, EventArgs e)
        {
            int inindex = 0;
            if (dataGridViewEdit_DLD.CurrentCell != null)
            {
                int rowindex = dataGridViewEdit_DLD.CurrentCell.RowIndex;
                if (rowindex >= 0 && rowindex < shop.Count)
                {
                    shop.RemoveAt(rowindex);
                }
            }
        }
        private void buttonSaveOld_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Вы уверены, что хотите перезаписать исходный файл? Данное действие будет невозможно отменить.", "Перезаписать файл",  MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                try
                {
                    int rows = dataGridViewEdit_DLD.RowCount;
                    int cols = dataGridViewEdit_DLD.ColumnCount;
                    string str = "";
                    File.WriteAllText(openfilepath, "");
                    for (int i = 0; i < rows; i++)
                    {
                        for (int j = 0; j < cols; j++)
                        {
                            if (j != cols - 1)
                            {
                                str = str + dataGridViewEdit_DLD.Rows[i].Cells[j].Value + ";";
                            }
                            else
                            {
                                str = str + dataGridViewEdit_DLD.Rows[i].Cells[j].Value;
                            }
                        }
                        File.AppendAllText(openfilepath, str + Environment.NewLine, Encoding.UTF8);
                        str = "";

                        List<Shop> shopout;
                        shopout = ds.LoadFromFile(openfilepath);

                        dataGridViewOutput_DLD.DataSource = shopout;
                        dataGridViewOutput_DLD.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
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
                dataGridViewEdit_DLD.EndEdit();

                saveFileDialogEdit_DLD.FileName = "NewEditedFile_Sprint7";
                saveFileDialogEdit_DLD.InitialDirectory = Directory.GetCurrentDirectory();
                saveFileDialogEdit_DLD.Filter = "CSV файлы (*.csv)|*.csv|Все файлы|*.*";
                saveFileDialogEdit_DLD.AddExtension = true;

                if (saveFileDialogEdit_DLD.ShowDialog() != DialogResult.OK)
                {
                    return;
                }

                string savefilepath = saveFileDialogEdit_DLD.FileName;
                FileInfo fileinfo = new FileInfo(savefilepath);
                bool fexists = fileinfo.Exists;

                if (fexists) { File.Delete(savefilepath); }

                int rows = dataGridViewEdit_DLD.RowCount;
                int cols = dataGridViewEdit_DLD.ColumnCount;
                string str = "";

                for (int i = 0; i < rows; i++)
                {
                    for (int j = 0; j < cols; j++)
                    {
                        if (j != cols - 1)
                        {
                            str = str + dataGridViewEdit_DLD.Rows[i].Cells[j].Value + ";";
                        }
                        else
                        {
                            str = str + dataGridViewEdit_DLD.Rows[i].Cells[j].Value;
                        }
                    }
                    File.AppendAllText(savefilepath, str + Environment.NewLine, Encoding.UTF8);
                    str = "";

                    List<Shop> shopout;
                    shopout = ds.LoadFromFile(savefilepath);

                    dataGridViewOutput_DLD.DataSource = shopout;
                    dataGridViewOutput_DLD.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

                }
            }
            catch
            {
                MessageBox.Show("Файл не сохранен, так как файл с таким же именем используется другой программой. Закройте программу.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            
        }
        private void buttonEditAbout_DLD_Click(object sender, EventArgs e)
        {
            MessageBox.Show("В данном окне вы можете изменить данные выбранного файла и сохранить в изменения в исходный или новый файл." + Environment.NewLine + Environment.NewLine +
                "Инструкция: " + Environment.NewLine +
                "> Выбираете файл для изменения кнопкой \"Выбрать файл\". " + Environment.NewLine +
                "> Редактируете необходимые данные в левом нижнем окне. " + Environment.NewLine +
                "> Кнопками \"Сохранить\" и \"Сохранить как...\" непосредственно сохраняете файл. ", "Инструкция", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }


        private void buttonFind_Click(object sender, EventArgs e)
        {
            string search = textBoxFind_DLD.Text.Trim();
            if (string.IsNullOrEmpty(search)) return;
            dataGridViewEdit_DLD.ClearSelection();
            bool found = false;
            foreach (DataGridViewRow row in dataGridViewEdit_DLD.Rows)
            {
                if (row.IsNewRow) continue;
                foreach (DataGridViewCell cell in row.Cells)
                {
                    if ((cell.Value != null) && (cell.Value.ToString().Contains(search, StringComparison.OrdinalIgnoreCase)))
                    {
                        cell.Selected = true;
                        if (!found)
                        {
                            dataGridViewEdit_DLD.CurrentCell = cell;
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
    }
}

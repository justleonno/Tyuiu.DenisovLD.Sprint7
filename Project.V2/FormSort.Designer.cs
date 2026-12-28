namespace Project.V2
{
    partial class FormSort
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormSort));
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            buttonOpenFile_DLD = new Button();
            openFileDialogSort_DLD = new OpenFileDialog();
            toolTipSort_DLD = new ToolTip(components);
            buttonSort_DLD = new Button();
            buttonSortInfo_DLD = new Button();
            buttonSaveFile_DLD = new Button();
            buttonFind_DLD = new Button();
            buttonFilter_DLD = new Button();
            textBoxSum_DLD = new TextBox();
            textBoxMax_DLD = new TextBox();
            textBoxAvg_DLD = new TextBox();
            textBoxAmount_DLD = new TextBox();
            textBoxMin_DLD = new TextBox();
            buttonSaveOld_DLD = new Button();
            radioButtonPie_DLD = new RadioButton();
            radioButtonCol_DLD = new RadioButton();
            buttonAddRow_DLD = new Button();
            buttonRemoveRow_DLD = new Button();
            saveFileDialogSort_DLD = new SaveFileDialog();
            chartSort_DLD = new System.Windows.Forms.DataVisualization.Charting.Chart();
            comboBoxSort_DLD = new ComboBox();
            splitContainerSort_DLD = new SplitContainer();
            dataGridViewSort_DLD = new DataGridView();
            dataGridViewOutput_DLD = new DataGridView();
            groupBoxSort_DLD = new GroupBox();
            textBoxFind_DLD = new TextBox();
            groupBoxStats_DLD = new GroupBox();
            comboBoxFilter_DLD = new ComboBox();
            comboBoxFind_DLD = new ComboBox();
            labelSearchResult_DLD = new Label();
            ((System.ComponentModel.ISupportInitialize)chartSort_DLD).BeginInit();
            ((System.ComponentModel.ISupportInitialize)splitContainerSort_DLD).BeginInit();
            splitContainerSort_DLD.Panel1.SuspendLayout();
            splitContainerSort_DLD.Panel2.SuspendLayout();
            splitContainerSort_DLD.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewSort_DLD).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewOutput_DLD).BeginInit();
            groupBoxStats_DLD.SuspendLayout();
            SuspendLayout();
            // 
            // buttonOpenFile_DLD
            // 
            buttonOpenFile_DLD.Image = (Image)resources.GetObject("buttonOpenFile_DLD.Image");
            buttonOpenFile_DLD.Location = new Point(12, 12);
            buttonOpenFile_DLD.Name = "buttonOpenFile_DLD";
            buttonOpenFile_DLD.Size = new Size(60, 60);
            buttonOpenFile_DLD.TabIndex = 0;
            toolTipSort_DLD.SetToolTip(buttonOpenFile_DLD, "Выбрать файл\r\nОткрыть файл для редактирования\r\n");
            buttonOpenFile_DLD.UseVisualStyleBackColor = true;
            buttonOpenFile_DLD.Click += buttonOpenFile_DLD_Click;
            // 
            // openFileDialogSort_DLD
            // 
            openFileDialogSort_DLD.FileName = "openFileDialogSort_DLD";
            // 
            // toolTipSort_DLD
            // 
            toolTipSort_DLD.AutomaticDelay = 300;
            toolTipSort_DLD.IsBalloon = true;
            // 
            // buttonSort_DLD
            // 
            buttonSort_DLD.Enabled = false;
            buttonSort_DLD.ImageAlign = ContentAlignment.MiddleLeft;
            buttonSort_DLD.Location = new Point(342, 13);
            buttonSort_DLD.Name = "buttonSort_DLD";
            buttonSort_DLD.Size = new Size(155, 31);
            buttonSort_DLD.TabIndex = 4;
            buttonSort_DLD.Text = "Отсортировать";
            toolTipSort_DLD.SetToolTip(buttonSort_DLD, "Отсортировать таблицу\r\nОтсортирует таблицу по выбранному сценарию\r\n");
            buttonSort_DLD.UseVisualStyleBackColor = true;
            buttonSort_DLD.Click += buttonSort_Click;
            // 
            // buttonSortInfo_DLD
            // 
            buttonSortInfo_DLD.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonSortInfo_DLD.Image = (Image)resources.GetObject("buttonSortInfo_DLD.Image");
            buttonSortInfo_DLD.Location = new Point(1062, 12);
            buttonSortInfo_DLD.Name = "buttonSortInfo_DLD";
            buttonSortInfo_DLD.Size = new Size(60, 60);
            buttonSortInfo_DLD.TabIndex = 5;
            toolTipSort_DLD.SetToolTip(buttonSortInfo_DLD, "Инструкция");
            buttonSortInfo_DLD.UseVisualStyleBackColor = true;
            buttonSortInfo_DLD.Click += buttonSortInfo_DLD_Click;
            // 
            // buttonSaveFile_DLD
            // 
            buttonSaveFile_DLD.Enabled = false;
            buttonSaveFile_DLD.Image = (Image)resources.GetObject("buttonSaveFile_DLD.Image");
            buttonSaveFile_DLD.Location = new Point(144, 13);
            buttonSaveFile_DLD.Name = "buttonSaveFile_DLD";
            buttonSaveFile_DLD.Size = new Size(60, 60);
            buttonSaveFile_DLD.TabIndex = 8;
            toolTipSort_DLD.SetToolTip(buttonSaveFile_DLD, "Сохранить в новый файл\r\nСохраняет изменения в новый файл с новым именем в формате .csv\r\n");
            buttonSaveFile_DLD.UseVisualStyleBackColor = true;
            buttonSaveFile_DLD.Click += buttonSaveNew_Click;
            // 
            // buttonFind_DLD
            // 
            buttonFind_DLD.Image = (Image)resources.GetObject("buttonFind_DLD.Image");
            buttonFind_DLD.Location = new Point(666, 12);
            buttonFind_DLD.Name = "buttonFind_DLD";
            buttonFind_DLD.Size = new Size(60, 60);
            buttonFind_DLD.TabIndex = 9;
            toolTipSort_DLD.SetToolTip(buttonFind_DLD, "Поиск\r\nПодсвечивает в таблице элементы, содержащие введенные символы\r\n");
            buttonFind_DLD.UseVisualStyleBackColor = true;
            buttonFind_DLD.Click += buttonFind_Click;
            // 
            // buttonFilter_DLD
            // 
            buttonFilter_DLD.Enabled = false;
            buttonFilter_DLD.Location = new Point(503, 13);
            buttonFilter_DLD.Name = "buttonFilter_DLD";
            buttonFilter_DLD.Size = new Size(150, 31);
            buttonFilter_DLD.TabIndex = 14;
            buttonFilter_DLD.Text = "Отфильтровать";
            toolTipSort_DLD.SetToolTip(buttonFilter_DLD, "Отфильтровать таблицу\r\nОтфильтрует таблицу по выбранному сценарию\r\n");
            buttonFilter_DLD.UseVisualStyleBackColor = true;
            buttonFilter_DLD.Click += buttonFilter_Click;
            // 
            // textBoxSum_DLD
            // 
            textBoxSum_DLD.BackColor = SystemColors.Control;
            textBoxSum_DLD.BorderStyle = BorderStyle.None;
            textBoxSum_DLD.Location = new Point(101, 22);
            textBoxSum_DLD.Name = "textBoxSum_DLD";
            textBoxSum_DLD.Size = new Size(137, 16);
            textBoxSum_DLD.TabIndex = 4;
            toolTipSort_DLD.SetToolTip(textBoxSum_DLD, "Сумма выручки магазинов");
            // 
            // textBoxMax_DLD
            // 
            textBoxMax_DLD.BorderStyle = BorderStyle.None;
            textBoxMax_DLD.Location = new Point(578, 22);
            textBoxMax_DLD.Name = "textBoxMax_DLD";
            textBoxMax_DLD.ReadOnly = true;
            textBoxMax_DLD.Size = new Size(130, 16);
            textBoxMax_DLD.TabIndex = 1;
            toolTipSort_DLD.SetToolTip(textBoxMax_DLD, "Наибольшая выручка");
            // 
            // textBoxAvg_DLD
            // 
            textBoxAvg_DLD.BorderStyle = BorderStyle.None;
            textBoxAvg_DLD.Location = new Point(244, 22);
            textBoxAvg_DLD.Name = "textBoxAvg_DLD";
            textBoxAvg_DLD.ReadOnly = true;
            textBoxAvg_DLD.Size = new Size(201, 16);
            textBoxAvg_DLD.TabIndex = 2;
            toolTipSort_DLD.SetToolTip(textBoxAvg_DLD, "Средняя выручка");
            // 
            // textBoxAmount_DLD
            // 
            textBoxAmount_DLD.BorderStyle = BorderStyle.None;
            textBoxAmount_DLD.Location = new Point(6, 22);
            textBoxAmount_DLD.Name = "textBoxAmount_DLD";
            textBoxAmount_DLD.ReadOnly = true;
            textBoxAmount_DLD.Size = new Size(89, 16);
            textBoxAmount_DLD.TabIndex = 0;
            toolTipSort_DLD.SetToolTip(textBoxAmount_DLD, "Общее количество магазинов");
            // 
            // textBoxMin_DLD
            // 
            textBoxMin_DLD.BorderStyle = BorderStyle.None;
            textBoxMin_DLD.Location = new Point(452, 22);
            textBoxMin_DLD.Name = "textBoxMin_DLD";
            textBoxMin_DLD.ReadOnly = true;
            textBoxMin_DLD.Size = new Size(120, 16);
            textBoxMin_DLD.TabIndex = 3;
            toolTipSort_DLD.SetToolTip(textBoxMin_DLD, "Наименьшая выручка");
            // 
            // buttonSaveOld_DLD
            // 
            buttonSaveOld_DLD.Enabled = false;
            buttonSaveOld_DLD.Image = (Image)resources.GetObject("buttonSaveOld_DLD.Image");
            buttonSaveOld_DLD.Location = new Point(78, 13);
            buttonSaveOld_DLD.Name = "buttonSaveOld_DLD";
            buttonSaveOld_DLD.Size = new Size(60, 60);
            buttonSaveOld_DLD.TabIndex = 16;
            toolTipSort_DLD.SetToolTip(buttonSaveOld_DLD, "Сохранить\r\nСохраняет изменения в исходный файл\r\n");
            buttonSaveOld_DLD.UseVisualStyleBackColor = true;
            buttonSaveOld_DLD.Click += buttonSaveOld_Click;
            // 
            // radioButtonPie_DLD
            // 
            radioButtonPie_DLD.AutoSize = true;
            radioButtonPie_DLD.Enabled = false;
            radioButtonPie_DLD.Location = new Point(732, 106);
            radioButtonPie_DLD.Name = "radioButtonPie_DLD";
            radioButtonPie_DLD.Size = new Size(139, 19);
            radioButtonPie_DLD.TabIndex = 3;
            radioButtonPie_DLD.Text = "Круговая диаграмма";
            toolTipSort_DLD.SetToolTip(radioButtonPie_DLD, "Круговая диаграмма\r\nСделать вид диаграммы \"Круговая диаграмма\"");
            radioButtonPie_DLD.UseVisualStyleBackColor = true;
            radioButtonPie_DLD.CheckedChanged += radioButtonPie_DLD_CheckedChanged;
            // 
            // radioButtonCol_DLD
            // 
            radioButtonCol_DLD.AutoSize = true;
            radioButtonCol_DLD.Checked = true;
            radioButtonCol_DLD.Enabled = false;
            radioButtonCol_DLD.Location = new Point(732, 88);
            radioButtonCol_DLD.Name = "radioButtonCol_DLD";
            radioButtonCol_DLD.Size = new Size(98, 19);
            radioButtonCol_DLD.TabIndex = 2;
            radioButtonCol_DLD.TabStop = true;
            radioButtonCol_DLD.Text = "Гистограмма";
            toolTipSort_DLD.SetToolTip(radioButtonCol_DLD, "Гистрограмма\r\nСделать вид диаграммы \"Гистограмма\"");
            radioButtonCol_DLD.UseVisualStyleBackColor = true;
            // 
            // buttonAddRow_DLD
            // 
            buttonAddRow_DLD.Enabled = false;
            buttonAddRow_DLD.Image = (Image)resources.GetObject("buttonAddRow_DLD.Image");
            buttonAddRow_DLD.Location = new Point(210, 13);
            buttonAddRow_DLD.Name = "buttonAddRow_DLD";
            buttonAddRow_DLD.Size = new Size(60, 60);
            buttonAddRow_DLD.TabIndex = 17;
            toolTipSort_DLD.SetToolTip(buttonAddRow_DLD, "Добавить новую строку");
            buttonAddRow_DLD.UseVisualStyleBackColor = true;
            buttonAddRow_DLD.Click += buttonAddRow_Click;
            // 
            // buttonRemoveRow_DLD
            // 
            buttonRemoveRow_DLD.Enabled = false;
            buttonRemoveRow_DLD.Image = (Image)resources.GetObject("buttonRemoveRow_DLD.Image");
            buttonRemoveRow_DLD.Location = new Point(276, 13);
            buttonRemoveRow_DLD.Name = "buttonRemoveRow_DLD";
            buttonRemoveRow_DLD.Size = new Size(60, 60);
            buttonRemoveRow_DLD.TabIndex = 13;
            toolTipSort_DLD.SetToolTip(buttonRemoveRow_DLD, "Удалить выбранную строку\r\n(данное действие нельзя будет отменить)\r\n");
            buttonRemoveRow_DLD.UseVisualStyleBackColor = true;
            buttonRemoveRow_DLD.Click += buttonRemoveRow_Click;
            // 
            // saveFileDialogSort_DLD
            // 
            saveFileDialogSort_DLD.FileName = "saveFileDialogSort_DLD";
            // 
            // chartSort_DLD
            // 
            chartArea1.Name = "ChartArea1";
            chartSort_DLD.ChartAreas.Add(chartArea1);
            chartSort_DLD.Dock = DockStyle.Bottom;
            legend1.Name = "Legend1";
            chartSort_DLD.Legends.Add(legend1);
            chartSort_DLD.Location = new Point(0, 493);
            chartSort_DLD.Name = "chartSort_DLD";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Выручка";
            chartSort_DLD.Series.Add(series1);
            chartSort_DLD.Size = new Size(1134, 293);
            chartSort_DLD.TabIndex = 2;
            chartSort_DLD.Text = "График выручки";
            // 
            // comboBoxSort_DLD
            // 
            comboBoxSort_DLD.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxSort_DLD.Enabled = false;
            comboBoxSort_DLD.FormattingEnabled = true;
            comboBoxSort_DLD.Items.AddRange(new object[] { "По номеру ", "По названию А-Я", "По названию Я-А", "По выручке МИН-МАКС", "По выручке МАКС-МИН" });
            comboBoxSort_DLD.Location = new Point(342, 50);
            comboBoxSort_DLD.Name = "comboBoxSort_DLD";
            comboBoxSort_DLD.Size = new Size(155, 23);
            comboBoxSort_DLD.TabIndex = 3;
            comboBoxSort_DLD.SelectedIndexChanged += comboBoxSort_DLD_SelectedIndexChanged;
            // 
            // splitContainerSort_DLD
            // 
            splitContainerSort_DLD.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            splitContainerSort_DLD.Location = new Point(12, 149);
            splitContainerSort_DLD.Name = "splitContainerSort_DLD";
            // 
            // splitContainerSort_DLD.Panel1
            // 
            splitContainerSort_DLD.Panel1.Controls.Add(dataGridViewSort_DLD);
            // 
            // splitContainerSort_DLD.Panel2
            // 
            splitContainerSort_DLD.Panel2.Controls.Add(dataGridViewOutput_DLD);
            splitContainerSort_DLD.Size = new Size(1110, 338);
            splitContainerSort_DLD.SplitterDistance = 615;
            splitContainerSort_DLD.TabIndex = 6;
            // 
            // dataGridViewSort_DLD
            // 
            dataGridViewSort_DLD.AllowUserToAddRows = false;
            dataGridViewSort_DLD.AllowUserToDeleteRows = false;
            dataGridViewSort_DLD.AllowUserToResizeColumns = false;
            dataGridViewSort_DLD.AllowUserToResizeRows = false;
            dataGridViewSort_DLD.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewSort_DLD.Dock = DockStyle.Fill;
            dataGridViewSort_DLD.Location = new Point(0, 0);
            dataGridViewSort_DLD.Name = "dataGridViewSort_DLD";
            dataGridViewSort_DLD.RowHeadersVisible = false;
            dataGridViewSort_DLD.Size = new Size(615, 338);
            dataGridViewSort_DLD.TabIndex = 1;
            dataGridViewSort_DLD.CellValidating += dataGridViewSort_DLD_CellValidating;
            // 
            // dataGridViewOutput_DLD
            // 
            dataGridViewOutput_DLD.AllowUserToResizeColumns = false;
            dataGridViewOutput_DLD.AllowUserToResizeRows = false;
            dataGridViewOutput_DLD.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewOutput_DLD.Dock = DockStyle.Fill;
            dataGridViewOutput_DLD.Location = new Point(0, 0);
            dataGridViewOutput_DLD.Name = "dataGridViewOutput_DLD";
            dataGridViewOutput_DLD.ReadOnly = true;
            dataGridViewOutput_DLD.RowHeadersVisible = false;
            dataGridViewOutput_DLD.Size = new Size(491, 338);
            dataGridViewOutput_DLD.TabIndex = 17;
            // 
            // groupBoxSort_DLD
            // 
            groupBoxSort_DLD.Location = new Point(12, 131);
            groupBoxSort_DLD.Name = "groupBoxSort_DLD";
            groupBoxSort_DLD.Size = new Size(957, 51);
            groupBoxSort_DLD.TabIndex = 7;
            groupBoxSort_DLD.TabStop = false;
            groupBoxSort_DLD.Text = "Таблица";
            // 
            // textBoxFind_DLD
            // 
            textBoxFind_DLD.Location = new Point(732, 43);
            textBoxFind_DLD.Name = "textBoxFind_DLD";
            textBoxFind_DLD.Size = new Size(154, 23);
            textBoxFind_DLD.TabIndex = 12;
            // 
            // groupBoxStats_DLD
            // 
            groupBoxStats_DLD.Controls.Add(textBoxSum_DLD);
            groupBoxStats_DLD.Controls.Add(textBoxMax_DLD);
            groupBoxStats_DLD.Controls.Add(textBoxAvg_DLD);
            groupBoxStats_DLD.Controls.Add(textBoxAmount_DLD);
            groupBoxStats_DLD.Controls.Add(textBoxMin_DLD);
            groupBoxStats_DLD.Location = new Point(12, 78);
            groupBoxStats_DLD.Name = "groupBoxStats_DLD";
            groupBoxStats_DLD.Size = new Size(714, 47);
            groupBoxStats_DLD.TabIndex = 13;
            groupBoxStats_DLD.TabStop = false;
            groupBoxStats_DLD.Text = "Статистика";
            // 
            // comboBoxFilter_DLD
            // 
            comboBoxFilter_DLD.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxFilter_DLD.Enabled = false;
            comboBoxFilter_DLD.FormattingEnabled = true;
            comboBoxFilter_DLD.Location = new Point(503, 50);
            comboBoxFilter_DLD.Name = "comboBoxFilter_DLD";
            comboBoxFilter_DLD.Size = new Size(150, 23);
            comboBoxFilter_DLD.TabIndex = 15;
            comboBoxFilter_DLD.SelectedIndexChanged += comboBoxFilter_DLD_SelectedIndexChanged;
            // 
            // comboBoxFind_DLD
            // 
            comboBoxFind_DLD.BackColor = SystemColors.Window;
            comboBoxFind_DLD.Cursor = Cursors.IBeam;
            comboBoxFind_DLD.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxFind_DLD.FormattingEnabled = true;
            comboBoxFind_DLD.Items.AddRange(new object[] { "Везде", "По номеру", "По названию", "По адресу", "По телефону", "По выручке" });
            comboBoxFind_DLD.Location = new Point(732, 14);
            comboBoxFind_DLD.Name = "comboBoxFind_DLD";
            comboBoxFind_DLD.Size = new Size(154, 23);
            comboBoxFind_DLD.TabIndex = 18;
            // 
            // labelSearchResult_DLD
            // 
            labelSearchResult_DLD.AutoSize = true;
            labelSearchResult_DLD.Location = new Point(892, 17);
            labelSearchResult_DLD.Name = "labelSearchResult_DLD";
            labelSearchResult_DLD.Size = new Size(51, 15);
            labelSearchResult_DLD.TabIndex = 19;
            labelSearchResult_DLD.Text = "Поиск...";
            // 
            // FormSort
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1134, 786);
            Controls.Add(labelSearchResult_DLD);
            Controls.Add(comboBoxFind_DLD);
            Controls.Add(radioButtonPie_DLD);
            Controls.Add(buttonRemoveRow_DLD);
            Controls.Add(radioButtonCol_DLD);
            Controls.Add(buttonAddRow_DLD);
            Controls.Add(buttonSaveOld_DLD);
            Controls.Add(comboBoxFilter_DLD);
            Controls.Add(chartSort_DLD);
            Controls.Add(buttonFilter_DLD);
            Controls.Add(groupBoxStats_DLD);
            Controls.Add(textBoxFind_DLD);
            Controls.Add(buttonFind_DLD);
            Controls.Add(buttonSaveFile_DLD);
            Controls.Add(splitContainerSort_DLD);
            Controls.Add(buttonSortInfo_DLD);
            Controls.Add(buttonSort_DLD);
            Controls.Add(comboBoxSort_DLD);
            Controls.Add(buttonOpenFile_DLD);
            Controls.Add(groupBoxSort_DLD);
            MinimumSize = new Size(1100, 700);
            Name = "FormSort";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Сеть магазинов: Сортировка";
            ((System.ComponentModel.ISupportInitialize)chartSort_DLD).EndInit();
            splitContainerSort_DLD.Panel1.ResumeLayout(false);
            splitContainerSort_DLD.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainerSort_DLD).EndInit();
            splitContainerSort_DLD.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewSort_DLD).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewOutput_DLD).EndInit();
            groupBoxStats_DLD.ResumeLayout(false);
            groupBoxStats_DLD.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button buttonOpenFile_DLD;
        private OpenFileDialog openFileDialogSort_DLD;
        private ToolTip toolTipSort_DLD;
        private SaveFileDialog saveFileDialogSort_DLD;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartSort_DLD;
        private ComboBox comboBoxSort_DLD;
        private Button buttonSort_DLD;
        private Button buttonSortInfo_DLD;
        private SplitContainer splitContainerSort_DLD;
        private DataGridView dataGridViewSort_DLD;
        private GroupBox groupBoxSort_DLD;
        private Button buttonSaveFile_DLD;
        private Button buttonFind_DLD;
        private TextBox textBoxFind_DLD;
        private GroupBox groupBoxStats_DLD;
        private TextBox textBoxSum_DLD;
        private TextBox textBoxAmount_DLD;
        private TextBox textBoxMax_DLD;
        private TextBox textBoxAvg_DLD;
        private TextBox textBoxMin_DLD;
        private Button buttonFilter_DLD;
        private ComboBox comboBoxFilter_DLD;
        private Button buttonSaveOld_DLD;
        private DataGridView dataGridViewOutput_DLD;
        private Button buttonAddRow_DLD;
        private Button buttonRemoveRow_DLD;
        private RadioButton radioButtonPie_DLD;
        private RadioButton radioButtonCol_DLD;
        private ComboBox comboBoxFind_DLD;
        private Label labelSearchResult_DLD;
    }
}
namespace Project.V2
{
    partial class FormEdit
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormEdit));
            dataGridViewEdit_DLD = new DataGridView();
            dataGridViewOutput_DLD = new DataGridView();
            splitContainerEdit_DLD = new SplitContainer();
            openFileDialogEdit_DLD = new OpenFileDialog();
            saveFileDialogEdit_DLD = new SaveFileDialog();
            buttonOpenFile_DLD = new Button();
            buttonSaveNew_DLD = new Button();
            buttonSaveOld_DLD = new Button();
            buttonEditAbout_DLD = new Button();
            toolTipEdit_DLD = new ToolTip(components);
            buttonFind_DLD = new Button();
            buttonRemoveRow_DLD = new Button();
            buttonAddRow_DLD = new Button();
            groupBoxInOutput_DLD = new GroupBox();
            textBoxFindText_DLD = new TextBox();
            textBoxFind_DLD = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dataGridViewEdit_DLD).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewOutput_DLD).BeginInit();
            ((System.ComponentModel.ISupportInitialize)splitContainerEdit_DLD).BeginInit();
            splitContainerEdit_DLD.Panel1.SuspendLayout();
            splitContainerEdit_DLD.Panel2.SuspendLayout();
            splitContainerEdit_DLD.SuspendLayout();
            groupBoxInOutput_DLD.SuspendLayout();
            SuspendLayout();
            // 
            // dataGridViewEdit_DLD
            // 
            dataGridViewEdit_DLD.AllowUserToResizeColumns = false;
            dataGridViewEdit_DLD.AllowUserToResizeRows = false;
            dataGridViewEdit_DLD.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewEdit_DLD.ColumnHeadersVisible = false;
            dataGridViewEdit_DLD.Dock = DockStyle.Fill;
            dataGridViewEdit_DLD.Location = new Point(0, 0);
            dataGridViewEdit_DLD.Name = "dataGridViewEdit_DLD";
            dataGridViewEdit_DLD.RowHeadersVisible = false;
            dataGridViewEdit_DLD.Size = new Size(485, 378);
            dataGridViewEdit_DLD.TabIndex = 0;
            dataGridViewEdit_DLD.CellContentClick += dataGridViewEdit_DLD_CellContentClick;
            // 
            // dataGridViewOutput_DLD
            // 
            dataGridViewOutput_DLD.AllowUserToResizeColumns = false;
            dataGridViewOutput_DLD.AllowUserToResizeRows = false;
            dataGridViewOutput_DLD.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewOutput_DLD.ColumnHeadersVisible = false;
            dataGridViewOutput_DLD.Dock = DockStyle.Fill;
            dataGridViewOutput_DLD.Location = new Point(0, 0);
            dataGridViewOutput_DLD.Name = "dataGridViewOutput_DLD";
            dataGridViewOutput_DLD.RowHeadersVisible = false;
            dataGridViewOutput_DLD.Size = new Size(471, 378);
            dataGridViewOutput_DLD.TabIndex = 1;
            // 
            // splitContainerEdit_DLD
            // 
            splitContainerEdit_DLD.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            splitContainerEdit_DLD.Location = new Point(12, 96);
            splitContainerEdit_DLD.Name = "splitContainerEdit_DLD";
            // 
            // splitContainerEdit_DLD.Panel1
            // 
            splitContainerEdit_DLD.Panel1.Controls.Add(dataGridViewEdit_DLD);
            // 
            // splitContainerEdit_DLD.Panel2
            // 
            splitContainerEdit_DLD.Panel2.Controls.Add(dataGridViewOutput_DLD);
            splitContainerEdit_DLD.Size = new Size(960, 378);
            splitContainerEdit_DLD.SplitterDistance = 485;
            splitContainerEdit_DLD.TabIndex = 2;
            // 
            // openFileDialogEdit_DLD
            // 
            openFileDialogEdit_DLD.FileName = "openFileDialogEdit_DLD";
            // 
            // saveFileDialogEdit_DLD
            // 
            saveFileDialogEdit_DLD.FileName = "saveFileDialogEdit_DLD";
            // 
            // buttonOpenFile_DLD
            // 
            buttonOpenFile_DLD.Image = (Image)resources.GetObject("buttonOpenFile_DLD.Image");
            buttonOpenFile_DLD.Location = new Point(12, 12);
            buttonOpenFile_DLD.Name = "buttonOpenFile_DLD";
            buttonOpenFile_DLD.Size = new Size(150, 60);
            buttonOpenFile_DLD.TabIndex = 3;
            toolTipEdit_DLD.SetToolTip(buttonOpenFile_DLD, "Выбрать файл\r\nОткрыть файл для редактирования");
            buttonOpenFile_DLD.UseVisualStyleBackColor = true;
            buttonOpenFile_DLD.Click += buttonOpenFile_DLD_Click;
            // 
            // buttonSaveNew_DLD
            // 
            buttonSaveNew_DLD.Enabled = false;
            buttonSaveNew_DLD.Image = (Image)resources.GetObject("buttonSaveNew_DLD.Image");
            buttonSaveNew_DLD.Location = new Point(324, 12);
            buttonSaveNew_DLD.Name = "buttonSaveNew_DLD";
            buttonSaveNew_DLD.Size = new Size(150, 60);
            buttonSaveNew_DLD.TabIndex = 4;
            toolTipEdit_DLD.SetToolTip(buttonSaveNew_DLD, "Сохранить в новый файл\r\nСохраняет изменения в новый файл с новым именем в формате .csv\r\n");
            buttonSaveNew_DLD.UseVisualStyleBackColor = true;
            buttonSaveNew_DLD.Click += buttonSaveNew_Click;
            // 
            // buttonSaveOld_DLD
            // 
            buttonSaveOld_DLD.Enabled = false;
            buttonSaveOld_DLD.Image = (Image)resources.GetObject("buttonSaveOld_DLD.Image");
            buttonSaveOld_DLD.Location = new Point(168, 12);
            buttonSaveOld_DLD.Name = "buttonSaveOld_DLD";
            buttonSaveOld_DLD.Size = new Size(150, 60);
            buttonSaveOld_DLD.TabIndex = 5;
            toolTipEdit_DLD.SetToolTip(buttonSaveOld_DLD, "Сохранить в исходный файл\r\nСохраняет изменения в исходный файл");
            buttonSaveOld_DLD.UseVisualStyleBackColor = true;
            buttonSaveOld_DLD.Click += buttonSaveOld_Click;
            // 
            // buttonEditAbout_DLD
            // 
            buttonEditAbout_DLD.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonEditAbout_DLD.Image = (Image)resources.GetObject("buttonEditAbout_DLD.Image");
            buttonEditAbout_DLD.Location = new Point(912, 12);
            buttonEditAbout_DLD.Name = "buttonEditAbout_DLD";
            buttonEditAbout_DLD.Size = new Size(60, 60);
            buttonEditAbout_DLD.TabIndex = 6;
            toolTipEdit_DLD.SetToolTip(buttonEditAbout_DLD, "Инструкция");
            buttonEditAbout_DLD.UseVisualStyleBackColor = true;
            buttonEditAbout_DLD.Click += buttonEditAbout_DLD_Click;
            // 
            // toolTipEdit_DLD
            // 
            toolTipEdit_DLD.IsBalloon = true;
            // 
            // buttonFind_DLD
            // 
            buttonFind_DLD.Image = (Image)resources.GetObject("buttonFind_DLD.Image");
            buttonFind_DLD.Location = new Point(480, 12);
            buttonFind_DLD.Name = "buttonFind_DLD";
            buttonFind_DLD.Size = new Size(60, 60);
            buttonFind_DLD.TabIndex = 8;
            toolTipEdit_DLD.SetToolTip(buttonFind_DLD, "Поиск\r\nПодсвечивает в таблице элементы, содержащие введенные символы");
            buttonFind_DLD.UseVisualStyleBackColor = true;
            buttonFind_DLD.Click += buttonFind_Click;
            // 
            // buttonRemoveRow_DLD
            // 
            buttonRemoveRow_DLD.Enabled = false;
            buttonRemoveRow_DLD.Location = new Point(79, 0);
            buttonRemoveRow_DLD.Name = "buttonRemoveRow_DLD";
            buttonRemoveRow_DLD.Size = new Size(15, 15);
            buttonRemoveRow_DLD.TabIndex = 12;
            buttonRemoveRow_DLD.Text = "‾ ";
            toolTipEdit_DLD.SetToolTip(buttonRemoveRow_DLD, "Убрать строку");
            buttonRemoveRow_DLD.UseVisualStyleBackColor = true;
            buttonRemoveRow_DLD.Click += buttonRemoveRow_Click;
            // 
            // buttonAddRow_DLD
            // 
            buttonAddRow_DLD.Enabled = false;
            buttonAddRow_DLD.Location = new Point(62, 0);
            buttonAddRow_DLD.Name = "buttonAddRow_DLD";
            buttonAddRow_DLD.Size = new Size(15, 15);
            buttonAddRow_DLD.TabIndex = 11;
            buttonAddRow_DLD.Text = "⁺";
            toolTipEdit_DLD.SetToolTip(buttonAddRow_DLD, "Добавить строку");
            buttonAddRow_DLD.UseVisualStyleBackColor = true;
            buttonAddRow_DLD.Click += buttonAddRow_Click;
            // 
            // groupBoxInOutput_DLD
            // 
            groupBoxInOutput_DLD.Controls.Add(buttonRemoveRow_DLD);
            groupBoxInOutput_DLD.Controls.Add(buttonAddRow_DLD);
            groupBoxInOutput_DLD.Location = new Point(12, 78);
            groupBoxInOutput_DLD.Name = "groupBoxInOutput_DLD";
            groupBoxInOutput_DLD.Size = new Size(860, 496);
            groupBoxInOutput_DLD.TabIndex = 7;
            groupBoxInOutput_DLD.TabStop = false;
            groupBoxInOutput_DLD.Text = "Таблица";
            // 
            // textBoxFindText_DLD
            // 
            textBoxFindText_DLD.BorderStyle = BorderStyle.None;
            textBoxFindText_DLD.Location = new Point(546, 27);
            textBoxFindText_DLD.Name = "textBoxFindText_DLD";
            textBoxFindText_DLD.ReadOnly = true;
            textBoxFindText_DLD.Size = new Size(100, 16);
            textBoxFindText_DLD.TabIndex = 9;
            textBoxFindText_DLD.Text = "Поиск...";
            // 
            // textBoxFind_DLD
            // 
            textBoxFind_DLD.Location = new Point(546, 49);
            textBoxFind_DLD.Name = "textBoxFind_DLD";
            textBoxFind_DLD.Size = new Size(154, 23);
            textBoxFind_DLD.TabIndex = 10;
            // 
            // FormEdit
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(984, 486);
            Controls.Add(textBoxFind_DLD);
            Controls.Add(textBoxFindText_DLD);
            Controls.Add(buttonFind_DLD);
            Controls.Add(buttonEditAbout_DLD);
            Controls.Add(buttonSaveOld_DLD);
            Controls.Add(buttonSaveNew_DLD);
            Controls.Add(buttonOpenFile_DLD);
            Controls.Add(splitContainerEdit_DLD);
            Controls.Add(groupBoxInOutput_DLD);
            MinimumSize = new Size(825, 525);
            Name = "FormEdit";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Сеть магазинов: Редактировать файл";
            ((System.ComponentModel.ISupportInitialize)dataGridViewEdit_DLD).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewOutput_DLD).EndInit();
            splitContainerEdit_DLD.Panel1.ResumeLayout(false);
            splitContainerEdit_DLD.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainerEdit_DLD).EndInit();
            splitContainerEdit_DLD.ResumeLayout(false);
            groupBoxInOutput_DLD.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridViewEdit_DLD;
        private DataGridView dataGridViewOutput_DLD;
        private SplitContainer splitContainerEdit_DLD;
        private OpenFileDialog openFileDialogEdit_DLD;
        private SaveFileDialog saveFileDialogEdit_DLD;
        private Button buttonOpenFile_DLD;
        private Button buttonSaveNew_DLD;
        private Button buttonSaveOld_DLD;
        private Button buttonEditAbout_DLD;
        private ToolTip toolTipEdit_DLD;
        private GroupBox groupBoxInOutput_DLD;
        private Button buttonFind_DLD;
        private TextBox textBoxFindText_DLD;
        private TextBox textBoxFind_DLD;
        private Button buttonRemoveRow_DLD;
        private Button buttonAddRow_DLD;
    }
}
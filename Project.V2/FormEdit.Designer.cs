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
            ((System.ComponentModel.ISupportInitialize)dataGridViewEdit_DLD).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewOutput_DLD).BeginInit();
            ((System.ComponentModel.ISupportInitialize)splitContainerEdit_DLD).BeginInit();
            splitContainerEdit_DLD.Panel1.SuspendLayout();
            splitContainerEdit_DLD.Panel2.SuspendLayout();
            splitContainerEdit_DLD.SuspendLayout();
            SuspendLayout();
            // 
            // dataGridViewEdit_DLD
            // 
            dataGridViewEdit_DLD.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewEdit_DLD.ColumnHeadersVisible = false;
            dataGridViewEdit_DLD.Dock = DockStyle.Fill;
            dataGridViewEdit_DLD.Location = new Point(0, 0);
            dataGridViewEdit_DLD.Name = "dataGridViewEdit_DLD";
            dataGridViewEdit_DLD.RowHeadersVisible = false;
            dataGridViewEdit_DLD.Size = new Size(435, 382);
            dataGridViewEdit_DLD.TabIndex = 0;
            dataGridViewEdit_DLD.CellContentClick += dataGridViewEdit_DLD_CellContentClick;
            // 
            // dataGridViewOutput_DLD
            // 
            dataGridViewOutput_DLD.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewOutput_DLD.ColumnHeadersVisible = false;
            dataGridViewOutput_DLD.Dock = DockStyle.Fill;
            dataGridViewOutput_DLD.Location = new Point(0, 0);
            dataGridViewOutput_DLD.Name = "dataGridViewOutput_DLD";
            dataGridViewOutput_DLD.RowHeadersVisible = false;
            dataGridViewOutput_DLD.Size = new Size(421, 382);
            dataGridViewOutput_DLD.TabIndex = 1;
            // 
            // splitContainerEdit_DLD
            // 
            splitContainerEdit_DLD.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            splitContainerEdit_DLD.Location = new Point(12, 192);
            splitContainerEdit_DLD.Name = "splitContainerEdit_DLD";
            // 
            // splitContainerEdit_DLD.Panel1
            // 
            splitContainerEdit_DLD.Panel1.Controls.Add(dataGridViewEdit_DLD);
            // 
            // splitContainerEdit_DLD.Panel2
            // 
            splitContainerEdit_DLD.Panel2.Controls.Add(dataGridViewOutput_DLD);
            splitContainerEdit_DLD.Size = new Size(860, 382);
            splitContainerEdit_DLD.SplitterDistance = 435;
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
            buttonEditAbout_DLD.Location = new Point(812, 12);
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
            // FormEdit
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(884, 586);
            Controls.Add(buttonEditAbout_DLD);
            Controls.Add(buttonSaveOld_DLD);
            Controls.Add(buttonSaveNew_DLD);
            Controls.Add(buttonOpenFile_DLD);
            Controls.Add(splitContainerEdit_DLD);
            MinimumSize = new Size(900, 625);
            Name = "FormEdit";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Сеть магазинов: Редактировать файл";
            ((System.ComponentModel.ISupportInitialize)dataGridViewEdit_DLD).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewOutput_DLD).EndInit();
            splitContainerEdit_DLD.Panel1.ResumeLayout(false);
            splitContainerEdit_DLD.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainerEdit_DLD).EndInit();
            splitContainerEdit_DLD.ResumeLayout(false);
            ResumeLayout(false);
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
    }
}
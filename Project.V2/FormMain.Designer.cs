namespace Project.V2
{
    partial class FormMain
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain));
            buttonAbout_DLD = new Button();
            buttonSort_DLD = new Button();
            toolTipMain_DLD = new ToolTip(components);
            groupBoxButtons_DLD = new GroupBox();
            groupBoxButtons_DLD.SuspendLayout();
            SuspendLayout();
            // 
            // buttonAbout_DLD
            // 
            buttonAbout_DLD.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonAbout_DLD.BackColor = Color.FromArgb(128, 128, 255);
            buttonAbout_DLD.Image = (Image)resources.GetObject("buttonAbout_DLD.Image");
            buttonAbout_DLD.Location = new Point(797, 474);
            buttonAbout_DLD.Name = "buttonAbout_DLD";
            buttonAbout_DLD.Size = new Size(75, 75);
            buttonAbout_DLD.TabIndex = 1;
            toolTipMain_DLD.SetToolTip(buttonAbout_DLD, "О программе");
            buttonAbout_DLD.UseVisualStyleBackColor = false;
            buttonAbout_DLD.Click += buttonAbout_Click;
            // 
            // buttonSort_DLD
            // 
            buttonSort_DLD.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonSort_DLD.BackColor = Color.FromArgb(192, 192, 255);
            buttonSort_DLD.Location = new Point(7, 6);
            buttonSort_DLD.Name = "buttonSort_DLD";
            buttonSort_DLD.Size = new Size(350, 106);
            buttonSort_DLD.TabIndex = 2;
            buttonSort_DLD.Text = "Работа с файлом";
            toolTipMain_DLD.SetToolTip(buttonSort_DLD, "Открыть новое окно\r\nОткрывает новое окно с функционалом редактирования, сортировки и фильтрации файла.\r\n\r\n");
            buttonSort_DLD.UseVisualStyleBackColor = false;
            buttonSort_DLD.Click += buttonSort_Click;
            // 
            // toolTipMain_DLD
            // 
            toolTipMain_DLD.IsBalloon = true;
            // 
            // groupBoxButtons_DLD
            // 
            groupBoxButtons_DLD.BackgroundImageLayout = ImageLayout.None;
            groupBoxButtons_DLD.Controls.Add(buttonSort_DLD);
            groupBoxButtons_DLD.FlatStyle = FlatStyle.Flat;
            groupBoxButtons_DLD.Location = new Point(264, 184);
            groupBoxButtons_DLD.Name = "groupBoxButtons_DLD";
            groupBoxButtons_DLD.Size = new Size(363, 118);
            groupBoxButtons_DLD.TabIndex = 3;
            groupBoxButtons_DLD.TabStop = false;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(884, 561);
            Controls.Add(groupBoxButtons_DLD);
            Controls.Add(buttonAbout_DLD);
            MinimumSize = new Size(900, 600);
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Сеть магазинов: Главное Меню";
            Load += FormMain_Load;
            Resize += FormMain_Resize;
            groupBoxButtons_DLD.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private Button buttonAbout_DLD;
        private Button buttonSort_DLD;
        private ToolTip toolTipMain_DLD;
        private GroupBox groupBoxButtons_DLD;
    }
}

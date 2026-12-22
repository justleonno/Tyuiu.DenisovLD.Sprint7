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
            buttonEdit_DLD = new Button();
            buttonAbout_DLD = new Button();
            buttonHZ_DLD = new Button();
            toolTipMain_DLD = new ToolTip(components);
            SuspendLayout();
            // 
            // buttonEdit_DLD
            // 
            buttonEdit_DLD.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            buttonEdit_DLD.BackColor = Color.FromArgb(128, 255, 128);
            buttonEdit_DLD.Location = new Point(261, 160);
            buttonEdit_DLD.MaximumSize = new Size(350, 100);
            buttonEdit_DLD.MinimumSize = new Size(350, 100);
            buttonEdit_DLD.Name = "buttonEdit_DLD";
            buttonEdit_DLD.Size = new Size(350, 100);
            buttonEdit_DLD.TabIndex = 0;
            buttonEdit_DLD.Text = "Редактировать файл";
            toolTipMain_DLD.SetToolTip(buttonEdit_DLD, "Открывает окно с функционалом редактирования csv файловв\r\n");
            buttonEdit_DLD.UseVisualStyleBackColor = false;
            buttonEdit_DLD.Click += buttonEdit_Click;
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
            // buttonHZ_DLD
            // 
            buttonHZ_DLD.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonHZ_DLD.Location = new Point(730, 74);
            buttonHZ_DLD.Name = "buttonHZ_DLD";
            buttonHZ_DLD.Size = new Size(75, 23);
            buttonHZ_DLD.TabIndex = 2;
            buttonHZ_DLD.Text = "button3";
            buttonHZ_DLD.UseVisualStyleBackColor = true;
            // 
            // toolTipMain_DLD
            // 
            toolTipMain_DLD.IsBalloon = true;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(884, 561);
            Controls.Add(buttonHZ_DLD);
            Controls.Add(buttonAbout_DLD);
            Controls.Add(buttonEdit_DLD);
            MinimumSize = new Size(900, 600);
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Сеть магазинов: Главное Меню";
            Load += FormMain_Load;
            Resize += FormMain_Resize;
            ResumeLayout(false);
        }

        #endregion

        private Button buttonEdit_DLD;
        private Button buttonAbout_DLD;
        private Button buttonHZ_DLD;
        private ToolTip toolTipMain_DLD;
    }
}

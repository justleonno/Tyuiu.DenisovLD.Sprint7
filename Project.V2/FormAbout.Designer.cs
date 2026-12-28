namespace Project.V2
{
    partial class FormAbout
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormAbout));
            buttonOK_DLD = new Button();
            textBoxInfo_DLD = new TextBox();
            pictureBoxC_DLD = new PictureBox();
            pictureBoxTYUIU_DLD = new PictureBox();
            pictureBoxForms_DLD = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBoxC_DLD).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxTYUIU_DLD).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxForms_DLD).BeginInit();
            SuspendLayout();
            // 
            // buttonOK_DLD
            // 
            buttonOK_DLD.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonOK_DLD.BackColor = Color.FromArgb(128, 128, 255);
            buttonOK_DLD.ForeColor = SystemColors.ActiveCaptionText;
            buttonOK_DLD.Location = new Point(494, 307);
            buttonOK_DLD.Name = "buttonOK_DLD";
            buttonOK_DLD.Size = new Size(103, 42);
            buttonOK_DLD.TabIndex = 0;
            buttonOK_DLD.Text = "#OK";
            buttonOK_DLD.UseVisualStyleBackColor = false;
            buttonOK_DLD.Click += buttonOK_DLD_Click;
            // 
            // textBoxInfo_DLD
            // 
            textBoxInfo_DLD.Location = new Point(222, 12);
            textBoxInfo_DLD.Multiline = true;
            textBoxInfo_DLD.Name = "textBoxInfo_DLD";
            textBoxInfo_DLD.ReadOnly = true;
            textBoxInfo_DLD.Size = new Size(375, 289);
            textBoxInfo_DLD.TabIndex = 1;
            textBoxInfo_DLD.Text = resources.GetString("textBoxInfo_DLD.Text");
            // 
            // pictureBoxC_DLD
            // 
            pictureBoxC_DLD.Image = (Image)resources.GetObject("pictureBoxC_DLD.Image");
            pictureBoxC_DLD.Location = new Point(117, 202);
            pictureBoxC_DLD.Name = "pictureBoxC_DLD";
            pictureBoxC_DLD.Size = new Size(99, 99);
            pictureBoxC_DLD.TabIndex = 2;
            pictureBoxC_DLD.TabStop = false;
            // 
            // pictureBoxTYUIU_DLD
            // 
            pictureBoxTYUIU_DLD.Image = (Image)resources.GetObject("pictureBoxTYUIU_DLD.Image");
            pictureBoxTYUIU_DLD.Location = new Point(12, 12);
            pictureBoxTYUIU_DLD.Name = "pictureBoxTYUIU_DLD";
            pictureBoxTYUIU_DLD.Size = new Size(204, 172);
            pictureBoxTYUIU_DLD.TabIndex = 3;
            pictureBoxTYUIU_DLD.TabStop = false;
            // 
            // pictureBoxForms_DLD
            // 
            pictureBoxForms_DLD.Image = (Image)resources.GetObject("pictureBoxForms_DLD.Image");
            pictureBoxForms_DLD.Location = new Point(12, 202);
            pictureBoxForms_DLD.Name = "pictureBoxForms_DLD";
            pictureBoxForms_DLD.Size = new Size(104, 99);
            pictureBoxForms_DLD.TabIndex = 4;
            pictureBoxForms_DLD.TabStop = false;
            // 
            // FormAbout
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonHighlight;
            ClientSize = new Size(609, 361);
            Controls.Add(pictureBoxForms_DLD);
            Controls.Add(pictureBoxTYUIU_DLD);
            Controls.Add(pictureBoxC_DLD);
            Controls.Add(textBoxInfo_DLD);
            Controls.Add(buttonOK_DLD);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormAbout";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Сеть магазинов: О программе";
            ((System.ComponentModel.ISupportInitialize)pictureBoxC_DLD).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxTYUIU_DLD).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxForms_DLD).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }


        #endregion

        private Button buttonOK_DLD;
        private TextBox textBoxInfo_DLD;
        private PictureBox pictureBoxC_DLD;
        private PictureBox pictureBoxTYUIU_DLD;
        private PictureBox pictureBoxForms_DLD;
    }
}
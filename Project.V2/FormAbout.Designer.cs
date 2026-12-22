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
            ((System.ComponentModel.ISupportInitialize)pictureBoxC_DLD).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxTYUIU_DLD).BeginInit();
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
            buttonOK_DLD.Click += ButtonOK_DLD_Click;
            // 
            // textBoxInfo_DLD
            // 
            textBoxInfo_DLD.Location = new Point(222, 12);
            textBoxInfo_DLD.Multiline = true;
            textBoxInfo_DLD.Name = "textBoxInfo_DLD";
            textBoxInfo_DLD.Size = new Size(375, 289);
            textBoxInfo_DLD.TabIndex = 1;
            textBoxInfo_DLD.Text = resources.GetString("textBoxInfo_DLD.Text");
            // 
            // pictureBoxC_DLD
            // 
            pictureBoxC_DLD.Image = (Image)resources.GetObject("pictureBoxC_DLD.Image");
            pictureBoxC_DLD.Location = new Point(25, 190);
            pictureBoxC_DLD.Name = "pictureBoxC_DLD";
            pictureBoxC_DLD.Size = new Size(168, 170);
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
            // FormAbout
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonHighlight;
            ClientSize = new Size(609, 361);
            Controls.Add(pictureBoxTYUIU_DLD);
            Controls.Add(pictureBoxC_DLD);
            Controls.Add(textBoxInfo_DLD);
            Controls.Add(buttonOK_DLD);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "FormAbout";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Сеть магазинов: О программе";
            ((System.ComponentModel.ISupportInitialize)pictureBoxC_DLD).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxTYUIU_DLD).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private void ButtonOK_DLD_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        #endregion

        private Button buttonOK_DLD;
        private TextBox textBoxInfo_DLD;
        private PictureBox pictureBoxC_DLD;
        private PictureBox pictureBoxTYUIU_DLD;
    }
}
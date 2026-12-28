namespace Project.V2
{
    partial class FormAdd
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
            buttonDone_DLD = new Button();
            textBoxNum_DLD = new TextBox();
            textBoxPhone_DLD = new TextBox();
            textBoxAddress_DLD = new TextBox();
            textBoxMoney_DLD = new TextBox();
            textBoxName_DLD = new TextBox();
            textBoxNumText_DLD = new TextBox();
            textBoxNameText_DLD = new TextBox();
            textBoxAddressText_DLD = new TextBox();
            textBoxPhoneText_DLD = new TextBox();
            textBoxMoneyText_DLD = new TextBox();
            buttonCancel_DLD = new Button();
            radioButtonEnd_DLD = new RadioButton();
            groupBoxAdd_DLD = new GroupBox();
            radioButtonBefore_DLD = new RadioButton();
            radioButtonAfter_DLD = new RadioButton();
            groupBoxAdd_DLD.SuspendLayout();
            SuspendLayout();
            // 
            // buttonDone_DLD
            // 
            buttonDone_DLD.Location = new Point(309, 241);
            buttonDone_DLD.Name = "buttonDone_DLD";
            buttonDone_DLD.Size = new Size(124, 54);
            buttonDone_DLD.TabIndex = 0;
            buttonDone_DLD.Text = "Добавить";
            buttonDone_DLD.UseVisualStyleBackColor = true;
            buttonDone_DLD.Click += buttonSave_Click;
            // 
            // textBoxNum_DLD
            // 
            textBoxNum_DLD.Location = new Point(12, 64);
            textBoxNum_DLD.Name = "textBoxNum_DLD";
            textBoxNum_DLD.Size = new Size(212, 23);
            textBoxNum_DLD.TabIndex = 1;
            // 
            // textBoxPhone_DLD
            // 
            textBoxPhone_DLD.Location = new Point(12, 221);
            textBoxPhone_DLD.Name = "textBoxPhone_DLD";
            textBoxPhone_DLD.Size = new Size(212, 23);
            textBoxPhone_DLD.TabIndex = 2;
            // 
            // textBoxAddress_DLD
            // 
            textBoxAddress_DLD.Location = new Point(12, 170);
            textBoxAddress_DLD.Name = "textBoxAddress_DLD";
            textBoxAddress_DLD.Size = new Size(212, 23);
            textBoxAddress_DLD.TabIndex = 3;
            // 
            // textBoxMoney_DLD
            // 
            textBoxMoney_DLD.Location = new Point(12, 272);
            textBoxMoney_DLD.Name = "textBoxMoney_DLD";
            textBoxMoney_DLD.Size = new Size(212, 23);
            textBoxMoney_DLD.TabIndex = 4;
            // 
            // textBoxName_DLD
            // 
            textBoxName_DLD.Location = new Point(12, 115);
            textBoxName_DLD.Name = "textBoxName_DLD";
            textBoxName_DLD.Size = new Size(212, 23);
            textBoxName_DLD.TabIndex = 5;
            // 
            // textBoxNumText_DLD
            // 
            textBoxNumText_DLD.BorderStyle = BorderStyle.None;
            textBoxNumText_DLD.Location = new Point(12, 42);
            textBoxNumText_DLD.Name = "textBoxNumText_DLD";
            textBoxNumText_DLD.ReadOnly = true;
            textBoxNumText_DLD.Size = new Size(127, 16);
            textBoxNumText_DLD.TabIndex = 6;
            textBoxNumText_DLD.Text = "Номер строки";
            // 
            // textBoxNameText_DLD
            // 
            textBoxNameText_DLD.BorderStyle = BorderStyle.None;
            textBoxNameText_DLD.Location = new Point(12, 93);
            textBoxNameText_DLD.Name = "textBoxNameText_DLD";
            textBoxNameText_DLD.ReadOnly = true;
            textBoxNameText_DLD.Size = new Size(127, 16);
            textBoxNameText_DLD.TabIndex = 12;
            textBoxNameText_DLD.Text = "Название магазина";
            // 
            // textBoxAddressText_DLD
            // 
            textBoxAddressText_DLD.BorderStyle = BorderStyle.None;
            textBoxAddressText_DLD.Location = new Point(12, 144);
            textBoxAddressText_DLD.Name = "textBoxAddressText_DLD";
            textBoxAddressText_DLD.ReadOnly = true;
            textBoxAddressText_DLD.Size = new Size(127, 16);
            textBoxAddressText_DLD.TabIndex = 13;
            textBoxAddressText_DLD.Text = "Адрес магазина";
            // 
            // textBoxPhoneText_DLD
            // 
            textBoxPhoneText_DLD.BorderStyle = BorderStyle.None;
            textBoxPhoneText_DLD.Location = new Point(12, 199);
            textBoxPhoneText_DLD.Name = "textBoxPhoneText_DLD";
            textBoxPhoneText_DLD.ReadOnly = true;
            textBoxPhoneText_DLD.Size = new Size(191, 16);
            textBoxPhoneText_DLD.TabIndex = 14;
            textBoxPhoneText_DLD.Text = "Номер телефона магазина";
            // 
            // textBoxMoneyText_DLD
            // 
            textBoxMoneyText_DLD.BorderStyle = BorderStyle.None;
            textBoxMoneyText_DLD.Location = new Point(12, 250);
            textBoxMoneyText_DLD.Name = "textBoxMoneyText_DLD";
            textBoxMoneyText_DLD.ReadOnly = true;
            textBoxMoneyText_DLD.Size = new Size(212, 16);
            textBoxMoneyText_DLD.TabIndex = 15;
            textBoxMoneyText_DLD.Text = "Месячная Выручка магазина в рублях";
            // 
            // buttonCancel_DLD
            // 
            buttonCancel_DLD.Location = new Point(439, 241);
            buttonCancel_DLD.Name = "buttonCancel_DLD";
            buttonCancel_DLD.Size = new Size(119, 54);
            buttonCancel_DLD.TabIndex = 16;
            buttonCancel_DLD.Text = "Отмена";
            buttonCancel_DLD.UseVisualStyleBackColor = true;
            buttonCancel_DLD.Click += buttonCancel_Click;
            // 
            // radioButtonEnd_DLD
            // 
            radioButtonEnd_DLD.AutoSize = true;
            radioButtonEnd_DLD.Location = new Point(6, 26);
            radioButtonEnd_DLD.Name = "radioButtonEnd_DLD";
            radioButtonEnd_DLD.Size = new Size(119, 19);
            radioButtonEnd_DLD.TabIndex = 17;
            radioButtonEnd_DLD.TabStop = true;
            radioButtonEnd_DLD.Text = "В конце таблицы";
            radioButtonEnd_DLD.UseVisualStyleBackColor = true;
            // 
            // groupBoxAdd_DLD
            // 
            groupBoxAdd_DLD.Controls.Add(radioButtonAfter_DLD);
            groupBoxAdd_DLD.Controls.Add(radioButtonBefore_DLD);
            groupBoxAdd_DLD.Controls.Add(radioButtonEnd_DLD);
            groupBoxAdd_DLD.Location = new Point(309, 115);
            groupBoxAdd_DLD.Name = "groupBoxAdd_DLD";
            groupBoxAdd_DLD.Size = new Size(249, 118);
            groupBoxAdd_DLD.TabIndex = 18;
            groupBoxAdd_DLD.TabStop = false;
            groupBoxAdd_DLD.Text = "Куда вставить строку?";
            // 
            // radioButtonBefore_DLD
            // 
            radioButtonBefore_DLD.AutoSize = true;
            radioButtonBefore_DLD.Location = new Point(6, 51);
            radioButtonBefore_DLD.Name = "radioButtonBefore_DLD";
            radioButtonBefore_DLD.Size = new Size(147, 19);
            radioButtonBefore_DLD.TabIndex = 18;
            radioButtonBefore_DLD.TabStop = true;
            radioButtonBefore_DLD.Text = "До выбранной строки";
            radioButtonBefore_DLD.UseVisualStyleBackColor = true;
            // 
            // radioButtonAfter_DLD
            // 
            radioButtonAfter_DLD.AutoSize = true;
            radioButtonAfter_DLD.Location = new Point(6, 77);
            radioButtonAfter_DLD.Name = "radioButtonAfter_DLD";
            radioButtonAfter_DLD.Size = new Size(167, 19);
            radioButtonAfter_DLD.TabIndex = 19;
            radioButtonAfter_DLD.TabStop = true;
            radioButtonAfter_DLD.Text = "После выбранной строки";
            radioButtonAfter_DLD.UseVisualStyleBackColor = true;
            // 
            // FormAdd
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(570, 337);
            Controls.Add(groupBoxAdd_DLD);
            Controls.Add(buttonCancel_DLD);
            Controls.Add(textBoxMoneyText_DLD);
            Controls.Add(textBoxPhoneText_DLD);
            Controls.Add(textBoxAddressText_DLD);
            Controls.Add(textBoxNameText_DLD);
            Controls.Add(textBoxNumText_DLD);
            Controls.Add(textBoxName_DLD);
            Controls.Add(textBoxMoney_DLD);
            Controls.Add(textBoxAddress_DLD);
            Controls.Add(textBoxPhone_DLD);
            Controls.Add(textBoxNum_DLD);
            Controls.Add(buttonDone_DLD);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "FormAdd";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Сеть магазинов: Добавить Строку";
            groupBoxAdd_DLD.ResumeLayout(false);
            groupBoxAdd_DLD.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button buttonDone_DLD;
        private TextBox textBoxNum_DLD;
        private TextBox textBoxPhone_DLD;
        private TextBox textBoxAddress_DLD;
        private TextBox textBoxMoney_DLD;
        private TextBox textBoxName_DLD;
        private TextBox textBoxNumText_DLD;
        private TextBox textBoxNameText_DLD;
        private TextBox textBoxAddressText_DLD;
        private TextBox textBoxPhoneText_DLD;
        private TextBox textBoxMoneyText_DLD;
        private Button buttonCancel_DLD;
        private RadioButton radioButtonEnd_DLD;
        private GroupBox groupBoxAdd_DLD;
        private RadioButton radioButtonBefore_DLD;
        private RadioButton radioButtonAfter_DLD;
    }
}
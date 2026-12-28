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
using System.Xml.Linq;

namespace Project.V2
{
    public partial class FormAdd : Form
    {
        public FormAdd()
        {
            InitializeComponent();
        }
        public Shop NewShop { get; private set; }
        public int InsertMode { get; private set; }
        private void buttonSave_Click(object sender, EventArgs e)
        {
            if ((!int.TryParse(textBoxNum_DLD.Text.Trim(), out int num)) || num <= 0)
            {
                MessageBox.Show("Номер должен быть положительным целым числом.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBoxNum_DLD.Focus();
                return;
            }
            string name = textBoxName_DLD.Text.Trim();
            if (string.IsNullOrEmpty(name) || !name.Any(char.IsLetter))
            {
                MessageBox.Show("Поле «Название» должно быть текстом и не содержать цифр.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBoxName_DLD.Focus();
                return;
            }
            string address = textBoxAddress_DLD.Text.Trim();
            if (string.IsNullOrEmpty(address))
            {
                MessageBox.Show("Заполните поле адреса.", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!double.TryParse(textBoxMoney_DLD.Text.Trim(), out double money) || money < 0)
            {
                MessageBox.Show("Поле «Выручка» должно содержать корректное число.", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBoxMoney_DLD.Focus();
                return;

            }
            string digitsOnly = new string(textBoxPhone_DLD.Text.Where(char.IsDigit).ToArray());

            if (digitsOnly.Length != 11 || (digitsOnly[0] != '7' && digitsOnly[0] != '8'))
            {
                MessageBox.Show("Введите корректный российский номер из 11 цифр.!", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBoxPhone_DLD.Focus();
                return;
            }
            long tenDigits = long.Parse(digitsOnly.Substring(1));
            string newphone = tenDigits.ToString("+7 (0000) 00-00-00");
            NewShop = new Shop
            {
                num = num.ToString(),
                name = name,
                address = address,
                phone = newphone,
                money = money.ToString()
            };
            if (radioButtonBefore_DLD.Checked)
            {
                InsertMode = 1;
            }
            else if (radioButtonAfter_DLD.Checked)
            {
                InsertMode = 2;
            }
            else
            {
                InsertMode = 0;
            }
            this.DialogResult = DialogResult.OK;
            this.Close();
        
        }
        private void buttonCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}

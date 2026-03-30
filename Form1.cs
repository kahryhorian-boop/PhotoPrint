using System;
using System.Windows.Forms;

namespace PhotoPrint
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void buttonCalc_Click(object sender, EventArgs e)
        {
            double price = 0;

            // Визначення ціни
            if (radio912.Checked) price = 5;
            else if (radio1215.Checked) price = 8;
            else if (radio1824.Checked) price = 15;
            else
            {
                MessageBox.Show("Оберіть розмір фотографій!");
                return;
            }

            int count = (int)numCount.Value;
            double sum = price * count;

            // Знижка 10%
            if (count > 20)
                sum *= 0.9;

            textResult.Text =
                $"Ціна за одиницю: {price} грн\n" +
                $"Кількість: {count}\n" +
                $"Знижка: {(count > 20 ? "10%" : "Немає")}\n" +
                $"--------------------------\n" +
                $"Сума до оплати: {sum} грн";
        }
    }
}
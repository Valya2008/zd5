using System;
using System.Linq;
using System.Windows.Forms;

namespace zd5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnShift_Click(object sender, EventArgs e)
        {
            // считываем числа из TextBox, разделяя по пробелам
            string input = textBoxInput.Text.Trim(); // .Trim() убирает лишние пробелы по краям

            if (string.IsNullOrEmpty(input))
            {
                MessageBox.Show("Пожалуйста, введите числа.", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int[] originalArray;
            try
            {
                // разделяем строку по пробелам, преобразуем каждую часть в int и помещаем в массив
                originalArray = input.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries)
                                     .Select(int.Parse)
                                     .ToArray();
            }
            catch (FormatException)
            {
                MessageBox.Show("Пожалуйста, введите корректные целые числа, разделенные пробелами.", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Произошла непредвиденная ошибка: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // проверка, что массив не пустой
            if (originalArray.Length == 0)
            {
                MessageBox.Show("Массив не может быть пустым. Введите числа.", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (originalArray.Length == 1)
            {
                // если массив состоит из одного элемента, сдвиг не меняет его
                MessageBox.Show("Массив из одного элемента не меняется при сдвиге.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DisplayArrays(originalArray, originalArray); // выводим один и тот же массив
                return;
            }


            // создаем копию исходного массива для демонстрации сдвига, COpy для того что массив не изменился
            int[] shiftedArray = new int[originalArray.Length];
            Array.Copy(originalArray, shiftedArray, originalArray.Length);

            //  выполняем  сдвиг вправо
            int lastElement = shiftedArray[shiftedArray.Length - 1]; // сохраняем последний элемент

            // сдвигаем все элементы на одну позицию вправо
            for (int i = shiftedArray.Length - 1; i > 0; i--)
            {
                shiftedArray[i] = shiftedArray[i - 1];
            }

            // помещаем сохраненный последний элемент на первую позицию
            shiftedArray[0] = lastElement;

            //  выводим  массивы
            DisplayArrays(originalArray, shiftedArray);
        }

        private void DisplayArrays(int[] original, int[] shifted)
        {
            listBoxOriginal.Items.Clear();
            foreach (int num in original)
            {
                listBoxOriginal.Items.Add(num);
            }

            listBoxShifted.Items.Clear();
            foreach (int num in shifted)
            {
                listBoxShifted.Items.Add(num);
            }
        }
    }
}
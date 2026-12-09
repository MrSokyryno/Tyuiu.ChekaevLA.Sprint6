using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Tyuiu.ChekaevLA.Sprint6.Task7.V23.Lib;

namespace Tyuiu.ChekaevLA.Sprint6.Task7.V23
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();

            //openFileDialogTask.Filter = "Значения, разделенные запятыми(*.csv)|*.csv|Все файлы(*.*)|*.*";
            //saveFileDialogMatrix.Filter = "Значения, разделенные запятыми(*.csv)|*.csv|Все файлы(*.*)|*.*";
        }

        static int rows;
        static int columns;
        static string openFilePath;

        DataService ds = new DataService();

        // Вспомогательный метод чтения исходного CSV для отображения в dataGridViewIn
        public static int[,] LoadFromFileData(string filePath)
        {
            string fileData = File.ReadAllText(filePath);
            fileData = fileData.Replace('\n', '\r');
            string[] lines = fileData.Split(new char[] { '\r' }, StringSplitOptions.RemoveEmptyEntries);

            rows = lines.Length;
            columns = lines[0].Split(';').Length;

            int[,] arrayValues = new int[rows, columns];

            for (int r = 0; r < rows; r++)
            {
                string[] lineValues = lines[r].Split(';');
                for (int c = 0; c < columns; c++)
                {
                    arrayValues[r, c] = Convert.ToInt32(lineValues[c]);
                }
            }

            return arrayValues;
        }

        private void button3_MouseClick(object sender, MouseEventArgs e)
        {
            MessageBox.Show("Таск 7 выполнил студент группы АСОИУб-26-1 Чекаев Лев Анатольевич", "Сообщение", MessageBoxButtons.OK);
        }

        private void button4_MouseClick(object sender, MouseEventArgs e)
        {
            saveFileDialog1.FileName = "OutPutFileTask7.csv";
            saveFileDialog1.InitialDirectory = Directory.GetCurrentDirectory();

            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                string path = saveFileDialog1.FileName;

                if (File.Exists(path))
                {
                    File.Delete(path);
                }

                int rowsCount = dataGridView2.RowCount;
                int columnsCount = dataGridView2.ColumnCount;
                string str = "";

                for (int i = 0; i < rowsCount; i++)
                {
                    for (int j = 0; j < columnsCount; j++)
                    {
                        if (j != columnsCount - 1)
                        {
                            str += dataGridView1.Rows[i].Cells[j].Value + ";";
                        }
                        else
                        {
                            str += dataGridView1.Rows[i].Cells[j].Value;
                        }
                    }
                    File.AppendAllText(path, str + Environment.NewLine);
                    str = "";
                }
            }
        }

        private void button5_MouseClick(object sender, MouseEventArgs e)
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                openFilePath = openFileDialog1.FileName;

                int[,] arayValues = LoadFromFileData(openFilePath);

                dataGridView1.ColumnCount = columns;
                dataGridView1.RowCount = rows;
                dataGridView2.ColumnCount = columns;
                dataGridView2.RowCount = rows;

                // Задаем ширину столбцов
                for (int i = 0; i < columns; i++)
                {
                    dataGridView1.Columns[i].Width = 35;
                    dataGridView2.Columns[i].Width = 35;
                }

                // Выводим исходную матрицу в dataGridViewIn
                for (int r = 0; r < rows; r++)
                {
                    for (int c = 0; c < columns; c++)
                    {
                        dataGridView1.Rows[r].Cells[c].Value = arayValues[r, c];
                    }
                }

                button5.Enabled = true;
            }

            int[,] arrayValues = ds.GetMatrix(openFilePath);

                for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < columns; c++)
                {
                    dataGridView2.Rows[r].Cells[c].Value = arrayValues[r, c];
                }
            }

            button5.Enabled = true;
        }

        private void button5_Click(object sender, EventArgs e)
        {

        }
    }
}

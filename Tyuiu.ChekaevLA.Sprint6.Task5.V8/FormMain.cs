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
using Tyuiu.ChekaevLA.Sprint6.Task5.V8.Lib;

namespace Tyuiu.ChekaevLA.Sprint6.Task5.V8
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        DataService dataService = new DataService();
        string openFilePath = Path.Combine(Path.GetTempPath(), "InPutDataFileTask5V8.txt");

        // Кнопка "Выполнить"
        private void buttonDone_Click(object sender, EventArgs e)
        {
            // Настраиваем таблицу (2 столбца: индекс и значение)
            dataGridView1.ColumnCount = 2;
            dataGridView1.Columns[0].Width = 30;
            dataGridView1.Columns[1].Width = 80;
            dataGridView1.Rows.Clear();

            // Настраиваем диаграмму
            this.chart1.ChartAreas[0].AxisX.Title = "Ось X";
            this.chart1.ChartAreas[0].AxisY.Title = "Ось Y";
            chart1.Series[0].Points.Clear();

            // Получаем отфильтрованный массив (< 0) и выводим
            double[] numsMass = dataService.LoadFromDataFile(openFilePath);

            for (int i = 0; i < numsMass.Length; i++)
            {
                dataGridView1.Rows.Add(Convert.ToString(i), Convert.ToString(numsMass[i]));
                chart1.Series[0].Points.AddXY(i, numsMass[i]);
            }
        }
    }
}

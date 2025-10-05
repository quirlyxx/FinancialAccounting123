using FinancialAccounting.Models;
using FinancialAccounting.BLL;
using FinancialAccounting.Interfaces;

namespace FinancialAccounting
{
    public partial class ReportInFrm : Form
    {
        private IDataProvider sld;
        private Report report;
        public ReportInFrm(IDataProvider sld)
        {
            InitializeComponent();
            this.sld = sld;
            report = new Report(sld);
            FillTable(sld.LoadData(true));
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void FillTable(List<Finance>? finances)
        {
            dataGridView1.Rows.Clear();
            //List<Finance>? finances = sld.LoadData(true);
            if (finances == null)
            {
                return;
            }
            int i = 0;
            foreach (var finance in finances)
            {
                dataGridView1.Rows.Add();
                dataGridView1.Rows[i].Cells["Id"].Value = finance.Id.ToString();
                dataGridView1.Rows[i].Cells["Description"].Value = finance.Description;
                dataGridView1.Rows[i].Cells["Amount"].Value = finance.Amount.ToString();
                dataGridView1.Rows[i].Cells["Date"].Value = finance.Date.ToString();
                i++;
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            FillTable(sld.LoadData(true));
            lbl_amount.Text = report.Amount(true).ToString();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            dataGridView1.Rows.Clear();
            List<Finance>? finances = sld.LoadData(true);
            if (finances == null)
            {
                return;
            }
            DateTime startDate = dtp_Start.Value.Date;
            DateTime endDate = dtp_end.Value.Date.AddDays(1).AddTicks(-1); ;
            finances = finances.Where(x => x.Date.Date >= startDate && x.Date.Date <= endDate).ToList();
            int i = 0;
            foreach (var finance in finances)
            {
                dataGridView1.Rows.Add();
                dataGridView1.Rows[i].Cells["Id"].Value = finance.Id.ToString();
                dataGridView1.Rows[i].Cells["Description"].Value = finance.Description;
                dataGridView1.Rows[i].Cells["Amount"].Value = finance.Amount.ToString();
                dataGridView1.Rows[i].Cells["Date"].Value = finance.Date.ToString();
                i++;
            }
            decimal Amount = finances.Sum(x => x.Amount);
            lbl_amount.Text = Amount.ToString();
        }

        private void BuildChart(List<Finance>? finances)
        {
            if (finances == null) return;

            chart_in.Series.Clear();
            chart_in.Legends.Clear();

            // Додаємо легенду
            var legend = new System.Windows.Forms.DataVisualization.Charting.Legend("Дати");
            chart_in.Legends.Add(legend);

            // Створюємо серію
            var series = new System.Windows.Forms.DataVisualization.Charting.Series("Сума")
            {
                ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Column,
                IsValueShownAsLabel = true,
                Legend = legend.Name
            };

            foreach (var finance in finances.OrderBy(f => f.Date))
            {
                string dateLabel = finance.Date.ToString("yyyy-MM-dd");
                var point = new System.Windows.Forms.DataVisualization.Charting.DataPoint();
                point.AxisLabel = dateLabel;
                point.LegendText = dateLabel;
                point.XValue = finance.Date.ToOADate();

                point.YValues = new double[] { (double)finance.Amount };
                series.Points.Add(point);
            }

            chart_in.Series.Add(series);
            chart_in.ChartAreas[0].AxisX.Title = "Дата";
            chart_in.ChartAreas[0].AxisY.Title = "Сума";
            MessageBox.Show(string.Join("\n", finances.Select(f => $"{f.Date:yyyy-MM-dd} {f.Amount}")));
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (!checkBox1.Checked)
            {
                FillTable(sld.LoadData(true));
                BuildChart(sld.LoadData(true));
            }
            else
            {
                List<Finance>? finances = report.GetFinancesGroupByMounth(true);
                FillTable(finances);
                BuildChart(finances ?? new List<Finance>());
            }
        }
    }
}

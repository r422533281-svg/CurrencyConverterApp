using System;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using CurrencyConverterApp.Services;

namespace CurrencyConverterApp
{
    public partial class HistoryForm : Form
    {
        private CurrencyService _service;

        public HistoryForm(CurrencyService service)
        {
            InitializeComponent();
            _service = service;
            LoadCurrencies();
        }

        private void LoadCurrencies()
        {
            var latest = _service.Repository.GetLatestRates();
            if (latest != null)
            {
                var currencies = latest.rates.Keys.Where(c => c != "USD").ToList();
                cmbCurrency.DataSource = currencies;
            }
            if (_service.Repository.Archive.Count > 0)
            {
                dtpFrom.Value = _service.Repository.Archive.Keys.First();
                dtpTo.Value = _service.Repository.Archive.Keys.Last();
            }
        }

        private void btnShowChart_Click(object sender, EventArgs e)
        {
            if (dtpFrom.Value.Date > dtpTo.Value.Date)
            {
                MessageBox.Show("تاريخ البداية يجب أن يكون أقدم من أو يساوي تاريخ النهاية!", "خطأ في التواريخ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbCurrency.SelectedItem == null) return;
            string currency = cmbCurrency.SelectedItem.ToString();

            var points = _service.GetHistory(currency, dtpFrom.Value, dtpTo.Value);

            chartHistory.Series.Clear();
            if (points.Count == 0)
            {
                lblStats.Text = "لا توجد بيانات متوفرة في هذه الفترة.";
                return;
            }

            Series series = new Series(currency)
            {
                ChartType = SeriesChartType.Line,
                BorderWidth = 3,
                MarkerStyle = MarkerStyle.Circle,
                MarkerSize = 8
            };

            foreach (var p in points)
            {
                series.Points.AddXY(p.DateLabel, p.Rate);
            }

            chartHistory.Series.Add(series);
            chartHistory.ChartAreas[0].AxisY.IsStartedFromZero = false;

            decimal min = points.Min(p => p.Rate);
            decimal max = points.Max(p => p.Rate);
            decimal avg = points.Average(p => p.Rate);

            lblStats.Text = $"عدد الأيام: {points.Count}   |   أدنى: {min:F4}   |   أعلى: {max:F4}   |   المتوسط: {avg:F4}";
        }
    }
}

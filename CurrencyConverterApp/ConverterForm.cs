using CurrencyConverterApp.Models;
using CurrencyConverterApp.Services;
using System;
using System.Linq;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace CurrencyConverterApp
{
    public partial class ConverterForm : Form
    {
        private CurrencyService _service;
        private DailyRates _latestRates;

        public ConverterForm(CurrencyService service, string initialFrom = "USD", string initialTo = "ILS")
        {
            InitializeComponent();
            _service = service;
            _latestRates = _service.Repository.GetLatestRates();

            if (_latestRates != null)
            {
                lblLatestDate.Text = $"أحدث تاريخ للأسعار: {_latestRates.date}";
                var codes = _latestRates.rates.Keys.ToList();
                cmbFrom.DataSource = new BindingSource(codes, null);
                cmbTo.DataSource = new BindingSource(codes, null);

                cmbFrom.SelectedItem = codes.Contains(initialFrom) ? initialFrom : codes.First();
                cmbTo.SelectedItem = codes.Contains(initialTo) ? initialTo : codes.Last();
                txtAmount.Text = "100";
                PerformConversion();
            }
            else
            {
                MessageBox.Show("لا توجد ملفات أسعار محملة!", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void PerformConversion()
        {
            if (_latestRates == null || cmbFrom.SelectedItem == null || cmbTo.SelectedItem == null) return;

            if (!decimal.TryParse(txtAmount.Text , out decimal amount) || amount < 0)
            {
                txtResult.Text = "قيمة غير صالحة";
                return;
            }

            string from = cmbFrom.SelectedItem.ToString();
            string to = cmbTo.SelectedItem.ToString();

            decimal rateFrom = _latestRates.rates[from];
            decimal rateTo = _latestRates.rates[to];

            decimal result = _service.Calculate(amount, rateFrom, rateTo);
            decimal unitRate = _service.Calculate(1m, rateFrom, rateTo);

            txtResult.Text = $"{result:F4} {to}";
            lblUnitRate.Text = $"1 {from} = {unitRate:F6} {to}";
        }

        private void btnConvert_Click(object sender, EventArgs e) => PerformConversion();
        private void textBox1_TextChanged(object sender, EventArgs e) => PerformConversion();
        private void cmbFrom_SelectedIndexChanged(object sender, EventArgs e) => PerformConversion();
        private void cmbTo_SelectedIndexChanged(object sender, EventArgs e) => PerformConversion();

        private void btnSwap_Click(object sender, EventArgs e)
        {
            var temp = cmbFrom.SelectedItem;
            cmbFrom.SelectedItem = cmbTo.SelectedItem;
            cmbTo.SelectedItem = temp;
            PerformConversion();
        }

        private void btnAddFavorite_Click(object sender, EventArgs e)
        {
            if (cmbFrom.SelectedItem == null || cmbTo.SelectedItem == null) return;
            string from = cmbFrom.SelectedItem.ToString();
            string to = cmbTo.SelectedItem.ToString();

            if (_service.AddToFavorites(from, to))
                MessageBox.Show($"تمت إضافة ({from} -> {to}) إلى المفضلة.", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
            else
                MessageBox.Show("هذا الزوج موجود بالفعل في المفضلة.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void label2_Click(object sender, EventArgs e) { }
        private void txtResult_TextChanged(object sender, EventArgs e) { }
        private void lblUnitRate_Click(object sender, EventArgs e) { }
    }
}


using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using CurrencyConverterApp.Models;
using CurrencyConverterApp.Services;

namespace CurrencyConverterApp
{
    public partial class RatesForm : Form
    {
        private CurrencyService _service;

        public RatesForm(CurrencyService service)
        {
            InitializeComponent();
            _service = service;
            SetupGrid();
            LoadDates();
        }

        private void SetupGrid()
        {
            dgvRates.Columns.Clear();
            dgvRates.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Code", HeaderText = "الرمز", Width = 100 });
            dgvRates.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Name", HeaderText = "العملة", Width = 180 });
            dgvRates.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "RateFormatted", HeaderText = "لكل دولار", Width = 120 });
        }

        private void LoadDates()
        {
            cmbDates.Items.Clear();
            foreach (var date in _service.Repository.Archive.Keys.Reverse())
            {
                cmbDates.Items.Add(date.ToString("dd-MM-yyyy"));
            }
            if (cmbDates.Items.Count > 0)
                cmbDates.SelectedIndex = 0;
            else
                lblCount.Text = "لا توجد بيانات متاحة";
        }

        private void cmbDates_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbDates.SelectedItem == null) return;
            DateTime selectedDate = DateTime.ParseExact(cmbDates.SelectedItem.ToString(), "dd-MM-yyyy", null);

            if (_service.Repository.Archive.TryGetValue(selectedDate, out DailyRates daily))
            {
                var list = daily.rates.Select(r => new CurrencyRateItem
                {
                    Code = r.Key,
                    Name = _service.GetArabicName(r.Key),
                    RateFormatted = r.Value.ToString("F4")
                }).ToList();

                dgvRates.DataSource = list;
                lblCount.Text = $"عدد العملات: {list.Count}";
            }
        }

        private void btnImport_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog { Filter = "JSON Files (*.json)|*.json", Multiselect = true })
            {
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    int imported = _service.Repository.ImportFiles(ofd.FileNames);
                    MessageBox.Show($"تم استيراد وتحديث {imported} ملف بنجاح.", "استيراد", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadDates();
                }
            }
        }
    }
}


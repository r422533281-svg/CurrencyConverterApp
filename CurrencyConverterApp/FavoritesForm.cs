using System;
using System.Linq;
using System.Windows.Forms;
using CurrencyConverterApp.Services;

namespace CurrencyConverterApp
{
    public partial class FavoritesForm : Form
    {
        private CurrencyService _service;
        private MainForm _mainForm;

        public FavoritesForm(CurrencyService service, MainForm mainForm)
        {
            InitializeComponent();
            _service = service;
            _mainForm = mainForm;
            SetupGrid();
            RefreshGrid();
        }

        private void SetupGrid()
        {
            dgvFavorites.Columns.Clear();
            dgvFavorites.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "From", HeaderText = "من عملة", Width = 150 });
            dgvFavorites.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "To", HeaderText = "إلى عملة", Width = 150 });
        }

        private void RefreshGrid()
        {
            var data = _service.Favorites.Select(f => new { From = f.Item1, To = f.Item2 }).ToList();
            dgvFavorites.DataSource = data;
        }

        private void UseSelectedPair()
        {
            if (dgvFavorites.CurrentRow == null) return;
            string from = dgvFavorites.CurrentRow.Cells[0].Value.ToString();
            string to = dgvFavorites.CurrentRow.Cells[1].Value.ToString();
            _mainForm.OpenChildForm(new ConverterForm(_service, from, to));
        }

        private void btnUsePair_Click(object sender, EventArgs e) => UseSelectedPair();

        private void dgvFavorites_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
                UseSelectedPair();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvFavorites.CurrentRow == null) return;
            string from = dgvFavorites.CurrentRow.Cells[0].Value.ToString();
            string to = dgvFavorites.CurrentRow.Cells[1].Value.ToString();
            _service.RemoveFavorite(from, to);
            RefreshGrid();
        }

        private void dgvFavorites_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
    }
}


using System;
using System.IO;
using System.Windows.Forms;
using CurrencyConverterApp.Services;

namespace CurrencyConverterApp
{
    public partial class MainForm : Form
    {
        private CurrencyService _currencyService;
        private bool isSidebarExpanded = true;

        public MainForm()
        {
            InitializeComponent();
            var repo = new JsonRateRepository();
            string dataPath = Path.Combine(Application.StartupPath, "Data");
            repo.LoadInitialFiles(dataPath);
            _currencyService = new CurrencyService(repo);
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            ShowHome();
        }

        public void OpenChildForm(Form childForm)
        {
            pnlContent.Controls.Clear();
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(childForm);
            childForm.Show();
        }

        private void ShowHome()
        {
            pnlContent.Controls.Clear();
            Label lblWelcome = new Label
            {
                Text = "نظام تحويل العملات\n\nمرحباً بك في نظام تحويل العملات\nإدارة أسعار الصرف وتحويل العملات وتحليلها تاريخياً\nاختر إحدى الوظائف من القائمة الجانبية",
                Dock = DockStyle.Fill,
                TextAlign = System.Drawing.ContentAlignment.MiddleCenter,
                Font = new System.Drawing.Font("Segoe UI", 14, System.Drawing.FontStyle.Regular)
            };
            pnlContent.Controls.Add(lblWelcome);
        }

        private void btnToggleMenu_Click(object sender, EventArgs e)
        {
            isSidebarExpanded = !isSidebarExpanded;
            pnlSidebar.Width = isSidebarExpanded ? 200 : 55;
        }

        private void btnHome_Click(object sender, EventArgs e) => ShowHome();
        private void btnRates_Click(object sender, EventArgs e) => OpenChildForm(new RatesForm(_currencyService));
        private void btnConverter_Click(object sender, EventArgs e) => OpenChildForm(new ConverterForm(_currencyService));
        private void btnFavorites_Click(object sender, EventArgs e) => OpenChildForm(new FavoritesForm(_currencyService, this));
        private void btnHistory_Click(object sender, EventArgs e) => OpenChildForm(new HistoryForm(_currencyService));

        private void btnLogout_Click(object sender, EventArgs e)
        {
            _currencyService.ClearFavorites();
            this.Hide();
            LoginForm login = new LoginForm();
            login.FormClosed += (s, args) => this.Close();
            login.Show();
        }
    }
}

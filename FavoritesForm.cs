using System;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;

namespace CurrencyConverter
{
    public class FavoritesForm : Form
    {
        private FavoriteService favoriteService;
        private DataGridView dgvFavorites;
        private Button btnDelete;
        private Button btnClear;

        public FavoritesForm()
        {
            favoriteService = new FavoriteService();

            Text = "العملات المفضلة";
            Size = new Size(650, 450);
            StartPosition = FormStartPosition.CenterScreen;
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;

            dgvFavorites = new DataGridView();
            dgvFavorites.Location = new Point(20, 20);
            dgvFavorites.Size = new Size(590, 300);
            dgvFavorites.ReadOnly = true;
            dgvFavorites.AllowUserToAddRows = false;
            dgvFavorites.AllowUserToDeleteRows = false;
            dgvFavorites.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvFavorites.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvFavorites.Columns.Add("From", "من");
            dgvFavorites.Columns.Add("To", "إلى");

            btnDelete = new Button();
            btnDelete.Text = "حذف المحدد";
            btnDelete.Location = new Point(350, 340);
            btnDelete.Size = new Size(120, 35);
            btnDelete.Click += BtnDelete_Click;

            btnClear = new Button();
            btnClear.Text = "مسح الكل";
            btnClear.Location = new Point(180, 340);
            btnClear.Size = new Size(120, 35);
            btnClear.Click += BtnClear_Click;

            Controls.Add(dgvFavorites);
            Controls.Add(btnDelete);
            Controls.Add(btnClear);
        }

        public void AddFavorite(string from, string to)
        {
            bool added = favoriteService.AddFavorite(from, to);

            if (!added)
            {
                MessageBox.Show("هذا الزوج موجود بالفعل في المفضلة");
                return;
            }

            RefreshFavorites();
        }

        private void RefreshFavorites()
        {
            dgvFavorites.Rows.Clear();

            List<Tuple<string, string>> items =
                favoriteService.GetFavorites();

            foreach (var item in items)
            {
                dgvFavorites.Rows.Add(
                    item.Item1,
                    item.Item2
                );
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dgvFavorites.SelectedRows.Count == 0)
            {
                MessageBox.Show("اختاري زوج العملات أولاً");
                return;
            }

            string from = dgvFavorites.SelectedRows[0]
                .Cells[0].Value.ToString();

            string to = dgvFavorites.SelectedRows[0]
                .Cells[1].Value.ToString();

            favoriteService.RemoveFavorite(from, to);

            RefreshFavorites();
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            favoriteService.ClearFavorites();
            RefreshFavorites();
        }
    }
}

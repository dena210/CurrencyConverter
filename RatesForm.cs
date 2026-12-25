using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using System.Globalization;
using System.Collections.Generic;

namespace CurrencyConverter
{
    public class RatesForm : Form
    {
        private CurrencyService currencyService;
        private DataGridView dgvRates;
        private ComboBox cmbDates;
        private Label lblCount;
        private Button btnLoad;

        public RatesForm()
        {
            currencyService = new CurrencyService();

            this.Text = "أسعار العملات";
            this.Size = new Size(850, 550);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.RightToLeft = RightToLeft.Yes;
            this.RightToLeftLayout = true;

            btnLoad = new Button();
            btnLoad.Text = "استيراد ملفات JSON";
            btnLoad.Location = new Point(620, 20);
            btnLoad.Size = new Size(180, 35);
            btnLoad.Click += BtnLoad_Click;

            cmbDates = new ComboBox();
            cmbDates.Location = new Point(350, 20);
            cmbDates.Size = new Size(180, 30);
            cmbDates.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDates.SelectedIndexChanged += CmbDates_SelectedIndexChanged;

            lblCount = new Label();
            lblCount.Location = new Point(20, 20);
            lblCount.Size = new Size(250, 30);
            lblCount.Text = "عدد العملات: 0";

            dgvRates = new DataGridView();
            dgvRates.Location = new Point(20, 75);
            dgvRates.Size = new Size(780, 420);
            dgvRates.ReadOnly = true;
            dgvRates.AllowUserToAddRows = false;
            dgvRates.AllowUserToDeleteRows = false;
            dgvRates.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
            dgvRates.RightToLeft = RightToLeft.Yes;

            dgvRates.Columns.Add("Code", "الرمز");
            dgvRates.Columns.Add("Currency", "العملة");
            dgvRates.Columns.Add("Rate", "لكل دولار");

            this.Controls.Add(btnLoad);
            this.Controls.Add(cmbDates);
            this.Controls.Add(lblCount);
            this.Controls.Add(dgvRates);
        }

        private void BtnLoad_Click(object sender, EventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();

            dialog.Filter = "JSON Files (*.json)|*.json";
            dialog.Multiselect = true;

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                int loaded = 0;

                foreach (string file in dialog.FileNames)
                {
                    try
                    {
                        string json = File.ReadAllText(file);
                        currencyService.LoadFromJson(json);
                        loaded++;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(
                            "تعذر تحميل الملف:\n" +
                            Path.GetFileName(file) +
                            "\n" + ex.Message
                        );
                    }
                }

                cmbDates.Items.Clear();

                List<DateTime> dates =
                    currencyService.GetAvailableDates();

                foreach (DateTime date in dates)
                {
                    cmbDates.Items.Add(
                        date.ToString("dd-MM-yyyy")
                    );
                }

                if (cmbDates.Items.Count > 0)
                    cmbDates.SelectedIndex =
                        cmbDates.Items.Count - 1;

                MessageBox.Show(
                    "تم تحميل " + loaded + " ملف بنجاح"
                );
            }
        }

        private void CmbDates_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            if (cmbDates.SelectedItem == null)
                return;

            DateTime date = DateTime.ParseExact(
                cmbDates.SelectedItem.ToString(),
                "dd-MM-yyyy",
                CultureInfo.InvariantCulture
            );

            CurrencyRate rates =
                currencyService.GetRates(date);

            dgvRates.Rows.Clear();

            if (rates == null)
                return;

            foreach (var item in rates.Rates)
            {
                dgvRates.Rows.Add(
                    item.Key,
                    item.Key,
                    item.Value.ToString("F4")
                );
            }

            lblCount.Text =
                "عدد العملات: " + rates.Rates.Count;
        }
    }
}

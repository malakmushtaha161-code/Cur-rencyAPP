using System;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace Cur_rencyAPP
{
    public partial class RatesForm : AppForm
    {
        RateArchive archive;

        ComboBox cmbDate;
        DataGridView grid;
        Label lblCount;

        public RatesForm(RateArchive archive)
        {
            InitializeComponent();

            this.archive = archive;

            Setup("أسعار العملات اليومية");

            AddLabel("التاريخ", 625, 65, 110);

            cmbDate = AddCombo(385, 65, 230);

            AddButton("استيراد JSON",
                20, 60, 190, ImportFiles);

            grid = AddGrid("الرمز", "العملة", "لكل دولار");

            lblCount = AddLabel("", 20, 480, 720);

            cmbDate.SelectedIndexChanged +=
                (s, e) => ShowRates();

            LoadDates();
        }

        private void LoadDates()
        {
            cmbDate.Items.Clear();
            grid.Rows.Clear();

            foreach (RateDay day in archive.Days.Reverse())
            {
                cmbDate.Items.Add(day);
            }

            if (cmbDate.Items.Count > 0)
                cmbDate.SelectedIndex = 0;
            else
                lblCount.Text = "لا توجد أسعار متوفرة";
        }

        private void ShowRates()
        {
            grid.Rows.Clear();

            RateDay day = cmbDate.SelectedItem as RateDay;

            if (day == null)
                return;

            foreach (var item in day.Rates)
            {
                grid.Rows.Add(
                    item.Key,
                    archive.GetCurrencyName(item.Key),
                    item.Value.ToString("F4",
                        CultureInfo.InvariantCulture));
            }

            lblCount.Text = "عدد العملات " + day.Rates.Count
                + "     تاريخ البيانات " + day;
        }

        private void ImportFiles()
        {
            using (OpenFileDialog file = new OpenFileDialog())
            {
                file.Filter = "JSON Files|*.json";
                file.Multiselect = true;
                file.Title = "اختيار ملفات الأسعار";

                if (file.ShowDialog() == DialogResult.OK)
                {
                    string errors =
                        archive.ImportFiles(file.FileNames, true);

                    LoadDates();

                    if (errors == "")
                    {
                        MessageBox.Show(
                            "تم استيراد الملفات بنجاح");
                    }
                    else
                    {
                        MessageBox.Show(
                            "تعذر استيراد بعض الملفات\n" + errors);
                    }
                }
            }
        }
    }
}
using System;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace Cur_rencyAPP
{
    public partial class HistoryForm : AppForm
    {
        RateArchive archive;

        DateTimePicker dtFrom;
        DateTimePicker dtTo;

        ComboBox cmbCurrency;

        Chart chart;

        Label lblStats;

        public HistoryForm(RateArchive archive)
        {
            InitializeComponent();

            this.archive = archive;

            Setup("التحليل التاريخي مقابل الدولار");

            AddLabel("من تاريخ", 610, 65, 110);

            dtFrom = AddControl(
                new DateTimePicker(), 400, 65, 200);

            AddLabel("إلى تاريخ", 610, 110, 110);

            dtTo = AddControl(
                new DateTimePicker(), 400, 110, 200);

            dtFrom.Format = DateTimePickerFormat.Custom;
            dtTo.Format = DateTimePickerFormat.Custom;

            dtFrom.CustomFormat = "dd-MM-yyyy";
            dtTo.CustomFormat = "dd-MM-yyyy";

            AddLabel("العملة", 245, 65, 100);

            cmbCurrency = AddCombo(40, 65, 190);

            AddButton("عرض الرسم",
                40, 105, 190, ShowChart);

            chart = AddControl(
                new Chart(), 20, 165, 720, 295);

            chart.BackColor = Color.White;

            ChartArea area = new ChartArea("Area1");

            area.AxisX.Title = "التاريخ";

            area.AxisX.LabelStyle.Format = "dd-MM-yyyy";

            area.AxisX.IntervalType =
                DateTimeIntervalType.Days;

            area.AxisY.Title = "السعر لكل دولار";

            area.AxisY.IsStartedFromZero = false;

            area.AxisX.MajorGrid.LineColor = Color.LightGray;
            area.AxisY.MajorGrid.LineColor = Color.LightGray;

            chart.ChartAreas.Add(area);

            lblStats = AddLabel("", 15, 470, 730, 55);

            LoadCurrencies();
        }

        private void LoadCurrencies()
        {
            var currencies = archive.Days
                .SelectMany(d => d.Rates.Keys)
                .Where(c => c != "USD")
                .Distinct()
                .OrderBy(c => c);

            foreach (string code in currencies)
            {
                cmbCurrency.Items.Add(code);
            }

            if (cmbCurrency.Items.Count > 0)
            {
                if (cmbCurrency.Items.Contains("ILS"))
                    cmbCurrency.SelectedItem = "ILS";
                else
                    cmbCurrency.SelectedIndex = 0;
            }

            if (archive.Latest != null)
            {
                DateTime first = archive.Days.First().Date;

                DateTime last = archive.Latest.Date;

                if (first >= dtFrom.MinDate &&
                    first <= dtFrom.MaxDate)
                {
                    dtFrom.Value = first;
                }

                if (last >= dtTo.MinDate &&
                    last <= dtTo.MaxDate)
                {
                    dtTo.Value = last;
                }
            }
            else
            {
                lblStats.Text = "لا توجد بيانات للتحليل";
            }
        }

        private void ShowChart()
        {
            chart.Series.Clear();

            lblStats.Text = "";

            if (cmbCurrency.SelectedIndex == -1)
            {
                MessageBox.Show("لا توجد عملات متاحة");
                return;
            }

            DateTime start = dtFrom.Value.Date;
            DateTime end = dtTo.Value.Date;

            if (start > end)
            {
                MessageBox.Show(
                    "تاريخ البداية يجب ألا يتجاوز تاريخ النهاية");

                return;
            }

            string code = cmbCurrency.Text;

            var data = archive.GetHistory(code, start, end);

            if (data.Count == 0)
            {
                MessageBox.Show("لا توجد بيانات لهذه الفترة");
                return;
            }

            Series series = new Series(code);

            series.ChartArea = "Area1";

            series.ChartType = SeriesChartType.Line;

            series.XValueType = ChartValueType.DateTime;

            series.Color = Color.SteelBlue;

            series.BorderWidth = 3;

            series.MarkerStyle = MarkerStyle.Circle;

            series.MarkerSize = 8;

            chart.Series.Add(series);

            double totalDays =
                (data.Last().Date - data.First().Date).TotalDays;

            chart.ChartAreas[0].AxisX.Interval =
                Math.Max(1, Math.Ceiling(totalDays / 6));

            chart.ChartAreas[0].AxisY.Title =
                code + " لكل دولار";

            foreach (RateDay day in data)
            {
                series.Points.AddXY(
                    day.Date.ToOADate(),
                    (double)day.Rates[code]);
            }

            var prices = data.Select(
                d => d.Rates[code]).ToList();

            decimal min = prices.Min();

            decimal max = prices.Max();

            decimal average = prices.Average();

            lblStats.Text = string.Format(
                CultureInfo.InvariantCulture,
                "عدد الأيام {0}     أدنى سعر {1:F4}     أعلى سعر {2:F4}     المتوسط {3:F4}",
                prices.Count, min, max, average);
        }
    }
}
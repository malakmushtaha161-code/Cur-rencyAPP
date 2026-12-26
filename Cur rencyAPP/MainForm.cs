using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Cur_rencyAPP
{
    public partial class MainForm : AppForm
    {
        Panel menu = new Panel();
        Panel content = new Panel();

        Button btnMenu;

        RateArchive archive =
            new RateArchive(new JsonRateReader());

        List<Tuple<string, string>> favorites =
            new List<Tuple<string, string>>();

        public MainForm()
        {
            InitializeComponent();

            Setup("نظام تحويل العملات", 950, 540, false);

            menu.Dock = DockStyle.Right;
            menu.Width = 190;
            menu.BackColor = Color.FromArgb(25, 60, 95);

            content.Dock = DockStyle.Fill;

            Controls.Add(content);
            Controls.Add(menu);

            btnMenu = AddMenuButton(
                "القائمة", 15, ToggleMenu);

            AddMenuButton("الرئيسية", 75, ShowHome);

            AddMenuButton("أسعار العملات", 135,
                () => OpenForm(new RatesForm(archive)));

            AddMenuButton("تحويل العملات", 195,
                () => OpenConverter("USD", null));

            AddMenuButton("المفضلة", 255,
                () => OpenForm(
                    new FavoritesForm(favorites, OpenConverter)));

            AddMenuButton("التحليل التاريخي", 315,
                () => OpenForm(new HistoryForm(archive)));

            AddMenuButton("تسجيل الخروج", 375, Logout);
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            string errors = archive.LoadFiles();

            ShowHome();

            if (errors != "")
                MessageBox.Show(errors);
        }

        private Button AddMenuButton(string text,
            int y, Action action)
        {
            Button btn = AddButton(text, 8, y, 174, action);

            menu.Controls.Add(btn);

            return btn;
        }

        private void ToggleMenu()
        {
            bool hide = menu.Width == 190;

            menu.Width = hide ? 60 : 190;

            foreach (Control item in menu.Controls)
            {
                item.Visible = !hide || item == btnMenu;
            }

            btnMenu.Width = menu.Width - 16;

            btnMenu.Text = hide ? "☰" : "القائمة";
        }

        private void OpenForm(Form form)
        {
            if (content.Controls.Count > 0)
            {
                content.Controls[0].Dispose();
            }

            form.TopLevel = false;

            form.FormBorderStyle = FormBorderStyle.None;

            form.Dock = DockStyle.Fill;

            content.Controls.Add(form);

            form.Show();
        }

        private void ShowHome()
        {
            OpenForm(new HomeForm(archive.Latest));
        }

        private void OpenConverter(string from, string to)
        {
            RateDay day = archive.Latest;

            if (day == null)
            {
                MessageBox.Show(
                    "يرجى تحميل أسعار العملات أولاً");

                return;
            }

            if (to == null)
            {
                if (day.Rates.ContainsKey("ILS"))
                {
                    to = "ILS";
                }
                else
                {
                    to = day.Rates.Keys.FirstOrDefault(
                        x => x != "USD") ?? "USD";
                }
            }

            if (!day.Rates.ContainsKey(from) ||
                !day.Rates.ContainsKey(to))
            {
                MessageBox.Show(
                    "العملات غير متوفرة في أحدث ملف");

                return;
            }

            OpenForm(new ConvertForm(
                day, favorites, from, to));
        }

        private void Logout()
        {
            favorites.Clear();

            DialogResult = DialogResult.OK;
        }
    }

    public class HomeForm : AppForm
    {
        public HomeForm(RateDay day)
        {
            Setup("نظام تحويل العملات");

            AddLabel("مرحباً بك في نظام تحويل العملات",
                80, 120, 600, 50);

            AddLabel("يمكنك استعراض الأسعار وتحويل العملات",
                80, 185, 600);

            AddLabel("وإدارة المفضلة وتحليل أسعار الصرف",
                80, 230, 600);

            AddLabel("اختر إحدى الوظائف من القائمة الجانبية",
                80, 290, 600);

            if (day == null)
            {
                AddLabel("لا توجد أسعار، يرجى استيراد الملفات",
                    80, 365, 600);
            }
            else
            {
                AddLabel("آخر تحديث للأسعار " + day,
                    80, 365, 600);
            }
        }
    }
}
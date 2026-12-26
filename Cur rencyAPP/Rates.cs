using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Text;

namespace Cur_rencyAPP
{
    [DataContract]
    public class RateDay
    {
        [DataMember(Name = "date")]
        public string DateText { get; private set; }

        [DataMember(Name = "base")]
        public string BaseCurrency { get; private set; }

        [DataMember(Name = "rates")]
        public Dictionary<string, decimal> Rates { get; private set; }

        public DateTime Date { get; private set; }

        public void Validate()
        {
            DateTime d;

            if (!DateTime.TryParseExact(DateText, "yyyy-MM-dd",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None, out d))
            {
                throw new Exception("تاريخ الملف غير صحيح");
            }

            if (BaseCurrency != "USD")
                throw new Exception("العملة الأساسية يجب أن تكون USD");

            if (Rates == null || Rates.Count == 0)
                throw new Exception("لا توجد أسعار في الملف");

            if (!Rates.ContainsKey("USD") || Rates["USD"] != 1)
                throw new Exception("سعر الدولار يجب أن يساوي 1");

            foreach (var item in Rates)
            {
                if (item.Value <= 0)
                    throw new Exception("يوجد سعر غير صحيح");

                if (item.Key.Length != 3 ||
                    item.Key.Any(c => c < 'A' || c > 'Z'))
                {
                    throw new Exception("رمز العملة غير صحيح");
                }
            }

            Date = d;
        }

        public decimal ConvertAmount(decimal amount,
            string from, string to)
        {
            if (amount < 0)
                throw new ArgumentException("المبلغ غير صحيح");

            return amount * (Rates[to] / Rates[from]);
        }

        public override string ToString()
        {
            return Date.ToString("dd-MM-yyyy",
                CultureInfo.InvariantCulture);
        }
    }

    public interface IRateReader
    {
        RateDay Read(string json);
    }

    public class JsonRateReader : IRateReader
    {
        public RateDay Read(string json)
        {
            var settings = new DataContractJsonSerializerSettings();

            settings.UseSimpleDictionaryFormat = true;

            var serializer = new DataContractJsonSerializer(
                typeof(RateDay), settings);

            byte[] data = Encoding.UTF8.GetBytes(json);

            using (MemoryStream stream = new MemoryStream(data))
            {
                RateDay day = serializer.ReadObject(stream) as RateDay;

                if (day == null)
                    throw new Exception("الملف فارغ");

                day.Validate();

                return day;
            }
        }
    }

    public class RateArchive
    {
        private SortedList<DateTime, RateDay> days =
            new SortedList<DateTime, RateDay>();

        private IRateReader reader;

        private string folder = Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory, "Data");

        public RateArchive(IRateReader reader)
        {
            this.reader = reader;
        }

        public IEnumerable<RateDay> Days
        {
            get { return days.Values; }
        }

        public RateDay Latest
        {
            get
            {
                if (days.Count == 0)
                    return null;

                return days.Values[days.Count - 1];
            }
        }

        public string LoadFiles()
        {
            try
            {
                Directory.CreateDirectory(folder);

                string[] files = Directory.GetFiles(folder, "*.json");

                return ImportFiles(files, false);
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public string ImportFiles(string[] files, bool save)
        {
            string errors = "";

            foreach (string file in files)
            {
                try
                {
                    string json = File.ReadAllText(file);

                    RateDay day = reader.Read(json);

                    if (save)
                    {
                        Directory.CreateDirectory(folder);

                        string path = Path.Combine(
                            folder, day.DateText + ".json");

                        File.WriteAllText(path, json);
                    }

                    days[day.Date] = day;
                }
                catch (Exception ex)
                {
                    errors += Path.GetFileName(file)
                        + " - " + ex.Message
                        + Environment.NewLine;
                }
            }

            return errors;
        }

        public List<RateDay> GetHistory(string code,
            DateTime start, DateTime end)
        {
            return days.Values.Where(d =>
                d.Date >= start &&
                d.Date <= end &&
                d.Rates.ContainsKey(code)).ToList();
        }

        public string GetCurrencyName(string code)
        {
            switch (code)
            {
                case "USD": return "دولار أمريكي";
                case "ILS": return "شيكل";
                case "JOD": return "دينار أردني";
                case "EGP": return "جنيه مصري";
                case "SAR": return "ريال سعودي";
                case "AED": return "درهم إماراتي";
                case "KWD": return "دينار كويتي";
                case "QAR": return "ريال قطري";
                case "BHD": return "دينار بحريني";
                case "OMR": return "ريال عماني";
                case "TRY": return "ليرة تركية";
                default: return code;
            }
        }
    }
}
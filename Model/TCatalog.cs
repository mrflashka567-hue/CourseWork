using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.Serialization.Formatters.Binary;
using System.IO;

namespace StoreSmartphone.Model
{
    [Serializable]
    internal class TCatalog
    {
        private string nameCatalog;// Наименование каталога
        DateTime date;// дата формирование 
        private List<TSmartphone> smartphones;
        public DateTime Date => date;
        
        public int PhoneCount => smartphones.Count;
        
        public TSmartphone this[int index]
        {
            get { return smartphones[index]; }
            set { smartphones[index] = value; }
        }
        public string Name
        {
            get { return nameCatalog; }
            set { nameCatalog = value; }
        }
        public TCatalog(string nameCatalog, DateTime date, List<TSmartphone> smartphones)
        {
            this.nameCatalog = nameCatalog;
            this.date = date;
            this.smartphones = smartphones ?? new List<TSmartphone>();
        }

        // Сохраниение каталога в бинарный файл
        public void SaveToFile(string fileName)
        {
            using (FileStream fs = new FileStream(fileName, FileMode.Create))
            {
                BinaryFormatter bf = new BinaryFormatter();
                bf.Serialize(fs, this);
            }
        }

        // Загрузка каталога из бинарного файла (статический метод)
        public static TCatalog LoadFromFile(string fileName)
        {
            using (FileStream fs = new FileStream(fileName, FileMode.Open))
            {
                BinaryFormatter bf = new BinaryFormatter();
                return (TCatalog)bf.Deserialize(fs);
            }
        }
        public double GetAveragePriceByBrand(string brand)
        {
            if (smartphones.Count == 0) return double.NaN;
            double sum = 0;
            int count = 0;
            foreach (var p in smartphones)
                if (p.NameCompany.Equals(brand, StringComparison.OrdinalIgnoreCase))
                { sum += p.Price; count++; }
            return count == 0 ? double.NaN : sum / count;
        }
        // Возвращает строку с полной информацией о каталоге
        public string GetCatalogInfo()
        {
            if (smartphones.Count == 0)
            {
                return "Каталог пуст.";
            }
            string result = $"КАТАЛОГ: {nameCatalog}\nДата: {date.ToShortDateString()}\n";
            result += $"Количество смартфонов: {smartphones.Count}\n\n";
            foreach (var phone in smartphones)
            {
                result += $"Компания: {phone.NameCompany}\nМодель: {phone.Model}\nОЗУ: {phone.VRAM} ГБ" +
                    $"\nЦвет: {phone.Color}\nЦена: {phone.Price} руб.\n\n";
            }
            return result;
        }
        // Возвращает строку: самый дорогой и самый дешёвый
        public string GetExpensiveAndCheapText()
        {
            if (smartphones.Count == 0) return "Нет смартфонов.";
            TSmartphone expensive = smartphones[0];
            TSmartphone cheap = smartphones[0];
            foreach (var p in smartphones)
            {
                if (p.Price > expensive.Price) expensive = p;
                if (p.Price < cheap.Price) cheap = p;
            }
            return $"Самый дорогой:\n{FormatPhoneShort(expensive)}\n\nСамый дешёвый:\n{FormatPhoneShort(cheap)}";
        }
        // Возвращает строку со смартфонами заданного цвета
        public string GetPhonesByColorText(string color)
        {
            var found = smartphones.FindAll(p => p.Color.Equals(color, StringComparison.OrdinalIgnoreCase));
            if (found.Count == 0) return $"Смартфонов цвета '{color}' не найдено.";
            string result = $"Смартфоны цвета {color}:\n";
            foreach (var p in found)
                result += $"{p.NameCompany} {p.Model} – {p.Price} руб.\n";
            return result;
        }
        // Возвращает строку с сортировкой по ОЗУ
        public string GetSortedByVRAMText()
        {
            if (smartphones.Count == 0) return "Нет смартфонов.";
            var sorted = new List<TSmartphone>(smartphones);
            sorted.Sort((a, b) => a.VRAM.CompareTo(b.VRAM));
            string result = "Сортировка по ОЗУ (возрастание):\n";
            foreach (var p in sorted)
                result += $"{p.NameCompany} {p.Model} – {p.VRAM} ГБ – {p.Price} руб.\n";
            return result;
        }
        // Возвращает строку с сортировкой по модели
        public string GetSortedByModelText()
        {
            if (smartphones.Count == 0) return "Нет смартфонов.";
            var sorted = new List<TSmartphone>(smartphones);
            sorted.Sort((a, b) => a.Model.CompareTo(b.Model));
            string result = "Сортировка по модели (алфавит):\n";
            foreach (var p in sorted)
                result += $"{p.NameCompany} {p.Model} – {p.VRAM} ГБ – {p.Price} руб.\n";
            return result;
        }
        private string FormatPhoneShort(TSmartphone p)
        {
            return $"{p.NameCompany} {p.Model}, {p.VRAM} ГБ, {p.Color}, {p.Price} руб.";
        }
        public List<TSmartphone> GetSmartphones() => new List<TSmartphone>(smartphones);

        // Добавление смартфона
        public void AddSmartphone(TSmartphone phone)
        {
            smartphones.Add(phone);
        }
    }
}

using System;

namespace StoreSmartphone.Model
{
    [Serializable]
    internal class TSmartphone
    {
        string nameCompany;
        string model;
        int vRAM;
        string color;
        double price;

        // Свойства для доступа к закрытым полям
        public string NameCompany
        {
            get{return nameCompany;}
            set{nameCompany = value;}
        }
        public string Model
        {
            get{return model;}
            set{model = value;}
        }
        public int VRAM
        {
            get{return vRAM;}
            set{ vRAM = value; }
        }
        public string Color
        {
            get{return color;}
            set{color = value;}
        }
        public double Price
        {
            get{return price;}
            set
            {
                if (value < 0)
                    throw new ArgumentException("Цена не может быть отрицательной.");
                price = value;
            }
        }
        public TSmartphone(string nameCompany, string model, int vRAM, string color, double price)
        {
            NameCompany = nameCompany;
            Model = model;
            VRAM = vRAM;
            Color = color;
            Price = price;
        }
    }
}

using System;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;

namespace ClassLibraryCompany
{
    [Serializable]
    public class Products : IValidatable //класс продукта
    {
        private static int _nextProductId = 0;
        public static int NextProductId
        {
            get
            {
                _nextProductId++;
                return _nextProductId;
            }
            set
            {
                _nextProductId = value;
            }
        }

        public int Id { get; }
        public string Name { get; set; } = "";
        public string Description { get; set; } = "";
        public decimal DeliveryCost { get; set; } = 0;//стоимость доставки

        public bool IsValid//проверяет что все поля корректны
        {
            get => !string.IsNullOrWhiteSpace(Name) && DeliveryCost >= 0;
            
        }

        /// <summary>
        ///конструктор по умолчанию
        /// </summary>
        public Products() => Id = NextProductId;

        public Products(string name, string description, decimal deliveryCost)
        {
            if (name == null)
                Name = "";
            else
                Name = name;
            Description = description ?? "";
            DeliveryCost = Math.Max(0, deliveryCost);
            Id = NextProductId;
        }


        public override string ToString()
        {
            return $"ID: {Id} | Название: {Name} | Описание: {Description} | Доставка:{DeliveryCost}";
        }
    }

}

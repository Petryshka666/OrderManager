using System;
using System.Text.RegularExpressions;


namespace ClassLibraryCompany
{
    [Serializable]
    public class Customer : IValidatable //класс клиента
    {
        private static int _nextCustomerId = 0;//статический счетчик
        public static int NextCustomerId
        {
            get
            {
                _nextCustomerId++;
                return _nextCustomerId;
            }
            set
            {
                _nextCustomerId = value;
            }
        }


        public string Name { get; set; } = "";
        public string Adress { get; set; } = "";
        public string Phone { get; set; } = "";

        public string Chief { get; set; } = "";//контактное лицо

      
        public bool IsValid//проверяет все ли поля корректные
        {
           
            get => !string.IsNullOrWhiteSpace(Name) && !string.IsNullOrWhiteSpace(Chief) && !string.IsNullOrWhiteSpace(Adress)&&Regex.IsMatch(Phone, @"^\+?\d+$");//регулярка, чтобы в телефоне были только цифры
        }
        public int Id { get; }

        public Customer() => Id = NextCustomerId;//установка id

        public Customer(string name, string adress, string phone, string chief)
        {
            if (name == null)
                Name = "";
            else
                Name = name;

            Id = NextCustomerId;
            Chief = chief;
            Adress= adress;
            Phone = phone;
        }

        public override string ToString()
        {
            return $"ID: {Id} | Наименование заказчика: {Name} | Адрес: {Adress} | Телефон: {Phone} | Контактное лицо: {Chief}";
        }
    }

}

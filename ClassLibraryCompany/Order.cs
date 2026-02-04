using System;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;

namespace ClassLibraryCompany
{
    [Serializable]
    public class Order : IValidatable//заказ
    {

        public Products Product { get; set; }
        public Customer Customer { get; set; }

        public int Count { get; set; } = 0;

        public DateTime Date { get; set; } = DateTime.Today;//дата расхода

        public bool IsValid
        {
            get
            {
                if (Product != null && Customer != null && Count >= 0 && Date <= DateTime.Today) return true;
                return false;
            }
        }


        public Order() { }

        public Order(Products product, Customer customer, int count, DateTime date)
        {
            Product = product;
            Customer = customer;
            
            Count = Math.Max(0, count);//чтобы не было отрицательного кол-ва
            Date = date <= DateTime.Today ? date : DateTime.Today;
        }


        public override string ToString()
        {
            return $"Дата: {Date:dd.MM.yyyy} | Количество: {Count} | Товар: {Product?.Name} | Заказчи: {Customer?.Name}";
        }
    }

}

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;
using System.Xml.Serialization;
using System.Xml;
using Newtonsoft.Json;



namespace ClassLibraryCompany.Serialization
{
    [Serializable]
    public class CompanySerializable
    {
        public CompanySerializable() { }
        public List<Customer> customers { get; set; } = new List<Customer>();
        public List<Products> products { get; set; } = new List<Products>();
        public List<OrderSerializable> orders { get; set; } = new List<OrderSerializable>();

        public static void Save(string fileName, SerializeType type)
        {
            var companySerializable = new CompanySerializable();
            var company = Company.Instance;
            foreach (var customer in company.Customers)
            {
                companySerializable.customers.Add(customer);//добавляю в коллекции
            }
            foreach (var product in company.Products)
            {
                companySerializable.products.Add(product);
            }
            foreach (var order in company.Orders)
            {
                companySerializable.orders.Add(new OrderSerializable//вместо класса order упрощенный класс для сериализации пригодный
                {
                    CustomerId = order.Customer.Id,
                    ProductId = order.Product.Id,
                    Count = order.Count,
                    Date = order.Date
                });
            }
            switch (type)//тип сериализации выбираю
            {
                case SerializeType.XML:
                    XmlSerializer xmlSerializer = new XmlSerializer(typeof(CompanySerializable));//создаю сериализатор xml для заданного типа
                    using (StreamWriter xmlStreamWriter = new StreamWriter(fileName))//fileName - путь куда сериализую. Текстовые форматы (XML/JSON) требуют текстовых адаптеров (StreamWriter), чтобы правильно обрабатывать кодировку и символы и скрыть байт-ориентированные методы
                    {
                        xmlSerializer.Serialize(xmlStreamWriter, companySerializable);
                    }
                    break;
                case SerializeType.JSON:
                    using (StreamWriter jsonStreamWriter = File.CreateText(fileName))
                    {
                        JsonSerializer jsonSerializer = new JsonSerializer { Formatting = Newtonsoft.Json.Formatting.Indented };//Formatting = Formatting.Indented, JSON будет отформатирован с отступами и переносами строк, что делает его читаемым для человека, по умолчанию все атрибуты объекта в строку
                        jsonSerializer.Serialize(jsonStreamWriter, companySerializable);
                    }
                    break;
                case SerializeType.Binary:
                    BinaryFormatter formatter = new BinaryFormatter();
                    using (FileStream binaryFileStream = new FileStream(fileName, FileMode.OpenOrCreate))//поток обязательно. Бинарный формат работает напрямую с байтами, поэтому нужен голый поток, такой как FileStream(поток привязанный к файлу)
                    {
                        formatter.Serialize(binaryFileStream, companySerializable);
                    }
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(type), type, null);
            }
        }

        public static void Load(string fileName, SerializeType type)
        {
            CompanySerializable companySerializable;
            switch (type)
            {
                case SerializeType.XML:
                    XmlSerializer xmlSerializer = new XmlSerializer(typeof(CompanySerializable));
                    using (StreamReader streamReader = new StreamReader(fileName))//обёртка над потоком для чтения текста. Читает данные как строки или символы, а не как байты
                    {
                        companySerializable = (CompanySerializable)xmlSerializer.Deserialize(streamReader);
                    }
                    break;
                case SerializeType.JSON:
                    using (StreamReader jsonStreamReader = File.OpenText(fileName))
                    {
                        JsonSerializer jsonSerializer = new JsonSerializer();
                        companySerializable = (CompanySerializable)jsonSerializer.Deserialize(jsonStreamReader, typeof(CompanySerializable));
                    }
                    break;
                case SerializeType.Binary:
                    BinaryFormatter formatter = new BinaryFormatter();
                    using (FileStream binaryFileStream = new FileStream(fileName, FileMode.Open))//низкоуровневая работа с файлами на уровне байтов. позволяет читать и записывать байты в файл или из файла
                    {
                        companySerializable = (CompanySerializable)formatter.Deserialize(binaryFileStream);
                    }
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(type), type, null);
            }

            var company = Company.Instance;//получу синглтон

            //получу старые коллекции
            var companyCustomers = company.Customers.ToList();
            var companyProducts = company.Products.ToList();
            var companyOrders = company.Orders.ToList();
            
            //очищу коллекции
            foreach (var companyCustomer in companyCustomers)
            {
                company.RemoveCustomer(companyCustomer.Id);
            }
            foreach (var companyProduct in companyProducts)
            {
                company.RemoveProduct(companyProduct.Id);
            }
            foreach (var companyOrder in companyOrders)
            {
                company.RemoveOrder(companyOrder);
            }
            //пока словари без расходов, подложка для них, расходы потом
            var customers = new Dictionary<int, Customer>();
            var products = new Dictionary<int, Products>();
            
            int maxCustomerId = 0;
            int maxProductId = 0;
            foreach (var customer in companySerializable.customers)
            {
                if (customer.Id > maxCustomerId) maxCustomerId = customer.Id;//восстанавливаю значение статичного счетчика id коллекции
                
                customers.Add(customer.Id, customer);//заполняю словарь
                company.AddCustomer(customer);//заполняю хранилище
            }
            foreach (var product in companySerializable.products)
            {
                if (product.Id > maxProductId) maxProductId = product.Id;
                products.Add(product.Id, product);
                company.AddProduct(product);
            }
            foreach (var order in companySerializable.orders)
            {
                company.AddOrder(new Order//добавляю в хранилище нормальный расход
                {
                    Product = products[order.ProductId],
                    Customer = customers[order.CustomerId],
                    Count = order.Count,
                    Date = order.Date
                });
            }
            Customer.NextCustomerId = maxCustomerId;//счетчик восстанавливаю
            Products.NextProductId = maxProductId;
        }
    }
}

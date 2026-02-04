using System;
using System.Collections.Generic;
using System.Linq;
using ClassLibraryCompany.Exceptions;

namespace ClassLibraryCompany
{
    /// <summary>
    ///хранилище всех данных системы учёта расходов (реализует паттерн одиночка)
    /// </summary>
    public class Company
    {
        //единственный экземпляр класса
        private static Company _instance;
        public static Company Instance//статический конструктор
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new Company();
                }
                return _instance;
            }
        }

        private Dictionary<int, Customer> _customers;
        private Dictionary<int, Products> _products;
        private List<Order> _orders;

        //приватный конструктор
        private Company()
        {

            _customers = new Dictionary<int, Customer>();
            _products = new Dictionary<int, Products>();
            _orders = new List<Order>();
        }



        public IEnumerable<Customer> Customers //основная цель IEnumerable<T> — позволить перебирать элементы коллекции с помощью foreach, LINQ-запросов и других стандартных механизмов, не зная, как именно реализована коллекция внутри.
        {
            get
            {
                return _customers.Values.AsEnumerable();//этот метод явно преобразует коллекцию к типу IEnumerable<Otdel>.
            }
        }
        public IEnumerable<Products> Products
        {
            get
            {
                return _products.Values.AsEnumerable();
            }
        }
        public IEnumerable<Order> Orders
        {
            get
            {
                return _orders.AsEnumerable();
            }

        }

        //события
        public event EventHandler CustomerAdded;
        public event EventHandler ProductsAdded;
        public event EventHandler OrderAdded;

        public event EventHandler CustomerRemoved;
        public event EventHandler ProductsRemoved;
        public event EventHandler OrderRemoved;


        public void AddCustomer(Customer customer)
        {

            if (!customer.IsValid)
                throw new InvalidCustomerException("Информация о заказчике заполнена некорректно");

            try
            {
                _customers.Add(customer.Id, customer);
                CustomerAdded?.Invoke(customer, EventArgs.Empty);//генерация события - в форме вызовется метод который отвественен за обновление интерфейса
            }
            catch (Exception ex)
            {
                throw new InvalidCustomerException("При добавлении заказчика произошла ошибка", ex);
            }
        }

        public void AddProduct(Products product)
        {

            if (!product.IsValid)
                throw new InvalidProductException("Информация о продукте заполнена некорректно");

            try
            {
                _products.Add(product.Id, product);
                ProductsAdded?.Invoke(product, EventArgs.Empty);
            }
            catch (Exception ex)
            {
                throw new InvalidProductException("При добавлении продукта произошла ошибка", ex);
            }
        }

        public void AddOrder(Order order)
        {
            if (!order.IsValid)
                throw new InvalidOrderException("Информация о заказе заполнена некорректно");

            try
            {
                _orders.Add(order);
                OrderAdded?.Invoke(order, EventArgs.Empty);
            }
            catch (Exception ex)
            {
                throw new InvalidOrderException("При добавлении заказа произошла ошибка", ex);
            }
        }

        public void RemoveCustomer(int customerId)
        {
            if (_customers.Remove(customerId))
            {
                CustomerRemoved?.Invoke(customerId, EventArgs.Empty);


                var removed_Orders = _orders.Where(r => r.Customer?.Id == customerId).ToList();
                foreach (var order in removed_Orders)
                {
                    RemoveOrder(order);
                }
            }
        }

        public void RemoveProduct(int productId)
        {
            if (_products.Remove(productId))
            {
                ProductsRemoved?.Invoke(productId, EventArgs.Empty);

                //удаляем все заказы этого типа
                var removed_Orders = _orders.Where(r => r.Product?.Id == productId).ToList();
                foreach (var order in removed_Orders)
                {
                    RemoveOrder(order);
                }
            }
        }

        public void RemoveOrder(Order order)
        {
            if (_orders.Remove(order))
            {
                OrderRemoved?.Invoke(order, EventArgs.Empty);
            }
        }
    }
}
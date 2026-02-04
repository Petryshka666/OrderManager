using System;
using System.Linq;
using System.Windows.Forms;
using ClassLibraryCompany;

namespace laba5
{
    public partial class Form_Order : Form
    {
        private Order _order;
        private readonly Company _company = Company.Instance;

        public Order Order
        {
            get => _order;
            set
            {
                _order = value ?? new Order();

                
                UpdateComboBoxes();

                comboBox_Customer.SelectedItem = _order.Customer;
                comboBox_Product.SelectedItem = _order.Product;
                numericUpDown_Count.Value = _order.Count;
                dateTimePicker_dataOrder.Value = _order.Date;
            }
        }

        public Form_Order()
        {
            InitializeComponent();

            //подписка на события для актуальности комбобоксов
            _company.CustomerAdded += OnCustomerChanged;
            _company.CustomerRemoved += OnCustomerChanged;
            _company.ProductsAdded += OnProductsChanged;
            _company.ProductsRemoved += OnProductsChanged;

            //UpdateComboBoxes();
        }

        private void OnCustomerChanged(object sender, EventArgs e) => UpdateComboBoxes();
        private void OnProductsChanged(object sender, EventArgs e) => UpdateComboBoxes();

        private void UpdateComboBoxes()
        {
            comboBox_Customer.DataSource = null;
            comboBox_Product.DataSource = null;

            if (_company.Customers.Any())//тут и надо мое enumerable
            {
                comboBox_Customer.DataSource = _company.Customers.ToList();
                comboBox_Customer.DisplayMember = "Name";
            }

            if (_company.Products.Any())
            {
                comboBox_Product.DataSource = _company.Products.ToList();
                comboBox_Product.DisplayMember = "Name";
            }
        }

        private void button_RashodSave_Click(object sender, EventArgs e)
        {
            var customer = comboBox_Customer.SelectedItem as Customer;
            var product = comboBox_Product.SelectedItem as Products;

            if (customer == null || product == null)
            {
                MessageBox.Show("Выберите заказчика и товар!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _order.Customer = customer;
            _order.Product = product;
            _order.Date = dateTimePicker_dataOrder.Value;
            _order.Count = (int)numericUpDown_Count.Value;

            if (_order.IsValid)
            {
               
                Close();
            }
            else
            {
                MessageBox.Show("Проверьте дату (не позже сегодня) и количество (неотрицательное)!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

       
        private void button_OrderCancel_Click(object sender, EventArgs e)
        {

            Close();
        }
    }
}
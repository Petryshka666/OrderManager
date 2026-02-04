using System;
using System.Windows.Forms;
using ClassLibraryCompany;

namespace laba5
{
    public partial class Form_Customer : Form
    {
        private Customer _customer;

        public Customer Customer
        {
            get => _customer;
            set
            {
                _customer = value ?? new Customer();
                //если объект для редактирования получен
                textBox_CustomerName.Text = _customer.Name;
                textBox_PhoneCustomer.Text = _customer.Phone;
                textBox_CustomerAdress.Text = _customer.Adress;
                textBox_Contact.Text = _customer.Chief;
            }
        }

        public Form_Customer()
        {
            InitializeComponent();
        }


        private void button_CustomerSave_Click(object sender, EventArgs e)
        {
            _customer.Name = textBox_CustomerName.Text.Trim();
            _customer.Adress = textBox_CustomerAdress.Text.Trim();
            _customer.Phone = textBox_PhoneCustomer.Text.Trim();

            _customer.Chief = textBox_Contact.Text.Trim();

            if (_customer.IsValid)
            {

                Close();
            }
            else
            {
                MessageBox.Show("Заполните форму заказчика корректно!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }


        private void button_CustomerCancel_Click(object sender, EventArgs e)
        {

            Close();
        }
    }
}
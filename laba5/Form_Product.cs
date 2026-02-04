using System;
using System.Windows.Forms;
using ClassLibraryCompany;

namespace laba5
{
    public partial class Form_Products : Form
    {
        private Products _product;

        public Products Product
        {
            get => _product;
            set
            {
                _product = value ?? new Products();
                //если изменяемый объект то заполню элементы управления
                textBox_ProductName.Text = _product.Name;
                textBox_ProductDescription.Text = _product.Description;
                numericUpDown_DeliveryCost.Value = _product.DeliveryCost;
            }
        }

        public Form_Products()
        {
            InitializeComponent();
        }

        
        private void button_ProductSave_Click(object sender, EventArgs e)
        {
            _product.Name = textBox_ProductName.Text.Trim();
            _product.Description = textBox_ProductDescription.Text;
            _product.DeliveryCost = numericUpDown_DeliveryCost.Value;

            if (_product.IsValid)
            {

                Close();
            }
            else
            {
                MessageBox.Show("Введите название и неотрицательную стоимость доставки!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

      
        private void button_ProductCancel_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
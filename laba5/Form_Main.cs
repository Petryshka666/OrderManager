using System;
using System.Windows.Forms;
using ClassLibraryCompany;
using ClassLibraryCompany.Serialization;
using WindowsFormsControlLibraryCompany;

namespace laba5
{
    public partial class Form_Main : Form
    {
        private readonly Company _company = Company.Instance;//единственный экземпляр класса company
        private readonly Form_Customer _formCustomer = new Form_Customer();//чтоб каждый раз экземпляры форм не создавать
        private readonly Form_Products _formProduct = new Form_Products();
        private readonly Form_Order _formOrder = new Form_Order();

        public Form_Main()
        {
            InitializeComponent();

            //подписка на события
            _company.CustomerAdded += OnCustomerAdded;
            _company.CustomerRemoved += OnCustomerRemoved;
            _company.ProductsAdded += OnProductsAdded;
            _company.ProductsRemoved += OnProductsRemoved;
            _company.OrderAdded += OnOrderAdded;
            _company.OrderRemoved += OnOrderRemoved;


        }
        private void Form_Main_Load(object sender, EventArgs e)
        {
            string filePath = "data.json";

            if (File.Exists(filePath))
            {
                try
                {
                   
                    CompanySerializable.Load(filePath, SerializeType.JSON);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        $"Ошибка загрузки данных из {filePath}:\n{ex.Message}",
                        "Ошибка",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                }
            }
        }
        //обработчики событий
        private void OnCustomerAdded(object sender, EventArgs e)
        {
            if (sender is Customer customer)
                AddCustomerToListView(customer);
        }

        private void OnCustomerRemoved(object sender, EventArgs e)
        {
            if (sender is int id)
            {
                for (int i = 0; i < listView_Customers.Items.Count; i++)//иду по строкам
                {
                    var item = listView_Customers.Items[i];//удаляемая строка
                    if (((Customer)item.Tag).Id == id)
                    {
                        listView_Customers.Items.RemoveAt(i);
                        break;
                    }
                }
            }
        }

        private void OnProductsAdded(object sender, EventArgs e)
        {
            if (sender is Products product)
                AddProductsToListView(product);
        }

        private void OnProductsRemoved(object sender, EventArgs e)
        {
            if (sender is int id)
            {
                for (int i = 0; i < listView_Products.Items.Count; i++)//иду по строкам
                {
                    var item = listView_Products.Items[i];
                    if (((Products)item.Tag).Id == id)
                    {
                        listView_Products.Items.RemoveAt(i);
                        break;
                    }
                }
            }
        }
        private void OnOrderAdded(object sender, EventArgs e)
        {
            if (sender is Order order)
                AddOrderToPanel(order);
        }

        private void OnOrderRemoved(object sender, EventArgs e)
        {
            if (sender is Order order)
            {
                for (int i = 0; i < panelOrders.Controls.Count; i++)
                {
                    if (panelOrders.Controls[i] is WindowsFormsControlLibraryCompany.UserControlOrder uc && uc.Order == order)
                    {
                        panelOrders.Controls.RemoveAt(i);
                        break;
                    }
                }
            }
        }


        //методы добавления в ListView
        private void AddCustomerToListView(Customer customer)
        {
            var item = new ListViewItem(customer.Id.ToString());//создаю строку
            item.SubItems.Add(customer.Name);
            item.SubItems.Add(customer.Adress);
            item.SubItems.Add(customer.Phone);
            item.SubItems.Add(customer.Chief);
            item.Tag = customer;
            listView_Customers.Items.Add(item);
        }

        private void AddProductsToListView(Products type)
        {
            var item = new ListViewItem(type.Id.ToString());
            item.SubItems.Add(type.Name);
            item.SubItems.Add(type.Description);
            item.SubItems.Add(type.DeliveryCost.ToString("C"));
            item.Tag = type;
            listView_Products.Items.Add(item);
        }

        private void AddOrderToPanel(Order order)
        {
            UserControlOrder control = new WindowsFormsControlLibraryCompany.UserControlOrder(order)//инициализирую свой эл-т управления
            {
                Dock = DockStyle.Top,//верхняя граница привязана

            };
            panelOrders.Controls.Add(control);
        }

        //обработчики меню
        private void добавитьЗаказчикаToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var customer = new Customer();
            _formCustomer.Customer = customer;
            if (_formCustomer.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    _company.AddCustomer(customer);//вызову метод который вызовет событие для обновления интерфейса
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void редактироватьЗаказчикаToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (listView_Customers.SelectedItems.Count == 0)
            {
                MessageBox.Show("Выберите отдел для редактирования!");
                return;
            }

            var customer = (Customer)listView_Customers.SelectedItems[0].Tag;
            _formCustomer.Customer = customer;
            if (_formCustomer.ShowDialog() == DialogResult.OK)
            {
                listView_Customers.SelectedItems[0].SubItems[1].Text = customer.Name;
                listView_Customers.SelectedItems[0].SubItems[2].Text = customer.Adress;
                listView_Customers.SelectedItems[0].SubItems[3].Text = customer.Phone;
                listView_Customers.SelectedItems[0].SubItems[4].Text = customer.Chief;
            }
        }


        private void добавитьТоварToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            var product = new Products();
            _formProduct.Product = product;
            if (_formProduct.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    _company.AddProduct(product);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void редактироватьТоварToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            if (listView_Products.SelectedItems.Count == 0)
            {
                MessageBox.Show("Выберите товар для редактирования!");
                return;
            }

            var product = (Products)listView_Products.SelectedItems[0].Tag;
            _formProduct.Product = product;
            if (_formProduct.ShowDialog() == DialogResult.OK)
            {
                listView_Products.SelectedItems[0].SubItems[1].Text = product.Name;
                listView_Products.SelectedItems[0].SubItems[2].Text = product.Description;
                listView_Products.SelectedItems[0].SubItems[3].Text = product.DeliveryCost.ToString("C");
            }
        }


        private void добавитьЗаказToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            var order = new Order();
            _formOrder.Order = order;
            if (_formOrder.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    _company.AddOrder(order);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void редактироватьЗаказToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            UserControlOrder selected = null;
            foreach (Control c in panelOrders.Controls)//проверяю выделен ли какой-то из пользовательских эл-тов управления
            {
                if (c is WindowsFormsControlLibraryCompany.UserControlOrder uc && uc.Selected)
                {
                    selected = uc;
                    break;
                }
            }

            if (selected == null)
            {
                MessageBox.Show("Выберите заказ для редактирования!");
                return;
            }

            _formOrder.Order = selected.Order;//передаю в форму
            if (_formOrder.ShowDialog() == DialogResult.OK)
            {

                var order = selected.Order;
                panelOrders.Controls.Remove(selected);//удаляю и добавляю заново
                AddOrderToPanel(order);
            }

        }

        //обработка клавиши Delete

        private void listView_Customers_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete && listView_Customers.SelectedItems.Count > 0)
            {
                var customer = (Customer)listView_Customers.SelectedItems[0].Tag;
                _company.RemoveCustomer(customer.Id);
            }
        }


        private void listView_Products_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete && listView_Products.SelectedItems.Count > 0)
            {
                var product = (Products)listView_Products.SelectedItems[0].Tag;
                _company.RemoveProduct(product.Id);
            }
        }



        private void save_xMLToolStripMenuItem_Click(object sender, EventArgs e)
        {
            saveFileDialogMain.Filter = "XML-файлы|*.xml|Все файлы|*.*";
            if (saveFileDialogMain.ShowDialog() == DialogResult.OK)
            {
                CompanySerializable.Save(saveFileDialogMain.FileName, SerializeType.XML);//получу имя файла в который надо сохранить и вызову сохранение соответствующего типа
            }
        }

        private void save_jSONToolStripMenuItem_Click(object sender, EventArgs e)
        {
            saveFileDialogMain.Filter = "JSON-файлы|*.json|Все файлы|*.*";
            if (saveFileDialogMain.ShowDialog() == DialogResult.OK)
            {
                CompanySerializable.Save(saveFileDialogMain.FileName, SerializeType.JSON);
            }
        }

        private void save_двоичныйToolStripMenuItem_Click(object sender, EventArgs e)
        {
            saveFileDialogMain.Filter = "Двоичные файлы|*.bin|Все файлы|*.*";
            if (saveFileDialogMain.ShowDialog() == DialogResult.OK)
            {
                CompanySerializable.Save(saveFileDialogMain.FileName, SerializeType.Binary);
            }

        }

        private void load_xMLToolStripMenuItem_Click(object sender, EventArgs e)
        {
            openFileDialogMain.Filter = "XML-файлы|*.xml|Все файлы|*.*";
            if (openFileDialogMain.ShowDialog() == DialogResult.OK)
            {
                CompanySerializable.Load(openFileDialogMain.FileName, SerializeType.XML);

            }

        }

        private void load_jSONToolStripMenuItem_Click(object sender, EventArgs e)
        {
            openFileDialogMain.Filter = "JSON-файлы|*.json|Все файлы|*.*";
            if (openFileDialogMain.ShowDialog() == DialogResult.OK)
            {
                CompanySerializable.Load(openFileDialogMain.FileName, SerializeType.JSON);
            }
        }

        private void load_двоичныйToolStripMenuItem_Click(object sender, EventArgs e)
        {
            openFileDialogMain.Filter = "Двоичные файлы|*.bin|Все файлы|*.*";
            if (openFileDialogMain.ShowDialog() == DialogResult.OK)
            {
                CompanySerializable.Load(openFileDialogMain.FileName, SerializeType.Binary);
            }
        }

        private void Form_Main_FormClosing(object sender, FormClosingEventArgs e)
        {
            
            try
            {
                CompanySerializable.Save("data.json", SerializeType.JSON);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
using System;
using System.Drawing;
using System.Windows.Forms;
using ClassLibraryCompany;

namespace WindowsFormsControlLibraryCompany
{
    public partial class UserControlOrder : UserControl
    {
        private readonly Company _company = Company.Instance;
        public Order Order { get; }

        private bool _selected;

        public bool Selected
        {
            get => _selected;
            set
            {
                _selected = value;
                UpdateBackColor();
            }
        }

        public UserControlOrder(Order order)
        {
            InitializeComponent();
            Order = order;
            RefreshData();

            //подписка на клики всех дочерних элементов
            SubscribeToAllClicks(this);
        }

        //рекурсия
        private void SubscribeToAllClicks(Control control)
        {
            control.MouseDown += (s, e) => SetAsSelected();
           

            //подписка на все вложенные контроли
            foreach (Control child in control.Controls)
            {
                SubscribeToAllClicks(child);
            }
        }

        private void RefreshData()
        {
            textBoxDate.Text = Order.Date.ToString("dd.MM.yyyy");
            textBoxCount.Text = Order.Count.ToString();
            textBoxProduct.Text = Order.Product?.Name ?? "";
            textBoxCustomer.Text = Order.Customer?.Name ?? "";

            UpdateBackColor();
        }

        private void UpdateBackColor()
        {
            if (_selected)
            {
                BackColor = Color.CornflowerBlue;
                return;
            }

            TimeSpan diff = DateTime.Today - Order.Date.Date;

            if (diff.TotalDays > 30)
            {
                BackColor = Color.LightCoral;
                ForeColor = Color.Black;
            }
            else if (diff.TotalDays > 7)
            {
                BackColor = Color.LightGoldenrodYellow;
                ForeColor = Color.Black;
            }
            else
            {
                BackColor = Color.LightGreen;
                ForeColor = Color.Black;
            }
        }

        //метод для установки выделения
        private void SetAsSelected()
        {
            //снятие выделения со всех соседних заказов в той же панели
            if (Parent != null)
            {
                foreach (Control ctrl in Parent.Controls)
                {
                    if (ctrl is UserControlOrder other && other != this)
                    {
                        other.Selected = false;
                    }
                }
            }

            //выделяем текущий
            Selected = true;
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            SetAsSelected();

            try
            {
                _company.RemoveOrder(Order);
            }
            catch (Exception)
            {
                MessageBox.Show("Не удалось удалить запись о заказе.", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
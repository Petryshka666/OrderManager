namespace laba5
{
    partial class Form_Main
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();
            ЗаказчикToolStripMenuItem = new ToolStripMenuItem();
            добавитьЗаказчикаToolStripMenuItem = new ToolStripMenuItem();
            редактироватьЗаказчикаToolStripMenuItem = new ToolStripMenuItem();
            ТоварToolStripMenuItem = new ToolStripMenuItem();
            добавитьТоварToolStripMenuItem1 = new ToolStripMenuItem();
            редактироватьТоварToolStripMenuItem1 = new ToolStripMenuItem();
            расходыToolStripMenuItem = new ToolStripMenuItem();
            добавитьЗаказToolStripMenuItem2 = new ToolStripMenuItem();
            редактироватьЗаказToolStripMenuItem2 = new ToolStripMenuItem();
            менюToolStripMenuItem = new ToolStripMenuItem();
            сохранитьToolStripMenuItem = new ToolStripMenuItem();
            binaryToolStripMenuItem = new ToolStripMenuItem();
            xMLToolStripMenuItem = new ToolStripMenuItem();
            jSONToolStripMenuItem = new ToolStripMenuItem();
            загрузитьToolStripMenuItem = new ToolStripMenuItem();
            binaryToolStripMenuItem1 = new ToolStripMenuItem();
            xMLToolStripMenuItem1 = new ToolStripMenuItem();
            jSONToolStripMenuItem1 = new ToolStripMenuItem();
            tabControl1 = new TabControl();
            tabPage_Customer = new TabPage();
            listView_Customers = new ListView();
            columnHeader_CustomerId = new ColumnHeader();
            columnHeader_CustomerName = new ColumnHeader();
            columnHeader_Adress = new ColumnHeader();
            columnHeader_Phone = new ColumnHeader();
            columnHeader_Contact = new ColumnHeader();
            tabPage_Product = new TabPage();
            listView_Products = new ListView();
            columnHeader_ProductId = new ColumnHeader();
            columnHeader_ProductName = new ColumnHeader();
            columnHeader_ProductDescription = new ColumnHeader();
            columnHeader_ProductDeliveryCost = new ColumnHeader();
            tabPage_Order = new TabPage();
            panelOrders = new Panel();
            saveFileDialogMain = new SaveFileDialog();
            openFileDialogMain = new OpenFileDialog();
            menuStrip1.SuspendLayout();
            tabControl1.SuspendLayout();
            tabPage_Customer.SuspendLayout();
            tabPage_Product.SuspendLayout();
            tabPage_Order.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.BackColor = SystemColors.ActiveBorder;
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { ЗаказчикToolStripMenuItem, ТоварToolStripMenuItem, расходыToolStripMenuItem, менюToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 28);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // ЗаказчикToolStripMenuItem
            // 
            ЗаказчикToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { добавитьЗаказчикаToolStripMenuItem, редактироватьЗаказчикаToolStripMenuItem });
            ЗаказчикToolStripMenuItem.Name = "ЗаказчикToolStripMenuItem";
            ЗаказчикToolStripMenuItem.Size = new Size(85, 24);
            ЗаказчикToolStripMenuItem.Text = "Заказчик";
            // 
            // добавитьЗаказчикаToolStripMenuItem
            // 
            добавитьЗаказчикаToolStripMenuItem.Name = "добавитьЗаказчикаToolStripMenuItem";
            добавитьЗаказчикаToolStripMenuItem.Size = new Size(194, 26);
            добавитьЗаказчикаToolStripMenuItem.Text = "Добавить";
            добавитьЗаказчикаToolStripMenuItem.Click += добавитьЗаказчикаToolStripMenuItem_Click;
            // 
            // редактироватьЗаказчикаToolStripMenuItem
            // 
            редактироватьЗаказчикаToolStripMenuItem.Name = "редактироватьЗаказчикаToolStripMenuItem";
            редактироватьЗаказчикаToolStripMenuItem.Size = new Size(194, 26);
            редактироватьЗаказчикаToolStripMenuItem.Text = "Редактировать";
            редактироватьЗаказчикаToolStripMenuItem.Click += редактироватьЗаказчикаToolStripMenuItem_Click;
            // 
            // ТоварToolStripMenuItem
            // 
            ТоварToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { добавитьТоварToolStripMenuItem1, редактироватьТоварToolStripMenuItem1 });
            ТоварToolStripMenuItem.Name = "ТоварToolStripMenuItem";
            ТоварToolStripMenuItem.Size = new Size(65, 24);
            ТоварToolStripMenuItem.Text = "Товар";
            // 
            // добавитьТоварToolStripMenuItem1
            // 
            добавитьТоварToolStripMenuItem1.Name = "добавитьТоварToolStripMenuItem1";
            добавитьТоварToolStripMenuItem1.Size = new Size(194, 26);
            добавитьТоварToolStripMenuItem1.Text = "Добавить";
            добавитьТоварToolStripMenuItem1.Click += добавитьТоварToolStripMenuItem1_Click;
            // 
            // редактироватьТоварToolStripMenuItem1
            // 
            редактироватьТоварToolStripMenuItem1.Name = "редактироватьТоварToolStripMenuItem1";
            редактироватьТоварToolStripMenuItem1.Size = new Size(194, 26);
            редактироватьТоварToolStripMenuItem1.Text = "Редактировать";
            редактироватьТоварToolStripMenuItem1.Click += редактироватьТоварToolStripMenuItem1_Click;
            // 
            // расходыToolStripMenuItem
            // 
            расходыToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { добавитьЗаказToolStripMenuItem2, редактироватьЗаказToolStripMenuItem2 });
            расходыToolStripMenuItem.Name = "расходыToolStripMenuItem";
            расходыToolStripMenuItem.Size = new Size(61, 24);
            расходыToolStripMenuItem.Text = "Заказ";
            // 
            // добавитьЗаказToolStripMenuItem2
            // 
            добавитьЗаказToolStripMenuItem2.Name = "добавитьЗаказToolStripMenuItem2";
            добавитьЗаказToolStripMenuItem2.Size = new Size(194, 26);
            добавитьЗаказToolStripMenuItem2.Text = "Добавить";
            добавитьЗаказToolStripMenuItem2.Click += добавитьЗаказToolStripMenuItem2_Click;
            // 
            // редактироватьЗаказToolStripMenuItem2
            // 
            редактироватьЗаказToolStripMenuItem2.Name = "редактироватьЗаказToolStripMenuItem2";
            редактироватьЗаказToolStripMenuItem2.Size = new Size(194, 26);
            редактироватьЗаказToolStripMenuItem2.Text = "Редактировать";
            редактироватьЗаказToolStripMenuItem2.Click += редактироватьЗаказToolStripMenuItem2_Click;
            // 
            // менюToolStripMenuItem
            // 
            менюToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { сохранитьToolStripMenuItem, загрузитьToolStripMenuItem });
            менюToolStripMenuItem.Name = "менюToolStripMenuItem";
            менюToolStripMenuItem.Size = new Size(65, 24);
            менюToolStripMenuItem.Text = "Меню";
            // 
            // сохранитьToolStripMenuItem
            // 
            сохранитьToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { binaryToolStripMenuItem, xMLToolStripMenuItem, jSONToolStripMenuItem });
            сохранитьToolStripMenuItem.Name = "сохранитьToolStripMenuItem";
            сохранитьToolStripMenuItem.Size = new Size(166, 26);
            сохранитьToolStripMenuItem.Text = "Сохранить";
            // 
            // binaryToolStripMenuItem
            // 
            binaryToolStripMenuItem.Name = "binaryToolStripMenuItem";
            binaryToolStripMenuItem.Size = new Size(133, 26);
            binaryToolStripMenuItem.Text = "Binary";
            binaryToolStripMenuItem.Click += save_двоичныйToolStripMenuItem_Click;
            // 
            // xMLToolStripMenuItem
            // 
            xMLToolStripMenuItem.Name = "xMLToolStripMenuItem";
            xMLToolStripMenuItem.Size = new Size(133, 26);
            xMLToolStripMenuItem.Text = "XML";
            xMLToolStripMenuItem.Click += save_xMLToolStripMenuItem_Click;
            // 
            // jSONToolStripMenuItem
            // 
            jSONToolStripMenuItem.Name = "jSONToolStripMenuItem";
            jSONToolStripMenuItem.Size = new Size(133, 26);
            jSONToolStripMenuItem.Text = "JSON";
            jSONToolStripMenuItem.Click += save_jSONToolStripMenuItem_Click;
            // 
            // загрузитьToolStripMenuItem
            // 
            загрузитьToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { binaryToolStripMenuItem1, xMLToolStripMenuItem1, jSONToolStripMenuItem1 });
            загрузитьToolStripMenuItem.Name = "загрузитьToolStripMenuItem";
            загрузитьToolStripMenuItem.Size = new Size(166, 26);
            загрузитьToolStripMenuItem.Text = "Загрузить";
            // 
            // binaryToolStripMenuItem1
            // 
            binaryToolStripMenuItem1.Name = "binaryToolStripMenuItem1";
            binaryToolStripMenuItem1.Size = new Size(133, 26);
            binaryToolStripMenuItem1.Text = "Binary";
            binaryToolStripMenuItem1.Click += load_двоичныйToolStripMenuItem_Click;
            // 
            // xMLToolStripMenuItem1
            // 
            xMLToolStripMenuItem1.Name = "xMLToolStripMenuItem1";
            xMLToolStripMenuItem1.Size = new Size(133, 26);
            xMLToolStripMenuItem1.Text = "XML";
            xMLToolStripMenuItem1.Click += load_xMLToolStripMenuItem_Click;
            // 
            // jSONToolStripMenuItem1
            // 
            jSONToolStripMenuItem1.Name = "jSONToolStripMenuItem1";
            jSONToolStripMenuItem1.Size = new Size(133, 26);
            jSONToolStripMenuItem1.Text = "JSON";
            jSONToolStripMenuItem1.Click += load_jSONToolStripMenuItem_Click;
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage_Customer);
            tabControl1.Controls.Add(tabPage_Product);
            tabControl1.Controls.Add(tabPage_Order);
            tabControl1.Dock = DockStyle.Fill;
            tabControl1.Location = new Point(0, 28);
            tabControl1.Margin = new Padding(3, 4, 3, 4);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(800, 534);
            tabControl1.TabIndex = 1;
            // 
            // tabPage_Customer
            // 
            tabPage_Customer.Controls.Add(listView_Customers);
            tabPage_Customer.Location = new Point(4, 29);
            tabPage_Customer.Margin = new Padding(3, 4, 3, 4);
            tabPage_Customer.Name = "tabPage_Customer";
            tabPage_Customer.Padding = new Padding(3, 4, 3, 4);
            tabPage_Customer.Size = new Size(792, 501);
            tabPage_Customer.TabIndex = 0;
            tabPage_Customer.Text = "Заказчик";
            tabPage_Customer.UseVisualStyleBackColor = true;
            // 
            // listView_Customers
            // 
            listView_Customers.BackColor = Color.White;
            listView_Customers.Columns.AddRange(new ColumnHeader[] { columnHeader_CustomerId, columnHeader_CustomerName, columnHeader_Adress, columnHeader_Phone, columnHeader_Contact });
            listView_Customers.Dock = DockStyle.Fill;
            listView_Customers.GridLines = true;
            listView_Customers.Location = new Point(3, 4);
            listView_Customers.Margin = new Padding(3, 4, 3, 4);
            listView_Customers.Name = "listView_Customers";
            listView_Customers.Size = new Size(786, 493);
            listView_Customers.TabIndex = 0;
            listView_Customers.UseCompatibleStateImageBehavior = false;
            listView_Customers.View = View.Details;
            listView_Customers.KeyUp += listView_Customers_KeyUp;
            // 
            // columnHeader_CustomerId
            // 
            columnHeader_CustomerId.Text = "ID";
            // 
            // columnHeader_CustomerName
            // 
            columnHeader_CustomerName.Text = "Наименование заказчика";
            columnHeader_CustomerName.Width = 250;
            // 
            // columnHeader_Adress
            // 
            columnHeader_Adress.Text = "Адрес";
            columnHeader_Adress.Width = 170;
            // 
            // columnHeader_Phone
            // 
            columnHeader_Phone.Text = "Телефон";
            columnHeader_Phone.Width = 170;
            // 
            // columnHeader_Contact
            // 
            columnHeader_Contact.Text = "Контактное лицо";
            columnHeader_Contact.Width = 170;
            // 
            // tabPage_Product
            // 
            tabPage_Product.Controls.Add(listView_Products);
            tabPage_Product.Location = new Point(4, 29);
            tabPage_Product.Margin = new Padding(3, 4, 3, 4);
            tabPage_Product.Name = "tabPage_Product";
            tabPage_Product.Padding = new Padding(3, 4, 3, 4);
            tabPage_Product.Size = new Size(792, 501);
            tabPage_Product.TabIndex = 1;
            tabPage_Product.Text = "Товары";
            tabPage_Product.UseVisualStyleBackColor = true;
            // 
            // listView_Products
            // 
            listView_Products.Columns.AddRange(new ColumnHeader[] { columnHeader_ProductId, columnHeader_ProductName, columnHeader_ProductDescription, columnHeader_ProductDeliveryCost });
            listView_Products.Dock = DockStyle.Fill;
            listView_Products.GridLines = true;
            listView_Products.Location = new Point(3, 4);
            listView_Products.Margin = new Padding(3, 4, 3, 4);
            listView_Products.Name = "listView_Products";
            listView_Products.Size = new Size(786, 493);
            listView_Products.TabIndex = 0;
            listView_Products.UseCompatibleStateImageBehavior = false;
            listView_Products.View = View.Details;
            listView_Products.KeyUp += listView_Products_KeyUp;
            // 
            // columnHeader_ProductId
            // 
            columnHeader_ProductId.Text = "ID";
            // 
            // columnHeader_ProductName
            // 
            columnHeader_ProductName.Text = "Название";
            columnHeader_ProductName.Width = 192;
            // 
            // columnHeader_ProductDescription
            // 
            columnHeader_ProductDescription.Text = "Описание";
            columnHeader_ProductDescription.Width = 393;
            // 
            // columnHeader_ProductDeliveryCost
            // 
            columnHeader_ProductDeliveryCost.Text = "Стоимость доставки";
            columnHeader_ProductDeliveryCost.Width = 138;
            // 
            // tabPage_Order
            // 
            tabPage_Order.Controls.Add(panelOrders);
            tabPage_Order.Location = new Point(4, 29);
            tabPage_Order.Margin = new Padding(3, 4, 3, 4);
            tabPage_Order.Name = "tabPage_Order";
            tabPage_Order.Padding = new Padding(3, 4, 3, 4);
            tabPage_Order.Size = new Size(792, 501);
            tabPage_Order.TabIndex = 2;
            tabPage_Order.Text = "Заказы";
            tabPage_Order.UseVisualStyleBackColor = true;
            // 
            // panelOrders
            // 
            panelOrders.AutoScroll = true;
            panelOrders.Dock = DockStyle.Fill;
            panelOrders.Location = new Point(3, 4);
            panelOrders.Name = "panelOrders";
            panelOrders.Size = new Size(786, 493);
            panelOrders.TabIndex = 0;
            // 
            // openFileDialogMain
            // 
            openFileDialogMain.FileName = "openFileDialog1";
            // 
            // Form_Main
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 562);
            Controls.Add(tabControl1);
            Controls.Add(menuStrip1);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            MainMenuStrip = menuStrip1;
            Margin = new Padding(3, 4, 3, 4);
            Name = "Form_Main";
            Text = "Компания";
            FormClosing += Form_Main_FormClosing;
            Load += Form_Main_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            tabControl1.ResumeLayout(false);
            tabPage_Customer.ResumeLayout(false);
            tabPage_Product.ResumeLayout(false);
            tabPage_Order.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem ЗаказчикToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem добавитьЗаказчикаToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem редактироватьЗаказчикаToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem ТоварToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem добавитьТоварToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem редактироватьТоварToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem расходыToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem добавитьЗаказToolStripMenuItem2;
        private System.Windows.Forms.ToolStripMenuItem редактироватьЗаказToolStripMenuItem2;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage_Customer;
        private System.Windows.Forms.TabPage tabPage_Product;
        private System.Windows.Forms.TabPage tabPage_Order;
        private System.Windows.Forms.ListView listView_Customers;
        private System.Windows.Forms.ColumnHeader columnHeader_CustomerName;
        private System.Windows.Forms.ColumnHeader columnHeader_Phone;
        private System.Windows.Forms.ColumnHeader columnHeader_CustomerId;
        private System.Windows.Forms.ListView listView_Products;
        private System.Windows.Forms.ColumnHeader columnHeader_ProductId;
        private System.Windows.Forms.ColumnHeader columnHeader_ProductName;
        private System.Windows.Forms.ColumnHeader columnHeader_ProductDescription;
        private System.Windows.Forms.ColumnHeader columnHeader_ProductDeliveryCost;
        private ColumnHeader columnHeader_Adress;
        private Panel panelOrders;
        private ColumnHeader columnHeader_Contact;
        private ToolStripMenuItem менюToolStripMenuItem;
        private ToolStripMenuItem сохранитьToolStripMenuItem;
        private ToolStripMenuItem binaryToolStripMenuItem;
        private ToolStripMenuItem xMLToolStripMenuItem;
        private ToolStripMenuItem jSONToolStripMenuItem;
        private ToolStripMenuItem загрузитьToolStripMenuItem;
        private ToolStripMenuItem binaryToolStripMenuItem1;
        private ToolStripMenuItem xMLToolStripMenuItem1;
        private ToolStripMenuItem jSONToolStripMenuItem1;
        private SaveFileDialog saveFileDialogMain;
        private OpenFileDialog openFileDialogMain;
    }
}
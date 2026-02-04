namespace laba5
{
    partial class Form_Order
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
            label_Rashod = new Label();
            comboBox_Product = new ComboBox();
            label1 = new Label();
            comboBox_Customer = new ComboBox();
            label2 = new Label();
            numericUpDown_Count = new NumericUpDown();
            label3 = new Label();
            dateTimePicker_dataOrder = new DateTimePicker();
            button_OrderSave = new Button();
            button_OrderCancel = new Button();
            ((System.ComponentModel.ISupportInitialize)numericUpDown_Count).BeginInit();
            SuspendLayout();
            // 
            // label_Rashod
            // 
            label_Rashod.AutoSize = true;
            label_Rashod.Location = new Point(37, 39);
            label_Rashod.Name = "label_Rashod";
            label_Rashod.Size = new Size(54, 20);
            label_Rashod.TabIndex = 0;
            label_Rashod.Text = "Товар:";
            // 
            // comboBox_Product
            // 
            comboBox_Product.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox_Product.FormattingEnabled = true;
            comboBox_Product.Location = new Point(147, 35);
            comboBox_Product.Margin = new Padding(3, 4, 3, 4);
            comboBox_Product.Name = "comboBox_Product";
            comboBox_Product.Size = new Size(416, 28);
            comboBox_Product.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(37, 111);
            label1.Name = "label1";
            label1.Size = new Size(74, 20);
            label1.TabIndex = 2;
            label1.Text = "Заказчик:";
            // 
            // comboBox_Customer
            // 
            comboBox_Customer.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox_Customer.FormattingEnabled = true;
            comboBox_Customer.Location = new Point(147, 108);
            comboBox_Customer.Margin = new Padding(3, 4, 3, 4);
            comboBox_Customer.Name = "comboBox_Customer";
            comboBox_Customer.Size = new Size(416, 28);
            comboBox_Customer.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(37, 181);
            label2.Name = "label2";
            label2.Size = new Size(61, 20);
            label2.TabIndex = 4;
            label2.Text = "Кол-во:";
            // 
            // numericUpDown_Count
            // 
            numericUpDown_Count.Location = new Point(147, 181);
            numericUpDown_Count.Margin = new Padding(3, 4, 3, 4);
            numericUpDown_Count.Maximum = new decimal(new int[] { 1410065408, 2, 0, 0 });
            numericUpDown_Count.Name = "numericUpDown_Count";
            numericUpDown_Count.Size = new Size(315, 27);
            numericUpDown_Count.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(37, 248);
            label3.Name = "label3";
            label3.Size = new Size(44, 20);
            label3.TabIndex = 6;
            label3.Text = "Дата:";
            // 
            // dateTimePicker_dataOrder
            // 
            dateTimePicker_dataOrder.Location = new Point(147, 248);
            dateTimePicker_dataOrder.Margin = new Padding(3, 4, 3, 4);
            dateTimePicker_dataOrder.Name = "dateTimePicker_dataOrder";
            dateTimePicker_dataOrder.Size = new Size(200, 27);
            dateTimePicker_dataOrder.TabIndex = 7;
            // 
            // button_OrderSave
            // 
            button_OrderSave.DialogResult = DialogResult.OK;
            button_OrderSave.Location = new Point(28, 330);
            button_OrderSave.Margin = new Padding(3, 4, 3, 4);
            button_OrderSave.Name = "button_OrderSave";
            button_OrderSave.Size = new Size(94, 38);
            button_OrderSave.TabIndex = 8;
            button_OrderSave.Text = "Сохранить";
            button_OrderSave.UseVisualStyleBackColor = true;
            button_OrderSave.Click += button_RashodSave_Click;
            // 
            // button_OrderCancel
            // 
            button_OrderCancel.DialogResult = DialogResult.Cancel;
            button_OrderCancel.Location = new Point(497, 330);
            button_OrderCancel.Margin = new Padding(3, 4, 3, 4);
            button_OrderCancel.Name = "button_OrderCancel";
            button_OrderCancel.Size = new Size(94, 38);
            button_OrderCancel.TabIndex = 9;
            button_OrderCancel.Text = "Отмена";
            button_OrderCancel.UseVisualStyleBackColor = true;
            button_OrderCancel.Click += button_OrderCancel_Click;
            // 
            // Form_Order
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(621, 405);
            Controls.Add(button_OrderCancel);
            Controls.Add(button_OrderSave);
            Controls.Add(dateTimePicker_dataOrder);
            Controls.Add(label3);
            Controls.Add(numericUpDown_Count);
            Controls.Add(label2);
            Controls.Add(comboBox_Customer);
            Controls.Add(label1);
            Controls.Add(comboBox_Product);
            Controls.Add(label_Rashod);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Margin = new Padding(3, 4, 3, 4);
            Name = "Form_Order";
            Text = "Расход";
            ((System.ComponentModel.ISupportInitialize)numericUpDown_Count).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label_Rashod;
        private System.Windows.Forms.ComboBox comboBox_Product;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox comboBox_Customer;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.NumericUpDown numericUpDown_Count;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DateTimePicker dateTimePicker_dataOrder;
        private System.Windows.Forms.Button button_OrderSave;
        private System.Windows.Forms.Button button_OrderCancel;
    }
}
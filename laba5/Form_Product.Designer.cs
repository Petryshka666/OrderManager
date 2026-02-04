namespace laba5
{
    partial class Form_Products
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
            label_RashodType = new Label();
            textBox_ProductName = new TextBox();
            label_description = new Label();
            textBox_ProductDescription = new TextBox();
            label_norma = new Label();
            numericUpDown_DeliveryCost = new NumericUpDown();
            button_ProductSave = new Button();
            button_ProductCancel = new Button();
            ((System.ComponentModel.ISupportInitialize)numericUpDown_DeliveryCost).BeginInit();
            SuspendLayout();
            // 
            // label_RashodType
            // 
            label_RashodType.AutoSize = true;
            label_RashodType.Location = new Point(28, 54);
            label_RashodType.Name = "label_RashodType";
            label_RashodType.Size = new Size(80, 20);
            label_RashodType.TabIndex = 0;
            label_RashodType.Text = "Название:";
            // 
            // textBox_ProductName
            // 
            textBox_ProductName.Location = new Point(135, 50);
            textBox_ProductName.Margin = new Padding(3, 4, 3, 4);
            textBox_ProductName.Name = "textBox_ProductName";
            textBox_ProductName.Size = new Size(386, 27);
            textBox_ProductName.TabIndex = 1;
            // 
            // label_description
            // 
            label_description.AutoSize = true;
            label_description.Location = new Point(29, 126);
            label_description.Name = "label_description";
            label_description.Size = new Size(82, 20);
            label_description.TabIndex = 2;
            label_description.Text = "Описание:";
            // 
            // textBox_ProductDescription
            // 
            textBox_ProductDescription.Location = new Point(135, 122);
            textBox_ProductDescription.Margin = new Padding(3, 4, 3, 4);
            textBox_ProductDescription.Multiline = true;
            textBox_ProductDescription.Name = "textBox_ProductDescription";
            textBox_ProductDescription.ScrollBars = ScrollBars.Both;
            textBox_ProductDescription.Size = new Size(386, 95);
            textBox_ProductDescription.TabIndex = 3;
            // 
            // label_norma
            // 
            label_norma.AutoSize = true;
            label_norma.Location = new Point(31, 279);
            label_norma.Name = "label_norma";
            label_norma.Size = new Size(194, 20);
            label_norma.TabIndex = 4;
            label_norma.Text = "Стоимость доставки (руб.):";
            // 
            // numericUpDown_DeliveryCost
            // 
            numericUpDown_DeliveryCost.Location = new Point(229, 276);
            numericUpDown_DeliveryCost.Margin = new Padding(3, 4, 3, 4);
            numericUpDown_DeliveryCost.Maximum = new decimal(new int[] { 1000000000, 0, 0, 0 });
            numericUpDown_DeliveryCost.Name = "numericUpDown_DeliveryCost";
            numericUpDown_DeliveryCost.Size = new Size(292, 27);
            numericUpDown_DeliveryCost.TabIndex = 5;
            // 
            // button_ProductSave
            // 
            button_ProductSave.DialogResult = DialogResult.OK;
            button_ProductSave.Location = new Point(34, 371);
            button_ProductSave.Margin = new Padding(3, 4, 3, 4);
            button_ProductSave.Name = "button_ProductSave";
            button_ProductSave.Size = new Size(100, 40);
            button_ProductSave.TabIndex = 6;
            button_ProductSave.Text = "Сохранить";
            button_ProductSave.UseVisualStyleBackColor = true;
            button_ProductSave.Click += button_ProductSave_Click;
            // 
            // button_ProductCancel
            // 
            button_ProductCancel.DialogResult = DialogResult.Cancel;
            button_ProductCancel.Location = new Point(433, 371);
            button_ProductCancel.Margin = new Padding(3, 4, 3, 4);
            button_ProductCancel.Name = "button_ProductCancel";
            button_ProductCancel.Size = new Size(100, 40);
            button_ProductCancel.TabIndex = 7;
            button_ProductCancel.Text = "Отмена";
            button_ProductCancel.UseVisualStyleBackColor = true;
            button_ProductCancel.Click += button_ProductCancel_Click;
            // 
            // Form_Products
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(573, 451);
            Controls.Add(button_ProductCancel);
            Controls.Add(button_ProductSave);
            Controls.Add(numericUpDown_DeliveryCost);
            Controls.Add(label_norma);
            Controls.Add(textBox_ProductDescription);
            Controls.Add(label_description);
            Controls.Add(textBox_ProductName);
            Controls.Add(label_RashodType);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Margin = new Padding(3, 4, 3, 4);
            Name = "Form_Products";
            Text = "Товар";
            ((System.ComponentModel.ISupportInitialize)numericUpDown_DeliveryCost).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label_RashodType;
        private System.Windows.Forms.TextBox textBox_ProductName;
        private System.Windows.Forms.Label label_description;
        private System.Windows.Forms.TextBox textBox_ProductDescription;
        private System.Windows.Forms.Label label_norma;
        private System.Windows.Forms.NumericUpDown numericUpDown_DeliveryCost;
        private System.Windows.Forms.Button button_ProductSave;
        private System.Windows.Forms.Button button_ProductCancel;
    }
}
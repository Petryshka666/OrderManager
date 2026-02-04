using static System.Net.Mime.MediaTypeNames;
using System.Drawing.Printing;
using System.Windows.Forms;
using System.Xml.Linq;

namespace laba5
{
    partial class Form_Customer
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
            label_OtdelName = new Label();
            textBox_CustomerName = new TextBox();
            label_SotrudnikCount = new Label();
            button_CustomerSave = new Button();
            button_CustomerCancel = new Button();
            label1 = new Label();
            textBox_PhoneCustomer = new TextBox();
            textBox_CustomerAdress = new TextBox();
            label2 = new Label();
            textBox_Contact = new TextBox();
            SuspendLayout();
            // 
            // label_OtdelName
            // 
            label_OtdelName.AutoSize = true;
            label_OtdelName.Location = new Point(21, 45);
            label_OtdelName.Name = "label_OtdelName";
            label_OtdelName.Size = new Size(119, 20);
            label_OtdelName.TabIndex = 0;
            label_OtdelName.Text = "Наименование:";
            // 
            // textBox_CustomerName
            // 
            textBox_CustomerName.Location = new Point(179, 42);
            textBox_CustomerName.Margin = new Padding(3, 4, 3, 4);
            textBox_CustomerName.Name = "textBox_CustomerName";
            textBox_CustomerName.Size = new Size(299, 27);
            textBox_CustomerName.TabIndex = 1;
            // 
            // label_SotrudnikCount
            // 
            label_SotrudnikCount.AutoSize = true;
            label_SotrudnikCount.Location = new Point(24, 100);
            label_SotrudnikCount.Name = "label_SotrudnikCount";
            label_SotrudnikCount.Size = new Size(54, 20);
            label_SotrudnikCount.TabIndex = 2;
            label_SotrudnikCount.Text = "Адрес:";
            // 
            // button_CustomerSave
            // 
            button_CustomerSave.DialogResult = DialogResult.OK;
            button_CustomerSave.Location = new Point(24, 257);
            button_CustomerSave.Margin = new Padding(3, 4, 3, 4);
            button_CustomerSave.Name = "button_CustomerSave";
            button_CustomerSave.Size = new Size(95, 39);
            button_CustomerSave.TabIndex = 4;
            button_CustomerSave.Text = "Сохранить";
            button_CustomerSave.UseVisualStyleBackColor = true;
            button_CustomerSave.Click += button_CustomerSave_Click;
            // 
            // button_CustomerCancel
            // 
            button_CustomerCancel.DialogResult = DialogResult.Cancel;
            button_CustomerCancel.Location = new Point(467, 257);
            button_CustomerCancel.Margin = new Padding(3, 4, 3, 4);
            button_CustomerCancel.Name = "button_CustomerCancel";
            button_CustomerCancel.Size = new Size(95, 39);
            button_CustomerCancel.TabIndex = 5;
            button_CustomerCancel.Text = "Отмена";
            button_CustomerCancel.UseVisualStyleBackColor = true;
            button_CustomerCancel.Click += button_CustomerCancel_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(24, 149);
            label1.Name = "label1";
            label1.Size = new Size(72, 20);
            label1.TabIndex = 6;
            label1.Text = "Телефон:";
            // 
            // textBox_PhoneCustomer
            // 
            textBox_PhoneCustomer.Location = new Point(179, 146);
            textBox_PhoneCustomer.Margin = new Padding(3, 4, 3, 4);
            textBox_PhoneCustomer.Name = "textBox_PhoneCustomer";
            textBox_PhoneCustomer.Size = new Size(299, 27);
            textBox_PhoneCustomer.TabIndex = 7;
            // 
            // textBox_CustomerAdress
            // 
            textBox_CustomerAdress.Location = new Point(179, 97);
            textBox_CustomerAdress.Margin = new Padding(3, 4, 3, 4);
            textBox_CustomerAdress.Name = "textBox_CustomerAdress";
            textBox_CustomerAdress.Size = new Size(299, 27);
            textBox_CustomerAdress.TabIndex = 8;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(24, 199);
            label2.Name = "label2";
            label2.Size = new Size(131, 20);
            label2.TabIndex = 9;
            label2.Text = "Контактное лицо:";
            // 
            // textBox_Contact
            // 
            textBox_Contact.Location = new Point(179, 199);
            textBox_Contact.Margin = new Padding(3, 4, 3, 4);
            textBox_Contact.Name = "textBox_Contact";
            textBox_Contact.Size = new Size(299, 27);
            textBox_Contact.TabIndex = 10;
            // 
            // Form_Customer
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(617, 337);
            Controls.Add(textBox_Contact);
            Controls.Add(label2);
            Controls.Add(textBox_CustomerAdress);
            Controls.Add(textBox_PhoneCustomer);
            Controls.Add(label1);
            Controls.Add(button_CustomerCancel);
            Controls.Add(button_CustomerSave);
            Controls.Add(label_SotrudnikCount);
            Controls.Add(textBox_CustomerName);
            Controls.Add(label_OtdelName);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Margin = new Padding(3, 4, 3, 4);
            Name = "Form_Customer";
            Text = "Заказчик";
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label_OtdelName;
        private System.Windows.Forms.TextBox textBox_CustomerName;
        private System.Windows.Forms.Label label_SotrudnikCount;
        private System.Windows.Forms.Button button_CustomerSave;
        private System.Windows.Forms.Button button_CustomerCancel;
        private Label label1;
        private TextBox textBox_PhoneCustomer;
        private TextBox textBox_CustomerAdress;
        private Label label2;
        private TextBox textBox_Contact;
    }
}
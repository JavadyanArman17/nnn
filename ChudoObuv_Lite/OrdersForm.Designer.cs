using System.Drawing;
using System.Windows.Forms;

namespace ChudoObuv;

partial class OrdersForm
{
    private System.ComponentModel.IContainer components = null;
    private DataGridView orders;
    private DataGridView items;
    private DateTimePicker date;
    private Button add;
    private Button delete;
    private Button save;
    private Button remove;
    private Button back;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null)
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        orders = new DataGridView();
        items = new DataGridView();
        date = new DateTimePicker();
        add = new Button();
        delete = new Button();
        save = new Button();
        remove = new Button();
        back = new Button();
        ((System.ComponentModel.ISupportInitialize)orders).BeginInit();
        ((System.ComponentModel.ISupportInitialize)items).BeginInit();
        SuspendLayout();
        // 
        // orders
        // 
        orders.AllowUserToAddRows = false;
        orders.AllowUserToDeleteRows = false;
        orders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        orders.BackgroundColor = SystemColors.Window;
        orders.ColumnHeadersHeight = 29;
        orders.Location = new Point(15, 15);
        orders.MultiSelect = false;
        orders.Name = "orders";
        orders.ReadOnly = true;
        orders.RowHeadersVisible = false;
        orders.RowHeadersWidth = 51;
        orders.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        orders.Size = new Size(830, 200);
        orders.TabIndex = 0;
        // 
        // items
        // 
        items.AllowUserToAddRows = false;
        items.AllowUserToDeleteRows = false;
        items.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        items.BackgroundColor = SystemColors.Window;
        items.ColumnHeadersHeight = 29;
        items.Location = new Point(15, 225);
        items.MultiSelect = false;
        items.Name = "items";
        items.ReadOnly = true;
        items.RowHeadersVisible = false;
        items.RowHeadersWidth = 51;
        items.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        items.Size = new Size(830, 190);
        items.TabIndex = 1;
        // 
        // date
        // 
        date.Format = DateTimePickerFormat.Short;
        date.Location = new Point(382, 428);
        date.Name = "date";
        date.Size = new Size(120, 28);
        date.TabIndex = 2;
        // 
        // add
        // 
        add.BackColor = Color.FromArgb(112, 178, 175);
        add.Location = new Point(15, 425);
        add.Name = "add";
        add.Size = new Size(150, 38);
        add.TabIndex = 3;
        add.Text = "Добавить заказ";
        add.UseVisualStyleBackColor = false;
        // 
        // delete
        // 
        delete.BackColor = Color.FromArgb(210, 246, 231);
        delete.Location = new Point(175, 425);
        delete.Name = "delete";
        delete.Size = new Size(150, 38);
        delete.TabIndex = 4;
        delete.Text = "Удалить заказ";
        delete.UseVisualStyleBackColor = false;
        // 
        // save
        // 
        save.BackColor = Color.FromArgb(112, 178, 175);
        save.Location = new Point(508, 428);
        save.Name = "save";
        save.Size = new Size(120, 38);
        save.TabIndex = 5;
        save.Text = "Сохранить дату";
        save.UseVisualStyleBackColor = false;
        // 
        // remove
        // 
        remove.BackColor = Color.FromArgb(210, 246, 231);
        remove.Location = new Point(634, 425);
        remove.Name = "remove";
        remove.Size = new Size(105, 38);
        remove.TabIndex = 6;
        remove.Text = "Позиция";
        remove.UseVisualStyleBackColor = false;
        // 
        // back
        // 
        back.BackColor = Color.FromArgb(210, 246, 231);
        back.Location = new Point(745, 425);
        back.Name = "back";
        back.Size = new Size(100, 38);
        back.TabIndex = 7;
        back.Text = "Назад";
        back.UseVisualStyleBackColor = false;
        // 
        // OrdersForm
        // 
        AutoScaleDimensions = new SizeF(9F, 21F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.White;
        ClientSize = new Size(860, 480);
        Controls.Add(orders);
        Controls.Add(items);
        Controls.Add(date);
        Controls.Add(add);
        Controls.Add(delete);
        Controls.Add(save);
        Controls.Add(remove);
        Controls.Add(back);
        Font = new Font("Calibri", 10F);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        Name = "OrdersForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Заказы";
        ((System.ComponentModel.ISupportInitialize)orders).EndInit();
        ((System.ComponentModel.ISupportInitialize)items).EndInit();
        ResumeLayout(false);
    }
}

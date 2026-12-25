using System.Drawing;
using System.Windows.Forms;

namespace ChudoObuv;

partial class CartForm
{
    private System.ComponentModel.IContainer components = null;
    private DataGridView grid;
    private Label total;
    private Button confirm;
    private Button cancel;
    private Button back;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null)
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        grid = new DataGridView();
        total = new Label();
        confirm = new Button();
        cancel = new Button();
        back = new Button();
        ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
        SuspendLayout();
        // 
        // grid
        // 
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.BackgroundColor = SystemColors.Window;
        grid.Location = new Point(15, 15);
        grid.MultiSelect = false;
        grid.Name = "grid";
        grid.ReadOnly = true;
        grid.RowHeadersVisible = false;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.Size = new Size(730, 330);
        grid.TabIndex = 0;
        // 
        // total
        // 
        total.Font = new Font("Calibri", 14F, FontStyle.Bold);
        total.Location = new Point(15, 355);
        total.Name = "total";
        total.Size = new Size(400, 30);
        total.TabIndex = 1;
        total.Text = "Итого: 0,00 ₽";
        // 
        // confirm
        // 
        confirm.BackColor = Color.FromArgb(112, 178, 175);
        confirm.Location = new Point(15, 390);
        confirm.Name = "confirm";
        confirm.Size = new Size(190, 40);
        confirm.TabIndex = 2;
        confirm.Text = "Подтвердить заказ";
        confirm.UseVisualStyleBackColor = false;
        // 
        // cancel
        // 
        cancel.BackColor = Color.FromArgb(210, 246, 231);
        cancel.Location = new Point(215, 390);
        cancel.Name = "cancel";
        cancel.Size = new Size(190, 40);
        cancel.TabIndex = 3;
        cancel.Text = "Отказаться от заказа";
        cancel.UseVisualStyleBackColor = false;
        // 
        // back
        // 
        back.BackColor = Color.FromArgb(210, 246, 231);
        back.Location = new Point(645, 390);
        back.Name = "back";
        back.Size = new Size(100, 40);
        back.TabIndex = 4;
        back.Text = "Назад";
        back.UseVisualStyleBackColor = false;
        // 
        // CartForm
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.White;
        ClientSize = new Size(760, 440);
        Controls.Add(grid);
        Controls.Add(total);
        Controls.Add(confirm);
        Controls.Add(cancel);
        Controls.Add(back);
        Font = new Font("Calibri", 10F);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        Name = "CartForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Оформление заказа";
        ((System.ComponentModel.ISupportInitialize)grid).EndInit();
        ResumeLayout(false);
    }
}

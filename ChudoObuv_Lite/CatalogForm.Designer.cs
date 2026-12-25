using System.Drawing;
using System.Windows.Forms;

namespace ChudoObuv;

partial class CatalogForm
{
    private System.ComponentModel.IContainer components = null;
    private Panel top;
    private PictureBox logo;
    private Label heading;
    private Label userName;
    private TextBox search;
    private ComboBox category;
    private ComboBox sort;
    private Button cart;
    private Button orders;
    private Button exit;
    private FlowLayoutPanel list;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null)
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        top = new Panel();
        logo = new PictureBox();
        heading = new Label();
        userName = new Label();
        search = new TextBox();
        category = new ComboBox();
        sort = new ComboBox();
        cart = new Button();
        orders = new Button();
        exit = new Button();
        list = new FlowLayoutPanel();
        top.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)logo).BeginInit();
        SuspendLayout();
        // 
        // top
        // 
        top.BackColor = Color.FromArgb(210, 246, 231);
        top.Controls.Add(logo);
        top.Controls.Add(heading);
        top.Controls.Add(userName);
        top.Controls.Add(search);
        top.Controls.Add(category);
        top.Controls.Add(sort);
        top.Controls.Add(cart);
        top.Controls.Add(orders);
        top.Controls.Add(exit);
        top.Dock = DockStyle.Top;
        top.Location = new Point(0, 0);
        top.Name = "top";
        top.Size = new Size(1171, 150);
        top.TabIndex = 0;
        top.Paint += top_Paint;
        // 
        // logo
        // 
        logo.Location = new Point(12, 10);
        logo.Name = "logo";
        logo.Size = new Size(70, 80);
        logo.SizeMode = PictureBoxSizeMode.Zoom;
        logo.TabIndex = 0;
        logo.TabStop = false;
        // 
        // heading
        // 
        heading.Font = new Font("Calibri", 14F, FontStyle.Bold);
        heading.Location = new Point(95, 18);
        heading.Name = "heading";
        heading.Size = new Size(480, 28);
        heading.TabIndex = 1;
        heading.Text = "Чудо Обувь — каталог";
        // 
        // userName
        // 
        userName.Font = new Font("Calibri", 10F);
        userName.Location = new Point(95, 50);
        userName.Name = "userName";
        userName.Size = new Size(480, 22);
        userName.TabIndex = 2;
        userName.Text = "Гость";
        // 
        // search
        // 
        search.Location = new Point(15, 105);
        search.Name = "search";
        search.PlaceholderText = "Поиск...";
        search.Size = new Size(250, 28);
        search.TabIndex = 3;
        // 
        // category
        // 
        category.DropDownStyle = ComboBoxStyle.DropDownList;
        category.Location = new Point(275, 105);
        category.Name = "category";
        category.Size = new Size(190, 29);
        category.TabIndex = 4;
        // 
        // sort
        // 
        sort.DropDownStyle = ComboBoxStyle.DropDownList;
        sort.Location = new Point(475, 105);
        sort.Name = "sort";
        sort.Size = new Size(200, 29);
        sort.TabIndex = 5;
        // 
        // cart
        // 
        cart.BackColor = Color.FromArgb(112, 178, 175);
        cart.Location = new Point(690, 98);
        cart.Name = "cart";
        cart.Size = new Size(100, 40);
        cart.TabIndex = 6;
        cart.Text = "Заказ";
        cart.UseVisualStyleBackColor = false;
        // 
        // orders
        // 
        orders.BackColor = Color.FromArgb(112, 178, 175);
        orders.Location = new Point(800, 98);
        orders.Name = "orders";
        orders.Size = new Size(100, 40);
        orders.TabIndex = 7;
        orders.Text = "Заказы";
        orders.UseVisualStyleBackColor = false;
        orders.Click += orders_Click;
        // 
        // exit
        // 
        exit.BackColor = Color.FromArgb(210, 246, 231);
        exit.Location = new Point(1050, 14);
        exit.Name = "exit";
        exit.Size = new Size(90, 40);
        exit.TabIndex = 8;
        exit.Text = "Выйти";
        exit.UseVisualStyleBackColor = false;
        // 
        // list
        // 
        list.AutoScroll = true;
        list.Dock = DockStyle.Fill;
        list.FlowDirection = FlowDirection.TopDown;
        list.Location = new Point(0, 150);
        list.Name = "list";
        list.Padding = new Padding(10);
        list.Size = new Size(1171, 578);
        list.TabIndex = 1;
        list.WrapContents = false;
        // 
        // CatalogForm
        // 
        AutoScaleDimensions = new SizeF(9F, 21F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.White;
        ClientSize = new Size(1171, 728);
        Controls.Add(list);
        Controls.Add(top);
        Font = new Font("Calibri", 10F);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        Name = "CatalogForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Каталог товаров";
        top.ResumeLayout(false);
        top.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)logo).EndInit();
        ResumeLayout(false);
    }
}

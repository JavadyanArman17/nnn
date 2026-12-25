using System.Drawing;
using System.Windows.Forms;

namespace ChudoObuv;

partial class ProductForm
{
    private System.ComponentModel.IContainer components = null;
    private PictureBox photo;
    private Panel infoPanel;
    private Label lblSize;
    private ComboBox size;
    private Label lblCount;
    private NumericUpDown count;
    private Button add;
    private Button close;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null)
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        photo = new PictureBox();
        infoPanel = new Panel();
        lblSize = new Label();
        size = new ComboBox();
        lblCount = new Label();
        count = new NumericUpDown();
        add = new Button();
        close = new Button();
        ((System.ComponentModel.ISupportInitialize)photo).BeginInit();
        ((System.ComponentModel.ISupportInitialize)count).BeginInit();
        SuspendLayout();
        // 
        // photo
        // 
        photo.Location = new Point(20, 20);
        photo.Name = "photo";
        photo.Size = new Size(240, 240);
        photo.SizeMode = PictureBoxSizeMode.Zoom;
        photo.TabIndex = 0;
        photo.TabStop = false;
        // 
        // infoPanel
        // 
        infoPanel.AutoScroll = true;
        infoPanel.Location = new Point(280, 15);
        infoPanel.Name = "infoPanel";
        infoPanel.Size = new Size(460, 370);
        infoPanel.TabIndex = 1;
        // 
        // lblSize
        // 
        lblSize.Location = new Point(20, 410);
        lblSize.Name = "lblSize";
        lblSize.Size = new Size(80, 24);
        lblSize.TabIndex = 2;
        lblSize.Text = "Размер:";
        // 
        // size
        // 
        size.DropDownStyle = ComboBoxStyle.DropDownList;
        size.Location = new Point(105, 407);
        size.Name = "size";
        size.Size = new Size(120, 29);
        size.TabIndex = 3;
        // 
        // lblCount
        // 
        lblCount.Location = new Point(231, 409);
        lblCount.Name = "lblCount";
        lblCount.Size = new Size(96, 24);
        lblCount.TabIndex = 4;
        lblCount.Text = "Количество:";
        // 
        // count
        // 
        count.Location = new Point(330, 407);
        count.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        count.Name = "count";
        count.Size = new Size(70, 28);
        count.TabIndex = 5;
        count.Value = new decimal(new int[] { 1, 0, 0, 0 });
        // 
        // add
        // 
        add.BackColor = Color.FromArgb(112, 178, 175);
        add.Location = new Point(20, 450);
        add.Name = "add";
        add.Size = new Size(200, 40);
        add.TabIndex = 6;
        add.Text = "Добавить в заказ";
        add.UseVisualStyleBackColor = false;
        // 
        // close
        // 
        close.BackColor = Color.FromArgb(210, 246, 231);
        close.Location = new Point(600, 450);
        close.Name = "close";
        close.Size = new Size(140, 40);
        close.TabIndex = 7;
        close.Text = "Закрыть";
        close.UseVisualStyleBackColor = false;
        // 
        // ProductForm
        // 
        AutoScaleDimensions = new SizeF(9F, 21F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.White;
        ClientSize = new Size(760, 500);
        Controls.Add(photo);
        Controls.Add(infoPanel);
        Controls.Add(lblSize);
        Controls.Add(size);
        Controls.Add(lblCount);
        Controls.Add(count);
        Controls.Add(add);
        Controls.Add(close);
        Font = new Font("Calibri", 10F);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        Name = "ProductForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Карточка товара";
        ((System.ComponentModel.ISupportInitialize)photo).EndInit();
        ((System.ComponentModel.ISupportInitialize)count).EndInit();
        ResumeLayout(false);
    }
}

using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace ChudoObuv;

public partial class ProductForm : Form
{
    readonly DataRow _r;
    DataTable _sizes;

    public ProductForm(DataRow row)
    {
        _r = row;
        InitializeComponent();
        Ui.SetIcon(this);
        photo.Image = Ui.Photo(row["Изображение"] as string);
        close.Click += (_, _) => Close();
        _sizes = Db.Query(
            "SELECT CAST(o.id AS int) AS КодОстатка, CAST(z.Размер AS decimal(10,1)) AS Размер, CAST(o.[count] AS int) AS Количество " +
            "FROM [dbo].[Stock_items$] o JOIN [dbo].[Sizes$] z ON z.id=o.id_sizes WHERE o.id_products=@id ORDER BY z.Размер",
            "@id", row["КодТовара"]);
        Fill();
        if (User.Id == 0) { 
            lblSize.Visible = size.Visible = lblCount.Visible = count.Visible = add.Visible = false; 
            return; 
        }
        size.SelectedIndexChanged += (_, _) => {
            var i = size.SelectedItem as DataRowView;
            count.Maximum = i == null ? 1 : (int)i["Количество"];
            if (count.Value > count.Maximum) count.Value = count.Maximum;
        };
        size.DataSource = new DataView(_sizes) { RowFilter = "Количество > 0" };
        size.DisplayMember = "Размер";
        add.Click += (_, _) => Add();
    }

    void Fill()
    {
        string sz = string.Join(", ", _sizes.Rows.Cast<DataRow>().Select(x => ((decimal)x["Размер"]).ToString("0.#")));
        string[,] a = {
            {"Производство",(string)_r["Производитель"]},
            {"Наименование",(string)_r["Наименование"]},
            {"Категория",(string)_r["Категория"]},
            {"Цена со скидкой",((decimal)_r["Цена"]).ToString("N0")+" ₽"},
            {"Состав",(string)_r["Состав"]},
            {"Описание",(string)_r["Описание"]},
            {"Размерный ряд",sz}
        };
        int y = 0;
        for (int i = 0; i < a.GetLength(0); i++)
        {
            int h = a[i, 0] == "Описание" ? 66 : 22;
            infoPanel.Controls.Add(new Label { Text = a[i, 0], Location = new Point(0, y), Size = new Size(440, 18) });
            infoPanel.Controls.Add(new Label { Text = a[i, 1], Font = Ui.Bold, Location = new Point(0, y + 18), Size = new Size(440, h) });
            y += h + 26;
        }
    }

    void Add()
    {
        var i = size.SelectedItem as DataRowView;
        if (i == null) { Ui.Warn("Выберите размер."); return; }
        int stock = (int)i["КодОстатка"], q = (int)count.Value;
        var row = Cart.Items.Rows.Cast<DataRow>().FirstOrDefault(x => (int)x["Остаток"] == stock);
        int already = row == null ? 0 : (int)row["Количество"];
        if (q + already > (int)i["Количество"]) { Ui.Warn("Недостаточно товара."); return; }
        if (row != null) row["Количество"] = already + q;
        else Cart.Items.Rows.Add(stock, _r["Наименование"] + " (" + _r["Производитель"] + ")", ((decimal)i["Размер"]).ToString("0.#"), q, _r["Цена"]);
        Ui.Info("Добавлено в заказ.");
    }
}

    using System;
using System.Data;
using System.Windows.Forms;

namespace ChudoObuv;

public partial class OrdersForm : Form
{
    public OrdersForm()
    {
        InitializeComponent(); Ui.SetIcon(this);
        date.Visible = save.Visible = remove.Visible = User.IsAdmin;
        add.Click += (_, _) => { Cart.Items.Clear(); new CatalogForm(true).ShowDialog(); Load(); };
        delete.Click += (_, _) => Del("Удалить заказ?", true);
        save.Click += (_, _) => SaveDate();
        remove.Click += (_, _) => Del("Удалить позицию?", false);
        back.Click += (_, _) => Close();
        orders.SelectionChanged += (_, _) => ShowItems();
        Load();
    }

    int Sel(DataGridView g, string col)
    {
        if (g.CurrentRow == null) { Ui.Warn("Выберите строку."); return 0; }
        return (int)g.CurrentRow.Cells[col].Value;
    }

    void Load()
    {
        try {
            orders.DataSource = Db.Query(@"
SELECT CAST(z.id AS int) AS КодЗаказа, z.[Дата заказа], CONCAT_WS(' ',u.Фамилия,u.Имя,u.Отчество) AS [ФИО клиента],
  ISNULL(SUM(CAST(os.Количество AS decimal(18,2))*CAST(p.Цена AS decimal(18,2))),0) AS [Сумма]
FROM [dbo].[Orders_import$] z JOIN [dbo].[Users$] u ON u.id=z.id_user
LEFT JOIN [dbo].[Order_stock$] os ON os.id_order=z.id
LEFT JOIN [dbo].[Stock_items$] s ON s.id=os.id_stock_items LEFT JOIN [dbo].[Products$] p ON p.id=s.id_products
GROUP BY z.id,z.[Дата заказа],u.Фамилия,u.Имя,u.Отчество ORDER BY z.[Дата заказа] DESC,z.id DESC");
            if (orders.Columns.Contains("КодЗаказа")) orders.Columns["КодЗаказа"].Visible = false;
            if (orders.Columns.Contains("Дата заказа")) orders.Columns["Дата заказа"].DefaultCellStyle.Format = "dd.MM.yyyy";
        } catch (Exception ex) { Ui.Error(ex.Message); }
    }

    void ShowItems()
    {
        if (orders.CurrentRow == null) return;
        items.DataSource = Db.Query(@"
SELECT CAST(os.id_stock_items AS int) AS КодПозиции, CONCAT(t.[Наименование товара],' (',m.Производство,')') AS [Товар],
  CAST(z.Размер AS decimal(10,1)) AS Размер, CAST(os.Количество AS int) AS Количество,
  CAST(t.Цена AS decimal(18,2)) AS [Цена за единицу],
  CAST(os.Количество*t.Цена AS decimal(18,2)) AS [Сумма]
FROM [dbo].[Order_stock$] os JOIN [dbo].[Stock_items$] s ON s.id=os.id_stock_items JOIN [dbo].[Products$] t ON t.id=s.id_products
JOIN [dbo].[Manufactures$] m ON m.id=t.id_manufactures JOIN [dbo].[Sizes$] z ON z.id=s.id_sizes WHERE os.id_order=@id",
            "@id", orders.CurrentRow.Cells["КодЗаказа"].Value);
        if (items.Columns.Contains("КодПозиции")) items.Columns["КодПозиции"].Visible = false;
        if (items.Columns.Contains("Размер")) items.Columns["Размер"].DefaultCellStyle.Format = "0.#";
        date.Value = (DateTime)orders.CurrentRow.Cells["Дата заказа"].Value;
    }

    void SaveDate()
    {
        int id = Sel(orders, "КодЗаказа"); if (id == 0) return;
        if (date.Value.Date > DateTime.Today) { Ui.Warn("Дата позже сегодня."); return; }
        Db.Run("UPDATE [dbo].[Orders_import$] SET [Дата заказа]=@d WHERE id=@id", "@d", date.Value.Date, "@id", id); Load();
    }

    void Del(string q, bool whole)
    {
        int o = Sel(orders, "КодЗаказа"), s = whole ? 0 : Sel(items, "КодПозиции");
        if (o == 0 || (!whole && s == 0) || !Ui.Ask(q)) return;
        string f = whole ? "id_order=@o" : "id_order=@o AND id_stock_items=@s";
        try {
            Db.Run(@"BEGIN TRY
    BEGIN TRANSACTION;
    UPDATE x SET x.[count]=x.[count]+q.К FROM [dbo].[Stock_items$] x
    JOIN (SELECT id_stock_items,SUM(Количество) AS К FROM [dbo].[Order_stock$] WHERE " + f + @" GROUP BY id_stock_items) q ON q.id_stock_items=x.id;
    " + (whole
                    ? "DELETE FROM [dbo].[Order_stock$] WHERE id_order=@o; DELETE FROM [dbo].[Orders_import$] WHERE id=@o;"
                    : "DELETE FROM [dbo].[Order_stock$] WHERE " + f + ";") + @"
    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;",
                "@o", o, "@s", s);
            Load();
        } catch (Exception ex) { Ui.Error(ex.Message); }
    }
}

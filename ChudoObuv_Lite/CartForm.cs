using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace ChudoObuv;

public partial class CartForm : Form
{
    public CartForm()
    {
        InitializeComponent();
        Ui.SetIcon(this);
        grid.DataBindingComplete += (_, _) =>
        {
            if (grid.Columns.Contains("Остаток")) grid.Columns["Остаток"].Visible = false;
        };
        grid.DataSource = Cart.Items;
        object sum = Cart.Items.Compute("SUM(Сумма)", "");
        total.Text = "Итого: " + (sum is DBNull ? 0 : Convert.ToDecimal(sum)).ToString("N2") + " ₽";
        confirm.Click += Confirm;
        cancel.Click += (_, _) =>
        {
            if (Cart.Items.Rows.Count == 0 || Ui.Ask("Отменить заказ?"))
            { Cart.Items.Clear(); Close(); }
        };
        back.Click += (_, _) => Close();
    }

    void Confirm(object sender, EventArgs e)
    {
        if (Cart.Items.Rows.Count == 0) { Ui.Warn("Заказ пуст."); return; }
        if (!Ui.Ask("Подтвердить? " + total.Text)) return;

        try
        {
            using var c = new SqlConnection(Db.Cs);
            c.Open();
            var tr = c.BeginTransaction();
            try
            {
                int order = Convert.ToInt32(Db.Cmd(c, tr,
                    @"DECLARE @id float;
SELECT @id = ISNULL(MAX(id), 0) + 1 FROM [dbo].[Orders_import$] WITH (UPDLOCK, HOLDLOCK);
INSERT INTO [dbo].[Orders_import$] (id, [Дата заказа], id_user)
OUTPUT INSERTED.id VALUES (@id, @d, @u)",
                    "@d", DateTime.Today, "@u", User.Id).ExecuteScalar());

                foreach (DataRow r in Cart.Items.Rows)
                {
                    Db.Cmd(c, tr, @"
UPDATE [dbo].[Stock_items$] SET [count]=[count]-@q WHERE id=@s AND [count]>=@q;
IF @@ROWCOUNT=0 THROW 50000,'Не хватает товара на складе.',1;
INSERT INTO [dbo].[Order_stock$] (id_order,id_stock_items,Количество) VALUES (@o,@s,@q)",
                        "@q", r["Количество"], "@s", r["Остаток"], "@o", order).ExecuteNonQuery();
                }
                tr.Commit();
                Cart.Items.Clear();
                Ui.Info("Заказ №" + order + " оформлен.");
                Close();
            }
            catch { tr.Rollback(); throw; }
        }
        catch (Exception ex) { Ui.Error("Не удалось оформить.\n" + ex.Message); }
    }
}

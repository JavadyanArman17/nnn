using System;
using System.Data;
using System.Windows.Forms;

namespace ChudoObuv;

public partial class LoginForm : Form
{
    public LoginForm()
    {
        InitializeComponent();
        Ui.SetIcon(this);
        picLogo.Image = Ui.Logo();
    }

    void btnEnter_Click(object sender, EventArgs e)
    {
        string login = txtLogin.Text.Trim();
        if (login == "") { Ui.Warn("Введите логин или войдите как гость."); return; }

        DataTable t;
        try
        {
            t = Db.Query(
                "SELECT CAST(u.id AS int), CONCAT_WS(' ', u.Фамилия, u.Имя, u.Отчество), r.[role] " +
                "FROM [dbo].[Users$] u JOIN [dbo].[Roles$] r ON r.id = u.id_role WHERE u.Логин = @l", "@l", login);
        }
        catch (Exception ex) { Ui.Error("Нет связи с БД.\n" + ex.Message); return; }

        if (t.Rows.Count == 0) { Ui.Error("Пользователь не найден."); return; }
        Open((int)t.Rows[0][0], (string)t.Rows[0][1], (string)t.Rows[0][2]);
    }

    void btnGuest_Click(object sender, EventArgs e) => Open(0, "Гость", "Гость");

    void Open(int id, string name, string role)
    {
        User.Id = id; User.Name = name; User.Role = role;
        Hide();
        new CatalogForm(false).ShowDialog();
        Cart.Items.Clear();
        txtLogin.Clear();
        Show();
    }
}

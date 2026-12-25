using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace ChudoObuv;

public static class User
{
    public static int Id;
    public static string Name = "Гость", Role = "Гость";
    public static bool IsManager => Role is "Менеджер" or "Администратор";
    public static bool IsAdmin => Role == "Администратор";
}

public static class Cart
{
    public static DataTable Items = Make();
    static DataTable Make()
    {
        var t = new DataTable();
        t.Columns.Add("Остаток", typeof(int));
        t.Columns.Add("Товар");
        t.Columns.Add("Размер");
        t.Columns.Add("Количество", typeof(int));
        t.Columns.Add("Цена", typeof(decimal));
        t.Columns.Add("Сумма", typeof(decimal), "Количество * Цена");
        return t;
    }
}

public static class Db
{
    public const string Cs = @"Server=LAPTOP-9S5NHPHV\SQLEXPRESS;Database=demo2026;Trusted_Connection=True;TrustServerCertificate=True";
    public static SqlCommand Cmd(SqlConnection c, SqlTransaction t, string sql, params object[] a)
    {
        var cmd = new SqlCommand(sql, c, t);
        for (int i = 0; i < a.Length; i += 2) cmd.Parameters.AddWithValue((string)a[i], a[i + 1] ?? DBNull.Value);
        return cmd;
    }
    public static DataTable Query(string sql, params object[] a)
    {
        var t = new DataTable();
        using var c = new SqlConnection(Cs);
        new SqlDataAdapter(Cmd(c, null, sql, a)).Fill(t);
        return t;
    }
    public static int Run(string sql, params object[] a)
    {
        using var c = new SqlConnection(Cs);
        c.Open();
        return Cmd(c, null, sql, a).ExecuteNonQuery();
    }
}

public static class Ui
{
    public static readonly Color Accent = Color.FromArgb(112, 178, 175), Extra = Color.FromArgb(210, 246, 231);
    public static readonly Color Red = ColorTranslator.FromHtml("#FF8080");
    public static readonly Font Bold = new Font("Calibri", 10F, FontStyle.Bold);
    public static string Root = @"C:\Users\Администратор\Desktop\Demo\ChudoObuv_Lite2\ChudoObuv_Lite";
    public static string Images => Path.Combine(Root, "Images");

    public static void SetIcon(Form f) { 
        var p = Path.Combine(Root, "icon.ico");
        if (File.Exists(p)) f.Icon = new Icon(p); 
    }

    public static Image Img(string name)
    {
        string n = Path.GetFileName(string.IsNullOrWhiteSpace(name) ? "picture.png" : name.Trim());

        foreach (var p in new[] { 
            Path.Combine(Images, n), Path.Combine(Root, n), Path.Combine(Images, "picture.png"), Path.Combine(Root, "picture.png") 
        })
            if (File.Exists(p)) return Image.FromStream(new MemoryStream(File.ReadAllBytes(p)));

        var b = new Bitmap(100, 100);
        using var g = Graphics.FromImage(b);
        g.Clear(Color.LightGray);
        g.DrawString("нет\nфото", Bold, Brushes.Gray, 20, 30);
        return b;
    }

    public static Image Logo() => Img("Чудо Обувь.png");
    public static Image Photo(string n) => Img(n);
    public static void Error(string t) => MessageBox.Show(t, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
    public static void Warn(string t) => MessageBox.Show(t, "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    public static void Info(string t) => MessageBox.Show(t, "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
    public static bool Ask(string t) => MessageBox.Show(t, "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
}

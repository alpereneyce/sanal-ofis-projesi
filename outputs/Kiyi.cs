using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

public static class Shortcuts
{
    static readonly string Store = Path.Combine(Path.GetDirectoryName(typeof(Shortcuts).Assembly.Location), "kisayollar.txt");
    public const string Documents = "*.txt;*.pdf;*.rtf;*.doc;*.docx;*.xls;*.xlsx;*.ppt;*.pptx;*.odt;*.ods;*.csv;*.md;*.html;*.htm;*.png;*.jpg;*.jpeg;*.gif;*.bmp;*.webp;*.mp3;*.wav;*.mp4;*.mkv";

    static string Validate(string path)
    {
        if (String.IsNullOrWhiteSpace(path) || path.Length < 4 || path[1] != ':' || path[2] != '\\' ||
            path.IndexOf(':', 2) >= 0 || path.Any(Char.IsControl))
            throw new ArgumentException("Yalnızca yerel bir sürücüdeki tam dosya yolunu seçebilirsin.");
        string full = Path.GetFullPath(path);
        DriveType drive = new DriveInfo(Path.GetPathRoot(full)).DriveType;
        if (drive != DriveType.Fixed && drive != DriveType.Removable)
            throw new ArgumentException("Ağ sürücülerine kısayol eklenemez.");
        string ext = Path.GetExtension(full).ToLowerInvariant();
        if (ext != ".exe" && !Documents.Split(';').Contains("*" + ext))
            throw new ArgumentException("Desteklenen bir belge, medya dosyası veya .exe uygulaması seç.");
        string cursor = Path.GetPathRoot(full);
        foreach (string part in full.Substring(cursor.Length).Split('\\'))
        {
            cursor = Path.Combine(cursor, part);
            if ((File.GetAttributes(cursor) & FileAttributes.ReparsePoint) != 0)
                throw new IOException("Bağlantılı konumlar desteklenmiyor. Dosyanın gerçek yerel yolunu seç.");
        }
        if (!File.Exists(full)) throw new FileNotFoundException("Dosya bulunamadı. Konumunu kontrol et.");
        return full;
    }

    public static string[] Load()
    {
        if (!File.Exists(Store)) return new string[0];
        return File.ReadAllLines(Store, Encoding.UTF8).Where(p => !String.IsNullOrWhiteSpace(p))
            .Distinct(StringComparer.OrdinalIgnoreCase).ToArray();
    }

    public static void Add(string path)
    {
        string full = Validate(path);
        if (Load().Contains(full, StringComparer.OrdinalIgnoreCase)) return;
        File.AppendAllText(Store, Environment.NewLine + full + Environment.NewLine, Encoding.UTF8);
    }

    public static Process Open(string path)
    {
        string full = Validate(path);
        if (!Load().Contains(full, StringComparer.OrdinalIgnoreCase))
            throw new ArgumentException("Önce kısayolu ekle.");
        return Process.Start(new ProcessStartInfo(full) { UseShellExecute = true, Verb = "open" });
    }
}

public class DesktopWindow : Form
{
    readonly ListView list = new ListView();
    readonly TextBox selected = new TextBox();
    readonly Button launch = ActionButton("Aç");
    static readonly Color Ink = Color.FromArgb(23,76,73);

    static Button ActionButton(string title)
    {
        return new Button { Text = title, AutoSize = true, FlatStyle = FlatStyle.Flat,
            BackColor = Ink, ForeColor = Color.White, Padding = new Padding(13,5,13,5),
            Margin = new Padding(0,0,12,0), Cursor = Cursors.Hand };
    }
    void TryAction(Action action)
    {
        try { action(); }
        catch (Exception e) { MessageBox.Show(this, e.Message, "Kıyı · İşlem tamamlanamadı", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
    }
    void Reload(string focus)
    {
        list.Items.Clear();
        foreach (string path in Shortcuts.Load())
        {
            string name = path.Substring(path.LastIndexOf('\\') + 1);
            var row = list.Items.Add(name);
            row.SubItems.Add(path);
            row.Tag = path;
            if (String.Equals(focus, path, StringComparison.OrdinalIgnoreCase))
            {
                row.Selected = true;
                row.Focused = true;
                row.EnsureVisible();
            }
        }
    }
    void Pick(bool app)
    {
        using (var picker = new OpenFileDialog {
            Title = app ? "Yerel uygulama seç" : "Yerel dosya seç",
            Filter = app ? "Uygulamalar|*.exe" : "Belgeler ve medya|" + Shortcuts.Documents,
            CheckFileExists = true, RestoreDirectory = true, DereferenceLinks = false })
        {
            if (picker.ShowDialog(this) != DialogResult.OK) return;
            if (app != picker.FileName.EndsWith(".exe", StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException("Dosya türü seçtiğin kategoriye uygun değil.");
            Shortcuts.Add(picker.FileName);
            Reload(picker.FileName);
            list.Focus();
        }
    }
    void Launch()
    {
        if (list.SelectedItems.Count == 1)
            TryAction(delegate { Shortcuts.Open((string)list.SelectedItems[0].Tag); });
    }
    public DesktopWindow()
    {
        Text = "Kıyı · Masaüstü";
        Font = new Font("Segoe UI", 11);
        BackColor = Color.FromArgb(246,246,240);
        ForeColor = Ink;
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(800,480);
        MinimumSize = new Size(570,390);
        Padding = new Padding(22);
        var grid = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 5 };
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));
        for (int i = 0; i < 5; i++) grid.RowStyles.Add(i == 3 ? new RowStyle(SizeType.Percent,100) : new RowStyle(SizeType.AutoSize));
        Controls.Add(grid);
        grid.Controls.Add(new Label { Text = "Kısayolların", AutoSize = true, Font = new Font("Georgia", 22), Margin = new Padding(0,0,0,8) });
        grid.Controls.Add(new Label { Text = "Yalnızca güvendiğin öğeleri ekle. Açmadan önce tam yolu kontrol et.", AutoSize = true, Margin = new Padding(0,0,0,18) });
        var bar = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, Margin = new Padding(0,0,0,12) };
        var file = ActionButton("Dosya ekle");
        var app = ActionButton("Uygulama ekle");
        file.Click += delegate { TryAction(delegate { Pick(false); }); };
        app.Click += delegate { TryAction(delegate { Pick(true); }); };
        launch.Click += delegate { Launch(); };
        launch.Enabled = false;
        bar.Controls.AddRange(new Control[] {file, app, launch});
        grid.Controls.Add(bar);
        list.Dock = DockStyle.Fill;
        list.AccessibleName = "Kısayollar";
        list.View = View.Details;
        list.MultiSelect = false;
        list.FullRowSelect = true;
        list.HideSelection = false;
        list.Columns.Add("Ad",200);
        list.Columns.Add("Dosya yolu",500);
        list.Resize += delegate { list.Columns[1].Width = Math.Max(240, list.ClientSize.Width - 206); };
        list.SelectedIndexChanged += delegate {
            launch.Enabled = list.SelectedItems.Count == 1;
            selected.Text = launch.Enabled ? (string)list.SelectedItems[0].Tag : "Açmak için bir kısayol seç.";
        };
        list.ItemActivate += delegate { Launch(); };
        grid.Controls.Add(list);
        selected.ReadOnly = true;
        selected.Dock = DockStyle.Fill;
        selected.AccessibleName = "Seçilen dosyanın tam yolu";
        selected.Text = "Açmak için bir kısayol seç.";
        selected.Margin = new Padding(3,12,3,0);
        grid.Controls.Add(selected);
        Shown += delegate { TryAction(delegate { Reload(null); }); };
    }
    [STAThread]
    public static void Main()
    {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        Application.Run(new DesktopWindow());
    }
}

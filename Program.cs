using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace VirtualMaster;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new MainForm());
    }
}

internal sealed class MainForm : Form
{
    private readonly Label status = new();

    public MainForm()
    {
        Text = "VirtualMaster";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(760, 520);
        Size = new Size(960, 650);
        BackColor = Color.FromArgb(15, 23, 42);
        ForeColor = Color.White;
        Font = new Font("Segoe UI", 10);

        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3,
            Padding = new Padding(26), BackColor = Color.FromArgb(15, 23, 42)
        };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 90));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
        Controls.Add(root);

        var header = new Panel { Dock = DockStyle.Fill };
        header.Controls.Add(new Label {
            Text = "VirtualMaster", Font = new Font("Segoe UI Semibold", 26),
            ForeColor = Color.White, AutoSize = true, Location = new Point(0, 0)
        });
        header.Controls.Add(new Label {
            Text = "Votre espace de travail Windows, organisé simplement.",
            ForeColor = Color.FromArgb(148, 163, 184), AutoSize = true, Location = new Point(2, 51)
        });
        root.Controls.Add(header, 0, 0);

        var grid = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        root.Controls.Add(grid, 0, 1);

        var apps = CreateCard("Applications");
        AddAction(apps, "Explorateur de fichiers", () => Launch("explorer.exe"));
        AddAction(apps, "Bloc-notes", () => Launch("notepad.exe"));
        AddAction(apps, "Calculatrice", () => Launch("calc.exe"));
        AddAction(apps, "Paramètres Windows", () => Launch("ms-settings:"));
        grid.Controls.Add(apps, 0, 0);

        var desktops = CreateCard("Bureaux virtuels Windows");
        AddAction(desktops, "Créer un bureau  ·  Win + Ctrl + D", () => Explain("Créer un bureau", "Appuyez sur Windows + Ctrl + D."));
        AddAction(desktops, "Bureau précédent  ·  Win + Ctrl + ←", () => Explain("Changer de bureau", "Appuyez sur Windows + Ctrl + Flèche gauche."));
        AddAction(desktops, "Bureau suivant  ·  Win + Ctrl + →", () => Explain("Changer de bureau", "Appuyez sur Windows + Ctrl + Flèche droite."));
        AddAction(desktops, "Vue des tâches  ·  Win + Tab", () => Explain("Vue des tâches", "Appuyez sur Windows + Tab."));
        grid.Controls.Add(desktops, 1, 0);

        status.Dock = DockStyle.Fill;
        status.TextAlign = ContentAlignment.MiddleLeft;
        status.ForeColor = Color.FromArgb(148, 163, 184);
        status.Text = "Prêt • Application exécutée dans votre session Windows";
        root.Controls.Add(status, 0, 2);
    }

    private Panel CreateCard(string title)
    {
        var panel = new Panel {
            Dock = DockStyle.Fill, BackColor = Color.FromArgb(30, 41, 59),
            Padding = new Padding(18), Margin = new Padding(0, 0, 14, 0)
        };
        panel.Controls.Add(new Label {
            Text = title, Dock = DockStyle.Top, Height = 42,
            Font = new Font("Segoe UI Semibold", 14), ForeColor = Color.White
        });
        return panel;
    }

    private void AddAction(Panel parent, string label, Action action)
    {
        var button = new Button {
            Text = label, Dock = DockStyle.Top, Height = 48,
            FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(51, 65, 85),
            ForeColor = Color.White, TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(12, 0, 0, 0), Margin = new Padding(0, 5, 0, 5)
        };
        button.FlatAppearance.BorderSize = 0;
        button.Click += (_, _) => action();
        parent.Controls.Add(button);
        parent.Controls.SetChildIndex(button, 0);
    }

    private void Launch(string command)
    {
        try {
            Process.Start(new ProcessStartInfo(command) { UseShellExecute = true });
            status.Text = $"Lancement demandé : {command}";
        }
        catch (Exception ex) {
            MessageBox.Show(ex.Message, "VirtualMaster", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private static void Explain(string title, string message) =>
        MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Information);
}

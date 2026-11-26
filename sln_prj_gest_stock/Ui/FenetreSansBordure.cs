// =====================================================================
//  Fichier : Ui/FenetreSansBordure.cs
//  Rôle    : Classe de base des fenêtres sans barre de titre Windows
//            (connexion, dialogues) : coins arrondis, ombre, déplacement, Échap.
// =====================================================================

using System.ComponentModel;
using System.Runtime.InteropServices;

namespace GestionStock.Ui;

/// <summary>
/// Fenêtre sans barre de titre Windows : coins arrondis (Windows 11), ombre,
/// déplacement à la souris et fermeture par Échap.
/// Classe de base des fenêtres de connexion et de dialogue.
/// </summary>
public class FenetreSansBordure : Form
{
    [DllImport("user32.dll")] private static extern bool ReleaseCapture();
    [DllImport("user32.dll")] private static extern IntPtr SendMessage(IntPtr hWnd, int msg, int wParam, int lParam);
    [DllImport("dwmapi.dll")] private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int valeur, int taille);

    // Constructeur : fenêtre sans bordure, double tampon (pas de scintillement), icône de l'application.
    public FenetreSansBordure()
    {
        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.CenterParent;
        BackColor = Theme.Surface;
        KeyPreview = true;
        DoubleBuffered = true;
        ShowInTaskbar = false;
        Icon = Theme.IconeApplication();
    }

    /// <summary>Échap ferme la fenêtre (comme « Annuler »).</summary>
    [Category("Comportement"), DefaultValue(true)]
    public bool FermerParEchap { get; set; } = true;

    protected override CreateParams CreateParams
    {
        get
        {
            var cp = base.CreateParams;
            cp.ClassStyle |= 0x00020000; // CS_DROPSHADOW
            return cp;
        }
    }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        try
        {
            int arrondi = 2; // DWMWCP_ROUND
            DwmSetWindowAttribute(Handle, 33, ref arrondi, sizeof(int));
        }
        catch { /* Windows 10 : coins droits */ }
    }

    /// <summary>Permet de déplacer la fenêtre en cliquant-glissant sur ce contrôle.</summary>
    public void RendreDeplacable(Control c)
    {
        c.MouseDown += (_, e) =>
        {
            if (e.Button != MouseButtons.Left) return;
            ReleaseCapture();
            SendMessage(Handle, 0xA1, 0x2, 0); // WM_NCLBUTTONDOWN, HTCAPTION
        };
    }

    /// <summary>
    /// Ajuste la hauteur de la fenêtre aux contrôles visibles ancrés en haut du corps
    /// (utile quand un bandeau apparaît ou disparaît).
    /// </summary>
    protected void AjusterHauteur(Panel corps, params Control[] fixes)
    {
        int contenu = corps.Controls.Cast<Control>().Where(c => c.Visible && c.Dock == DockStyle.Top).Sum(c => c.Height);
        int h = fixes.Where(c => c.Visible).Sum(c => c.Height) + corps.Padding.Vertical + contenu + 2;
        int max = Screen.FromControl(this).WorkingArea.Height - 40;
        ClientSize = new Size(ClientSize.Width, Math.Min(h, max));
    }

    // Gestion du clavier (Échap pour fermer, Entrée/Espace pour activer).
    protected override void OnKeyDown(KeyEventArgs e)
    {
        if (FermerParEchap && e.KeyCode == Keys.Escape)
        {
            DialogResult = DialogResult.Cancel;
            Close();
            e.Handled = true;
        }
        base.OnKeyDown(e);
    }

    // Dessin du contrôle (GDI+) : fond, cadre arrondi, icône et textes.
    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        using var pen = new Pen(Theme.BordureForte);
        e.Graphics.DrawRectangle(pen, 0, 0, Width - 1, Height - 1);
    }
}

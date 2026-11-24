using System.Drawing;
using System.Windows.Forms;

namespace RestauranteApp.Formularios
{
    public static class Estilo
    {
        static Color Fondo = Color.FromArgb(251, 246, 238);
        static Color Principal = Color.FromArgb(184, 71, 42);
        static Color Oscuro = Color.FromArgb(42, 29, 23);

        public static void Aplicar(Form f, string titulo, bool menu = false)
        {
            foreach (Control x in f.Controls)
                if (x.Name == "pnlEstiloHeader") return;

            const int alto = 70;
            f.SuspendLayout();
            f.BackColor = Fondo;
            f.Font = new Font("Segoe UI", 10f);

            foreach (Control c in f.Controls)
                if (c.Dock == DockStyle.None) c.Top += alto;
            f.ClientSize = new Size(f.ClientSize.Width, f.ClientSize.Height + alto);

            Recorrer(f.Controls, menu);

            Panel header = new Panel { Name = "pnlEstiloHeader", Dock = DockStyle.Top, Height = alto, BackColor = Oscuro };
            Label lbl = new Label
            {
                Text = titulo,
                ForeColor = Fondo,
                Font = new Font("Georgia", 16f, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(24, 20)
            };
            header.Controls.Add(lbl);
            f.Controls.Add(header);
            header.SendToBack();
            f.ResumeLayout();
        }

        static void Recorrer(Control.ControlCollection controles, bool menu)
        {
            foreach (Control c in controles)
            {
                if (c is Button b)
                {
                    b.FlatStyle = FlatStyle.Flat;
                    b.FlatAppearance.BorderSize = 0;
                    b.BackColor = Principal;
                    b.ForeColor = Color.White;
                    b.Cursor = Cursors.Hand;
                    if (menu) b.Font = new Font("Segoe UI", 11f, FontStyle.Bold);
                }
                else if (c is DataGridView g)
                {
                    g.EnableHeadersVisualStyles = false;
                    g.BorderStyle = BorderStyle.None;
                    g.BackgroundColor = Color.White;
                    g.RowHeadersVisible = false;
                    g.ColumnHeadersDefaultCellStyle.BackColor = Oscuro;
                    g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                    g.DefaultCellStyle.SelectionBackColor = Principal;
                    g.DefaultCellStyle.SelectionForeColor = Color.White;
                    g.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(247, 240, 230);
                }
                else if (c is Label l)
                {
                    l.ForeColor = Oscuro;
                }
                Recorrer(c.Controls, menu);
            }
        }
    }
}
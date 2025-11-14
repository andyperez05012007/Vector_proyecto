using System;
using System.Drawing;
using System.Windows.Forms;

public class PlanoForm : Form
{
    private Graph grafo;

    public PlanoForm(Graph grafo)
    {
        this.grafo = grafo;
        this.Text = "Plano Cartesiano";
        this.Size = new Size(1000, 700);
        this.BackColor = Color.White;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        Graphics g = e.Graphics;
        int centroX = this.ClientSize.Width / 2;
        int centroY = this.ClientSize.Height / 2;

        Pen eje = new Pen(Color.Gray, 1);
        Brush punto = Brushes.Red;
        Font fuente = new Font("Arial", 10);

        // Dibujar ejes
        g.DrawLine(eje, 0, centroY, this.ClientSize.Width, centroY); // eje X
        g.DrawLine(eje, centroX, 0, centroX, this.ClientSize.Height); // eje Y

        // Dibujar vectores
        for (int i = 0; i < grafo.Vectores.Count; i++)
        {
            var v = grafo.Vectores[i];
            float pantallaX = centroX + v.X * 20;
            float pantallaY = centroY - v.Y * 20;

            g.FillEllipse(punto, pantallaX - 5, pantallaY - 5, 10, 10);
            g.DrawString($"V{i} ({v.X},{v.Y})", fuente, Brushes.Black, pantallaX + 5, pantallaY - 15);
        }

        // Marcar entrada por el lado izquierdo
        g.DrawString(" eje -x", fuente, Brushes.Black, 10, centroY); // Izquierda del eje X
        g.DrawString(" eje +x", fuente, Brushes.Black, ClientSize.Width - 80, centroY); // Derecha del eje X

        g.DrawString(" eje +y", fuente, Brushes.Black, centroX - 30, 10); // Arriba del eje Y
        g.DrawString(" eje -y", fuente, Brushes.Black, centroX - 30,  ClientSize.Height - 30); // Abajo del eje Y
    }
}
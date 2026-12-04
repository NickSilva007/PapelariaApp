using PapelariaApp.Models;

namespace PapelariaApp.Forms;

public class GraficoBarras : Control
{
    private List<VendaDiaria> _dados = new();

    private static readonly Color CorBarra = Color.FromArgb(37, 99, 235);
    private static readonly Color CorTexto = Color.FromArgb(55, 65, 81);
    private static readonly Color CorEixo = Color.FromArgb(209, 213, 219);

    public GraficoBarras()
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
        BackColor = Color.White;
        Font = new Font("Segoe UI", 9F);
    }

    public void Exibir(List<VendaDiaria> dados)
    {
        _dados = dados;
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

        if (_dados.Count == 0) return;

        decimal maximo = _dados.Max(d => d.Total);
        if (maximo == 0)
        {
            TextRenderer.DrawText(g, "Nenhuma venda no período.", Font, ClientRectangle, CorTexto,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            return;
        }

        const int margem = 12, alturaValor = 20, alturaData = 22;
        int topo = margem + alturaValor;
        int baseY = Height - margem - alturaData;
        int alturaUtil = baseY - topo;
        if (alturaUtil <= 0) return;

        float larguraFaixa = (Width - 2f * margem) / _dados.Count;
        float larguraBarra = Math.Min(larguraFaixa * 0.6f, 60f);

        using var pincelBarra = new SolidBrush(CorBarra);
        using var canetaEixo = new Pen(CorEixo);
        g.DrawLine(canetaEixo, margem, baseY, Width - margem, baseY);

        for (int i = 0; i < _dados.Count; i++)
        {
            var dia = _dados[i];
            float centro = margem + larguraFaixa * i + larguraFaixa / 2;
            float altura = (float)(dia.Total / maximo) * alturaUtil;
            var barra = new RectangleF(centro - larguraBarra / 2, baseY - altura, larguraBarra, altura);

            if (altura > 0) g.FillRectangle(pincelBarra, barra);

            var faixa = new Rectangle((int)(centro - larguraFaixa / 2), 0, (int)larguraFaixa, 0);

            faixa.Y = (int)barra.Top - alturaValor;
            faixa.Height = alturaValor;
            TextRenderer.DrawText(g, dia.Total == 0 ? "-" : dia.Total.ToString("C0"), Font, faixa, CorTexto,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.Bottom);

            faixa.Y = baseY + 4;
            faixa.Height = alturaData;
            bool hoje = dia.Dia == DateTime.Today;
            using var fonteData = hoje ? new Font(Font, FontStyle.Bold) : new Font(Font, FontStyle.Regular);
            TextRenderer.DrawText(g, dia.Dia.ToString("ddd dd/MM"), fonteData, faixa, CorTexto,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.Top);
        }
    }
}

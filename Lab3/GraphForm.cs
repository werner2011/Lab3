using System;
using System.ComponentModel;
using System.Drawing; // Ważne: to pozwala nam rysować po ekranie!
using System.Windows.Forms;

namespace Lab3
{
    public class GraphForm : Form
    {
        private BindingList<Neuron> _daneNeuronow;

        public GraphForm(BindingList<Neuron> neurons)
        {
            _daneNeuronow = neurons;
            Text = "Wizualizacja Grafu Neuronów";
            Width = 600;
            Height = 600;
            StartPosition = FormStartPosition.CenterParent;

            // Wymusza przerysowanie grafu przy zmianie rozmiaru okna
            ResizeRedraw = true;
        }

        // Ta metoda wywołuje się automatycznie i maluje graf
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;

            // Wygładzanie krawędzi (antyaliasing)
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            // Sprawdzamy, czy w ogóle mamy jakieś neurony w bazie
            if (_daneNeuronow == null || _daneNeuronow.Count == 0)
            {
                g.DrawString("Dodaj najpierw neurony do bazy w głównym oknie!", Font, Brushes.Black, 20, 20);
                return;
            }

            // Obliczamy środek okna i promień okręgu, na którym ułożymy neurony
            int centerX = ClientSize.Width / 2;
            int centerY = ClientSize.Height / 2;
            int radius = Math.Min(centerX, centerY) - 60;

            double angleStep = 2 * Math.PI / _daneNeuronow.Count;

            // Rysujemy neurony układając je w okrąg
            for (int i = 0; i < _daneNeuronow.Count; i++)
            {
                double angle = i * angleStep;
                int x = centerX + (int)(radius * Math.Cos(angle));
                int y = centerY + (int)(radius * Math.Sin(angle));

                // TYMCZASOWE KRAWĘDZIE: Łączymy w kółko każdy neuron z następnym
                if (_daneNeuronow.Count > 1)
                {
                    int nextI = (i + 1) % _daneNeuronow.Count;
                    double nextAngle = nextI * angleStep;
                    int nextX = centerX + (int)(radius * Math.Cos(nextAngle));
                    int nextY = centerY + (int)(radius * Math.Sin(nextAngle));
                    g.DrawLine(Pens.Gray, x, y, nextX, nextY);
                }

                // Rysujemy wierzchołek (komórkę)
                Rectangle nodeRect = new Rectangle(x - 20, y - 20, 40, 40);
                g.FillEllipse(Brushes.LightSkyBlue, nodeRect);
                g.DrawEllipse(Pens.DodgerBlue, nodeRect);

                // Wypisujemy nazwę neuronu na środku kółka
                SizeF textSize = g.MeasureString(_daneNeuronow[i].Nazwa, Font);
                g.DrawString(_daneNeuronow[i].Nazwa, Font, Brushes.Black,
                             x - (textSize.Width / 2), y - (textSize.Height / 2));
            }
        }
    }
}
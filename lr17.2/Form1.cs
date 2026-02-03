using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace CircleShadingExample
{
    public partial class Form1 : Form
    {
        private const float SCALE = 100f; // 1 единица = 100 пикселей

        public Form1()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
            this.BackColor = Color.White;
            this.Size = new Size(920, 920);
            this.Text = "Задача 6 — заштрихованные области";
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int cx = ClientSize.Width / 2;
            int cy = ClientSize.Height / 2;

            // Центр + инверсия Y (математическая ориентация)
            g.TranslateTransform(cx, cy);
            g.ScaleTransform(1f, -1f);

            // Оси координат + стрелки
            using (Pen axisPen = new Pen(Color.Black, 2f))
            {
                g.DrawLine(axisPen, -400, 0, 400, 0);
                g.DrawLine(axisPen, 0, -400, 0, 400);

                g.DrawLine(axisPen, 370, -10, 400, 0);
                g.DrawLine(axisPen, 370, 10, 400, 0);
                g.DrawLine(axisPen, -10, 370, 0, 400);
                g.DrawLine(axisPen, 10, 370, 0, 400);
            }

            // Заштриховка (до контуров окружностей)
            using (Brush shadeBrush = new SolidBrush(Color.FromArgb(180, 140, 140, 140)))
            {
                // Левый верхний сектор кольца (90°–180°)
                g.FillPie(shadeBrush,
                    -2f * SCALE, -2f * SCALE,
                    4f * SCALE, 4f * SCALE,
                    90f, 90f);
                // Правый верхний сектор кольца (0°–90°)
                g.FillPie(shadeBrush,
                    -2f * SCALE, -2f * SCALE,
                    4f * SCALE, 4f * SCALE,
                    0f, 45f);
                // Вырезаем внутренний круг целиком
                g.FillEllipse(Brushes.White,
                    -1f * SCALE, -1f * SCALE,
                    2f * SCALE, 2f * SCALE);
            }

            // Окружности
            DrawCircle(g, 0, 0, 2, Color.Black, 2.5f);  // большая
            DrawCircle(g, 0, 0, 1, Color.Black, 2.5f);  // малая

            // Диагональ y = x
            using (Pen diagPen = new Pen(Color.Black, 3f))
            {
                g.DrawLine(diagPen, -2.4f * SCALE, -2.4f * SCALE, 2.4f * SCALE, 2.4f * SCALE);
            }

            // Пунктирный квадрат в правом верхнем углу (от (2,0) до (2,2))
            using (Pen dashPen = new Pen(Color.Black, 2f))
            {
                dashPen.DashStyle = DashStyle.Dash;
                float x2 = 2f * SCALE;
                float y0 = 0;
                float y2 = 2f * SCALE;

                g.DrawLine(dashPen, x2, y0, x2, y2);           // вертикальная
                g.DrawLine(dashPen, x2, y2, x2 - 20, y2);      // горизонтальная короткая (чтобы видно было)
            }

            // Чёрный квадратик в точке (2,2)
            float sq = 12f;
            g.FillRectangle(Brushes.Black,
                2f * SCALE - sq / 2,
                2f * SCALE - sq / 2,
                sq, sq);

            // ────────────────────────────────────────
            // Подписи (экранные координаты)
            g.ResetTransform();

            using (Font f = new Font("Segoe UI", 11f, FontStyle.Bold))
            using (Brush br = Brushes.Black)
            {
                g.DrawString("x", f, br, cx + 370, cy + 10);
                g.DrawString("y", f, br, cx - 35, cy - 390);

                DrawLabel(g, "0", cx, cy, f, br);
                DrawLabel(g, "1", cx + SCALE, cy, f, br);
                DrawLabel(g, "1", cx, cy - SCALE, f, br);
                DrawLabel(g, "2", cx + 2 * SCALE, cy, f, br);
                DrawLabel(g, "2", cx, cy - 2 * SCALE, f, br);
                DrawLabel(g, "2", cx - 2 * SCALE, cy, f, br);
            }
        }

        private void DrawCircle(Graphics g, float cx, float cy, float r, Color clr, float width = 2f)
        {
            using (Pen p = new Pen(clr, width))
            {
                float left = (cx - r) * SCALE;
                float top = (cy - r) * SCALE;
                float diam = r * 2 * SCALE;
                g.DrawEllipse(p, left, top, diam, diam);
            }
        }

        private void DrawLabel(Graphics g, string text, float sx, float sy, Font f, Brush br)
        {
            SizeF sz = g.MeasureString(text, f);
            g.DrawString(text, f, br, sx - sz.Width / 2, sy - sz.Height / 2);
        }
    }
}
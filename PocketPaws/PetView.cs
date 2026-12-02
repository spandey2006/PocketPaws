
using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace PocketPaws
{
    public class PetView : Control
    {
        [DesignerSerializationVisibility(
            DesignerSerializationVisibility.Hidden)]
        public string Species { get; set; } = "Cat";

        [DesignerSerializationVisibility(
            DesignerSerializationVisibility.Hidden)]
        public string Accessory { get; set; } = "None";

        private bool excited;
        private int frame;

        private readonly System.Windows.Forms.Timer animation =
            new System.Windows.Forms.Timer
            {
                Interval = 40
            };

        public PetView()
        {
            DoubleBuffered = true;

            SetStyle(
                ControlStyles.SupportsTransparentBackColor,
                true);

            ResizeRedraw = true;

            BackColor = Color.FromArgb(255, 245, 248);

            animation.Tick += (s, e) =>
            {
                frame++;

                if (frame >= 40)
                {
                    animation.Stop();
                    excited = false;
                    frame = 0;
                }

                Invalidate();
            };
        }

        public void Celebrate()
        {
            excited = true;
            frame = 0;

            animation.Start();
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            Graphics g = e.Graphics;

            g.SmoothingMode = SmoothingMode.AntiAlias;

            float scale = Math.Min(
                Width / 300f,
                Height / 260f);

            g.TranslateTransform(
                (Width - 300 * scale) / 2,
                (Height - 260 * scale) / 2);

            g.ScaleTransform(scale, scale);

            

            Fill(g, Color.FromArgb(65, 100, 70, 80),
                80, 235, 140, 12);

           

            if (excited)
            {
                float jump = (float)Math.Abs(
                    Math.Sin(frame * 0.3)) * 18;

                g.TranslateTransform(0, -jump);
            }

            

            Color fur = Species switch
            {
                "Cat" => Color.FromArgb(240, 197, 143),
                "Dog" => Color.FromArgb(218, 179, 139),
                _ => Color.Ivory
            };


            if (Species == "Cat")
            {
                Shape(g, fur,
                    new Point(85, 125),
                    new Point(80, 45),
                    new Point(140, 95));

                Shape(g, fur,
                    new Point(215, 125),
                    new Point(220, 45),
                    new Point(160, 95));

                Shape(g, Color.LightPink,
                    new Point(92, 100),
                    new Point(91, 65),
                    new Point(123, 94));

                Shape(g, Color.LightPink,
                    new Point(208, 100),
                    new Point(209, 65),
                    new Point(177, 94));
            }

            else if (Species == "Dog")
            {
                Fill(g, Color.Sienna,
                    62, 85, 48, 95);

                Fill(g, Color.Sienna,
                    190, 85, 48, 95);
            }

            else
            {
                Fill(g, fur,
                    105, 12, 32, 100);

                Fill(g, fur,
                    163, 12, 32, 100);

                Fill(g, Color.LightPink,
                    113, 22, 16, 75);

                Fill(g, Color.LightPink,
                    171, 22, 16, 75);
            }

            Fill(g, fur,
                100, 160, 100, 75);

            Fill(g, Color.Cornsilk,
                125, 178, 50, 48);

            Fill(g, fur,
                80, 85, 140, 105);

            if (Species == "Dog")
            {
                Fill(g, Color.Cornsilk,
                    119, 139, 62, 39);
            }

            Fill(g, fur,
                96, 218, 45, 24);

            Fill(g, fur,
                159, 218, 45, 24);

            using Pen eyePen =
                new Pen(Color.SaddleBrown, 3);

            if (excited)
            {
                g.DrawArc(eyePen,
                    113, 118, 20, 15, 180, 180);

                g.DrawArc(eyePen,
                    167, 118, 20, 15, 180, 180);
            }
            else
            {
                Fill(g, Color.SaddleBrown,
                    119, 120, 12, 18);

                Fill(g, Color.SaddleBrown,
                    169, 120, 12, 18);

                Fill(g, Color.White,
                    121, 122, 4, 5);

                Fill(g, Color.White,
                    171, 122, 4, 5);
            }

            Fill(g, Color.LightPink,
                99, 143, 25, 13);

            Fill(g, Color.LightPink,
                176, 143, 25, 13);

            Fill(g,
                Species == "Dog"
                    ? Color.SaddleBrown
                    : Color.RosyBrown,
                143, 140, 14, 9);

            if (excited)
            {
                Fill(g, Color.IndianRed,
                    140, 153, 20, 15);

                Fill(g, Color.LightPink,
                    145, 161, 10, 6);
            }
            else
            {
                g.DrawArc(eyePen,
                    136, 145, 14, 12, 0, 180);

                g.DrawArc(eyePen,
                    150, 145, 14, 12, 0, 180);
            }

            if (Species == "Cat")
            {
                using Pen whisker =
                    new Pen(Color.Sienna, 1.5f);

                g.DrawLine(whisker,
                    113, 151, 83, 145);

                g.DrawLine(whisker,
                    113, 157, 82, 161);

                g.DrawLine(whisker,
                    187, 151, 217, 145);

                g.DrawLine(whisker,
                    187, 157, 218, 161);
            }

            switch (Accessory)
            {
                case "Bow":

                    Shape(g, Color.HotPink,
                        new Point(190, 95),
                        new Point(167, 76),
                        new Point(167, 113));

                    Shape(g, Color.HotPink,
                        new Point(190, 95),
                        new Point(213, 76),
                        new Point(213, 113));

                    Fill(g, Color.DeepPink,
                        182, 87, 16, 16);

                    break;

                case "Crown":

                    Shape(g, Color.Gold,
                        new Point(115, 95),
                        new Point(108, 55),
                        new Point(135, 70),
                        new Point(150, 43),
                        new Point(165, 70),
                        new Point(192, 55),
                        new Point(185, 95));

                    Fill(g, Color.HotPink,
                        143, 73, 14, 14);

                    break;

                case "Glasses":

                    using (Pen pen =
                        new Pen(Color.MediumPurple, 4))
                    {
                        g.DrawEllipse(pen,
                            104, 110, 38, 38);

                        g.DrawEllipse(pen,
                            158, 110, 38, 38);

                        g.DrawLine(pen,
                            142, 129, 158, 129);
                    }

                    break;

                case "Scarf":

                    Fill(g, Color.MediumPurple,
                        105, 177, 90, 18);

                    Fill(g, Color.MediumPurple,
                        170, 184, 20, 40);

                    break;

                case "Flower":

                    for (int i = 0; i < 5; i++)
                    {
                        double angle =
                            i * Math.PI * 2 / 5;

                        Fill(g, Color.HotPink,
                            190 + (float)Math.Cos(angle) * 12,
                            85 + (float)Math.Sin(angle) * 12,
                            17, 17);
                    }

                    Fill(g, Color.Gold,
                        193, 88, 12, 12);

                    break;
            }

            if (excited)
            {
                using Font font =
                    new Font("Segoe UI", 24);

                using Brush brush =
                    new SolidBrush(Color.HotPink);

                float floatUp = frame * 0.5f;

                g.DrawString("♥", font, brush,
                    35, 55 - floatUp);

                g.DrawString("♥", font, brush,
                    235, 65 - floatUp);

                g.DrawString("♥", font, brush,
                    210, 20 - floatUp);
            }
        }

        private void Fill(
            Graphics g,
            Color color,
            float x,
            float y,
            float w,
            float h)
        {
            using Brush brush =
                new SolidBrush(color);

            g.FillEllipse(brush, x, y, w, h);
        }

        private void Shape(
            Graphics g,
            Color color,
            params Point[] points)
        {
            using Brush brush =
                new SolidBrush(color);

            g.FillPolygon(brush, points);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                animation.Stop();
                animation.Dispose();
            }

            base.Dispose(disposing);
        }
    }
}

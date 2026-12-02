
using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace PocketPaws
{
    public class RoomView : Control
    {
        [DesignerSerializationVisibility(
            DesignerSerializationVisibility.Hidden)]
        public Color Wallpaper { get; set; } = Color.MistyRose;

        [DesignerSerializationVisibility(
            DesignerSerializationVisibility.Hidden)]
        public Color Curtain { get; set; } = Color.LightPink;

        [DesignerSerializationVisibility(
            DesignerSerializationVisibility.Hidden)]
        public Color SofaColor { get; set; } = Color.Thistle;

        [DesignerSerializationVisibility(
            DesignerSerializationVisibility.Hidden)]
        public Color HouseColor { get; set; } = Color.BurlyWood;

        [DesignerSerializationVisibility(
            DesignerSerializationVisibility.Hidden)]
        public string RugShape { get; set; } = "Heart";

        [DesignerSerializationVisibility(
            DesignerSerializationVisibility.Hidden)]
        public string SofaStyle { get; set; } = "Rounded";

        [DesignerSerializationVisibility(
            DesignerSerializationVisibility.Hidden)]
        public bool ShowPlant { get; set; } = true;

        [DesignerSerializationVisibility(
            DesignerSerializationVisibility.Hidden)]
        public bool ShowArt { get; set; } = true;

        [DesignerSerializationVisibility(
            DesignerSerializationVisibility.Hidden)]
        public bool ShowToys { get; set; } = true;

        [DesignerSerializationVisibility(
            DesignerSerializationVisibility.Hidden)]
        public bool NightMode { get; set; } = false;

        public RoomView()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            base.OnPaintBackground(e);

            if (Width <= 0 || Height <= 0)
                return;

            Graphics g = e.Graphics;

            GraphicsState state = g.Save();

            g.SmoothingMode = SmoothingMode.AntiAlias;

            g.ScaleTransform(
                Width / 800f,
                Height / 400f);

            Rect(g, Wallpaper, 0, 0, 800, 280);

            for (int x = 0; x < 800; x += 50)
            {
                Rect(g,
                    Color.FromArgb(35, Color.White),
                    x, 0, 22, 280);
            }

            Rect(g,
                Color.FromArgb(222, 193, 164),
                0, 280, 800, 120);

            using (Pen pen = new Pen(Color.Tan, 2))
            {
                for (int y = 300; y < 400; y += 30)
                {
                    g.DrawLine(pen, 0, y, 800, y);
                }
            }

            Rect(g, Color.FloralWhite,
                0, 272, 800, 9);

            Round(g, Color.White,
                65, 25, 180, 180, 15);

            Rect(g,
                NightMode
                    ? Color.MidnightBlue
                    : Color.LightSkyBlue,
                77, 37, 156, 156);

            if (NightMode)
            {
                Oval(g, Color.LemonChiffon,
                    170, 48, 35, 35);

                Oval(g, Color.MidnightBlue,
                    181, 42, 35, 35);

                Oval(g, Color.White,
                    100, 60, 5, 5);

                Oval(g, Color.White,
                    140, 95, 5, 5);
            }
            else
            {
                Oval(g, Color.LemonChiffon,
                    170, 48, 35, 35);

                Oval(g, Color.White,
                    90, 80, 55, 22);

                Oval(g, Color.White,
                    120, 72, 45, 25);
            }

            Rect(g, Color.White,
                150, 37, 8, 156);

            Rect(g, Color.White,
                77, 110, 156, 8);

            Round(g, Color.SaddleBrown,
                45, 18, 220, 8, 4);

            Polygon(g, Curtain,
                new Point(50, 26),
                new Point(115, 26),
                new Point(90, 120),
                new Point(110, 205),
                new Point(45, 205));

            Polygon(g, Curtain,
                new Point(195, 26),
                new Point(260, 26),
                new Point(265, 205),
                new Point(200, 205),
                new Point(220, 120));

            Round(g, Color.Gold,
                55, 115, 40, 7, 3);

            Round(g, Color.Gold,
                215, 115, 40, 7, 3);

            Color rugColor =
                Color.FromArgb(224, 155, 183);

            switch (RugShape)
            {
                case "Heart":

                    using (GraphicsPath heart =
                        new GraphicsPath())
                    {
                        heart.AddBezier(
                            400, 315,
                            300, 255,
                            230, 330,
                            400, 390);

                        heart.AddBezier(
                            400, 390,
                            570, 330,
                            500, 255,
                            400, 315);

                        heart.CloseFigure();

                        using Brush brush =
                            new SolidBrush(rugColor);

                        g.FillPath(brush, heart);
                    }

                    break;

                case "Round":

                    Oval(g, Color.Thistle,
                        260, 300, 280, 85);

                    Oval(g, Color.Lavender,
                        280, 310, 240, 65);

                    break;

                case "Cloud":

                    Oval(g, Color.WhiteSmoke,
                        250, 320, 100, 55);

                    Oval(g, Color.WhiteSmoke,
                        310, 295, 110, 85);

                    Oval(g, Color.WhiteSmoke,
                        380, 305, 110, 75);

                    Oval(g, Color.WhiteSmoke,
                        450, 320, 100, 55);

                    break;

                case "Rectangle":

                    Round(g, Color.LightPink,
                        250, 305, 300, 80, 12);

                    break;
            }

            Rect(g, Color.SaddleBrown,
                585, 300, 12, 20);

            Rect(g, Color.SaddleBrown,
                745, 300, 12, 20);

            if (SofaStyle == "Armchair")
            {
                Round(g, SofaColor,
                    610, 180, 125, 125, 30);

                Round(g, SofaColor,
                    590, 240, 165, 65, 20);

                Round(g, Color.FloralWhite,
                    625, 245, 95, 30, 10);
            }
            else
            {
                int radius =
                    SofaStyle == "Classic" ? 8 : 30;

                Round(g, SofaColor,
                    565, 175, 205, 120, radius);

                Round(g, SofaColor,
                    550, 240, 235, 65, radius);

                Round(g,
                    Color.FromArgb(65, Color.White),
                    580, 250, 175, 30, 10);

                Round(g, SofaColor,
                    550, 225, 35, 75, 15);

                Round(g, SofaColor,
                    750, 225, 35, 75, 15);

                Round(g, Color.FloralWhite,
                    595, 190, 55, 45, 12);

                Round(g, Color.LightPink,
                    680, 190, 55, 45, 12);
            }

            Round(g, HouseColor,
                55, 235, 155, 120, 8);

            Polygon(g, Color.Sienna,
                new Point(35, 240),
                new Point(132, 175),
                new Point(230, 240));

            Round(g, Color.SaddleBrown,
                95, 270, 75, 85, 30);

            Oval(g, Color.FloralWhite,
                100, 330, 65, 15);

            if (ShowArt)
            {
                Rect(g, Color.Sienna,
                    340, 35, 105, 105);

                Rect(g, Color.FloralWhite,
                    347, 42, 91, 91);

                using Font font =
                    new Font("Segoe UI", 36);

                using Brush brush =
                    new SolidBrush(Color.PaleVioletRed);

                g.DrawString(
                    "♥", font, brush, 360, 55);
            }


            if (ShowPlant)
            {
                Oval(g, Color.DarkSeaGreen,
                    720, 100, 25, 70);

                Oval(g, Color.SeaGreen,
                    695, 120, 35, 50);

                Oval(g, Color.DarkSeaGreen,
                    740, 120, 35, 50);

                Polygon(g, Color.Peru,
                    new Point(700, 155),
                    new Point(770, 155),
                    new Point(760, 205),
                    new Point(710, 205));
            }


            if (ShowToys)
            {
                Oval(g, Color.LightCoral,
                    225, 345, 35, 35);

                Oval(g, Color.Khaki,
                    232, 350, 15, 15);

                Round(g, Color.FloralWhite,
                    570, 350, 60, 14, 7);

                Oval(g, Color.FloralWhite,
                    560, 342, 20, 20);

                Oval(g, Color.FloralWhite,
                    620, 342, 20, 20);
            }

           

            Oval(g, Color.RosyBrown,
                655, 340, 80, 20);

            Round(g, Color.LightPink,
                655, 350, 80, 25, 10);

            Oval(g, Color.Sienna,
                665, 343, 60, 12);

           

            if (NightMode)
            {
                Rect(g,
                    Color.FromArgb(65, 30, 35, 80),
                    0, 0, 800, 400);
            }

            g.Restore(state);
        }

        private void Rect(
            Graphics g, Color color,
            float x, float y, float w, float h)
        {
            using Brush brush =
                new SolidBrush(color);

            g.FillRectangle(brush, x, y, w, h);
        }

        private void Oval(
            Graphics g, Color color,
            float x, float y, float w, float h)
        {
            using Brush brush =
                new SolidBrush(color);

            g.FillEllipse(brush, x, y, w, h);
        }

        private void Polygon(
            Graphics g, Color color,
            params Point[] points)
        {
            using Brush brush =
                new SolidBrush(color);

            g.FillPolygon(brush, points);
        }

        private void Round(
            Graphics g, Color color,
            float x, float y,
            float w, float h, float radius)
        {
            float d = Math.Min(
                radius * 2,
                Math.Min(w, h));

            using GraphicsPath path =
                new GraphicsPath();

            path.AddArc(
                x, y, d, d, 180, 90);

            path.AddArc(
                x + w - d, y,
                d, d, 270, 90);

            path.AddArc(
                x + w - d, y + h - d,
                d, d, 0, 90);

            path.AddArc(
                x, y + h - d,
                d, d, 90, 90);

            path.CloseFigure();

            using Brush brush =
                new SolidBrush(color);

            g.FillPath(brush, path);
        }
    }
}

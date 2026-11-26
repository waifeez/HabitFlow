using System.Drawing;
using System.Drawing.Drawing2D;

namespace HabitFlow.App.Services;

public static class TrayIconFactory
{
    // Фиолетовый круг с белой галочкой
    public static Icon Create()
    {
        using var bmp = new Bitmap(32, 32);
        using (var g = Graphics.FromImage(bmp))
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.Transparent);

            using var fill = new SolidBrush(Color.FromArgb(0x51, 0x2D, 0xA8));
            g.FillEllipse(fill, 1, 1, 30, 30);

            using var pen = new Pen(Color.White, 3.5f)
            {
                StartCap = LineCap.Round,
                EndCap = LineCap.Round,
                LineJoin = LineJoin.Round
            };
            g.DrawLines(pen, new[] { new PointF(8, 17), new PointF(14, 23), new PointF(24, 10) });
        }

        return Icon.FromHandle(bmp.GetHicon());
    }
}
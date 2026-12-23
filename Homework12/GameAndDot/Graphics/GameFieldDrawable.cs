using DotAndGame.Shared;
using Microsoft.Maui.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameAndDot.Graphics
{
    public class GameFieldDrawable : IDrawable
    {
        public List<GamePoint> Points { get; } = new();

        public void Draw(
            ICanvas canvas,
            RectF dirtyRect)
        {
            canvas.FillColor = Colors.White;

            canvas.FillRectangle(dirtyRect);

            canvas.FillColor = Colors.Black;

            foreach (GamePoint point in Points)
            {
                float x = point.X * dirtyRect.Width;
                float y = point.Y * dirtyRect.Height;

                canvas.FillColor = Color.FromArgb(point.Color);

                canvas.FillCircle(x, y, 5);
            }
        }
    }
}

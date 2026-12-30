using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;

namespace Watch_Face_Editor
{
    /// <summary>Дизеринг Riemersma для картинок с палитрой. Ошибка цвета передается вдоль кривой Гильберта 16 следующим
    /// пикселям, веса убывают и в сумме дают 1. Сделан здесь, т.к. ImageMagick 7.1 передает дальше только около 35%
    /// ошибки (в сумме весов ErrorRelativeWeight / weight), и на плавных переходах остаются полосы</summary>
    internal sealed class RiemersmaDither
    {
        private const int QueueLength = 16;
        private const int Channels = 4;

        // [0] — вес ошибки предыдущего пикселя, [15] — самой старой
        private static readonly double[] weights = CreateWeights();

        private readonly ushort[] pixels;
        private readonly int width;
        private readonly byte[] indexes;

        // палитра упорядочена по сумме каналов, цвета умножены на прозрачность
        private readonly double[] palette;
        private readonly double[] paletteSum;
        private readonly int[] paletteIndex;

        private readonly double[] errors = new double[QueueLength * Channels];
        private readonly double[] color = new double[Channels];
        private int newestError;
        private int lastEntry;

        /// <summary>Номера цветов палитры для всех пикселей, построчно</summary>
        /// <param name="rgba">Пиксели картинки, 4 канала по 16 бит</param>
        public static byte[] GetIndexes(ushort[] rgba, int width, int height, IList<Color> colorMap)
        {
            RiemersmaDither dither = new RiemersmaDither(rgba, width, height, colorMap);
            if (width >= height) dither.Walk(0, 0, width, 0, 0, height);
            else dither.Walk(0, 0, 0, height, width, 0);
            return dither.indexes;
        }

        private RiemersmaDither(ushort[] rgba, int width, int height, IList<Color> colorMap)
        {
            pixels = rgba;
            this.width = width;
            indexes = new byte[width * height];

            var entries = colorMap.Take(256).Select((c, index) =>
            {
                double alpha = c.A / 255.0;
                double[] value = { c.R * alpha, c.G * alpha, c.B * alpha, c.A };
                return new { index, value, sum = value.Sum() };
            }).OrderBy(e => e.sum).ToArray();
            palette = entries.SelectMany(e => e.value).ToArray();
            paletteSum = entries.Select(e => e.sum).ToArray();
            paletteIndex = entries.Select(e => e.index).ToArray();
        }

        private static double[] CreateWeights()
        {
            double[] result = new double[QueueLength];
            for (int i = 0; i < QueueLength; i++) result[i] = Math.Pow(65536, -i / (QueueLength - 1.0));
            double sum = result.Sum();
            return result.Select(w => w / sum).ToArray();
        }

        /// <summary>Обходит прямоугольник любого размера по обобщенной кривой Гильберта</summary>
        /// <param name="ax">Вектор (ax, ay) — длинная сторона, вдоль которой идет обход</param>
        /// <param name="bx">Вектор (bx, by) — вторая сторона</param>
        private void Walk(int x, int y, int ax, int ay, int bx, int by)
        {
            int w = Math.Abs(ax + ay);
            int h = Math.Abs(bx + by);
            int dax = Math.Sign(ax), day = Math.Sign(ay);
            int dbx = Math.Sign(bx), dby = Math.Sign(by);

            if (h == 1)
            {
                for (int i = 0; i < w; i++) ProcessPixel(x + i * dax, y + i * day);
                return;
            }
            if (w == 1)
            {
                for (int i = 0; i < h; i++) ProcessPixel(x + i * dbx, y + i * dby);
                return;
            }

            // сдвиг, а не деление: отрицательные числа тоже округляются вниз
            int ax2 = ax >> 1, ay2 = ay >> 1;
            int bx2 = bx >> 1, by2 = by >> 1;
            if (2 * w > 3 * h)
            {
                if (Math.Abs(ax2 + ay2) % 2 != 0 && w > 2)
                {
                    ax2 += dax;
                    ay2 += day;
                }
                Walk(x, y, ax2, ay2, bx, by);
                Walk(x + ax2, y + ay2, ax - ax2, ay - ay2, bx, by);
            }
            else
            {
                if (Math.Abs(bx2 + by2) % 2 != 0 && h > 2)
                {
                    bx2 += dbx;
                    by2 += dby;
                }
                Walk(x, y, bx2, by2, ax2, ay2);
                Walk(x + bx2, y + by2, ax, ay, bx - bx2, by - by2);
                Walk(x + (ax - dax) + (bx2 - dbx), y + (ay - day) + (by2 - dby), -bx2, -by2, -(ax - ax2), -(ay - ay2));
            }
        }

        private void ProcessPixel(int x, int y)
        {
            int position = y * width + x;
            double alpha = pixels[position * Channels + 3] / 65535.0;
            for (int c = 0; c < Channels; c++)
            {
                double value = pixels[position * Channels + c] / 257.0;
                if (c < 3) value *= alpha;
                for (int i = 0; i < QueueLength; i++)
                {
                    value += weights[i] * errors[((newestError - i) & (QueueLength - 1)) * Channels + c];
                }
                color[c] = Math.Max(0, Math.Min(255, value));
            }

            int entry = FindClosest();
            indexes[position] = (byte)paletteIndex[entry];
            lastEntry = entry;

            newestError = (newestError + 1) & (QueueLength - 1);
            for (int c = 0; c < Channels; c++)
            {
                errors[newestError * Channels + c] = color[c] - palette[entry * Channels + c];
            }
        }

        /// <summary>Ближайший к color цвет палитры. Поиск идет в обе стороны от цвета с такой же суммой каналов и
        /// прекращается, когда разница сумм уже не позволяет найти цвет ближе</summary>
        private int FindClosest()
        {
            double sum = color[0] + color[1] + color[2] + color[3];
            int up = Array.BinarySearch(paletteSum, sum);
            if (up < 0) up = ~up;
            int down = up - 1;

            int best = lastEntry;
            double bestDistance = Distance(best);
            while (up < paletteSum.Length || down >= 0)
            {
                if (up < paletteSum.Length)
                {
                    double difference = paletteSum[up] - sum;
                    if (difference * difference > bestDistance * Channels) up = paletteSum.Length;
                    else Compare(up++, ref best, ref bestDistance);
                }
                if (down >= 0)
                {
                    double difference = sum - paletteSum[down];
                    if (difference * difference > bestDistance * Channels) down = -1;
                    else Compare(down--, ref best, ref bestDistance);
                }
            }
            return best;
        }

        private void Compare(int entry, ref int best, ref double bestDistance)
        {
            double distance = Distance(entry);
            if (distance >= bestDistance) return;
            best = entry;
            bestDistance = distance;
        }

        private double Distance(int entry)
        {
            int offset = entry * Channels;
            double r = color[0] - palette[offset];
            double g = color[1] - palette[offset + 1];
            double b = color[2] - palette[offset + 2];
            double a = color[3] - palette[offset + 3];
            return r * r + g * g + b * b + a * a;
        }
    }
}

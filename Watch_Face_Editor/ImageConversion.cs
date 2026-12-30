using ImageMagick;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ZeppOS_Converter_VB_;

namespace Watch_Face_Editor
{
    public partial class Form1 : Form
    {
        /// <summary>Определяем тип файла и способ его конвертации в Png</summary>
        private string ImageAutoDetectReadFormat(string fileNameFull, string targetFileName, int fix_color)
        {
            string path = "";
            if (File.Exists(fileNameFull))
            {
                try
                {
                    string fileName = Path.GetFileNameWithoutExtension(fileNameFull);
                    //path = Path.GetDirectoryName(fileNameFull);
                    string targetFolder = Path.Combine(Path.GetDirectoryName(fileNameFull), "Png");
                    if (!Directory.Exists(targetFolder)) Directory.CreateDirectory(targetFolder);
                    //string targetFileName = Path.Combine(targetFolder, fileName + ".png");
                    //path = Path.GetDirectoryName(fileNameFull);
                    using (var fileStream = File.OpenRead(fileNameFull))
                    {
                        byte[] _streamBuffer;
                        _streamBuffer = new byte[fileStream.Length];
                        fileStream.Read(_streamBuffer, 0, (int)fileStream.Length);

                        if (_streamBuffer[0] == 0x89 &&
                            _streamBuffer[1] == 0x50 && _streamBuffer[2] == 0x4E && _streamBuffer[3] == 0x47 && // PNG
                            _streamBuffer[4] == 0x0D && _streamBuffer[5] == 0x0A && _streamBuffer[6] == 0x1A)
                        {
                            //using (var stream = File.OpenRead(fileNameFull))
                            //{
                            //    ImageMagick.MagickImage image = new ImageMagick.MagickImage(stream);
                            //    image.Write(targetFileName, ImageMagick.MagickFormat.Png32);
                            //    path = targetFileName;
                            //}
                            File.Copy(fileNameFull, targetFileName, true);
                            path = targetFileName;
                        }
                        else
                        {
                            Header header = new Header(_streamBuffer, fileNameFull, targetFileName);
                            int colorMap = header.GetExistsColorMap();
                            int imageType = header.GetImageType();
                            int bitsPerPixel = header.GetBitsPerPixel();
                            if (colorMap == 1 && imageType == 1) path = TgaToPng(fileNameFull, targetFileName, fix_color);
                            if (colorMap == 0 && imageType == 2)
                            {
                                if (bitsPerPixel != 32 && fix_color == 1)
                                {
                                    ZeppOSConverter_VB myLibrary = new ZeppOSConverter_VB();
                                    bool result = myLibrary.MyMethod(fileNameFull, targetFileName);
                                    if (result) path = Path.GetDirectoryName(targetFileName);
                                }
                                else
                                {
                                    path = TgaARGBToPng(fileNameFull, targetFileName, fix_color);
                                }
                            }
                            if (colorMap == 1 && imageType == 9) path = TgaToPng(fileNameFull, targetFileName, fix_color); 
                        }
                    }
                }
                catch (Exception exp)
                {
                    MessageBox.Show(Properties.FormStrings.Img_Convert_Error_WrongImg + Environment.NewLine +
                        exp);
                }
            }
            return path;
        }

        /// <summary>Ошибки конвертации при параллельной упаковке: копятся и показываются одним окном после цикла.
        /// null — ошибка показывается сразу, как раньше</summary>
        private System.Collections.Concurrent.ConcurrentQueue<string> imageConvertErrors;

        /// <summary>Сообщение об ошибке конвертации: сразу или в общий список при параллельной обработке</summary>
        private void ShowImageConvertError(string text, string caption = "", MessageBoxIcon icon = MessageBoxIcon.None)
        {
            System.Collections.Concurrent.ConcurrentQueue<string> errors = imageConvertErrors;
            if (errors != null) errors.Enqueue(text);
            else MessageBox.Show(text, caption, MessageBoxButtons.OK, icon);
        }

        /// <summary>Расширяет картинку до ширины, кратной 16 (через GDI, как и раньше, чтобы результат не менялся)</summary>
        /// <param name="fromBytes">true — новая картинка читается из PNG (палитра), false — прямо из Bitmap (ARGB)</param>
        private static ImageMagick.MagickImage FixImageWidth16(ImageMagick.MagickImage image, bool fromBytes)
        {
            int newWidth = (int)image.Width;
            while (newWidth % 16 != 0) newWidth++;
            if (newWidth == image.Width) return image;

            ImageMagick.MagickImage result;
            using (Bitmap bitmap = image.ToBitmap())
            using (Bitmap bitmapNew = new Bitmap(newWidth, (int)image.Height))
            {
                using (Graphics gfx = Graphics.FromImage(bitmapNew))
                {
                    gfx.DrawImage(bitmap, 0, 0, bitmap.Width, bitmap.Height);
                }
                if (fromBytes) result = new ImageMagick.MagickImage(ImgConvert.CopyImageToByteArray(bitmapNew));
                else
                {
                    result = new ImageMagick.MagickImage();
                    result.Read(bitmapNew);
                }
            }
            image.Dispose();
            return result;
        }

        /// <summary>Определяем способ конвертации в Tga. Не использует общие поля формы, поэтому можно вызывать
        /// для разных файлов параллельно</summary>
        private void ImageAutoDetectWriteFormat(string fileNameFull, string targetFolder, bool fix_size, int fix_color)
        {
            if (!File.Exists(fileNameFull)) return;
            string fileName = Path.GetFileNameWithoutExtension(fileNameFull);
            if (!ProgramSettings.Use_ARGB_encoding)
            {
                WritePaletteImage(fileNameFull, targetFolder, fileName, fix_color, fix_size);
                return;
            }
            else if (ProgramSettings.ARGB_encoding_forced)
            {
                ImageMagick.MagickImage image;
                using (var fileStream = File.OpenRead(fileNameFull))
                {
                    image = new ImageMagick.MagickImage(fileStream);
                }
                try
                {
                    int imageWidth = (int)image.Width;
                    if (fix_size) image = FixImageWidth16(image, false);

                    if (!Directory.Exists(targetFolder)) Directory.CreateDirectory(targetFolder);

                    byte[] tga = PngToTgaARGB(fileNameFull, image, fix_color);
                    if (tga != null) ImageFix_ARGB(tga, targetFolder, fileName, imageWidth);
                }
                finally
                {
                    image.Dispose();
                }
                return;
            }
            else
            {
                try
                {
                    ImageMagick.MagickImage image;

                    using (var fileStream = File.OpenRead(fileNameFull))
                    {
                        image = new ImageMagick.MagickImage(fileStream);
                    }
                    try
                    {
                        int imageWidth = (int)image.Width;
                        if (fix_size) image = FixImageWidth16(image, false);

                        if (!Directory.Exists(targetFolder)) Directory.CreateDirectory(targetFolder);

                        if (image.TotalColors >= ProgramSettings.ARGB_encoding_color_count)
                        {
                            byte[] tga = PngToTgaARGB(fileNameFull, image, fix_color);
                            if (tga != null) ImageFix_ARGB(tga, targetFolder, fileName, imageWidth);
                            return;
                        }
                    }
                    finally
                    {
                        image.Dispose();
                    }
                    WritePaletteImage(fileNameFull, targetFolder, fileName, fix_color, fix_size);
                    return;
                }
                catch (Exception exp)
                {
                    ShowImageConvertError("Не верный формат исходного файла" + Environment.NewLine + exp);
                }
                return;
            }
        }

        /// <summary>Png в Tga с палитрой и запись итогового файла (палитра 32 бит, описание с реальной шириной)</summary>
        private void WritePaletteImage(string fileNameFull, string targetFolder, string fileName, int fix_color, bool fix_size)
        {
            int imageWidth;
            List<Color> colorMapList;
            byte[] tga = PngToTga(fileNameFull, fix_color, fix_size, out imageWidth, out colorMapList);
            if (tga != null) ImageFix(tga, targetFolder, fileName, imageWidth, colorMapList, fix_color);
        }

        /// <summary>Преобразуем ARGB Tga в Png</summary>
        private string TgaARGBToPng(string file, string targetFile, int fix_color)
        {
            string path = "";
            if (File.Exists(file))
            {
                try
                {
                    //string fileNameFull = openFileDialog.FileName;
                    ImageMagick.MagickImage image;
                    string fileNameFull = file;
                    string fileName = Path.GetFileNameWithoutExtension(fileNameFull);
                    path = Path.GetDirectoryName(fileNameFull);
                    //fileName = Path.Combine(path, fileName);
                    int RealWidth = -1;
                    using (var fileStream = File.OpenRead(fileNameFull))
                    {
                        byte[] _streamBuffer;
                        _streamBuffer = new byte[fileStream.Length];
                        fileStream.Read(_streamBuffer, 0, (int)fileStream.Length);

                        Header header = new Header(_streamBuffer, Path.GetFileName(fileNameFull));
                        ImageDescription imageDescription = new ImageDescription(_streamBuffer, header.GetImageIDLength());
                        RealWidth = imageDescription.GetRealWidth();
                    }

                    using (var fileStream = File.OpenRead(fileNameFull))
                    {
                        image = new ImageMagick.MagickImage(fileStream, ImageMagick.MagickFormat.Tga);
                    }

                    image.Format = ImageMagick.MagickFormat.Png32;
                    if (RealWidth > 0 && RealWidth != image.Width)
                    {
                        image = (ImageMagick.MagickImage)image.CloneArea((uint)RealWidth, image.Height);
                    }

                    //ImageMagick.IMagickImage Blue = image.Separate(ImageMagick.Channels.Blue).First();
                    //ImageMagick.IMagickImage Red = image.Separate(ImageMagick.Channels.Red).First();
                    //ImageMagick.IMagickImage Alpha = image.Separate(ImageMagick.Channels.Red).First();
                    //if (fix_color)
                    //{
                    //    image.Composite(Red, ImageMagick.CompositeOperator.Replace, ImageMagick.Channels.Blue);
                    //    image.Composite(Blue, ImageMagick.CompositeOperator.Replace, ImageMagick.Channels.Red);
                    //}
                    image.Write(targetFile);
                }
                catch (Exception exp)
                {
                    if (exp.Message != Properties.FormStrings.Img_Convert_Error_NoPalette)
                    {
                        MessageBox.Show(Properties.FormStrings.Img_Convert_Error_WrongImg + Environment.NewLine +
                                        Properties.FormStrings.Img_Convert_Error_NotSave1 + " \"" + Path.GetFileName(targetFile) + "\" " +
                                        Properties.FormStrings.Img_Convert_Error_NotSave2 + Environment.NewLine + exp);
                    }
                }
            }
            path = Path.GetDirectoryName(targetFile);
            return path;
        }

        /// <summary>Преобразуем Tga в Png</summary>
        private string TgaToPng(string file, string targetFile, int fix_color)
        {
            string path = "";
            if (File.Exists(file))
            {
                try
                {
                    //string fileNameFull = openFileDialog.FileName;
                    ImageMagick.MagickImage image;
                    string fileNameFull = file;
                    string fileName = Path.GetFileNameWithoutExtension(fileNameFull);
                    path = Path.GetDirectoryName(fileNameFull);
                    //fileName = Path.Combine(path, fileName);
                    int RealWidth = -1;
                    bool colored = true;
                    byte[] _streamBuffer = File.ReadAllBytes(fileNameFull);

                    Header header = new Header(_streamBuffer, Path.GetFileName(fileNameFull));
                    if (header.GetColorMapCount() == 0) colored = false;
                    ImageDescription imageDescription = new ImageDescription(_streamBuffer, header.GetImageIDLength());
                    RealWidth = imageDescription.GetRealWidth();

                    // палитра переставляется до чтения картинки: замена цветов палитры у готовой MagickImage не меняет ее пиксели
                    if (fix_color == 3 && header.GetColorMapCount() == 256) TransposeColorMap(_streamBuffer, header);

                    image = new ImageMagick.MagickImage(_streamBuffer, ImageMagick.MagickFormat.Tga);

                    image.Format = ImageMagick.MagickFormat.Png32;
                    if (RealWidth > 0 && RealWidth != image.Width)
                    {
                        image = (ImageMagick.MagickImage)image.CloneArea((uint)RealWidth, image.Height);
                    }

                    ImageMagick.IMagickImage<ushort> Blue = image.Separate(ImageMagick.Channels.Blue).First();
                    ImageMagick.IMagickImage<ushort> Red = image.Separate(ImageMagick.Channels.Red).First();
                    ImageMagick.IMagickImage<ushort> Alpha = image.Separate(ImageMagick.Channels.Red).First();
                    if (fix_color == 1)
                    {
                        image.Composite(Red, ImageMagick.CompositeOperator.Replace, ImageMagick.Channels.Blue);
                        image.Composite(Blue, ImageMagick.CompositeOperator.Replace, ImageMagick.Channels.Red);
                        if (!colored)
                        {
                            image.Composite(Alpha, ImageMagick.CompositeOperator.CopyAlpha, ImageMagick.Channels.Alpha);
                        }
                        image.Write(targetFile, MagickFormat.Png32);
                    }
                    if (fix_color == 2 || fix_color == 3)
                    {
                        if (!colored)
                        {
                            image.Composite(Alpha, ImageMagick.CompositeOperator.CopyAlpha, ImageMagick.Channels.Alpha);
                        }
                        image.Write(targetFile, MagickFormat.Png32);
                    }
                }
                catch (Exception exp)
                {
                    if (exp.Message != Properties.FormStrings.Img_Convert_Error_NoPalette)
                    {
                        MessageBox.Show(Properties.FormStrings.Img_Convert_Error_WrongImg + Environment.NewLine +
                                        Properties.FormStrings.Img_Convert_Error_NotSave1 + " \"" + Path.GetFileName(targetFile) + "\" " + 
                                        Properties.FormStrings.Img_Convert_Error_NotSave2 + Environment.NewLine + exp);
                    }
                }
            }
            path = Path.GetDirectoryName(targetFile);
            return path;
        }

        /// <summary>Меняет местами строки и столбцы палитры 16×16 прямо в байтах Tga (для схемы цветов 3)</summary>
        private static void TransposeColorMap(byte[] tga, Header header)
        {
            int entrySize = header.GetColorMapEntrySize() / 8;
            int offset = 18 + header.GetImageIDLength();
            byte[] colorMap = new byte[256 * entrySize];
            Array.Copy(tga, offset, colorMap, 0, colorMap.Length);
            for (int index = 0; index < 256; index++)
            {
                int source = index % 16 * 16 + index / 16;
                Array.Copy(colorMap, source * entrySize, tga, offset + index * entrySize, entrySize);
            }
        }

        /// <summary>Способ дизеринга при переводе в палитру из настроек: Riemersma (по умолчанию), None или FloydSteinberg.
        /// Для Riemersma ImageMagick подбирает только палитру, сам дизеринг выполняет класс RiemersmaDither</summary>
        private static string PaletteDither()
        {
            string dither = ProgramSettings.Palette_Dither;
            if (dither == "None" || dither == "FloydSteinberg") return dither;
            return "Riemersma";
        }

        /// <summary>Все пиксели картинки построчно, 4 канала по 16 бит</summary>
        private static ushort[] GetPixelsRGBA(ImageMagick.MagickImage image)
        {
            using (IPixelCollection<ushort> pixels = image.GetPixels())
            {
                return pixels.ToShortArray(PixelMapping.RGBA);
            }
        }

        /// <summary>Преобразуем Png в Tga с палитрой (в памяти)</summary>
        /// <param name="imageWidth">Ширина исходной картинки (до расширения до кратной 16)</param>
        /// <param name="colorMapList">Палитра картинки для ImageFix</param>
        /// <returns>Байты Tga или null при ошибке</returns>
        private byte[] PngToTga(string fileNameFull, int fix_color, bool fix_size, out int imageWidth, out List<Color> colorMapList)
        {
            imageWidth = 0;
            colorMapList = new List<Color>();
            if (!File.Exists(fileNameFull)) return null;

            ImageMagick.MagickImage image = null;
            ImageMagick.MagickImage image_temp = null;
            try
            {
                using (var fileStream = File.OpenRead(fileNameFull))
                {
                    image = new ImageMagick.MagickImage(fileStream);
                }
                imageWidth = (int)image.Width;
                if (fix_size) image = FixImageWidth16(image, true);

                if (fix_color == 3)
                {
                    int newWidth = (int)image.Width;
                    int newHeight = (int)image.Height + 1;

                    using (Bitmap bitmap = image.ToBitmap())
                    {
                        Color pixel1 = bitmap.GetPixel(0, 0);
                        Color pixel2 = bitmap.GetPixel(bitmap.Width - 1, 0);
                        Color pixel3 = bitmap.GetPixel(0, bitmap.Height - 1);
                        Color pixel4 = bitmap.GetPixel(bitmap.Width - 1, bitmap.Height - 1);
                        if (pixel1.A == 255 && pixel2.A == 255 && pixel3.A == 255 && pixel4.A == 255)
                        {
                            using (Bitmap bitmapNew = new Bitmap(newWidth, newHeight))
                            {
                                using (Graphics gfx = Graphics.FromImage(bitmapNew))
                                {
                                    gfx.DrawImage(bitmap, 0, 0, bitmap.Width, bitmap.Height);
                                }
                                image.Dispose();
                                image = new MagickImage(ImgConvert.CopyImageToByteArray(bitmapNew));
                            }
                        }
                    }
                }
                ImageMagick.IPixel<ushort> pixel = image.GetPixels().GetPixel(0, 0);

                bool transparent = false;

                // копия до перевода в палитру: нужна, если картинка окажется не цветной (раньше второй раз читалась из файла)
                image_temp = (ImageMagick.MagickImage)image.Clone();

                // пытаеммся преобразовать в формат 32bit но с картой цветов
                string dither = PaletteDither();
                image.SetArtifact("dither", dither);
                ushort[] sourcePixels = dither == "Riemersma" ? GetPixelsRGBA(image) : null;
                image.ColorType = ImageMagick.ColorType.Palette;
                if (image.ColorSpace != ImageMagick.ColorSpace.sRGB)
                {
                    image.Dispose();
                    image = image_temp;
                    image_temp = null;
                    ushort[] p;
                    int pixel_offset = 256;
                    if (pixel[2] > 256) pixel_offset = -256;
                    if (pixel.Channels == 5) p = new ushort[] { pixel[0], pixel[1], (ushort)(pixel[2] + pixel_offset), pixel[3], pixel[4] };
                    else if (pixel.Channels == 4) p = new ushort[] { pixel[0], pixel[1], (ushort)(pixel[2] + pixel_offset), pixel[3] };
                    else
                    {
                        p = new ushort[] { pixel[0], pixel[1], (ushort)(pixel[2] + pixel_offset) };
                        if (pixel_offset == 256) transparent = true;
                    }
                    image.GetPixels().SetPixel(0, 0, p);

                    image.SetArtifact("dither", dither);
                    if (sourcePixels != null) sourcePixels = GetPixelsRGBA(image);
                    image.ColorType = ImageMagick.ColorType.Palette;
                    if (image.ColorSpace != ImageMagick.ColorSpace.sRGB)
                    {
                        ShowImageConvertError(Properties.FormStrings.Img_Convert_Error_Not32bit +
                            Environment.NewLine + fileNameFull);
                        return null;
                    }
                }

                for (int i = 0; i < image.ColormapSize; i++)
                {
                    colorMapList.Add(image.GetColormapColor(i).ToColor());
                }
                byte[] indexes = null;
                if (sourcePixels != null)
                {
                    indexes = RiemersmaDither.GetIndexes(sourcePixels, (int)image.Width, (int)image.Height, colorMapList);
                }
                while (fix_color == 3 && colorMapList.Count < 256)
                {
                    colorMapList.Add(Color.FromArgb(0, 0, 0, 0));
                }
                if (transparent && colorMapList.Count == 2) // если двухцветное изображение
                {
                    colorMapList[0] = Color.FromArgb(0, colorMapList[0].R, colorMapList[0].G, colorMapList[0].B);
                    colorMapList[1] = Color.FromArgb(0, colorMapList[1].R, colorMapList[1].G, colorMapList[1].B);
                }
                // без этого черно-белая картинка пишется в Tga оттенками серого (тип 3), без карты цветов
                image.Settings.ColorType = ImageMagick.ColorType.Palette;
                byte[] tga = image.ToByteArray(ImageMagick.MagickFormat.Tga);
                if (indexes != null)
                {
                    // номера цветов идут сразу после заголовка, описания и карты цветов
                    Header header = new Header(tga, fileNameFull);
                    int offset = 18 + header.GetImageIDLength() + header.GetColorMapCount() * header.GetColorMapEntrySize() / 8;
                    Array.Copy(indexes, 0, tga, offset, indexes.Length);
                }
                return tga;
            }
            catch (Exception exp)
            {
                ShowImageConvertError(Properties.FormStrings.Img_Convert_Error_WrongImg + Environment.NewLine + exp);
            }
            finally
            {
                if (image != null) image.Dispose();
                if (image_temp != null) image_temp.Dispose();
            }
            return null;
        }

        /// <summary>Итоговый файл из Tga с палитрой: описание с реальной шириной, палитра 256 цветов по 32 бит</summary>
        private void ImageFix(byte[] _streamBuffer, string targetFolder, string fileName, int imageWidth, List<Color> colorMapList, int fix_color)
        {
            try
            {
                Header header = new Header(_streamBuffer);
                ImageDescription imageDescription = new ImageDescription(_streamBuffer, header.GetImageIDLength());

                int ColorMapCount = header.GetColorMapCount(); // количество цветов в карте
                byte ColorMapEntrySize = header.GetColorMapEntrySize(); // битность цвета
                byte ImageIDLength = header.GetImageIDLength(); // длина описания
                ColorMap ColorMap = new ColorMap(_streamBuffer, ColorMapCount, ColorMapEntrySize, 18 + ImageIDLength);

                int ColorMapLength = ColorMap._colorMap.Length;
                Image_data imageData = new Image_data(_streamBuffer, 18 + ImageIDLength + ColorMapLength);

                #region fix
                header.SetImageIDLength(46);
                imageDescription.SetSize(46, imageWidth);

                bool argb_brga = true;
                int colorMapCount = 256;
                header.SetColorMapCount(colorMapCount);
                byte colorMapEntrySize = 32;

                ColorMap.RestoreColor(colorMapList);
                ColorMap.ColorsFix(argb_brga, colorMapCount, colorMapEntrySize, fix_color);
                header.SetColorMapEntrySize(32);
                #endregion

                int newLength = 18 + header.GetImageIDLength() + ColorMap._colorMap.Length + imageData._imageData.Length;
                byte[] newTGA = new byte[newLength];

                header._header.CopyTo(newTGA, 0);
                int offset = header._header.Length;

                imageDescription._imageDescription.CopyTo(newTGA, offset);
                offset = offset + imageDescription._imageDescription.Length;

                ColorMap._colorMap.CopyTo(newTGA, offset);
                offset = offset + ColorMap._colorMap.Length;

                imageData._imageData.CopyTo(newTGA, offset);

                if (!Directory.Exists(targetFolder)) Directory.CreateDirectory(targetFolder);
                File.WriteAllBytes(Path.Combine(targetFolder, fileName + ".png"), newTGA);
            }
            catch (Exception exp)
            {
                ShowImageConvertError(Properties.FormStrings.Message_ImageFix_Error + Environment.NewLine + exp,
                    Properties.FormStrings.Message_Warning_Caption, MessageBoxIcon.Warning);
            }
        }

        /// <summary>Png в Tga без палитры (ARGB, в памяти)</summary>
        /// <returns>Байты Tga или null при ошибке</returns>
        private byte[] PngToTgaARGB(string fileNameFull, ImageMagick.MagickImage image, int fix_color)
        {
            try
            {
                // у палитрового Png номер цвета считается отдельным каналом: без перевода в обычные цвета
                // непрозрачная картинка запишется с палитрой, а прозрачная не пройдет проверку на 4 канала
                if (image.ClassType != ClassType.Direct) image.ClassType = ClassType.Direct;

                if (image.ChannelCount != 4)
                {
                    image.Format = MagickFormat.Png32;
                    image.Alpha(AlphaAction.On);
                }
                if (image.ColorSpace != ImageMagick.ColorSpace.sRGB || image.ChannelCount != 4)
                {
                    ShowImageConvertError("Изображение не должно быть монохромным и должно быть в формате 32bit" +
                        Environment.NewLine + fileNameFull);
                    return null;
                }

                if (fix_color == 1)
                {
                    // цвет умножается на альфу. Все пиксели читаются и записываются одним массивом:
                    // обращение к каждому каналу каждого пикселя отдельно занимало секунды на большой картинке
                    IPixelCollection<ushort> pixels = image.GetPixels();
                    ushort[] values = pixels.GetValues();
                    int channels = (int)pixels.Channels;
                    for (int i = 0; i + 3 < values.Length; i += channels)
                    {
                        ushort alpha = values[i + 3];
                        float scale = (float)alpha / ushort.MaxValue;
                        values[i] = (ushort)(values[i] * scale);
                        values[i + 1] = (ushort)(values[i + 1] * scale);
                        values[i + 2] = (ushort)(values[i + 2] * scale);
                    }
                    pixels.SetPixels(values);
                }

                return image.ToByteArray(ImageMagick.MagickFormat.Tga);
            }
            catch (Exception exp)
            {
                ShowImageConvertError("Не верный формат исходного файла" + Environment.NewLine + exp);
            }
            return null;
        }

        /// <summary>Итоговый файл из Tga без палитры: описание с реальной шириной, без карты цветов</summary>
        private void ImageFix_ARGB(byte[] _streamBuffer, string targetFolder, string fileName, int imageWidth)
        {
            try
            {
                Header header = new Header(_streamBuffer);
                ImageDescription imageDescription = new ImageDescription(_streamBuffer, header.GetImageIDLength());

                byte ImageIDLength = header.GetImageIDLength(); // длина описания
                Image_data imageData = new Image_data(_streamBuffer, 18 + ImageIDLength);

                #region fix
                header.SetImageIDLength(46);
                imageDescription.SetSize(46, imageWidth);

                header.SetColorMapCount(0);
                header.SetColorMapEntrySize(0);
                #endregion

                int newLength = 18 + header.GetImageIDLength() + imageData._imageData.Length;
                byte[] newTGA = new byte[newLength];

                header._header.CopyTo(newTGA, 0);
                int offset = header._header.Length;

                imageDescription._imageDescription.CopyTo(newTGA, offset);
                offset = offset + imageDescription._imageDescription.Length;

                imageData._imageData.CopyTo(newTGA, offset);

                if (!Directory.Exists(targetFolder)) Directory.CreateDirectory(targetFolder);
                File.WriteAllBytes(Path.Combine(targetFolder, fileName + ".png"), newTGA);
            }
            catch (Exception exp)
            {
                ShowImageConvertError(Properties.FormStrings.Message_ImageFix_Error + Environment.NewLine + exp,
                    Properties.FormStrings.Message_Warning_Caption, MessageBoxIcon.Warning);
            }
        }
    }
}

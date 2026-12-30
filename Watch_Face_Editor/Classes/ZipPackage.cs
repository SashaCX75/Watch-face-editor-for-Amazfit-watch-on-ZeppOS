using System;
using System.IO;
using System.IO.Compression;
using System.Linq;

namespace Watch_Face_Editor
{
    /// <summary>Работа с архивами циферблата (.zip, .zpk, .zab) через System.IO.Compression</summary>
    public static class ZipPackage
    {
        /// <summary>Упаковывает содержимое папки. Для каждой подпапки пишется отдельная запись ("assets/")</summary>
        public static void CreateFromDirectory(string sourceDir, string zipFileName)
        {
            string root = Path.GetFullPath(sourceDir).TrimEnd('\\', '/') + "\\";
            using (FileStream stream = new FileStream(zipFileName, FileMode.Create, FileAccess.ReadWrite))
            using (ZipArchive zip = new ZipArchive(stream, ZipArchiveMode.Create))
            {
                AddDirectory(zip, root, "");
            }
        }

        private static void AddDirectory(ZipArchive zip, string dir, string entryPrefix)
        {
            foreach (string file in Directory.GetFiles(dir))
            {
                zip.CreateEntryFromFile(file, entryPrefix + Path.GetFileName(file), CompressionLevel.Optimal);
            }
            foreach (string subDir in Directory.GetDirectories(dir))
            {
                string name = entryPrefix + Path.GetFileName(subDir) + "/";
                zip.CreateEntry(name).LastWriteTime = Directory.GetLastWriteTime(subDir);
                AddDirectory(zip, subDir, name);
            }
        }

        /// <summary>Создает архив из шаблона и добавляет в его корень файлы. Файл шаблона не меняется,
        /// запись шаблона с таким же именем заменяется</summary>
        public static void CreateFromTemplate(string templateFileName, string zipFileName, params string[] files)
        {
            using (FileStream stream = new FileStream(zipFileName, FileMode.Create, FileAccess.ReadWrite))
            {
                using (FileStream template = File.OpenRead(templateFileName)) template.CopyTo(stream);
                using (ZipArchive zip = new ZipArchive(stream, ZipArchiveMode.Update))
                {
                    foreach (string file in files)
                    {
                        string name = Path.GetFileName(file);
                        FindEntry(zip, name)?.Delete();
                        zip.CreateEntryFromFile(file, name, CompressionLevel.Optimal);
                    }
                }
            }
        }

        /// <summary>Распаковывает архив в папку. Если запись указывает за пределы папки (zip slip),
        /// возникает InvalidDataException и ни один файл не распаковывается</summary>
        public static void ExtractToDirectory(string zipFileName, string targetDir)
        {
            using (ZipArchive zip = ZipFile.OpenRead(zipFileName))
            {
                // сначала проверяются все пути, чтобы не оставить архив распакованным частично
                var items = zip.Entries.Select(entry => new { entry, path = GetSafePath(targetDir, entry) }).ToList();
                foreach (var item in items)
                {
                    if (NormalizeName(item.entry).EndsWith("/"))
                    {
                        Directory.CreateDirectory(item.path);
                        continue;
                    }
                    Directory.CreateDirectory(Path.GetDirectoryName(item.path));
                    item.entry.ExtractToFile(item.path, true);
                }
            }
        }

        /// <summary>Полный путь для распаковки записи. Путь за пределами папки назначения — ошибка</summary>
        private static string GetSafePath(string targetDir, ZipArchiveEntry entry)
        {
            string root = Path.GetFullPath(targetDir).TrimEnd('\\', '/') + "\\";
            // ведущие разделители отбрасываются, как и раньше: "/assets/1.png" — это "assets/1.png"
            string name = NormalizeName(entry).TrimStart('/');
            // двоеточие — это диск ("C:\1.txt") или альтернативный поток файла ("1.txt:stream")
            if (name.IndexOf(':') < 0)
            {
                string path = Path.GetFullPath(Path.Combine(root, name));
                if (path.StartsWith(root, StringComparison.OrdinalIgnoreCase)) return path;
            }
            throw new InvalidDataException(Properties.FormStrings.Message_Zip_UnsafePath + Environment.NewLine + entry.FullName);
        }

        /// <summary>Проверяем что есть необходимые файлы для циферблата</summary>
        public static bool IsWatchFace(ZipArchive zip)
        {
            return (FindEntry(zip, "app.js") != null || FindEntry(zip, "app.bin") != null) &&
                FindEntry(zip, "app.json") != null &&
                zip.Entries.Any(e => NormalizeName(e).StartsWith("assets/", StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>Запись архива по имени без учета регистра или null</summary>
        public static ZipArchiveEntry FindEntry(ZipArchive zip, string name)
        {
            return zip.Entries.FirstOrDefault(e => string.Equals(NormalizeName(e), name, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>Содержимое файла из архива в памяти или null, если его нет</summary>
        public static byte[] ReadEntry(byte[] zipData, string name)
        {
            using (MemoryStream input = new MemoryStream(zipData))
            using (ZipArchive zip = new ZipArchive(input, ZipArchiveMode.Read))
            {
                ZipArchiveEntry entry = FindEntry(zip, name);
                if (entry == null) return null;
                using (Stream stream = entry.Open())
                using (MemoryStream output = new MemoryStream())
                {
                    stream.CopyTo(output);
                    return output.ToArray();
                }
            }
        }

        // некоторые программы пишут в архив пути с обратной косой чертой
        private static string NormalizeName(ZipArchiveEntry entry)
        {
            return entry.FullName.Replace('\\', '/');
        }
    }
}

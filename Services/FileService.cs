namespace CharityHub.Services
{
    /// <summary>
    /// Перевірка та підготовка файлів (фото і скан-копій) перед збереженням у базу (LONGBLOB).
    /// </summary>
    public static class FileService
    {
        public const long MaxFileSize = 5 * 1024 * 1024;   // 5 МБ
        public const string DialogFilter = "Фото та PDF (*.jpg;*.jpeg;*.png;*.pdf)|*.jpg;*.jpeg;*.png;*.pdf";

        /// <summary>
        /// Читає файл з диска у масив байтів, перевіривши тип і розмір.
        /// Якщо файл не підходить — кидає виняток із поясненням.
        /// </summary>
        public static byte[] ReadFile(string path)
        {
            string extension = Path.GetExtension(path).ToLower();
            if (extension != ".jpg" && extension != ".jpeg" && extension != ".png" && extension != ".pdf")
                throw new Exception("Дозволено лише файли JPG, JPEG, PNG або PDF.");

            long size = new FileInfo(path).Length;
            if (size == 0) throw new Exception("Файл порожній.");
            if (size > MaxFileSize) throw new Exception("Файл завеликий. Максимальний розмір — 5 МБ.");

            return File.ReadAllBytes(path);
        }

        /// <summary>Чи є файл зображенням (його можна показати в PictureBox).</summary>
        public static bool IsImage(string fileName)
        {
            string extension = Path.GetExtension(fileName).ToLower();
            return extension == ".jpg" || extension == ".jpeg" || extension == ".png";
        }

        /// <summary>Перетворює байти з бази даних на зображення для PictureBox.</summary>
        public static Image ToImage(byte[] data)
        {
            using (MemoryStream stream = new MemoryStream(data))
            using (Image image = Image.FromStream(stream))
                return new Bitmap(image);   // копія, щоб картинка не залежала від закритого потоку
        }
    }
}

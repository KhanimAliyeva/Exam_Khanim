namespace Exam_Khanim.Helpers
{
    public static class GetExtensionMethods
    {
        public static bool CheckSize(this IFormFile file, int mb)
        {
            return file.Length < 1024 * 1024 * mb;
        }
        public static bool CheckType(this IFormFile file, string type)
        {
            return file.ContentType.Contains(type);
        }

        public static string SaveFile(this IFormFile file, string folderpath)
        {
            string imageUrl = Guid.NewGuid().ToString() + file.FileName;
            string path = Path.Combine(folderpath, imageUrl);
            using FileStream stream = new(path, FileMode.Create);
            file.CopyTo(stream);
            return imageUrl;
        }
    }
}

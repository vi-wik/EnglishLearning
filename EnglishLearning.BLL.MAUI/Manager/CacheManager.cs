using EnglishLearning.Model;
using EnglishLearning.Utility;

namespace EnglishLearning.BLL.MAUI.Manager
{
    public class CacheManager : FileManager
    {
        private static string imageFolderName => "image";
        private static string audioFolderName => "audio";
        private static string tempFolderName => "temp";

        public static string ImageCacheFolder => Path.Combine(CacheRootFolder, imageFolderName);
        public static string AudioCacheFolder => Path.Combine(CacheRootFolder, audioFolderName);
        public static string TempCacheFolder => Path.Combine(CacheRootFolder, tempFolderName);

        static CacheManager()
        {
            if (!Directory.Exists(ImageCacheFolder))
            {
                Directory.CreateDirectory(ImageCacheFolder);
            }

            if (!Directory.Exists(AudioCacheFolder))
            {
                Directory.CreateDirectory(AudioCacheFolder);
            }

            if (!Directory.Exists(TempCacheFolder))
            {
                Directory.CreateDirectory(TempCacheFolder);
            }
        }

        public static string GetMediaImageCacheFilePath(V_EnglishMedia media)
        {
            string extension = !string.IsNullOrEmpty(media.ImageUrl) ? Path.GetExtension(media.ImageUrl) : ".jpg";

            string fileName = $"media_{media.MediaId}{extension}";

            return Path.Combine(ImageCacheFolder, fileName);
        }

        public static string GetAudioCacheFilePath(string fileName)
        {
            return Path.Combine(AudioCacheFolder, fileName);
        }

        public static string GetTempCacheFilePath(string fileName)
        {
            return Path.Combine(TempCacheFolder, fileName);
        }

        public static bool Clear(CacheFolderType folderType)
        {
            try
            {
                if (folderType.HasFlag(CacheFolderType.Image))
                {
                    ClearFolder(ImageCacheFolder);
                }

                if (folderType.HasFlag(CacheFolderType.Audio))
                {
                    ClearFolder(AudioCacheFolder);
                    ClearFolder(TempCacheFolder);
                }

                return true;
            }
            catch (Exception ex)
            {
                LogManager.LogError(ExceptionHelper.GetExceptionDetails(ex));

                return false;
            }
        }

        private static void ClearFolder(string folder)
        {
            var files = Directory.GetFiles(folder);

            foreach (var file in files)
            {
                File.Delete(file);
            }
        }
    }

    [Flags]
    public enum CacheFolderType
    {
        None = 0,
        Image = 2,
        Audio = 4,
    }
}

using EnglishLearning.BLL.Core.Model;
using EnglishLearning.BLL.MAUI.Helper;
using EnglishLearning.BLL.MAUI.Manager;
using Plugin.Maui.Audio;
using System.Net;

namespace EnglishLearning.App.Helper
{
    public class AudioPlayHelper
    {
        public static string wordAudioUrlFormat_Bd = "https://sensearch.baidu.com/gettts?lan={0}&spd=3&source=alading&text={1}";
        public static string wordAudioUrlFormat_Yd = "https://dict.youdao.com/dictvoice?audio={0}&type={1}";

        public static async void PlayEnglishWord(string word, bool isUS)
        {
            var setting = SettingManager.GetSetting();

            bool played = false;

            if (setting != null)
            {
                if ((await PermissionHelper.CheckReadWritePermission(PermissionType.Read)))
                {
                    string folder = setting.PronunciationFileRootFolder;

                    if (Directory.Exists(folder))
                    {
                        string subFolder = isUS ? "us" : "uk";

                        string cleanWord = word.Replace("-", "").Replace(" ", "");

                        string filePath = Path.Combine(folder, subFolder, $"{word}.mp3");

                        if (!File.Exists(filePath))
                        {
                            filePath = Path.Combine(folder, subFolder, $"{word}_.mp3");
                        }

                        if (File.Exists(filePath))
                        {
                            if (PlayLocalFile(filePath, true))
                            {
                                played = true;
                            }
                        }
                    }
                }
            }

            if (!played)
            {
                if (NetworkHelper.IsConnectedToInternet())
                {
                    string url = string.Format(wordAudioUrlFormat_Yd, word, isUS ? 2 : 1);

                    bool success = await PlayNetworkFile(url, true);

                    if (!success)
                    {
                        url = string.Format(wordAudioUrlFormat_Bd, isUS ? "en" : "uk", word);

                        await PlayNetworkFile(url, true);
                    }
                }
                else
                {
                    PlayTextUsingDefaultSpeech(word, true);
                }
            }
        }

        public static bool PlayLocalFile(string filePath, bool isWord)
        {
            try
            {
                if (DeviceInfo.Platform == DevicePlatform.Android)
                {
                    PlayFile(filePath, isWord);
                }
                else
                {
                    PlayFile(filePath, isWord, true);
                }

                return true;
            }
            catch (Exception ex)
            {
                LogManager.LogException(ex);

                return false;
            }
        }

        public static async Task<bool> PlayNetworkFile(string url, bool isWord)
        {
            if (!NetworkHelper.IsConnectedToInternet())
            {
                MessageHelper.ShowToastMessage("未连接到网络！", CommunityToolkit.Maui.Core.ToastDuration.Short);

                return false;
            }

            if (string.IsNullOrEmpty(url))
            {
                return false;
            }

            try
            {
                using (WebClient webClient = new WebClient())
                {
                    MemoryStream ms = new MemoryStream(await webClient.DownloadDataTaskAsync(url));

                    PlayMemory(ms, isWord);

                    return true;
                }
            }
            catch (Exception ex)
            {
                LogManager.LogException(ex);

                return false;
            }
        }

        public static async void PlayTextUsingDefaultSpeech(string content, bool isWord)
        {
            IEnumerable<Locale> locales = await TextToSpeech.Default.GetLocalesAsync();

            var setting = SettingManager.GetSetting();

            bool useSlowRate = (isWord && setting.WordSpeechSpeedMode == SpeechSpeedMode.Slow)
                                || (!isWord && setting.SentenceSpeechSpeedMode == SpeechSpeedMode.Slow);

            SpeechOptions options = new SpeechOptions()
            {
                Rate = useSlowRate ? 0.5f : 1,
                Pitch = 1.5f,   // 0.0 - 2.0
                Volume = 1f, // 0.0 - 1.0
                Locale = locales.FirstOrDefault(item => item.Name == "en")
            };

            await TextToSpeech.Default.SpeakAsync(content, options);
        }

        private static void PlayFile(string filePath, bool isWord, bool useMemory = false)
        {
            IAudioPlayer player = null;

            if (useMemory)
            {
                using (FileStream fs = File.OpenRead(filePath))
                {
                    MemoryStream ms = new MemoryStream();

                    fs.CopyTo(ms);

                    player = GetPlayer(ms, isWord);
                }
            }
            else
            {
                player = GetPlayer(filePath, isWord);
            }

            player.Play();
        }

        private static void PlayMemory(MemoryStream ms, bool isWord)
        {
            var player = GetPlayer(ms, isWord);

            player.Play();
        }

        private static IAudioPlayer GetPlayer(string filePath, bool isWord)
        {
            var player = AudioManager.Current.CreatePlayer(filePath);

            SetPlayerOptions(player, isWord);

            return player;
        }

        private static IAudioPlayer GetPlayer(MemoryStream ms, bool isWord)
        {
            var player = AudioManager.Current.CreatePlayer(ms);

            SetPlayerOptions(player, isWord);

            return player;
        }

        private static void SetPlayerOptions(IAudioPlayer player, bool isWord)
        {
            if (player.CanSetSpeed)
            {
                var setting = SettingManager.GetSetting();

                if (isWord && setting.WordSpeechSpeedMode == SpeechSpeedMode.Slow
                    || (!isWord && setting.SentenceSpeechSpeedMode == SpeechSpeedMode.Slow)
                    )
                {
                    player.Speed = 0.5f;
                }
            }
        }
    }
}

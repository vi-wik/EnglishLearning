namespace EnglishLearning.BLL.Core.Model
{
    public class ControlDisplay
    {
        public static Dictionary<ExpanderDisplayMode, string> ExpanderDisplayModeNames = new Dictionary<ExpanderDisplayMode, string>()
        {
            { ExpanderDisplayMode.Expanded, "展开" },
            { ExpanderDisplayMode.Collapsed, "折叠" },
            { ExpanderDisplayMode.Hidden, "隐藏" }
        };

        public static Dictionary<WordPronunciationBracketDisplayMode, string> WordPronunciationBracketDisplayModeNames = new Dictionary<WordPronunciationBracketDisplayMode, string>()
        {
            { WordPronunciationBracketDisplayMode.Square, "中括号"},
            { WordPronunciationBracketDisplayMode.Slash, "斜杠"}
        };

        public static Dictionary<SpeechSpeedMode, string> SpeechSpeedModeNames = new Dictionary<SpeechSpeedMode, string>()
        {
            { SpeechSpeedMode.Normal, "常速"},
            { SpeechSpeedMode.Slow, "慢速"}
        };
    }

    public enum ExpanderDisplayMode
    {
        Expanded = 1,
        Collapsed = 2,
        Hidden = 3
    }

    public enum WordPronunciationBracketDisplayMode
    {
        Square = 1,
        Slash = 2
    }

    public enum SpeechSpeedMode
    {
        Normal = 1,
        Slow = 2
    }
}

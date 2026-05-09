using Orc_Invaders.Game;

namespace Orc_Invaders.Scenes
{
    internal class MenuSceneStrings
    {
        private static readonly Dictionary<Language, MenuSceneStrings> LanguageStrings = new()
        {
            {
                Language.English, new MenuSceneStrings
                {
                    Title = "ORC INVADERS",
                    Controls = "CONTROLS: WASD",
                    PlayButtonText = "PLAY"
                }
            },
            {
                Language.German, new MenuSceneStrings
                {
                    Title = "ORK EINDRINGLINGE",
                    Controls = "STEUERUNG: WASD",
                    PlayButtonText = "SPIELEN"
                }
            },
            {
                Language.Elvish, new MenuSceneStrings
                {
                    Title = "GLAMHOTH",
                    Controls = "TURI: WASD",
                    PlayButtonText = "CERI"
                }
            }
        };

        public string Title { get; set; } = "ORC INVADERS";
        public string Controls { get; set; } = "CONTROLS: WASD";
        public string PlayButtonText { get; set; } = "PLAY";

        public static MenuSceneStrings GetStrings(Language language)
        {
            return LanguageStrings.TryGetValue(language, out var strings)
                ? strings
                : LanguageStrings[Language.English];
        }
    }
}

using System.Collections.Generic;
using Orc_Invaders.Game;

namespace Orc_Invaders.Framework
{
    internal static class LanguageManager
    {
        // Fallback language if a key or language is missing
        private const Language DefaultLanguage = Language.English;

        // Group your strings cleanly by Scene or UI Element
        public class MenuStrings
        {
            public string Title { get; init; } = "";
            public string Play { get; init; } = "";
            public string Settings { get; init; } = "";
        }

        public class SettingsStrings
        {
            public string Title { get; init; } = "";
            public string MoveUp { get; init; } = "";
            public string MoveDown { get; init; } = "";
            public string MoveLeft { get; init; } = "";
            public string MoveRight { get; init; } = "";
            public string Back { get; init; } = "";
            public string Save { get; init; } = "";
            public string Change { get; init; } = "";
            public string Shoot { get; init; } = "";
            public string Language { get; init; } = "";
        }

        public class PauseStrings
        {
            public string Title { get; init; } = "";
            public string Subtitle { get; init; } = "";
            public string Resume { get; init; } = "";
            public string MainMenu { get; init; } = "";
        }

        public class GameOverStrings
        {
            public string Title { get; init; } = "";
            public string MainMenu { get; init; } = "";
        }

        // The master dictionary containing ALL text for ALL languages
        private static readonly Dictionary<Language, (MenuStrings Menu, SettingsStrings Settings, PauseStrings Pause, GameOverStrings GameOver)> Locales = new()
        {
            {
                Language.English,
                (
                    new MenuStrings { Title = "ORC INVADERS", Play = "PLAY", Settings = "SETTINGS" },
                    new SettingsStrings { Title = "SETTINGS MENU", MoveUp = "UP:", MoveDown = "DOWN:", MoveLeft = "LEFT:", MoveRight = "RIGHT:", Shoot = "SHOOT:", Language = "LANGUAGE", Back = "BACK", Save = "SAVE", Change = "CHANGE" },
                    new PauseStrings { Title = "PAUSED", Subtitle = "Click the gear icon to resume", Resume = "RESUME", MainMenu = "MAIN MENU" },
                    new GameOverStrings { Title = "GAME OVER", MainMenu = "Press Any Key to Return to Main Menu" }
                    
                )
            },
            {
                Language.German,
                (
                    new MenuStrings { Title = "ORK EINDRINGLINGE", Play = "SPIELEN", Settings = "EINSTELLUNGEN" },
                    new SettingsStrings { Title = "EINSTELLUNGEN", MoveUp = "HOCH:", MoveDown = "RUNTER:", MoveLeft = "LINKS:", MoveRight = "RECHTS:", Shoot = "SCHIESSEN:", Language = "SPRACHE", Back = "ZURÜCK", Save = "SPEICHERN", Change = "ÄNDERN" },
                    new PauseStrings { Title = "PAUSIERT", Subtitle = "Klicke auf das Zahnradsymbol, um fortzufahren", Resume = "FORTSETZEN", MainMenu = "HAUPTMENÜ" },
                    new GameOverStrings { Title = "SPIEL VORBEI", MainMenu = "Drücken eine beliebige Taste, um zum Hauptmenü zurückzukehren" }
                )
            },
            {
                Language.Elvish,
                (
                    new MenuStrings { Title = "GLAMHOTH", Play = "CERI", Settings = "THALION" },
                    new SettingsStrings { Title = "DHORDH MENÚ", MoveUp = "AM-MEN-", MoveDown = "AM-DOWN-", MoveLeft = "AM-LEFT-", MoveRight = "AM-RIGHT-", Shoot = "AM-SHOOT-", Language = "LANGUAGE", Back = "DAN", Save = "BREG", Change = "CHANGE" },
                    new PauseStrings { Title = "PAUSIERT", Subtitle = "Klicke auf das Zahnradsymbol, um fortzufahren", Resume = "FORTSETZEN", MainMenu = "HAUPTMENÜ" },
                    new GameOverStrings { Title = "GLAMHOTH", MainMenu = "AM-ANY-KEY-RETURN-MAIN-MENU" }
                )
            }
        };

        /// <summary>
        /// Safely retrieves the localized strings for a specific language.
        /// </summary>
        public static (MenuStrings Menu, SettingsStrings Settings, PauseStrings Pause, GameOverStrings GameOver) Get(Language language)
        {
            return Locales.TryGetValue(language, out var translations)
                ? translations
                : Locales[DefaultLanguage];
        }
    }
}
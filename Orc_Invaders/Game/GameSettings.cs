using OpenTK.Windowing.GraphicsLibraryFramework;
using Orc_Invaders.Framework;

namespace Orc_Invaders.Game
{
    public class GameSettings
    {
        public Keys MoveUp { get; set; } = Keys.W;
        public Keys MoveDown { get; set; } = Keys.S;
        public Keys MoveLeft { get; set; } = Keys.A;
        public Keys MoveRight { get; set; } = Keys.D;
        public Keys Shoot { get; set; } = Keys.Space;

        public LanguageManager.Language Language { get; set; } = LanguageManager.Language.English;
    }
}

using Orc_Invaders.Scenes;

namespace Orc_Invaders.Game
{
    internal class GameManager
    {
        private IScene _currentScene;

        public GameManager()
        {
            _currentScene = new MenuScene(this);
        }

        public void SwitchScene(IScene newScene)
        {
            _currentScene = newScene;
        }

        public void Update(float deltaTime)
        {
            _currentScene.Update(deltaTime);
        }

        public void Render()
        {
            _currentScene.Render();
        }
    }
}

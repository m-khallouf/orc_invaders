using Orc_Invaders.Framework;

namespace Orc_Invaders.Scenes
{
    internal interface IScene
    {
        void Update(float deltaTime, InputManager inputManager);
        void Render();
        void RenderBackground();
        void OnMouseClick(float xNormalized, float yNormalized);
    }
}

namespace Orc_Invaders.Scenes
{
    internal interface IScene
    {
        void Update(float deltaTime, Framework.InputManager inputManager);
        void Render();
        void OnMouseClick(float xNormalized, float yNormalized);
    }
}

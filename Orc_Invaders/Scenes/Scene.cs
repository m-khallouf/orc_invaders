using OpenTK.Mathematics;
using OpenTK.Graphics.OpenGL;
using Zenseless.OpenTK;
using Orc_Invaders.Framework;


namespace Orc_Invaders.Scenes
{
    internal abstract class Scene : IScene
    {
        protected static readonly Box2 FullScreenBounds = new(-1f, -1f, 1f, 1f);
        protected static readonly Box2 FullTextureSource = new(0f, 0f, 1f, 1f);

        public abstract void Update(float deltaTime, InputManager inputManager);
        public abstract void Render();
        public abstract void OnMouseClick(float xNormalized, float yNormalized);

        // default background
        public virtual void RenderBackground()
        {
            GL.ClearColor(Color4.Black);
            GL.Clear(ClearBufferMask.ColorBufferBit);
        }
    }
}
using Orc_Invaders.Framework;
using Zenseless.OpenTK;

namespace Orc_Invaders.Scenes
{
    internal abstract class TexturedBackgroundScene : Scene
    {

        private readonly Texture2D _backgroundTexture;

        protected TexturedBackgroundScene(string textureResourceName)
        {
            _backgroundTexture = EmbeddedResource.LoadTexture(textureResourceName);
        }

        public override void RenderBackground()
        {
            Draw.Sprite(_backgroundTexture, FullScreenBounds, FullTextureSource);
        }
    }
}

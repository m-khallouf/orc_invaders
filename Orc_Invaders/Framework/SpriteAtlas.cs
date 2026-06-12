using System.Text.Json;
using OpenTK.Mathematics;

namespace Orc_Invaders.Framework
{
    internal class SpriteAtlas
    {
        private readonly List<SpriteData> _sprites;

        private record SpriteData(string name, float x, float y, float width, float height);

        public SpriteAtlas(string jsonContent)
        {
            _sprites = JsonSerializer.Deserialize<List<SpriteData>>(jsonContent,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
                ?? new List<SpriteData>();
        }

        public Box2 GetUV(string spriteName, float texW, float texH)
        {
            var sprite = _sprites.FirstOrDefault(s => s.name == spriteName)
                ?? throw new ArgumentException($"Sprite '{spriteName}' not found in atlas.");

            var min = new Vector2(sprite.x / texW, 1f - (sprite.y + sprite.height) / texH);
            var max = new Vector2((sprite.x + sprite.width) / texW, 1f - sprite.y / texH);
            return new Box2(min, max);
        }

        public (float width, float height)? GetSpriteDimensions(string spriteName)
        {
            var sprite = _sprites.FirstOrDefault(s => s.name == spriteName);
            return sprite != null ? (sprite.width, sprite.height) : null;
        }
    }
}
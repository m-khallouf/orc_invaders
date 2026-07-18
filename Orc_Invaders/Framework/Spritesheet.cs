using System.Collections.Generic;
using System.Text.RegularExpressions;
using OpenTK.Mathematics;
using Orc_Invaders.Framework;
using Zenseless.OpenTK;

namespace Orc_Invaders.Framework
{
    internal class SpriteSheet
    {
        public Texture2D Texture { get; }
        private readonly SpriteAtlas _atlas;
        private readonly Dictionary<string, Vector2> _spriteSizes = new();

        public SpriteSheet(string texturePath, string jsonCoordinatesResourceName)
        {
            Texture = TextureCache.Get(texturePath);

            string jsonText;
            using (var coords = EmbeddedResource.LoadResource(jsonCoordinatesResourceName))
            using (var reader = new System.IO.StreamReader(coords))
            {
                jsonText = reader.ReadToEnd();
            }

            _atlas = new SpriteAtlas(jsonText);

            // Dynamically parse the size dimensions from the coordinates file
            var matches = Regex.Matches(jsonText, @"\""name\""\s*:\s*\""([^\""]+)\"".*?\""width\""\s*:\s*(\d+).*?\""height\""\s*:\s*(\d+)");
            foreach (Match match in matches)
            {
                string name = match.Groups[1].Value;
                float w = float.Parse(match.Groups[2].Value);
                float h = float.Parse(match.Groups[3].Value);
                _spriteSizes[name] = new Vector2(w, h);
            }
        }

        /// <summary>
        /// Retrieves the precise bounding UV box and raw texture pixel size for a given frame name.
        /// </summary>
        public (Box2 UV, Vector2 Size) GetFrameData(string spriteName, float defaultWidth, float defaultHeight)
        {
            Box2 uv = _atlas.GetUV(spriteName, Texture.Width, Texture.Height);

            Vector2 frameSize = new(defaultWidth, defaultHeight);
            if (_spriteSizes.TryGetValue(spriteName, out var sizeTuple))
            {
                frameSize = sizeTuple;
            }

            return (uv, frameSize);
        }
    }
}
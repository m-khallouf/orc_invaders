using System.Collections.Generic;
using Zenseless.OpenTK;

namespace Orc_Invaders.Framework
{
    internal static class TextureCache
    {
        private static readonly Dictionary<string, Texture2D> _cache = new();

        public static Texture2D Get(string name)
        {
            if (!_cache.TryGetValue(name, out var texture))
            {
                texture = EmbeddedResource.LoadTexture(name);
                _cache[name] = texture;
            }
            return texture;
        }

        public static void Clear() => _cache.Clear();
    }
}
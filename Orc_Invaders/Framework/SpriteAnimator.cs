using OpenTK.Mathematics;

namespace Orc_Invaders.Framework
{
    public class SpriteAnimator
    {
        private readonly int _columns;
        private readonly int _rows;

        private int _currentRow;
        private int _currentFrame;
        private int _frameCount;
        private float _frameDuration;
        private float _elapsed;
        private bool _looping;

        public SpriteAnimator(int columns, int rows)
        {
            _columns = columns;
            _rows = rows;
        }

        /// <summary>
        /// Play an animation row with given frame count, FPS, and loop setting.
        /// </summary>
        public void Play(int row, int frameCount, float fps, bool loop = true)
        {
            _currentRow = row;
            _frameCount = frameCount;
            _frameDuration = 1f / fps;
            _looping = loop;
            _currentFrame = 0;
            _elapsed = 0f;
        }

        public void Update(float deltaTime)
        {
            _elapsed += deltaTime;
            if (_elapsed >= _frameDuration)
            {
                _elapsed -= _frameDuration;
                if (_looping)
                    _currentFrame = (_currentFrame + 1) % _frameCount;
                else
                    _currentFrame = Math.Min(_currentFrame + 1, _frameCount - 1);
            }
        }

        /// <summary>
        /// Returns UV Box2 for the current frame in the spritesheet.
        /// </summary>
        public Box2 GetTexCoord()
        {
            float frameW = 1f / _columns;
            float frameH = 1f / _rows;

            float u0 = _currentFrame * frameW;
            float v0 = _currentRow * frameH;
            float u1 = u0 + frameW;
            float v1 = v0 + frameH;

            return new Box2(u0, v0, u1, v1);
        }
    }
}
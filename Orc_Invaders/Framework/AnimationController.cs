namespace Orc_Invaders.Framework
{
    internal class AnimationController
    {
        private readonly float _frameDuration;
        private readonly int _totalFrames;
        private float _timer;

        public int CurrentFrame { get; private set; }
        public bool IsPlaying { get; private set; }

        public AnimationController(float frameDuration, int totalFrames)
        {
            _frameDuration = frameDuration;
            _totalFrames = totalFrames;
        }

        public void Play()
        {
            IsPlaying = true;
            CurrentFrame = 0;
            _timer = 0f;
        }

        public void Update(float deltaTime)
        {
            if (!IsPlaying) return;

            _timer += deltaTime;
            if (_timer >= _frameDuration)
            {
                _timer = 0f;
                CurrentFrame++;

                if (CurrentFrame >= _totalFrames)
                {
                    IsPlaying = false;
                    CurrentFrame = 0; // Fall back to idle baseline
                }
            }
        }
    }
}
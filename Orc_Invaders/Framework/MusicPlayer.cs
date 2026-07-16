using NAudio.Wave;

namespace Orc_Invaders.Framework;

internal static class MusicPlayer
{
    private static readonly object SyncRoot = new();
    private static WaveOutEvent? _output;
    private static LoopStream? _loopStream;
    private static string? _currentTrackPath;

    public static void PlayLoop(string relativePath)
    {
        var absolutePath = Path.Combine(AppContext.BaseDirectory, relativePath);

        lock (SyncRoot)
        {
            if (string.Equals(_currentTrackPath, absolutePath, StringComparison.OrdinalIgnoreCase) &&
                _output?.PlaybackState == PlaybackState.Playing)
                return;

            StopInternal();

            if (!File.Exists(absolutePath)) return;

            try
            {
                _loopStream = new LoopStream(new MediaFoundationReader(absolutePath));
                _output = new WaveOutEvent();
                _output.Init(_loopStream);
                _currentTrackPath = absolutePath;
                _output.Play();
            }
            catch
            {
                StopInternal();
            }
        }
    }

    public static void Stop()
    {
        lock (SyncRoot) StopInternal();
    }

    internal static void SetVolume(float v)
    {
        if (_output is not null)
            _output.Volume = Math.Clamp(v, 0f, 1f);
    }

    private static void StopInternal()
    {
        _output?.Stop();
        _output?.Dispose();
        _output = null;

        _loopStream?.Dispose();
        _loopStream = null;
        _currentTrackPath = null;
    }

    private sealed class LoopStream(WaveStream sourceStream) : WaveStream
    {
        public override WaveFormat WaveFormat => sourceStream.WaveFormat;
        public override long Length => sourceStream.Length;
        public override long Position
        {
            get => sourceStream.Position;
            set => sourceStream.Position = value;
        }

        public override int Read(byte[] buffer, int offset, int count)
        {
            int totalRead = 0;
            while (totalRead < count)
            {
                int read = sourceStream.Read(buffer, offset + totalRead, count - totalRead);
                if (read == 0) { sourceStream.Position = 0; continue; }
                totalRead += read;
            }
            return totalRead;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) sourceStream.Dispose();
            base.Dispose(disposing);
        }
    }
}
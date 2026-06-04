// manager audio: incarca efecte ogg si reda muzica mp3 in loop continuu
// AI-generated
using NAudio.Vorbis;
using NAudio.Wave;
using NAudio.Wave.SampleProviders;

namespace TheAdventure.Audio;

public enum SoundEffect { Coin, Key, Hurt, LevelComplete, Victory, GameOver, Bump }

public sealed class AudioManager : IDisposable
{
    private readonly Dictionary<SoundEffect, byte[]> _pcmCache = new();
    private WaveOutEvent?          _waveOut;
    private MixingSampleProvider?  _mixer;
    private WaveOutEvent?          _musicOut;
    private LoopStream?            _musicLoop;
    private bool _available;
    private bool _disposed;

    private const int SampleRate = 44100;
    private const int Channels   = 2;

    public AudioManager(string assetsDir)
    {
        try
        {
            var format = WaveFormat.CreateIeeeFloatWaveFormat(SampleRate, Channels);
            _mixer     = new MixingSampleProvider(format) { ReadFully = true };
            _waveOut   = new WaveOutEvent();
            _waveOut.Init(_mixer);
            _waveOut.Play();
            _available = true;
        }
        catch
        {
            return;
        }

        Load(SoundEffect.Coin,          Path.Combine(assetsDir, "sfx_coin.ogg"));
        Load(SoundEffect.Key,           Path.Combine(assetsDir, "sfx_gem.ogg"));
        Load(SoundEffect.Hurt,          Path.Combine(assetsDir, "sfx_hurt.ogg"));
        Load(SoundEffect.LevelComplete, Path.Combine(assetsDir, "sfx_select.ogg"));
        Load(SoundEffect.Victory,       Path.Combine(assetsDir, "sfx_magic.ogg"));
        Load(SoundEffect.GameOver,      Path.Combine(assetsDir, "sfx_disappear.ogg"));
        Load(SoundEffect.Bump,          Path.Combine(assetsDir, "sfx_bump.ogg"));

        StartMusic(Path.Combine(assetsDir, "music.mp3"));
    }

    private void StartMusic(string path)
    {
        if (!File.Exists(path)) return;
        try
        {
            var reader     = new Mp3FileReader(path);
            _musicLoop     = new LoopStream(reader);
            _musicOut      = new WaveOutEvent { Volume = 0.45f };
            _musicOut.Init(_musicLoop);
            _musicOut.Play();
        }
        catch { }
    }

    private void Load(SoundEffect effect, string path)
    {
        if (!File.Exists(path)) return;
        try
        {
            using var vorbis    = new VorbisWaveReader(path);
            var targetFmt       = WaveFormat.CreateIeeeFloatWaveFormat(SampleRate, Channels);
            using var resampled = new MediaFoundationResampler(vorbis, targetFmt);
            using var ms        = new MemoryStream();
            var buf = new byte[4096];
            int read;
            while ((read = resampled.Read(buf, 0, buf.Length)) > 0)
                ms.Write(buf, 0, read);
            _pcmCache[effect] = ms.ToArray();
        }
        catch { }
    }

    public void Play(SoundEffect effect)
    {
        if (!_available || _mixer is null || !_pcmCache.TryGetValue(effect, out var pcm)) return;
        try
        {
            var fmt      = WaveFormat.CreateIeeeFloatWaveFormat(SampleRate, Channels);
            var provider = new RawSourceWaveStream(new MemoryStream(pcm), fmt);
            _mixer.AddMixerInput(provider.ToSampleProvider());
        }
        catch { }
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        _musicOut?.Stop();
        _musicOut?.Dispose();
        _musicLoop?.Dispose();
        _waveOut?.Stop();
        _waveOut?.Dispose();
    }

    // ── Inner helper: loops any WaveStream indefinitely ───────────────────────
    private sealed class LoopStream : WaveStream
    {
        private readonly WaveStream _source;
        public LoopStream(WaveStream source) => _source = source;
        public override WaveFormat WaveFormat  => _source.WaveFormat;
        public override long       Length      => long.MaxValue;
        public override long       Position
        {
            get => _source.Position;
            set => _source.Position = value;
        }
        public override int Read(byte[] buffer, int offset, int count)
        {
            int total = 0;
            while (total < count)
            {
                int read = _source.Read(buffer, offset + total, count - total);
                if (read == 0) _source.Position = 0;
                else total += read;
            }
            return total;
        }
        protected override void Dispose(bool disposing)
        {
            if (disposing) _source.Dispose();
            base.Dispose(disposing);
        }
    }
}
// end AI-generated

using System.Collections.Concurrent;

namespace tplay.Audio;

public class AudioAnalyzer
{
    private readonly ConcurrentQueue<float> _amplitudeBuffer = new();
    private readonly int _bandCount;
    private readonly float[] _bandAmplitudes;
    private bool _isProcessing;

    public IReadOnlyList<float> BandAmplitudes => _bandAmplitudes;

    public AudioAnalyzer(int bandCount = 32)
    {
        _bandCount = bandCount;
        _bandAmplitudes = new float[bandCount];
    }

    public void Start()
    {
        _isProcessing = true;
    }

    public void Stop()
    {
        _isProcessing = false;
    }

    public void ProcessSamples(byte[] samples, int sampleRate, int channels)
    {
        if (!_isProcessing || samples.Length == 0) return;

        var samplesPerChannel = samples.Length / (sizeof(short) * channels);
        var interval = Math.Max(1, samplesPerChannel / _bandCount);

        Array.Clear(_bandAmplitudes, 0, _bandCount);

        for (int band = 0; band < _bandCount; band++)
        {
            var startSample = band * interval;
            var endSample = Math.Min(startSample + interval, samplesPerChannel);
            float sum = 0;
            var count = 0;

            for (int i = startSample; i < endSample; i++)
            {
                var sampleIndex = i * channels * sizeof(short);
                if (sampleIndex + sizeof(short) <= samples.Length)
                {
                    var sample = BitConverter.ToInt16(samples, sampleIndex);
                    sum += Math.Abs(sample / 32768f);
                    count++;
                }
            }

            _bandAmplitudes[band] = count > 0 ? sum / count : 0;
        }
    }

    public void ProcessSamplesFloat(float[] samples)
    {
        if (!_isProcessing || samples.Length == 0) return;

        var interval = Math.Max(1, samples.Length / _bandCount);

        Array.Clear(_bandAmplitudes, 0, _bandCount);

        for (int band = 0; band < _bandCount; band++)
        {
            var startSample = band * interval;
            var endSample = Math.Min(startSample + interval, samples.Length);
            float sum = 0;

            for (int i = startSample; i < endSample; i++)
            {
                sum += Math.Abs(samples[i]);
            }

            var count = endSample - startSample;
            _bandAmplitudes[band] = count > 0 ? sum / count : 0;
        }
    }

    public float[] GetNormalizedAmplitudes()
    {
        var maxAmplitude = _bandAmplitudes.Max();
        if (maxAmplitude <= 0) return _bandAmplitudes;

        var normalized = new float[_bandCount];
        for (int i = 0; i < _bandCount; i++)
        {
            normalized[i] = _bandAmplitudes[i] / maxAmplitude;
        }
        return normalized;
    }

    public void Clear()
    {
        Array.Clear(_bandAmplitudes, 0, _bandCount);
        while (_amplitudeBuffer.TryDequeue(out _)) { }
    }
}
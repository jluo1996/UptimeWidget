using System.Diagnostics;
using NAudio.Wave;

namespace UptimeWidget;

internal sealed class HourlySoundPlayer : IDisposable
{
    private AudioFileReader? _audioFile;
    private WaveOutEvent? _outputDevice;

    public void Play(string filePath)
    {
        DisposeCurrentPlayback();

        WaveOutEvent outputDevice = new();
        AudioFileReader? audioFile = null;
        try
        {
            audioFile = new AudioFileReader(filePath);
            outputDevice.PlaybackStopped += OnPlaybackStopped;
            outputDevice.Init(audioFile);
            _audioFile = audioFile;
            _outputDevice = outputDevice;
            outputDevice.Play();
        }
        catch
        {
            outputDevice.PlaybackStopped -= OnPlaybackStopped;
            outputDevice.Dispose();
            audioFile?.Dispose();
            throw;
        }
    }

    private void OnPlaybackStopped(object? sender, StoppedEventArgs e)
    {
        if (sender is not WaveOutEvent outputDevice
            || !ReferenceEquals(_outputDevice, outputDevice))
        {
            return;
        }

        _outputDevice = null;
        _audioFile?.Dispose();
        _audioFile = null;
        outputDevice.PlaybackStopped -= OnPlaybackStopped;
        outputDevice.Dispose();

        if (e.Exception is not null)
        {
            Debug.WriteLine($"Hourly sound playback failed: {e.Exception}");
        }
    }

    private void DisposeCurrentPlayback()
    {
        WaveOutEvent? outputDevice = _outputDevice;
        AudioFileReader? audioFile = _audioFile;
        _outputDevice = null;
        _audioFile = null;

        try
        {
            if (outputDevice is not null)
            {
                outputDevice.PlaybackStopped -= OnPlaybackStopped;
                try
                {
                    outputDevice.Stop();
                }
                finally
                {
                    outputDevice.Dispose();
                }
            }
        }
        finally
        {
            audioFile?.Dispose();
        }
    }

    public void Dispose()
    {
        DisposeCurrentPlayback();
    }
}

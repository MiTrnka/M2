using kCollectMobileClient.Services.Interface;
using Plugin.SimpleAudioPlayer;

namespace kCollectMobileClient.Services;

public class SoundPlayer : ISoundPlayer
{
    public Task PlaySound(byte[] data)
    {
        CrossSimpleAudioPlayer.Current?.Load(new MemoryStream(data));
        CrossSimpleAudioPlayer.Current?.Play();
        return Task.CompletedTask;
    }

    public void Stop()
    {
        CrossSimpleAudioPlayer.Current?.Stop();
    }
}

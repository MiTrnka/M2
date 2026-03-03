namespace kCollectMobileClient.Services.Interface;

public interface ISoundPlayer
{
    Task PlaySound(byte[] data);
    void Stop();
}

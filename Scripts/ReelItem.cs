using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

public class ReelItem : MonoBehaviour
{
    public VideoPlayer videoPlayer;
    public RawImage rawImage;
    public AudioSource audioSource; // 👈 Add this

    public void PlayClip(VideoClip clip)
    {
        videoPlayer.clip = clip;
        videoPlayer.audioOutputMode = VideoAudioOutputMode.AudioSource; // 🔥 IMPORTANT
        videoPlayer.SetTargetAudioSource(0, audioSource);  // connect audio
        videoPlayer.Play();
    }

    void Update()
    {
        if (videoPlayer.isPlaying)
            rawImage.texture = videoPlayer.texture;
    }
}

using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

public class ReelSpawner : MonoBehaviour
{
    public GameObject reelPrefab;
    public Transform parent;
    public RenderTexture renderTexture;
    public VideoClip[] clips;

    [HideInInspector] public ReelItem[] spawnedReels;

    void Start()
    {
        spawnedReels = new ReelItem[clips.Length];

        for (int i = 0; i < clips.Length; i++)
        {
            GameObject obj = Instantiate(reelPrefab, parent);
            ReelItem reel = obj.GetComponent<ReelItem>();

            reel.videoPlayer = obj.GetComponent<VideoPlayer>();
            reel.rawImage = obj.GetComponent<RawImage>();

            reel.PlayClip(clips[i]);       // Load clip
            reel.videoPlayer.Pause();      // ⬅ STOP AUDIO & VIDEO

            spawnedReels[i] = reel;
        }

        // Only first one plays
        ActivateIndex(0);
    }


    public void ActivateIndex(int index)
    {
        for (int i = 0; i < spawnedReels.Length; i++)
        {
            if (i == index) spawnedReels[i].videoPlayer.Play();
            else spawnedReels[i].videoPlayer.Pause();
        }
    }
}



//using UnityEngine;
//using UnityEngine.UI;
//using UnityEngine.Video;

//public class ReelSpawner : MonoBehaviour
//{
//    public GameObject reelPrefab;
//    public Transform parent;
//    public RenderTexture renderTexture; 

//    public VideoClip[] clips; // drag all video clips here

//    void Start()
//    {
//        // 🎲 Pick ONE random clip
//        int randomIndex = Random.Range(0, clips.Length);
//        VideoClip chosenClip = clips[randomIndex];

//        // 🧬 Spawn ONE reel only
//        GameObject reelObj = Instantiate(reelPrefab, parent);
//        ReelItem reelItem = reelObj.GetComponent<ReelItem>();

//        reelItem.videoPlayer = reelObj.GetComponent<VideoPlayer>();
//        reelItem.rawImage = reelObj.GetComponent<RawImage>();
//        reelItem.renderTexture = renderTexture;

//        reelItem.PlayClip(chosenClip);

//        reelObj.SetActive(true); // show it
//    }
//}

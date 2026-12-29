using UnityEngine;
using UnityEngine.Video;
using System.Collections;

public class SnapScroll : MonoBehaviour
{
    public RectTransform parent;          // UI parent (Vertical Layout Group)
    public float snapSpeed = 10f;

    private int currentIndex = 0;
    private bool isSnapping = false;

    void Update()
    {
        float scroll = Input.GetAxis("Mouse ScrollWheel");

        if (!isSnapping && Mathf.Abs(scroll) > 0.01f)
        {
            if (scroll > 0) currentIndex = Mathf.Clamp(currentIndex - 1, 0, parent.childCount - 1);
            else currentIndex = Mathf.Clamp(currentIndex + 1, 0, parent.childCount - 1);

            StartCoroutine(SnapToReel());
        }
    }

    IEnumerator SnapToReel()
    {
        isSnapping = true;

        // Height of one reel
        float reelHeight = parent.GetChild(0).GetComponent<RectTransform>().rect.height;
        Vector2 targetPos = new Vector2(0, currentIndex * reelHeight);

        while (Vector2.Distance(parent.anchoredPosition, targetPos) > 1f)
        {
            parent.anchoredPosition = Vector2.Lerp(parent.anchoredPosition, targetPos, snapSpeed * Time.deltaTime);
            yield return null;
        }

        parent.anchoredPosition = targetPos;
        ActivateOnlySelectedReel();
        isSnapping = false;
    }


    void ActivateOnlySelectedReel()
    {
        for (int i = 0; i < parent.childCount; i++)
        {
            var reel = parent.GetChild(i).gameObject;
            var player = reel.GetComponent<VideoPlayer>();
            var audio = reel.GetComponent<AudioSource>();


            if (i == currentIndex)
            {
                reel.SetActive(true);
                if (player != null)
                {
                    player.Stop();
                    player.Play();
                }
                if (audio != null) audio.mute = false;   // 🔊 PLAY THIS ONE
            }
            else
            {
                if (player != null) player.Stop();
                if (audio != null) audio.mute = true;    // 🤫 MUTE OTHERS
                reel.SetActive(false);
            }

        }
    }

}

using UnityEngine;
using TMPro;

public class FpsCounter : MonoBehaviour
{
    public TextMeshProUGUI text;
    public float updateTime;

    float timer;
    int frames;

    void Update()
    {
        frames++;
        timer += Time.unscaledDeltaTime;

        if (timer >= updateTime)
        {
            text.text = Mathf.RoundToInt(frames / timer) + " FPS";
            frames = 0;
            timer = 0f;
        }
    }
}

using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UI;

public class HubCollectibleUI : MonoBehaviour
{
    [SerializeField] private Image[] images;

    public void SetUI(int stageId)
    {
        int saved = GetMask(stageId);
        for (int i = 0; i < images.Length; i++)
            images[i].color = (saved & ToMask(i + 1)) != 0 ? Color.white : Color.black;
    }

    public void UnSetUI()
    {
        for (int i = 0; i < images.Length; i++)
            images[i].color = new Color(1, 1, 1, 0);
    }

    int GetMask(int stageNum)
    {
        return PlayerPrefs.GetInt($"{stageNum}Collectible", 0);
    }

    private int ToMask(int number)
    {
        return 1 << (4 - number);
    }
}

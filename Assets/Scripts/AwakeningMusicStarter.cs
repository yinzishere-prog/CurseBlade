using UnityEngine;

public class AwakeningMusicStarter : MonoBehaviour
{
    private void Awake()
    {
        GameManager.Instance.PlayAwakeningmusic();
    }
}
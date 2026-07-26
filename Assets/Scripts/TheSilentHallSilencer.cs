using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TheSilentHallSilencer : MonoBehaviour
{
    private void Awake()
    {
        GameManager.Instance.StopMusic();
    }
}

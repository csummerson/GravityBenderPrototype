using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Rendering;
using UnityEngine.UI;

public class GravitySelectorWheel : MonoBehaviour
{
    public PlayerManager playerManager;
    public Button[] buttons;
    public int hovered = -1;
    public AudioClip[] wheelSounds;
    int[] konamiCode = { 0, 0, 2, 2, 3, 1, 3, 1 };
    List<int> inputSequence = new List<int>();
    public bool konamiCodeEntered = false;
    public GameObject wheel;
    public SamanthaSays samanthaSays;

    void Start()
    {
        samanthaSays.gameObject.SetActive(false);
    }

    void Update()
    {
        if (konamiCodeEntered) { return; }

        for (int i = 0; i < 4; i++)
        {
            if (playerManager.gravitySurfaces[i] != null)
            {
                buttons[i].interactable = true;
            }
            else
            {
                buttons[i].interactable = false;
            }
        }

        if (Input.GetKeyUp(KeyCode.Mouse2))
        {
            if (hovered != -1)
            {
                KonamiCheck(hovered);
                playerManager.SetGravitySurface(hovered);
                GlobalSoundManager.PlaySound(wheelSounds[hovered]);
            }
            if (!konamiCodeEntered)
            {
                UIManager.Instance.WheelRelease();
            }
            hovered = -1;
        }
    }

    void KonamiCheck(int num)
    {
        inputSequence.Add(num);
        if (inputSequence.Count > konamiCode.Length)
        {
            inputSequence.RemoveAt(0);
        }

        if (inputSequence.Count == konamiCode.Length)
        {
            bool match = true;
            for (int i = 0; i < konamiCode.Length; i++)
            {
                if (inputSequence[i] != konamiCode[i])
                {
                    match = false;
                    break;
                }
            }

            if (match)
            {
                konamiCodeEntered = true;
                SamanthaSays();
                inputSequence.Clear();
            }
        }
    }

    void SamanthaSays()
    {
        samanthaSays.gameObject.SetActive(true);
        samanthaSays.Run(this);
        wheel.SetActive(false);
    }
}

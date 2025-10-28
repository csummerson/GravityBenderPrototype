using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SamanthaSays : MonoBehaviour
{
    public Button[] buttons;
    public AudioClip[] wheelSounds;
    public AudioClip[] wheelFails;

    public AudioClip introSong;

    public GameObject wheelBlocker;

    bool playerResponded = false;

    GravitySelectorWheel wheelOrig;

    public TextMeshProUGUI counter;

    public void Run(GravitySelectorWheel wheelie)
    {
        counter.text = 0 + "";
        wheelBlocker.SetActive(true);
        StartCoroutine(Intro());
        wheelOrig = wheelie;
    }

    IEnumerator Intro()
    {
        yield return new WaitForSecondsRealtime(1f);

        GlobalSoundManager.PlaySound(introSong);

        // SHOW ANIMATION SOMETIME

        yield return new WaitForSecondsRealtime(4f);

        StartCoroutine(Game());
    }

    List<int> pattern = new List<int>();
    List<int> playerPattern = new List<int>();
    bool failed = false;

    int sequenceLength = 1;

    IEnumerator Game()
    {
        failed = false;
        sequenceLength = 1;
        float doubletime = 1;
        pattern.Clear();

        
        wheelBlocker.SetActive(true);

        while (!failed)
        {

            if (sequenceLength > 5) { doubletime = 0.5f; }

            pattern.Add(Random.Range(0, 4));

            for (int i = 0; i < sequenceLength; i++)
            {
                GlobalSoundManager.PlaySound(wheelSounds[pattern[i]]);

                buttons[pattern[i]].interactable = false;
                // making them uninteractable shows their animation

                yield return new WaitForSecondsRealtime(0.5f * doubletime);
                buttons[pattern[i]].interactable = true;

                yield return new WaitForSecondsRealtime(0.5f * doubletime);
            }

            wheelBlocker.SetActive(false);

            playerPattern.Clear();
            playerResponded = false;

            while (!playerResponded)
            {
                yield return null;
            }

            wheelBlocker.SetActive(true);

            yield return new WaitForSecondsRealtime(1);
            sequenceLength++;
        }

        
        yield return new WaitForSecondsRealtime(3);

        foreach (Button b in buttons)
        {
            b.interactable = true;
        }

        //player failure
        wheelOrig.konamiCodeEntered = false;
        wheelOrig.wheel.SetActive(true);
        UIManager.Instance.WheelRelease();
        gameObject.SetActive(false);
    }

    public void WheelInput(int i)
    {
        UnityEngine.EventSystems.EventSystem.current.SetSelectedGameObject(null);

        playerPattern.Add(i);

        for (int j = 0; j < playerPattern.Count; j++)
        {
            if (playerPattern[j] != pattern[j])
            {
                failed = true;
                counter.text = "):";
                playerResponded = true;
                wheelBlocker.SetActive(true);
                buttons[i].interactable = false;
                GlobalSoundManager.PlaySound(wheelFails[i]);
                return;
            }
        }
        
        GlobalSoundManager.PlaySound(wheelSounds[i]);

        if (playerPattern.Count == pattern.Count)
        {
            counter.text = sequenceLength + "";
            playerResponded = true;
        }
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    
    public static UIManager Instance { get; private set; }

    public GameObject selectorWheel;

    void Start()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        if (Input.GetKey(KeyCode.Mouse2))
        {
            if (GameManager.Instance.playerMovementMode != MovementMode.Planar) { return; }

            GameManager.Instance.ChangeGameState(GameManager.GameState.Pause);
            selectorWheel.SetActive(true);
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }

    public void WheelRelease()
    {
        GameManager.Instance.ChangeGameState(GameManager.GameState.Play);
        selectorWheel.SetActive(false);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}

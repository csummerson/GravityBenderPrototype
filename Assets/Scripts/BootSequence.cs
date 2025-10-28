using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;

public class BootSequence : MonoBehaviour
{
    TextMeshProUGUI terminalText;
    int totalDeaths = 1;
    
    private StringBuilder _buffer = new StringBuilder();

    void Start()
    {
        terminalText = GetComponent<TextMeshProUGUI>();
        AppendLine($"TOR Subprocess - {GenerateUUID()} - [Version {GetVersion()}]");
        AppendLine("");
        StartCoroutine(FirstBoot());
    }

    IEnumerator FirstBoot() {
        yield return new WaitForSeconds(1);
        AppendLine("Initializing...");
        yield return new WaitForSeconds(1);

        AppendLine($"Launching Gravity Bender in Pod {totalDeaths + 1}...");
        yield return new WaitForSeconds(1);

        AppendLine("Running diagnostics...");
        yield return new WaitForSeconds(1);

        AppendLine("<color=#FF0000>ERROR</color>: Calibration settings missing...");
        yield return new WaitForSeconds(1);

        //TODO: Settings inputs and other things

        yield return new WaitForSeconds(5);

        GameManager.Instance.LoadScene("Stage 1");
    }

    public void AppendLine(string s) {
        _buffer.Append(s + "\n");
        terminalText.text = _buffer.ToString();
    }

    private string GenerateUUID() => System.Guid.NewGuid().ToString();
    private string GetVersion() => "0.0.0";

}

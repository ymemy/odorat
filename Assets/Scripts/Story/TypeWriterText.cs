using UnityEngine;
using System.Collections;
using TMPro;
using JetBrains.Annotations;
using UnityEditor;

public class TypeWriterText : MonoBehaviour
{
    public TMP_Text textComponent;
    public float typingSpeed = 0.05f;

    public void StartTyping(string line)
    {
        StopAllCoroutines();
        StartCoroutine(TypeLine(line));
    }

    private IEnumerator TypeLine(string line)
    {
        textComponent.text = "";
        foreach (char c in line)
        {
            textComponent.text += c;
            yield return new WaitForSeconds(typingSpeed);
        }
    }
}

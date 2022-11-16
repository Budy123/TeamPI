using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class StoryUI : MonoBehaviour
{
    public Text _chatText;

    public string writerText = "";

    void Start()
    {
        StartCoroutine(Chat());
    }

    void Update()
    {

    }

    IEnumerator Chat()
    {
        yield return StartCoroutine(PlayerChat(" "));
    }

    IEnumerator PlayerChat(string text)
    {
        int a = 0;
        writerText = "";

        for (a = 0; a < text.Length; a++)
        {
            writerText += text[a];
            _chatText.text = writerText;
            yield return null;
        }

        while (true)
        {
            if (Input.GetMouseButtonDown(0))
            {
                break;
            }
            yield return null;
        }
    }

    public void Next_StageChoice()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("StageChoice");
    }
}

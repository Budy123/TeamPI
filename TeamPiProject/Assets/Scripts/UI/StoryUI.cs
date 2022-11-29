using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.PlayerLoop;
using DG.Tweening;
using FMOD.Studio;

public class StoryUI : MonoBehaviour
{
    [SerializeField]private Text _chatText;
    private string _writerText = "";
    [SerializeField]private List<GameObject> _illust = new List<GameObject>();
    [SerializeField] private GameObject _Story = null;
    [SerializeField] private SoundManager.SoundEventDatas _data;
    [SerializeField] private SoundManager.SoundEventEmitter _emitter;
    private int _counter = 0;


    void Start()
    {
		StartCoroutine(Chat());
	}


    IEnumerator Chat()
    {
        //1
        ChangeIllust(0);
		yield return StartCoroutine(PlayerChat("태초에 제우스와 신들이 세상을 창조했다."));
		yield return StartCoroutine(PlayerChat("그들의 손에서 태어난 생명은 빠짐없이 모두 신의 사랑을 받으며 자랐기에\n금빛 지구는 긴 세기 동안 아름다운 생을 꽃피워왔다."));
        ChangeIllust(1);
        yield return StartCoroutine(PlayerChat("단 한 가지 생물만을 제외하고."));
        yield return StartCoroutine(PlayerChat("인간 Human. 신에게 사랑받지 못한 유일한 생명체."));

        //2
        ChangeIllust(2);
        yield return StartCoroutine(PlayerChat("인간은 문명을 창조하고 발전시켰으나, 결국 신에게 박해받는 처지를 피할 수는 없었다."));
        yield return StartCoroutine(PlayerChat("그들은 노예처럼 부려지기 시작했다."));
        yield return StartCoroutine(PlayerChat("그러나 인간들은 신들의 절대적인 힘 앞에 저항 한 번 할 수 없었다."));

        //3
        ChangeIllust(3);
        yield return StartCoroutine(PlayerChat("그러나 모든 신이 인간의 손을 놓은 것은 아니었다."));
        yield return StartCoroutine(PlayerChat("인간에게 우호적이었던 몇몇 신들은 그들에게 작은 선물 하나를 남겼다."));
        yield return StartCoroutine(PlayerChat("이는 신의 힘이 담긴 코어."));
        yield return StartCoroutine(PlayerChat("인간이 비로소 코어를 통해 신에게 대적할 수 있는 힘을 얻게 된 것이다."));

        //4
        ChangeIllust(4);
        yield return StartCoroutine(PlayerChat("이에 인간은 절대신 제우스를 쓰러트리고 이 신세계의 새로운 신이 되고자 한다."));
        yield return StartCoroutine(PlayerChat("우리는 이 땅의 주도권을 되찾을 것이다."));
        yield return StartCoroutine(PlayerChat("KILL THE SKY!"));
        ChangeIllust(5);

        yield return StartCoroutine(PlayerChat(" "));
        ChangeIllust(6);
        yield return StartCoroutine(PlayerChat(" "));
        ChangeIllust(7);
        yield return StartCoroutine(PlayerChat(" "));
        ChangeIllust(8);
        yield return StartCoroutine(PlayerChat(" "));
        ChangeIllust(9);
        yield return StartCoroutine(PlayerChat(" "));
        ChangeIllust(10);
        yield return StartCoroutine(PlayerChat(" "));

        ChangeIllust(11);
        yield return StartCoroutine(PlayerChat(" "));
        ChangeIllust(12);
        yield return StartCoroutine(PlayerChat(" "));
        ChangeIllust(13);
        yield return StartCoroutine(PlayerChat(" "));
        ChangeIllust(14);
        yield return StartCoroutine(PlayerChat(" "));
        ChangeIllust(15);
        yield return StartCoroutine(PlayerChat(" "));

        ChangeIllust(16);
        yield return StartCoroutine(PlayerChat(" "));
        ChangeIllust(17);
        yield return StartCoroutine(PlayerChat(" "));

        NextScene("PickCharacter");
    }

    IEnumerator PlayerChat(string text)
    {
        int a = 0;
        _writerText = "";

		/*_emitter._emitter.EventReference = _data.GetSoundEventData((++_counter).ToString())._soundEvent;
		_emitter._emitter.Play();
        _emitter._emitter.*/
		FMODUnity.StudioEventEmitter e = null;
		if (_data._datas.Count > _counter)
        {
            e = gameObject.AddComponent<FMODUnity.StudioEventEmitter>();
			e.EventReference = _data.GetSoundEventData((++_counter).ToString())._soundEvent;
			e.Play();
			e.DOPlay();
		}
        

        for (a = 0; a < text.Length; a++)
        {
            _writerText += text[a];
            _chatText.text = _writerText;
            yield return null;
        }

        while (true)
        {
            if (Input.GetKeyDown(KeyCode.Return))
            {
                if(e != null && e.IsPlaying())
                    e.Stop();
                break;
            }
            yield return null;
        }
    }

    public void ChangeIllust(int order)
    {
        if(order > 0)
            _illust[order - 1].SetActive(false);

        _illust[order].SetActive(true);
	}

    public void NextScene(string nextScene)
    {
        //NextScene("PickCharacter");으로 사용하면 됨

        Time.timeScale = 1f;
        SceneManager.LoadScene(nextScene);
    }

    public void dd()
    {

		_emitter.Play(_data.GetSoundEventData((++_counter).ToString()));
	}
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : SingleTone<GameManager>
{
    public SpecialMoveUI specialMoveUI;

    private void Start()
    {
        specialMoveUI.UpdateUI();
    }

	public void GameRestart()
	{
		SceneManager.LoadScene(SceneManager.GetActiveScene().name);
	}

	public void GoToDungeon()
	{
		SceneManager.LoadScene("Dungeon");
	}

	public void GoToTitle()
	{
		SceneManager.LoadScene("Title");
	}
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : SingleTone<GameManager>
{
    public SpecialMoveUI specialMoveUI;

    private void Start()
    {
        specialMoveUI.UpdateUI();
    }
}

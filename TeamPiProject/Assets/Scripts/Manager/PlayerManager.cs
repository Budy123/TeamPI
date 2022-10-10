using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerManager : SingleTone<PlayerManager>
{
    // Ä³¸¯ÅÍ
    [SerializeField] private List<PlayerCharacter> _players;
    public PlayerCharacter _curPlayer;

    public PlayerCharacter GetPlayer(int casterID)
    {
        for(int i = 0; i < _players.Count; i++)
        {
            if(_players[i]._casterID == casterID)
            {
                return _players[i];
            }
        }

        Debug.LogWarning("Character Is Not Exist");
        return null;
    }

    public void SetPlayer(PlayerCharacter pc)
    {
        if (_players.Contains(pc))
        {
            _curPlayer = pc;
        }
        else
        {
            Debug.Log("PC is Not Exist In List");
        }
    }
}

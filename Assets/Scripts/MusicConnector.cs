using System;
using UnityEngine;

public class MusicConnector : MonoBehaviour
{
    MusicManager music;
    private MonsterVision monster;
    
    void Start()
    {
        monster = GameObject.Find("StealthHandler").GetComponent<MonsterVision>();
        
        music = GameObject.Find("MusicManager")?.GetComponent<MusicManager>();

        if (music == null)
        {
            return;
        }

        monster.MonsterStartsLooking.AddListener(music.OnMonsterStartSearch);
        monster.MonsterStopsLooking.AddListener(music.OnMonsterEndSearch);
    }
    
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PacManBuffController : MonoBehaviour
{
    public enum BuffType
    {
        SpeedUp,
        ScoreMultifly,
        None
    }

    BuffType    curBuffType = BuffType.None;
    float       remainTime = 0;
    float       bonusRatio = 1f;
    bool        buffRunning = false;

    public void Init()
    {
        curBuffType = BuffType.None;
        remainTime = 0;
        bonusRatio = 1f;
        buffRunning = false;
    }
    
    public void SetBuff(BuffType type, float buffTime, float _bonusRatio)
    {
        curBuffType = type;
        remainTime = buffTime;
        bonusRatio = _bonusRatio;
    }

    private void Update()
    {
        if (buffRunning == false) return;
        
        remainTime -= Time.deltaTime;
        if(remainTime < 0)
            Init();
    }
}

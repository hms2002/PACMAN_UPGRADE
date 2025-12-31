using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Star : MonoBehaviour
{
    internal Star Init()
    {
        gameObject.SetActive(false);
        return this;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // 팩맨인지 확인
        if (collision.gameObject.layer == LayerMask.NameToLayer("Pacman"))
        {
            // 세 가지 효과 중 하나 적용
            // 1. 이동속도 30% 증가, 5초 지속, 55%확률로 적용
            // 2. 추가 목숨, 5%확률로 적용
            // 3. 점수 20%추가 획득, 10초 지속, 40%확률로 적용
            int rand = Random.Range(0, 100);
            Pacman pacman = collision.GetComponent<Pacman>();

            // Other Buff Reset, Aviod Both Effect 
            pacman.ResetStarBUff();
            GameManager.Instance.ResetStarBuff();

            // 1. 이동속도 30% 증가, 5초 지속, 55%확률로 적용
            if (rand >= 60) // 40%
            {
                pacman.SpeedUp_Star(0.3f, 5f);
            }
            // 3. 점수 20%추가 획득, 10초 지속, 40%확률로 적용
            else if (rand >= 5) // 55%
            {
                GameManager.Instance.ScoreBuff_Star(0.2f, 10f);
            }
            // 2. 추가 목숨, 5%확률로 적용
            else // 5%
            {
                int curLives = GameManager.Instance.lives;
                if (curLives < 3)
                    GameManager.Instance.SetLives(curLives + 1);
            }

            gameObject.SetActive(false);
        }

    }
}

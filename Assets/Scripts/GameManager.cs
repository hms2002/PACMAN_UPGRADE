using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[DefaultExecutionOrder(-100)]
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField] private Ghost[] ghosts;
    [SerializeField] private Pacman pacman;
    [SerializeField] private Transform pellets;
    [SerializeField] private Text gameOverText;
    [SerializeField] private Text scoreText;
    [SerializeField] private Text livesText;
    [SerializeField] private GameObject starObject;
    [SerializeField] private TilemapSnapshot[] tilemapSnamshot;
    [SerializeField] private DropItemSpawner dropItemSpawner;
    List<Star> stars = new List<Star>();
    const int MAX_SPAWNED_STAR = 3;

    public int score { get; private set; } = 0;
    public int lives { get; private set; } = 3;

    private int ghostMultiplier = 1;

    // About Star Buff
    bool isStarBuffOn = false;
    float curStarBuffRatio = 0;
    float curStarBuffRemainTime = 0;

    private void Awake()
    {
        if (Instance != null) {
            DestroyImmediate(gameObject);
        } else {
            Instance = this;
        }
        MakeStarInstance();
    }

    private void OnDestroy()
    {
        if (Instance == this) {
            Instance = null;
        }
    }

    private void Start()
    {
        NewGame();
    }

    private void Update()
    {
        if (lives <= 0 && Input.anyKeyDown) {
            NewGame();
        }
    }

    private void NewGame()
    {
        SetScore(0);
        SetLives(3);
        NewRound();
    }

    private void NewRound()
    {
        gameOverText.enabled = false;

        foreach (Transform pellet in pellets) {
            pellet.gameObject.SetActive(true);
        }

        ResetState();
        ResetStarBuff();
        ResetStars();
        foreach(TilemapSnapshot snapshot in tilemapSnamshot)
            snapshot?.Restore();
        dropItemSpawner.ResetSpawner();
        dropItemSpawner.RunSpawner();
    }

    private void ResetState()
    {
        for (int i = 0; i < ghosts.Length; i++) {
            ghosts[i].ResetState();
        }

        pacman.ResetState();
    }

    private void GameOver()
    {
        gameOverText.enabled = true;

        for (int i = 0; i < ghosts.Length; i++) {
            ghosts[i].gameObject.SetActive(false);
        }

        pacman.gameObject.SetActive(false);
        dropItemSpawner.StopSpawner();
    }

    public void SetLives(int lives)
    {
        this.lives = lives;
        livesText.text = "x" + lives.ToString();
    }

    private void SetScore(int score)
    {
        this.score = score;
        scoreText.text = score.ToString().PadLeft(2, '0');
    }

    public void PacmanEaten()
    {
        pacman.DeathSequence();

        SetLives(lives - 1);

        if (lives > 0) {
            Invoke(nameof(ResetState), 3f);
        } else {
            GameOver();
        }
    }

    public void GhostEaten(Ghost ghost)
    {
        int points = ghost.points * ghostMultiplier;
        SetScore(score + points);

        ghostMultiplier++;

        if(UnityEngine.Random.Range(0, 100) < 35) 
            StartCoroutine("ISpawnStarWithDelay", ghost.transform.position);
    }

    private void ResetStars()
    {
        foreach (Star star in stars)
        {
            star.gameObject.SetActive(false);
        }
    }
    private void SpawnStar(Vector3 position)
    {
        foreach(Star star in stars)
        {
            if (star.gameObject.activeSelf == false)
            {
                star.gameObject.SetActive(true);
                star.transform.position = position;
                break;
            }
        }
    }
    IEnumerator ISpawnStarWithDelay(Vector3 spawnPos)
    {
        yield return new WaitForSeconds(1f);
        SpawnStar(spawnPos);
    }

    public void PelletEaten(Pellet pellet)
    {
        pellet.gameObject.SetActive(false);
        // Calc Star Buff Bonus 
        int finalPoint = pellet.points + (int)(pellet.points * curStarBuffRatio);
        SetScore(score + finalPoint);

        if (!HasRemainingPellets())
        {
            pacman.gameObject.SetActive(false);
            Invoke(nameof(NewRound), 3f);
        }
    }

    public void PowerPelletEaten(PowerPellet pellet)
    {
        for (int i = 0; i < ghosts.Length; i++) {
            ghosts[i].frightened.Enable(pellet.duration);
        }

        PelletEaten(pellet);
        CancelInvoke(nameof(ResetGhostMultiplier));
        Invoke(nameof(ResetGhostMultiplier), pellet.duration);
    }

    private bool HasRemainingPellets()
    {
        foreach (Transform pellet in pellets)
        {
            if (pellet.gameObject.activeSelf) {
                return true;
            }
        }

        return false;
    }

    private void ResetGhostMultiplier()
    {
        ghostMultiplier = 1;
    }


    private void UpdateStarBuff()
    {
        if (isStarBuffOn == false) return;
        curStarBuffRemainTime -= Time.deltaTime;
        if (curStarBuffRemainTime < 0)
        {
            ResetStarBuff();
        }
    }

    internal void ScoreBuff_Star(float ratio, float duration)
    {
        // Buff Override
        isStarBuffOn = true;
        curStarBuffRatio = ratio;
        curStarBuffRemainTime = duration;
        SetPelletOutlineEnabled(true);
    }

    internal void ResetStarBuff()
    {
        isStarBuffOn = false;
        curStarBuffRatio = 0;
        curStarBuffRemainTime = 0;
        SetPelletOutlineEnabled(false);
    }

    static readonly int OutlineEnabledId = Shader.PropertyToID("_OutlineEnabled");

    [SerializeField] private Material pelletOutlineMat; // 인스펙터에 넣기

    public void SetPelletOutlineEnabled(bool enabled)
    {
        if (!pelletOutlineMat) return;
        pelletOutlineMat.SetFloat(OutlineEnabledId, enabled ? 1f : 0f);
    }

    void MakeStarInstance()
    {
        for (int i = 0; i < MAX_SPAWNED_STAR; i++)
            stars.Add(Instantiate<GameObject>(starObject).GetComponent<Star>().Init());
    }
}

// #DATE#
using UnityEngine;
using System.Collections.Generic;

public class PlayerManager : MonoBehaviour
{
    public GameObject canvas;
    public bool gameOver = false;

    List<PlayerControl>[] players;
    #region Singelton Pattern
    private static PlayerManager playerManager;

    public static PlayerManager instance
    {
        get
        {
            if (!playerManager)
            {
                playerManager = FindObjectOfType(typeof(PlayerManager)) as PlayerManager;

                if (!playerManager)
                {
                    Debug.LogError("There needs to be one active BrickManager script on a GameObject in your scene.");
                }
                else
                {
                    playerManager.Init();
                }
            }

            return playerManager;
        }
    }
    #endregion


    public const float TIME_TO_WIN = 15f;
    public float timeBoxHold = 0f;
    PlayerTypes? boxOwnedBy = null;


    void Init()
    {
        players = new List<PlayerControl>[(int)PlayerTypes.COUNT];

        for (int i = 0; i < (int)PlayerTypes.COUNT; i++)
        {
            players[i] = new List<PlayerControl>();
        }
    }


    public void AddPlayer(PlayerControl player)
    {
        players[(int)player.playerType].Add(player);

        int realPlayer = Random.Range(0, players[(int)player.playerType].Count);

        for (int i = 0; i < players[(int)player.playerType].Count; i++)
        {
            if (i == realPlayer)
                players[(int)player.playerType][i].MakeRealPlayer();
            else
            {
                players[(int)player.playerType][i].MakeSlave();
            }
        }
    }


    public void ShowBoxForTeam(PlayerTypes type)
    {
        List<PlayerControl> current = players[(int)type];
        for (int i = 0; i < current.Count; i++)
        {
            current[i].ShowBox();
        }

        boxOwnedBy = type;
    }

    public void HideBoxForTeam(PlayerTypes type)
    {
        List<PlayerControl> current = players[(int)type];
        for (int i = 0; i < current.Count; i++)
        {
            current[i].HideBox();
        }

        boxOwnedBy = null;
    }


    void Update()
    {
        if (boxOwnedBy.HasValue)
        {
            if(!gameOver)
            {
                timeBoxHold -= Time.deltaTime;
            }
            else
            {
                timeBoxHold = 0;
            }
        }
        else
        {
            timeBoxHold = TIME_TO_WIN;
        }

        if (timeBoxHold < 0 && !gameOver)
        {
            gameOver = true;
            canvas.SetActive(true);
            // SET child active depending on which team has won
            canvas.transform.GetChild((int)boxOwnedBy.Value).gameObject.SetActive(true);
            canvas.GetComponent<AudioSource>().Play();

            for (int i = 0; i < (int)PlayerTypes.COUNT; i++)
            {
                List<PlayerControl> current = players[i];

                for (int j = 0; j < current.Count; j++)
                {
                    current[j].enabled = false;
                }
            }
        }

    }
}
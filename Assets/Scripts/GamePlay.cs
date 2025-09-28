using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

public class GamePlay : MonoBehaviour
{
    public Object mapBorder;
    public BackGroundMusic backGroundMusic;
    public int playerHealth;
    public bool isDisabled;
    public GamePlayCanvas gamePlayCanvas;
    private bool _hasCall;
    public int enemyCount;
    public int enemyTotal;
    public Object enemy;
    public Transform player;
    public int playerDamage;
    public Slider healthBar;
    public TextMeshProUGUI enemyText;
    public Vector3[] altPos;
    

    public void PlayAgain()
    {
        enemyTotal = 5 + (backGroundMusic.playerD.damageLevel + backGroundMusic.playerD.hpLevel) / 2;
        enemyCount = enemyTotal;
        isDisabled = false;
        foreach (Transform tran in transform)
        {
            Destroy(tran.gameObject);
        }
        for (int i = 0; i < enemyTotal; i++)
        {
            Object temp = Instantiate(enemy, new Vector3(-20f,0f,0f), Quaternion.identity);
            temp.GetComponent<Transform>().parent = transform;
        }
        player.position = Vector3.zero;
        Time.timeScale = 1;
        playerHealth = 100 + backGroundMusic.playerD.hpLevel * 20;
        _hasCall = false;
    }

    private void Update()
    {
        if (!_hasCall)
        {
            healthBar.value = playerHealth / (100f + backGroundMusic.playerD.hpLevel * 20);
            enemyText.text = enemyCount + "/" + enemyTotal;
            if (playerHealth <= 0)
            {
                backGroundMusic.PlaySound(backGroundMusic.lose);
                _hasCall = true;
                isDisabled = true;
                Time.timeScale = 0;
                gamePlayCanvas.losePanel.SetActive(true);
            } else if (enemyCount == 0)
            {
                _hasCall = true;
                isDisabled = true;
                backGroundMusic.PlaySound(backGroundMusic.win);
                Time.timeScale = 0;
                gamePlayCanvas.winPanel.SetActive(true);
                backGroundMusic.playerD.totalCoin += 40;
                SaveSystem.SaveData(backGroundMusic.playerD);
            }
        }
    }

    private void Start()
    {
        backGroundMusic = GameObject.FindGameObjectWithTag("BackGroundMusic").GetComponent<BackGroundMusic>();
        backGroundMusic.PlaySound(backGroundMusic.button);
        Instantiate(mapBorder, transform);
        enemyTotal = 5 + (backGroundMusic.playerD.damageLevel + backGroundMusic.playerD.hpLevel) / 2;
        enemyCount = enemyTotal;
        playerHealth = 100 + backGroundMusic.playerD.hpLevel * 20;
        playerDamage = 30 + backGroundMusic.playerD.damageLevel * 10;
        Time.timeScale = 1;
        for (int i = 0; i < enemyTotal; i++)
        {
            Object temp = Instantiate(enemy, altPos[i], Quaternion.identity);
            temp.GetComponent<Transform>().parent = transform;
        }
    }
}

using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    public GameObject settingsTab;
    public GameObject upgradeTab;
    public BackGroundMusic backGroundMusic;
    public Sprite[] levelSprites;     //0: empty           1: filled
    public Image[] levelImages;   //0 -> 4: HP            5 -> 9: Damage
    public TextMeshProUGUI totalCoin;
    public TextMeshProUGUI hpUpCost;
    public GameObject hpUpCostOb;
    public TextMeshProUGUI damageUpCost;
    public GameObject damageUpCostOb;
    public Button buyHpButton;
    public Button buyDamageButton;
    public Slider volumeSlider;
    
    void Start()
    {
        Time.timeScale = 1;
        buyDamageButton.onClick.AddListener(delegate {BuyButton(false);});
        buyHpButton.onClick.AddListener(delegate {BuyButton(true);});
        settingsTab.SetActive(false);
        upgradeTab.SetActive(false);
        backGroundMusic = GameObject.FindGameObjectWithTag("BackGroundMusic").GetComponent<BackGroundMusic>();
        volumeSlider.value = backGroundMusic.volume;
    }

    public void ChangeVolume()
    {
        backGroundMusic.volume = volumeSlider.value;
        backGroundMusic.audioSource.mute = volumeSlider.value == 0;
        backGroundMusic.isMuted = volumeSlider.value == 0;
        backGroundMusic.audioSource.volume = volumeSlider.value;
    }

    private void BuyButton(bool isHp)
    {
        backGroundMusic.PlaySound(backGroundMusic.button);
        if (isHp)
        {
            if (backGroundMusic.playerD.totalCoin >= (backGroundMusic.playerD.hpLevel + 1) * 100)
            {
                backGroundMusic.playerD.totalCoin -= (backGroundMusic.playerD.hpLevel + 1) * 100;
                backGroundMusic.playerD.hpLevel++;
            }
        }
        else
        {
            if (backGroundMusic.playerD.totalCoin >= (backGroundMusic.playerD.damageLevel + 1) * 100)
            {
                backGroundMusic.playerD.totalCoin -= (backGroundMusic.playerD.damageLevel + 1) * 100;
                backGroundMusic.playerD.damageLevel++;
            }
        }
        SaveSystem.SaveData(backGroundMusic.playerD);
        UpgradeButton();
    }

    public void LoadGamePlayButton()
    {
        SceneManager.LoadScene(1);
    }

    public void BackToMenu()
    {
        backGroundMusic.PlaySound(backGroundMusic.button);
        settingsTab.SetActive(false);
        upgradeTab.SetActive(false);
    }

    public void SettingsButton()
    {
        backGroundMusic.PlaySound(backGroundMusic.button);
        settingsTab.SetActive(true);
    }

    public void UpgradeButton()
    {
        upgradeTab.SetActive(true);
        if (backGroundMusic.playerD.totalCoin < (backGroundMusic.playerD.hpLevel + 1) * 100)
        {
            buyHpButton.interactable = false;
        }

        if (backGroundMusic.playerD.totalCoin < (backGroundMusic.playerD.damageLevel + 1) * 100)
        {
            buyDamageButton.interactable = false;
        }
        for (int i = 0; i < backGroundMusic.playerD.hpLevel; i++)
        {
            levelImages[i].sprite = levelSprites[1];
        }
        for (int i = 0; i < backGroundMusic.playerD.damageLevel; i++)
        {
            levelImages[i + 5].sprite = levelSprites[1];
        }
        totalCoin.text = backGroundMusic.playerD.totalCoin.ToString();
        hpUpCost.text = ((backGroundMusic.playerD.hpLevel + 1) * 100).ToString();
        damageUpCost.text = ((backGroundMusic.playerD.damageLevel + 1) * 100).ToString();
        if (backGroundMusic.playerD.damageLevel >= 5)
        {
            buyDamageButton.interactable = false;
            damageUpCostOb.SetActive(false);
        }

        if (backGroundMusic.playerD.hpLevel >= 5)
        {
            buyHpButton.interactable = false;
            hpUpCostOb.SetActive(false);
        }
    }
}

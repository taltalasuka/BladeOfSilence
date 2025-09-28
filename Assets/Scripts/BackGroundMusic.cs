using UnityEngine;

public class BackGroundMusic : MonoBehaviour
{
    public PlayerData playerD;
    public bool isMuted;
    public AudioSource audioSource;
    public float volume;
    public AudioClip win;
    public AudioClip lose;
    public AudioClip oof;
    public AudioClip hit;
    public AudioClip button;
    

    public void PlaySound(AudioClip sound)
    {
        if (!isMuted)
        {
            audioSource.PlayOneShot(sound, volume);
        }
    }
    private void Awake()
    {
        Application.targetFrameRate = 120;
        GameObject[] goj = GameObject.FindGameObjectsWithTag("BackGroundMusic");
        if (goj.Length > 1)
        {
            Destroy(gameObject);
        }
        else
        {
            DontDestroyOnLoad(gameObject);
        }
        if (!SaveSystem.IsExists())
        {
            PlayerData temp = new PlayerData(0, 0,0);
            SaveSystem.SaveData(temp);
        }
        playerD = SaveSystem.LoadData();
        audioSource = GetComponent<AudioSource>();
        volume = 0.7f;
    }
}
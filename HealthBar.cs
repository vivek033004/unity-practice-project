using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HealthBar : MonoBehaviour
{
    public Slider healthSlider;
    public TMP_Text healthBarText;

    Damageable playerDamageable;
    private void Awake()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null)
        {
            Debug.Log("NO player found in the scence. Make sure it has tag 'player'");
        }
        playerDamageable = player.GetComponent<Damageable>();
    }
    void Start()
    {
        
        
        healthSlider.value =CalculateSliderPercetage(playerDamageable.Health, playerDamageable.MaxHealth);
        healthBarText.text ="HP " + playerDamageable.Health +" / "+playerDamageable.MaxHealth;
    }


    private void OnEnable()
    {
        playerDamageable.healthChanged.AddListener(OnPlayerHaelthChanged);
    }
    private void OnDisable()
    {
        playerDamageable.healthChanged.RemoveListener(OnPlayerHaelthChanged);
    }

    private float CalculateSliderPercetage( float currentHealth,float maxHealth)
    {
        return currentHealth / maxHealth;
    }

    
   private void OnPlayerHaelthChanged(int newHealth, int maxHealth)
    {
        healthSlider.value =CalculateSliderPercetage(newHealth, maxHealth);
        healthBarText.text ="HP " + newHealth +" / "+maxHealth;
    }
}

using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.InputSystem;


public class UIManager : MonoBehaviour
{
    public GameObject damageTextprefab;
    public GameObject healthTextprefeb;
    public Canvas gameCanvas;
    private void Awake()
    {
        gameCanvas =FindObjectOfType<Canvas>();
       
    }
    private void OnEnable()
    {
         CharacterEvents.characterDamaged += CharacterTookDamage;
        CharacterEvents.characterHealed += CharacterHealed;
    }
    private void OnDisable()
    {
         CharacterEvents.characterDamaged -= CharacterTookDamage;
        CharacterEvents.characterHealed -= CharacterHealed;
    }
    public void CharacterTookDamage( GameObject character,int damageReceived)
    {
        Vector3 spawnPosition = Camera.main.WorldToScreenPoint(character.transform.position);
        TMP_Text tMPText = Instantiate(damageTextprefab,spawnPosition,Quaternion.identity,gameCanvas.transform).GetComponent<TMP_Text>();

        tMPText.text = damageReceived.ToString();

    }
     public void CharacterHealed(GameObject character,int healthRestored)
    {
         Vector3 spawnPosition = Camera.main.WorldToScreenPoint(character.transform.position);
        // Use the dedicated heal/health text prefab so it can have a green color
        TMP_Text tMPText = Instantiate(healthTextprefeb,spawnPosition,Quaternion.identity,gameCanvas.transform).GetComponent<TMP_Text>();

        tMPText.text = healthRestored.ToString();
    }
        public void OnExitGame(InputAction.CallbackContext context)
    {
        if(context.started)
        {

            #if(UNITY_EDITOR || DEVELOPMENT_BUILD)
            

            Debug.Log(this.name +" : "+this.GetType() +":"+System.Reflection.MethodBase.GetCurrentMethod().Name);
            #endif

            #if(UNITY_EDITOR)
            UnityEditor.EditorApplication.isPlaying = false;
            #elif(UNITY_STANDALONE)
                Application.Quit(); 
            #elif(UNITY_WEBGL)
            ScaneManager.LoadScene("QuitScena");
            #endif
        } 
    }
}

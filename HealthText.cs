using UnityEngine;
using UnityEngine.UI;
using TMPro;


public class HealthText : MonoBehaviour
{
   public Vector3 moveSpeed =new Vector3(0,80,0);
    public float timeToFade =2f;
   RectTransform textTransform;
   TextMeshProUGUI textMeshPro;
   private float timeELapsed =0f;
   private Color stratColor;
   private void Awake()
    {
        textTransform = GetComponent<RectTransform>();
         textMeshPro = GetComponent<TextMeshProUGUI>();
         stratColor = textMeshPro.color;
    
    }
   private void Update()
    {
        textTransform.position +=moveSpeed * Time.deltaTime;
        timeELapsed += Time.deltaTime;

        if (timeELapsed < timeToFade)

        {
            float fadeAlpha = stratColor.a * (1-(timeELapsed/timeToFade));
            // Use the original RGB color of the text and only fade the alpha
            textMeshPro.color = new Color(stratColor.r, stratColor.g, stratColor.b, fadeAlpha);
        }
        else
        {
            Destroy(gameObject);
        }
    }
}

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using tryingAgain;


public class CardDisplay : MonoBehaviour{
    public Card cardData;
    public Image cardImage;
    public Image backgroundCardImage;
    public TMP_Text nameText;
    public TMP_Text healthText;
    public TMP_Text damageText;
    public Image[] typeImages;

    private UnityEngine.Color[] cardColors =
    {
        UnityEngine.Color.red,                         // Fire
        new UnityEngine.Color(0.8f, 0.52f, 0.24f),     // Earth
        UnityEngine.Color.blue,                        // Water
        new UnityEngine.Color(0.23f,0.06f,0.21f),      // Dark
        UnityEngine.Color.yellow,                      // Light
        UnityEngine.Color.cyan                         // Air
    };

    private UnityEngine.Color[] typeColors =
    {
        UnityEngine.Color.red,                         // Fire
        new UnityEngine.Color(0.8f, 0.52f, 0.24f),     // Earth
        UnityEngine.Color.blue,                        // Water
        new UnityEngine.Color(0.47f,0f,0.4f),      // Dark
        UnityEngine.Color.yellow,                      // Light
        UnityEngine.Color.cyan                         // Air
    };

    void Start(){
        UpdateCardDisplay();
    }

    public void UpdateCardDisplay(){

        //Update the main card image color based on the first card type
        backgroundCardImage.color = cardColors[(int)cardData.cardType[0]];

        nameText.text = cardData.cardName;
        healthText.text = cardData.health.ToString();
        damageText.text = $"{cardData.damageMin} - {cardData.damageMax}";

        //Update type images
        for(int i = 0; i < typeImages.Length; i++)
        {
            if(i < cardData.cardType.Count)
            {
                typeImages[i].gameObject.SetActive(true);
                typeImages[i].color = typeColors[(int)cardData.cardType[i]];
            } else
            {
                typeImages[i].gameObject.SetActive(false);
            }
        }
    }
}
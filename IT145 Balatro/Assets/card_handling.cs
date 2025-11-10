using System.Drawing;
using System.Numerics;
using System.Runtime.InteropServices;
using System.Collections.Generic;
using UnityEngine;
using System.Net.Security;
using System.ComponentModel;
using System.Diagnostics;
using System;


public class card_handling : MonoBehaviour
{
    // Array to hold GameObjects (like cards in your hand)
    List<GameObject> cards = new List<GameObject>();
    List<String> hand = new List<String>();
    List<String> deck = new List<String>();
     List<placeHolders> cardScript = new List<placeHolders>();

    public Sprite sprite;

    public int placeHolderAmount;


    SpriteRenderer spriterender;


    void initalizeDeck()
    {
        //Debug.Write("deck initialized");
    }

    // Start is called once before the first frame update
    void Start()
    {
        initalizeDeck();
        for (int i = 0; i < placeHolderAmount; i++){
            cards.Add(GameObject.Find("placeholder" + i));
        }
    }



    // Update is called once per frame
    void Update()
    {
        for (int i = 0; i < placeHolderAmount; i++)
        {
            spriterender = cards[i].gameObject.GetComponent<SpriteRenderer>();
            cardScript.Add(cards[i].gameObject.GetComponent<placeHolders>());
            //if it is a ace or face card
           /*
            sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/sprites/cards/" + cardScript[i].suite + "/" + cardScript[i].suite + cardScript[i].value);
            spriterender.sprite = sprite;
            */
            
            switch (cardScript[i].value)
            {


                //if its a ace
                case 1:
                    spriterender.color = UnityEngine.Color.yellow;
                    break;

                //if its a jack
                case 10:
                spriterender.color = UnityEngine.Color.purple;

                    break;
                //if its a ueen
                case 11:
                spriterender.color = UnityEngine.Color.orange;

                    break;
                //if its a king 
                case 12:
                spriterender.color = UnityEngine.Color.blue;

                    break;

                default:
                    spriterender.color = UnityEngine.Color.red;
                    break;
                

            }
            
            


        }
        
        

    }
}
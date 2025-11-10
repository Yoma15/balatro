using System.Drawing;
using System.Numerics;
using System.Runtime.InteropServices;
using System.Collections.Generic;
using UnityEngine;

public class card_handling : MonoBehaviour
{
    // Array to hold GameObjects (like cards in your hand)
    List<GameObject> cards = new List<GameObject>();
    public int placeHolderAmount;

    SpriteRenderer spriterender;



    // Start is called once before the first frame update
    void Start()
    {
        // Example: activate the first card in the array
        for (int i = 0; i < placeHolderAmount; i++){
            cards.Add(GameObject.Find("placeholder" + i));
        }
    }

    // Update is called once per frame
    void Update()
    {
        for (int i = 0; i < placeHolderAmount; i++){
            spriterender = cards[i].gameObject.GetComponent<SpriteRenderer>();
            spriterender.color = UnityEngine.Color.red;

        }
    }
}
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Passed : MonoBehaviour
{
    public Logic logic;
    // Start is called before the first frame update
    void Start() {
        logic = GameObject.FindGameObjectWithTag("Logic").GetComponent<Logic>(); //it's like the drag a nd drop but in code and with tags
    }

    // Update is called once per frame
    void Update() {
        
    }

    private void OnTriggerEnter2D(Collider2D collision) { //when the hitbox is touched
        logic.addScore(2);
    }
}

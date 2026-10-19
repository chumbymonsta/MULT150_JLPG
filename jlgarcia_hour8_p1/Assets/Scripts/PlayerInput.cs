using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerInput : MonoBehaviour
{
    void Start()
    {

    }

    void Update()
    {
        // Reading in User Input
        float hVal = Input.GetAxis("Horizontal");
        float vVal = Input.GetAxis("Vertical");

        if (hVal != 0)
            print("Horizontal movement selected: " + hVal);

        if (vVal != 0)
            print("Vertical movement selected: " + vVal);

        // Reading in Specific Key Presses
        if (Input.GetKey(KeyCode.M))
            print("The 'M' key is pressed down");

        if (Input.GetKeyDown(KeyCode.O))
            print("The 'O' key was pressed");
    }
}
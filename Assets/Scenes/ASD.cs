using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ASD : MonoBehaviour
{
    public GameObject dpseld;
    // Start is called before the first frame update
    void Start()
    {
        dpseld.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if(Player.clear == 4)
        {
            dpseld.SetActive(true);
        }
    }
}

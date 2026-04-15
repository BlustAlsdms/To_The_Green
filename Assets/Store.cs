using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class Store : MonoBehaviour
{
    public Player player;
    public Button button;
    public int code;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        button.onClick.AddListener(tlfgod);
    }
    void tlfgod()
    {
        //기본
        if(code == 0)
        {
            if(Player.Money >= 0)
            {
                Player.UP = 1;
            }
            
        }
        //무난한
        if(code == 1)
        {
            if(Player.Money >= 5000)
            {
                Player.Money -= 5000;
                Player.UP = 2;
            }
            
        }
        //기본적인
        else if(code == 2)
        {
            if(Player.Money >= 7000)
            {
                Player.Money -= 7000;
                Player.UP = 3;
            }
        }
        //강력한
        else if(code == 3)
        {
            if(Player.Money >= 12000)
            {
                Player.Money -= 12000;
                Player.UP = 4;
            }
        }
        //엄청난
        else if(code == 4)
        {
            if(Player.Money >= 18000)
            {
                Player.Money -= 18000;
                Player.UP = 5;
            }
        }
        //사막 바퀴
        else if(code == 5)
        {
            if(Player.Money >= 1500 && Player.sand_wheel == false)
            {
                Player.Money -= 1500;
                Player.sand_wheel = true;
            }
        }
        //산악
        else if(code == 6)
        {
            if(Player.Money >= 6000 && Player.mountain_wheel == false)
            {
                Player.Money-= 6000;
                Player.mountain_wheel = true;
            }
        }
        //도심
        else if(code == 7)
        {
            if(Player.Money >= 10000 && Player.city_wheel == false)
            {
                Player.Money-= 10000;
                Player.city_wheel = true;
            }
        }

    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class Movebutton : MonoBehaviour
{

    public int code;
    public Button button;
    //엔딩버튼
    public Player cur;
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
        if(code == 1)
        {
            //시작화면으로 가기
           SceneManager.LoadScene("Game Start Screen");
        }
        else if(code == 2)
        {

        }
        else if(code == 3)
        {
            //게임 스테이지에 가기
            SceneManager.LoadScene("스테이지");            
        }
        else if(code == 4)
        {
            //사막 네임드에 가기
            SceneManager.LoadScene("sand race screen");              
        }
        else if(code == 5)
        {
            if(Player.clear ==  2)
            {
                //산악 네임드에 가기
                SceneManager.LoadScene("mountain race screen");    
            }
        }
        else if(code == 6)
        {   
            if(Player.clear == 3)
            {
                //도심 네임드에 가기
                SceneManager.LoadScene("City race screen"); 
            }           
        }
        else if(code == 7)
        {
            //상점으로 가기
            SceneManager.LoadScene("Store");              
        }
        else if(code == 8)
        {
            //바퀴상점으로 가기
            SceneManager.LoadScene("바퀴Store");              
        }
        else if(code == 9)
        {
            //엔딩으로 가기
            SceneManager.LoadScene("엔딩");              
        }
        else if(code == 10)
        {
            //도움말으로 가기
            SceneManager.LoadScene("게임 방법");              
        }
    }
}

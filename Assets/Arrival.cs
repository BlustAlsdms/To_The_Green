using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine;

public class Arrival : MonoBehaviour
{
    public int Ranking = 1;
    public Text RankingText;

    //상점 가기
    public GameObject TKDWJA;
    // 스테이지 선택
    public GameObject tmxpdlw; 

    public int Rankingplayer;

    public Player player; //플레이어

    public rjfl time; //시간 제한

    //어느 스테이지인지 구분하는 변수
    public int code;



    // Start is called before the first frame update
    void Start()
    {
        Ranking = 1;
        
    }

    // Update is called once per frame
    void Update()
    {
        TKDWJA.SetActive(player.end_game);
        tmxpdlw.SetActive(player.end_game);
        if(time.timeover ==  true)
        {
            RankingText.text = ("리타이어");
        }
    }
    public void OnTriggerEnter2D(Collider2D collision)
    {
        //왈매 세력이 도착지점에 도달시 순위가 강등됨
        if(collision.gameObject.tag == "word" ||collision.gameObject.tag == "BOSS" )
        {
            Ranking += 1;
        }
        //만약 플레이어가 도달시 순위를 매기고 반복 금지용으로 end 변수를 진실로 바꿈
        else if(collision.gameObject.tag == "Player" && time.timeover == false)
        {
            RankingText.text = (Ranking.ToString() + "등");
            Rankingplayer = Ranking;
            if(Rankingplayer == 1)
            {
                Player.Money += 2000;
                if(code == 1)
                {
                    Player.clear = 2;
                }
                else if(code == 2)
                {
                    Player.clear = 3;
                }
                else if(code == 3)
                {
                    Player.clear = 4;
                }
            }
            else if(Rankingplayer == 2)
            {
                Player.Money += 1000;
            }
            else if(Rankingplayer == 3)
            {
                Player.Money += 500;
            }          
        }
        
    }
    
}

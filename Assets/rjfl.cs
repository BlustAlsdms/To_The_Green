using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class rjfl : MonoBehaviour
{
    public Player car;
    public GameObject ehckr;
    public Text distance;
    public float length;

    public Text TextTime;
    public float time = 30f;

    public bool timeover;  //시간이 끝인걸 알리는 변수

    // Start is called before the first frame update
    void Start()
    {
        timeover = false;   //처음부터 타임아웃은 아님
    }

    // Update is called once per frame
    void Update()
    {
        if(time >= 0)
        {
            time -= Time.deltaTime; //타이머가 0이상이면 지속적으로 감소
        }
        
        TextTime.text = "남은 시간: " + time.ToString("F2") +"초";  //제한 시간 텍스트에 표시함

        length = this.ehckr.transform.position.y 
        - this.car.transform.position.y;            //플레이어와 도착선의 y좌표를 계산함

        distance.text = "남은 거리: " + length.ToString("F2") + "M"; //도착선과 플레이어의 거리텍스트에 표시함

        if(length < 0)
        {
            distance.text = "골인!!";       // 0 이하일때 골인판정
        }
        if(time <= 0)               //시간이 0 이하일때
        {
            if(car.end_game == false)       //만약 게임끝나지 않았다면
            {
                TextTime.text = "시간 끝";
                car.end_game = true;
                car.stop = true;
                timeover = true;
            }
        }

    }
}

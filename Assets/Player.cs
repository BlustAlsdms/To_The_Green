using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
public class Player : MonoBehaviour
{
    public float maxSpeed; // 차량 최대 속도

    public float Limit; // 현재 속도 한계치

    public float RKTHREH; //가속도

    public float M; //차량 최대 속도 임시 변수
    public float cutSpeed = 1f; // 차량 현재 속도

    public float sideSpeed;// 차량 옆 속도

    public bool overspeed;//속도 초과 상태를 알려주는 변수


    public static bool sand_wheel = false; //모래 바퀴 있는지 여부 판단
    public static bool mountain_wheel = false; // 산악 바퀴 있는지 여부 판단
    public static bool city_wheel = false; // 도심 바퀴 있는지 여부 판단


    public static int clear = 1;// 클리어율

    public static int UP = 1; //현재 업그레이드 수치

    public bool end_game; //게임 종료 여부

    public bool stop; //차량 정지

    public static float Money = 0; //소지한 돈

    public int PlayerCode; // 플레이어인지 구분하게 하는 변수

    public Text SpeedText;

    public Text MoneyText;

    public Text UPText;

    // Start is called before the first frame update
    void Start()
    {
        overspeed = false;
        end_game = false;
        M = maxSpeed;
    }

    // Update is called once per frame
    void Update()
    {
        if(stop == false)
        {
            float horizontalInput = Input.GetAxis("Horizontal");
            //플레이어 일떄
            if(PlayerCode == 1)
            {
                //앞으로 갈때 전방 이속 상승
                if(Input.GetKey(KeyCode.UpArrow))
                {
                    if(overspeed == false)
                    {
                        cutSpeed += Time.deltaTime * RKTHREH;
                    }
                }
                //뒤로 갈때 전방 이속 감소
                else if(Input.GetKey(KeyCode.DownArrow))
                {
                    cutSpeed -= Time.deltaTime * 2;
                }
                //그냥 있으면 전방 이속 조금 감소
                else
                {
                    cutSpeed -= Time.deltaTime;
                }

                MoneyText.text = ("소지금: " + Money.ToString() + "만원");
                SpeedText.text = ("현재 속도: " + Mathf.FloorToInt(cutSpeed).ToString() + "km/h");
                UPText.text = ("엔진 레벨 : " + UP.ToString());   
            }
            //AI일때
            else if(PlayerCode != 1)
            {
                if(overspeed == false)
                {
                    cutSpeed += Time.deltaTime * RKTHREH;
                }
            }

            //최대 속도 제한
            if(maxSpeed < cutSpeed)
            {
                cutSpeed -= Time.deltaTime;
                overspeed = true;
            }
            else if(maxSpeed >= cutSpeed)
            {
                overspeed = false;
            }
            //최소 속도 제한
            if(cutSpeed < 1f)
            {
                cutSpeed = 1f;
            }
            //한계 속도 제한
            if(Limit < cutSpeed)
            {
                cutSpeed = Limit;
            }        
            // X축과 Y축으로 움직이기
            if(PlayerCode == 1)
            {
                Vector3 movement = new Vector3(cutSpeed , (horizontalInput * -sideSpeed), 0)  * Time.deltaTime;
                transform.Translate(movement);
            }
            else if(PlayerCode != 1)
            {
                Vector3 movement2 = new Vector3(cutSpeed , 0, 0)  * Time.deltaTime;
                transform.Translate(movement2);
            }    
        }

        //업그레이드 수치를 보고 차량 스탯 바꿈
        //초보
        if(UP == 1 && PlayerCode == 1)
        {
            maxSpeed = 12;
            Limit = 30;
            sideSpeed = 4;
            RKTHREH = 2;
        }
        //무난한
        else if(UP == 2 && PlayerCode == 1)
        {
            maxSpeed = 14;
            Limit = 35;
            sideSpeed = 5;
            RKTHREH = 2.2f;
        }
        //기본적인
        else if(UP == 3 && PlayerCode == 1)
        {
            maxSpeed = 16;
            Limit = 40;
            sideSpeed = 5;
            RKTHREH = 2.3f;
        }
        //강력한
        else if(UP == 4 && PlayerCode == 1)
        {
            maxSpeed = 18;
            Limit = 45;
            sideSpeed = 6;
            RKTHREH = 2.4f;
        }
        //엄청난
        else if(UP == 5 && PlayerCode == 1)
        {
            maxSpeed = 20;
            Limit = 50;
            sideSpeed = 7;
            RKTHREH = 3;
        }
        //사막 왈매
        else if(PlayerCode == 2)
        {
            maxSpeed = 15;
            Limit = 30;
            sideSpeed = 5;
            RKTHREH = 2.1f;
        } 
        //사막 정예 왈매
        else if(PlayerCode == 3)
        {
            maxSpeed = 17;
            Limit = 50;
            sideSpeed = 5;
            RKTHREH = 2.2f;
        } 
        //산악 왈매
        else if(PlayerCode == 4)
        {
            maxSpeed = 20;
            Limit = 60;
            sideSpeed = 5;
            RKTHREH = 2.3f;
        }
        //산악 정예 왈매
        else if(PlayerCode == 5)
        {
            maxSpeed = 23;
            Limit = 60;
            sideSpeed = 5;
            RKTHREH = 2.4f;
        }
        //도심 왈매
        else if(PlayerCode == 6)
        {
            maxSpeed = 25;
            Limit = 60;
            sideSpeed = 5;
            RKTHREH = 2.5f;
        }
        //도심 정예 왈매
        else if(PlayerCode == 7)
        {
            maxSpeed = 27;
            Limit = 60;
            sideSpeed = 5;
            RKTHREH = 2.7f;
        }
        //도심 왈매의 우두머리
        else if(PlayerCode == 8)
        {
            maxSpeed = 43;
            Limit = 100;
            sideSpeed = 7;
            RKTHREH = 3.6f;
        }  
        //엔딩 전용 속도 
        else if(PlayerCode == 9)
        {
            maxSpeed = 10;
            Limit = 10;
            sideSpeed = 7;
            RKTHREH = 1f;
        }                       
    }

    public void OnTriggerEnter2D(Collider2D collision)
    {           
        //만약 앞을 접촉하면
        if(collision.gameObject.tag == "front")
        {
            //현재 속도 증가
            cutSpeed += 5f;
        }
        //만약 뒤를 접촉하면
        if(collision.gameObject.tag == "Back")
        {
            //현재 속도 감소
            cutSpeed -= 10f;
        }
        //가속 발판 밞을시
        if(collision.gameObject.tag == "Acceleration effect")
        {
            //현재 속도 증가
            cutSpeed += 2f;
        }
        //산악 전용 가속 발판 밟을 시
        if(collision.gameObject.tag == "SAcceleration effect")
        {
            //현재 속도 증가
            cutSpeed += 5f;
        }
        //차선 접촉시 최대 속도 감소
        if(collision.gameObject.tag == "car line")
        {
            //최대 속도 감소
            cutSpeed -= 0.2f;

        }
        //장애물 접촉 시
        if(collision.gameObject.tag == "Obstacle")
        {
            //최대 속도 감소
            cutSpeed -= 3f;
            //접촉한 장애물이 사라짐
            Destroy(collision.gameObject);

        }
        //안 좋은 모래 접촉시
        if(collision.gameObject.tag == "bad sand")
        {
            if(PlayerCode == 1 && sand_wheel == true)
            {

            }
            //만약 모래 바퀴를 미장착시
            else 
            {
                if(collision.gameObject.tag != "BOSS")
                {
                    cutSpeed -= 3f;
                    //최대 속도 감소
                    maxSpeed = 6f;
                    Invoke("step_line_off",1f);  
                }

            }
        }
        //안 좋은 도로
        if(collision.gameObject.tag == "bad Road")
        {
            
            if(PlayerCode == 1 && city_wheel == true)
            {

            }
            //만약 도심 바퀴를 미장착시
            else
            {
                if(collision.gameObject.tag != "BOSS")
                {
                    cutSpeed -= 10f;
                    //최대 속도 감소
                    maxSpeed = 3f;
                    Invoke("step_line_off",3f);                    
                }

            }
        }

        //안 좋은 돌길
        if(collision.gameObject.tag == "bad ston")
        {
            
            if(PlayerCode == 1 && mountain_wheel == true)
            {

            }
            //만약 산악 바퀴를 미장착시
            else
            {
                if(collision.gameObject.tag != "BOSS")
                {
                    cutSpeed -= 7f;
                    //최대 속도 감소
                    maxSpeed = 4f;
                    Invoke("step_line_off",2f);                    
                }
            }
        }
        //도착 선 접촉시
        if(collision.gameObject.tag == "Arrival" )
        {
            //2초후 경기 종료 상태 됨
            maxSpeed = 0f;
            end_game = true;
            Invoke("End_Game",0.2f);
        }
        //가속 아이템 접촉시
        if(collision.gameObject.tag == "Acceleration item")
        {
            maxSpeed += 2f;
            cutSpeed += 2f;
            Destroy(collision.gameObject);
            Invoke("step_line_off",0.5f);
        }
        //메가 가속 아이템 접촉시
        if(collision.gameObject.tag == "Mega acceleration item")
        {
            maxSpeed += 5f;
            cutSpeed += 5f;
            Destroy(collision.gameObject);
            Invoke("step_line_off",0.5f);
        } 
    }
    //최대 속도 수치 원상 복구
    public void step_line_off()
    {
        maxSpeed = M;
    }
    public void End_Game()
    {
        stop = true;
    }

}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Sponge_system : MonoBehaviour
{
    public int code;//화폐 종류 코드

    public Player player;//플레이어
    public int Route; //어떤 수가 나와야 삭제가 안되는지 알려주는 변수

    // Start is called before the first frame update
    void Start()
    {
        Route = Random.Range(0,2);
        if(Route == 1)
        {
            Destroy(gameObject);  
        }
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.tag == "Player")
        {
            if(code == 1)
            {
                Player.Money += 100;
                Destroy(gameObject);
            }
            else if(code == 2)
            {
                Player.Money += 500;
                Destroy(gameObject);
            }
            else if(code == 3)
            {
                Player.Money += 1000;
                Destroy(gameObject);
            }
        }
    }
}

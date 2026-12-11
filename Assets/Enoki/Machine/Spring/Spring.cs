using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.UIElements;
using System.Collections.Generic;
public class Spring : MachineParts
{
    Vector3 MyPosition;
    bool Hold = false;
    [SerializeField] float DefaultForce = 8;
    float Charge = 0;

    GameObject Anchor;

    List<GameObject> Balls = new List<GameObject>();

    Vector2 AnchorPos()
    {
        return transform.Find("Anchor").gameObject.transform.position;
    }

    void FixedUpdate(){
        if (GetNumber() != StageData().RoomNumber) return;
        if (!Input.Space && Hold) {
            Hold = false;
            if (Charge > 0) Shotball();
            Charge = 0;
        }else if (Input.Space) { 
            Charge += 0.04f; if (Charge > 1) Charge = 1;
            Hold = true;
        }
        
    }

    void Shotball()
    {//アンカーの座標と自身の座標との距離を計算し、発射するベクトルと力を決定する
        Vector2 Force = (AnchorPos() - (Vector2)transform.position * (DefaultForce * Charge));
        foreach(var ball in Balls)
        {
            ball.GetComponent<Rigidbody2D>().AddForce(Force, ForceMode2D.Impulse);
        }

    }




    private void OnTriggerEnter2D(Collider2D col)
    {
        if(col.gameObject.tag=="Player"|| col.gameObject.tag == "PlayerSub")
        {
            Balls.Add(col.gameObject);
        }
    }
    private void OnTriggerExit2D(Collider2D col)
    {
        if (col.gameObject.tag == "Player" || col.gameObject.tag == "PlayerSub")
        {
            Balls.Remove(col.gameObject);
        }
    }
}

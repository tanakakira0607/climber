using UnityEngine;
using System.Collections;
public class NextHole_Exit : MachineParts
{
    GameObject ForWarpPos;
    [SerializeField] Vector2 ShotVector;
    [SerializeField] float Delay;
    private void Start()
    {
        ForWarpPos = transform.Find("Exit_WarpPos").gameObject;
    }
    void OnTriggerEnter2D(Collider2D col)
    {
        GameObject Hit = col.gameObject;
        if (Hit.tag != "Player") return;
        Hit.GetComponent<Ball>().arrival(gameObject.transform.position);
        StartCoroutine(DelayShot(Hit));
        
    }
    IEnumerator DelayShot(GameObject Hit)
    {
        StageData().ResetCamera(StageData().RoomNumber);
        yield return new WaitForSeconds(Delay);
        Hit.layer = LayerMask.NameToLayer("Front");
        Hit.transform.position = ForWarpPos.transform.position;
        Hit.GetComponent<Rigidbody2D>().linearVelocity = ShotVector;
        Camera_C().CameraSpeed = 1;
        yield return new WaitForSeconds(0.6f);
        P_GetMachineC().CloseNextGate();
        GetMachine_Current().StartStage();
    }
}
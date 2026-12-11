using UnityEngine;
using System.Collections;
public class NextHole : MachineParts
{
    GameObject ForWarpPos;//ボールが向かう座標を取得する
    GameObject ForBallGoPos;//ボールが背景で移動開始する地点
    [SerializeField] int NextNum = 1;
    [SerializeField] float Delay = 3f;
    [SerializeField] float waitTime = 3f;//どのくらい時間をかけて移動するか
    private void Start()
    { 
        ForWarpPos = transform.Find("Enter_Pos").gameObject;
        ForBallGoPos = transform.Find("Next_Anchor")?.gameObject ?? transform.Find("End_Anchor").gameObject;
        
    }
    private void OnTriggerEnter2D(Collider2D col)
    {
        GameObject Hit = col.gameObject;
        if (Hit.tag != "Player") return;
        Hit.layer = LayerMask.NameToLayer("Back_Rail");
        Hit.GetComponent<Ball>().arrival(gameObject.transform.position);
        foreach(Enemy enemy in FindEnemys()) enemy.Enemy_Clear();
        StageData().StageChange(NextNum);
        Camera_C().FollowPlayerMode = true;
        Camera_C().CameraSpeed = 0.3f;
        StartCoroutine(DelayGo(Hit));

    }
    IEnumerator DelayGo(GameObject Hit)
    {
        yield return new WaitForSeconds(Delay);
        Hit.GetComponent<Ball>().ChangeTargetPos(ForBallGoPos.transform.position, ForWarpPos.transform.position, waitTime);//接続点または出口の座標を移動先に設定する

        Camera_C().CameraSpeed = 1;
    }
}

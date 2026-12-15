using UnityEngine;

public class Machine_IMG : MonoBehaviour{
    [Header("このオブジェクトはシーンビューで表示するためだけにあるます")]
    [SerializeField] int i;
    private void Start()
    {
        Destroy(gameObject);
    }
}

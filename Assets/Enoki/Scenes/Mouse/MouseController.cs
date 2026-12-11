using UnityEngine;
using UnityEngine.InputSystem;

public class MouseController : MonoBehaviour
{
    void Start(){
        //Cursor.visible = false;
    }
    private void Update(){
        transform.position = Mouse.current.position.ReadValue();
    }
}

using UnityEngine;
using UnityEngine.InputSystem;
public class Mouse_IMG : MonoBehaviour
{
    [Header("マウスを離してる時とクリックしたときの画像を入れる")]
    [SerializeField]Sprite Normal;
    [SerializeField] Sprite Clicked;
    [SerializeField]SpriteRenderer R;

    private void Update()
    {
        if (Mouse.current.leftButton.isPressed) R.sprite = Clicked;
        else R.sprite = Normal;
    }
}

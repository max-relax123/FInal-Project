using UnityEngine;

public class PlayerRotateX : MonoBehaviour
{
    private float mouseX;
    private float sensativity = 0.7f;
    private void Update()
    {
        mouseX = Input.GetAxis("Mouse X");
        if (mouseX != 0)
        {
            transform.Rotate(0, mouseX * sensativity, 0);
        }
    }
}

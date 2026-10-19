
using UnityEngine;

public class CameraControl : MonoBehaviour
{
    void Update()
    {
        float mouseX = Input.GetAxis("Mouse X");
        float mouseY = Input.GetAxis("Mouse Y");

        transform.Translate(mouseX, mouseY, 0f);
    }
}

using UnityEngine;

public class PlayerController : MonoBehaviour

{
    public float moveSpeed = 5f;
    public float turnSpeed = 200f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    void OnGUI()
    {
        Color oldColor = GUI.color;
        GUI.color = Color.green;
        float centerX = Screen.width / 2f;
        float centerY = Screen.height / 2f;
        float length = 12f;
        float thickness = 2f;
        // Horizontal line
        GUI.DrawTexture(new Rect(centerX - length, centerY - thickness / 2, length * 2, thickness), Texture2D.whiteTexture);
        // Vertical line
        GUI.DrawTexture(new Rect(centerX - thickness / 2, centerY - length, thickness, length * 2), Texture2D.whiteTexture);
        GUI.color = oldColor;
    }
    // Update is called once per frame
    void Update()
    {
        float moveX = Input.GetAxis("Horizontal");
        float moveZ = Input.GetAxis("Vertical");
        Vector3 move = (transform.right * moveX + transform.forward * moveZ) * moveSpeed * Time.deltaTime;
        transform.position += move;

        float mouseX = Input.GetAxis("Mouse X");
        transform.Rotate(0, mouseX * turnSpeed * Time.deltaTime, 0);
        float mouseY = Input.GetAxis("Mouse Y");
        Camera.main.transform.Rotate(-mouseY * turnSpeed * Time.deltaTime, 0, 0);
    }
}

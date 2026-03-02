using UnityEngine;

public class HeadRotation : MonoBehaviour
{
    [SerializeField] private float sensitivitasMouse = 100f;
    private float headPitch = 0f;
    private float mouseY;

    private void Update()
    {
        mouseY = Input.GetAxis("Mouse Y") * sensitivitasMouse * Time.deltaTime;

        headPitch -= mouseY;

        headPitch = Mathf.Clamp(headPitch, -55, 90);

        transform.localRotation = Quaternion.Euler(headPitch, 0f, 0f);
    }
}

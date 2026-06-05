using UnityEngine;
using DG.Tweening;

public class PlayerCam : MonoBehaviour
{
    public float sensX = 100f; // Valor inicial de la sensibilidad en el eje X
    public float sensY = 100f; // Valor inicial de la sensibilidad en el eje Y

    public Transform orientation;
    public Transform camHolder;

    private float xRotation;
    private float yRotation;

    private void Start()
    {
        // Cargar los valores guardados o usar valores predeterminados
        sensX = PlayerPrefs.GetFloat("SensX", 100f); // Valor por defecto 100f
        sensY = PlayerPrefs.GetFloat("SensY", 100f); // Valor por defecto 100f

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void Update()
    {
        // Obtener la entrada del ratón
        float mouseX = Input.GetAxisRaw("Mouse X") * Time.deltaTime * sensX;
        float mouseY = Input.GetAxisRaw("Mouse Y") * Time.deltaTime * sensY;

        yRotation += mouseX;
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        // Rotar la cámara y la orientación
        camHolder.rotation = Quaternion.Euler(xRotation, yRotation, 0);
        orientation.rotation = Quaternion.Euler(0, yRotation, 0);
    }

    public void DoFov(float endValue, float duration = 0.25f)
    {
        GetComponent<Camera>().DOFieldOfView(endValue, duration);
    }

    public void DoTilt(float zTilt, float duration = 0.25f)
    {
        transform.DOLocalRotate(new Vector3(0, 0, zTilt), duration);
    }
}

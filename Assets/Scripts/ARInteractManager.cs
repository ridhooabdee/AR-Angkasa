using UnityEngine;

public class ARInteractManager : MonoBehaviour
{
    [Header("Pengaturan Zoom (Cubit 2 Jari)")]
    public float zoomSpeed = 0.005f;
    public float minScale = 0.2f;
    public float maxScale = 5f;

    [Header("Pengaturan Rotasi (Geser 1 Jari)")]
    public float rotateSpeed = 0.5f;

    [Header("Pengaturan Geser/Drag (Geser 2 Jari)")]
    public float dragSpeed = 0.001f;

    private Transform targetTransform;

    void Start()
    {
        // Target yang akan dimanipulasi adalah objek tempat skrip ini dipasang (PlanetSpawnPoint)
        targetTransform = this.transform;
    }

    void Update()
    {
        // Jika tidak ada sentuhan, lewati
        if (Input.touchCount == 0) return;

        // --- INTERAKSI 1 JARI : ROTASI ---
        if (Input.touchCount == 1)
        {
            Touch touch = Input.GetTouch(0);
            if (touch.phase == TouchPhase.Moved)
            {
                // Memutar planet ke segala arah berdasarkan gerakan jari
                targetTransform.Rotate(Vector3.up, -touch.deltaPosition.x * rotateSpeed, Space.World);
                targetTransform.Rotate(Vector3.right, touch.deltaPosition.y * rotateSpeed, Space.World);
            }
        }
        // --- INTERAKSI 2 JARI : ZOOM & GESER ---
        else if (Input.touchCount == 2)
        {
            Touch touch0 = Input.GetTouch(0);
            Touch touch1 = Input.GetTouch(1);

            // Menghitung Zoom (Jarak antar jari)
            Vector2 touch0PrevPos = touch0.position - touch0.deltaPosition;
            Vector2 touch1PrevPos = touch1.position - touch1.deltaPosition;

            float prevMagnitude = (touch0PrevPos - touch1PrevPos).magnitude;
            float currentMagnitude = (touch0.position - touch1.position).magnitude;
            float difference = currentMagnitude - prevMagnitude;

            ScaleObject(difference * zoomSpeed);

            // Menghitung Drag/Geser (Jika kedua jari bergerak searah)
            if (touch0.phase == TouchPhase.Moved && touch1.phase == TouchPhase.Moved)
            {
                Vector2 delta = (touch0.deltaPosition + touch1.deltaPosition) / 2f;
                Vector3 movePos = new Vector3(delta.x * dragSpeed, delta.y * dragSpeed, 0);
                
                // Menggeser posisi relatif terhadap layar
                targetTransform.Translate(movePos, Space.World);
            }
        }
    }

    private void ScaleObject(float increment)
    {
        Vector3 newScale = targetTransform.localScale;
        newScale += Vector3.one * increment;

        // Membatasi zoom agar tidak terlalu kecil atau terlalu besar
        newScale.x = Mathf.Clamp(newScale.x, minScale, maxScale);
        newScale.y = Mathf.Clamp(newScale.y, minScale, maxScale);
        newScale.z = Mathf.Clamp(newScale.z, minScale, maxScale);

        targetTransform.localScale = newScale;
    }
}
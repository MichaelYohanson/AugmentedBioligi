using UnityEngine;
using UnityEngine.EventSystems;

public class NewEmptyCSharpScript : MonoBehaviour
{
    [Header("Rotate (drag)")]
    public float rotateSpeed = 150f;        // kecepatan rotasi
    public bool rotateOnlyWhenHit = false;  // true = drag harus mulai di atas collider

    [Header("Pinch Zoom")]
    public float zoomSpeed = 0.005f;
    public float minScale = 0.1f;
    public float maxScale = 5f;

    [Header("Two-finger Pan")]
    public float panSpeed = 0.002f;

    [Header("Click/Tap")]
    public float tapMaxTime = 0.25f;        // max durasi dianggap tap
    public float tapMaxMove = 10f;          // max perpindahan pixel dianggap tap
    public LayerMask pickMask = ~0;         // filter raycast (opsional)

    Camera cam;
    bool dragging = false;
    int activePointerId = -1;

    Vector2 lastMidPos;
    float lastPinchDist;

    // tracking untuk TAP
    float tapStartTime;
    Vector2 tapStartPos;

    Rigidbody rb; // optional

    void Awake()
    {
        cam = Camera.main;
        rb = GetComponent<Rigidbody>();
        if (rb) rb.isKinematic = true; // kalau ada rigidbody, biar tidak “jatuh”
    }

    void Update()
    {
        // Editor / Desktop (no touch)
        if (Input.touchCount == 0)
        {
            HandleMouse();
            return;
        }

        // -------- TOUCH (Mobile/AR) --------
        if (Input.touchCount == 1)
        {
            Touch t = Input.GetTouch(0);

            // abaikan kalau menekan UI
            if (IsOverUI(t.fingerId)) return;

            if (t.phase == TouchPhase.Began)
            {
                tapStartTime = Time.time;
                tapStartPos = t.position;

                if (!rotateOnlyWhenHit || IsPointerOverThis(t.position))
                {
                    dragging = true;
                    activePointerId = t.fingerId;
                }
            }
            else if (t.fingerId == activePointerId && dragging)
            {
                if (t.phase == TouchPhase.Moved)
                {
                    Vector2 d = t.deltaPosition;
                    RotateByDelta(d.x, d.y);
                }
                else if (t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled)
                {
                    // cek TAP
                    if (Time.time - tapStartTime <= tapMaxTime &&
                        (t.position - tapStartPos).sqrMagnitude <= tapMaxMove * tapMaxMove &&
                        IsPointerOverThis(t.position))
                    {
                        OnClicked();
                    }

                    dragging = false;
                    activePointerId = -1;
                }
            }
        }
        else if (Input.touchCount == 2)
        {
            Touch t0 = Input.GetTouch(0);
            Touch t1 = Input.GetTouch(1);

            // kalau salah satu touch di UI, jangan proses gesture
            if (IsOverUI(t0.fingerId) || IsOverUI(t1.fingerId)) return;

            Vector2 mid = (t0.position + t1.position) * 0.5f;
            float dist = Vector2.Distance(t0.position, t1.position);

            if (t0.phase == TouchPhase.Began || t1.phase == TouchPhase.Began)
            {
                lastMidPos = mid;
                lastPinchDist = dist;
            }
            else
            {
                // Pinch zoom
                float pinchDelta = dist - lastPinchDist;
                float scaleFactor = 1f + (pinchDelta * zoomSpeed);
                ApplyUniformScale(scaleFactor);
                lastPinchDist = dist;

                // Two-finger pan
                Vector2 midDelta = mid - lastMidPos;
                lastMidPos = mid;
                Vector3 move = (cam.transform.right * midDelta.x + cam.transform.up * midDelta.y) * panSpeed;
                MoveWorld(move);
            }

            dragging = false;
            activePointerId = -1;
        }
    }

    void HandleMouse()
    {
        // Abaikan kalau mouse di atas UI
        if (IsOverUI()) return;

        if (Input.GetMouseButtonDown(0))
        {
            tapStartTime = Time.time;
            tapStartPos = Input.mousePosition;

            if (!rotateOnlyWhenHit || IsPointerOverThis(Input.mousePosition))
                dragging = true;
        }

        if (Input.GetMouseButton(0) && dragging)
        {
            float dx = Input.GetAxis("Mouse X");
            float dy = Input.GetAxis("Mouse Y");
            RotateByDelta(dx, dy);
        }

        if (Input.GetMouseButtonUp(0))
        {
            // cek klik
            if (Time.time - tapStartTime <= tapMaxTime &&
                ( (Vector2)Input.mousePosition - tapStartPos ).sqrMagnitude <= tapMaxMove * tapMaxMove &&
                IsPointerOverThis(Input.mousePosition))
            {
                OnClicked();
            }

            dragging = false;
        }

        // Scroll zoom
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (Mathf.Abs(scroll) > 0.0001f)
        {
            float scaleFactor = 1f + scroll * 5f * zoomSpeed * 100f;
            ApplyUniformScale(scaleFactor);
        }
    }

    // === Helpers ===
    void RotateByDelta(float dx, float dy)
    {
        transform.Rotate(Vector3.up,    dx * rotateSpeed * Time.deltaTime,   Space.World);
        transform.Rotate(Vector3.right, -dy * rotateSpeed * Time.deltaTime,  Space.World);
    }

    void ApplyUniformScale(float factor)
    {
        Vector3 newScale = transform.localScale * Mathf.Max(0.0001f, factor);
        float clamped = Mathf.Clamp(newScale.x, minScale, maxScale);
        transform.localScale = Vector3.one * clamped;
    }

    void MoveWorld(Vector3 delta)
    {
        if (rb)
            rb.MovePosition(rb.position + delta);
        else
            transform.position += delta;
    }

    bool IsPointerOverThis(Vector2 screenPos)
    {
        if (!cam) cam = Camera.main;
        Ray ray = cam.ScreenPointToRay(screenPos);
        if (Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, pickMask))
            return hit.transform == transform || hit.transform.IsChildOf(transform);
        return false;
    }

    bool IsOverUI(int touchId = -10)
    {
        // mouse: touchId default -10 => gunakan overload tanpa argumen
        if (EventSystem.current == null) return false;
        return touchId == -10
            ? EventSystem.current.IsPointerOverGameObject()
            : EventSystem.current.IsPointerOverGameObject(touchId);
    }

    // === Event klik/tap ===
    void OnClicked()
    {
        Debug.Log("Objek diklik: " + name);
        // contoh aksi: toggle highlight / animasi kecil
        // transform.localScale *= 1.1f;
        // TODO: panggil logika kamu di sini (buka panel, ganti material, dsb)
    }
}

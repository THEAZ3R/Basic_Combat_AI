using UnityEngine;
public class PlayerCombatController : MonoBehaviour
{
    [Header("References")]
    public Weapon currentWeapon;
    public Camera mainCamera;
    public LayerMask shootableLayers;
    [Header("Settings")]
    public float mouseSensitivity = 2f;
    private float cameraPitch = 0f;
    void Start()
    {
        if (mainCamera == null) mainCamera = Camera.main;
        if (currentWeapon == null) currentWeapon =
        GetComponentInChildren<Weapon>();
        Cursor.lockState = CursorLockMode.Locked;
    }
    void Update() { HandleRotation(); HandleShooting(); }
    private void HandleRotation()
    {
        float mx = Input.GetAxis("Mouse X") * mouseSensitivity;
        float my = Input.GetAxis("Mouse Y") * mouseSensitivity;
        transform.Rotate(Vector3.up * mx);
        cameraPitch -= my;
        cameraPitch = Mathf.Clamp(cameraPitch, -80f, 80f);
        mainCamera.transform.localEulerAngles = Vector3.right * cameraPitch;
    }
    private void HandleShooting()

    {
        if (Input.GetButton("Fire1") && currentWeapon != null)
            currentWeapon.Attack(GetAimPoint());
    }
    private Vector3 GetAimPoint()
    {
        Ray ray = mainCamera.ScreenPointToRay(new Vector3(Screen.width / 2f,
        Screen.height / 2f, 0));
        return Physics.Raycast(ray, out RaycastHit hit, 100f, shootableLayers)
        ? hit.point : ray.origin + ray.direction * 100f;
    }
}
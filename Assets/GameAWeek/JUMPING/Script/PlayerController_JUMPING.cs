using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.Rendering.DebugUI;

public class PlayerController_JUMPING : MonoBehaviour
{
    Rigidbody rb;
    RaycastHit hit;

    [SerializeField]
    float groundCheckRadius = 0.4f;
    [SerializeField]
    float groundCheckOffsetY = -0.5f;
    [SerializeField]
    float groundCheckDistance = 0.2f;
    [SerializeField]
    LayerMask groundLayers = 3;

    [SerializeField]
    float mouseSensi = 200.0f;
    [SerializeField]
    Transform cam;

    Vector2 moveInput = Vector2.zero;
    Vector2 lookInput = Vector2.zero;
    float pitch;
    float yaw;
    float xRot = 0f;
    float yRot = 0f;
    float pSpeed = 10f;
    float jumpPow = 5f;
    bool isGround;                      //地面に接しているか

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        cam = GetComponent<PlayerInput>().camera.transform;

        // マウスカーソルを画面中央に固定し、非表示にする
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        isGround = CheckGroundStatus();

        HandleMouseLook();

        //移動
        var move = new Vector3(moveInput.x, 0f, moveInput.y) * pSpeed * Time.deltaTime;
        transform.Translate(move);
    }

    //-----InputSystem用の関数-----//
    public void OnMove(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
    }
    public void OnLook(InputAction.CallbackContext context)
    {
        lookInput = context.ReadValue<Vector2>();
    }
    public void OnJump(InputAction.CallbackContext context)
    {
        if (!isGround || !context.performed) return;

        rb.AddForce(Vector2.up * jumpPow, ForceMode.Impulse);
    }

    /// <summary>
    /// 回転の計算と適用
    /// </summary>
    void HandleMouseLook()
    {
        if (cam == null) return;

        //1フレームあたりの回転量に変換
        float mouseX = lookInput.x * mouseSensi * Time.deltaTime;
        float mouseY = lookInput.y * mouseSensi * Time.deltaTime;

        yaw += mouseX;
        pitch -= mouseY;

        pitch = Mathf.Clamp(pitch, -60f, 60f);

        // プレイヤー中心で回転
        cam.rotation = Quaternion.Euler(pitch, yaw, 0f);
    }
    /// <summary>
    /// 接地判定
    /// </summary>
    /// <returns></returns>
    bool CheckGroundStatus()
    {
        return Physics.SphereCast(transform.position + groundCheckOffsetY * Vector3.up, 
            groundCheckRadius, 
            Vector3.down, out hit, 
            groundCheckDistance, 
            groundLayers, 
            QueryTriggerInteraction.Ignore
            );
    }
    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;

        Vector3 origin = transform.position + groundCheckOffsetY * Vector3.up;

        Gizmos.DrawWireSphere(origin, groundCheckRadius);

        Gizmos.DrawWireSphere(
            origin + Vector3.down * groundCheckDistance,
            groundCheckRadius
        );
    }
}

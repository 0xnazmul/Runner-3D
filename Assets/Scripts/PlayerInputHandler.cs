using GameCreator.Runtime.Characters;
using UnityEngine;
using UnityEngine.InputSystem;

[DisallowMultipleComponent]
[RequireComponent(typeof(Character))]
public sealed class PlayerInputHandler : MonoBehaviour
{
    [SerializeField] private InputActionAsset m_ActionsAsset;

    private Character m_Character;
    private InputActionMap m_PlayerMap;
    private InputAction m_MoveAction;
    private InputAction m_JumpAction;
    private bool m_PreviousPlayerControllable;
    private bool m_HasPlayerControlState;

    private void Awake()
    {
        m_Character = GetComponent<Character>();

        if (m_ActionsAsset == null)
        {
            Debug.LogError("PlayerInputHandler requires a Player Input Actions asset.", this);
            enabled = false;
            return;
        }

        m_PlayerMap = m_ActionsAsset.FindActionMap("Player", true);
        m_MoveAction = m_PlayerMap.FindAction("Move", true);
        m_JumpAction = m_PlayerMap.FindAction("Jump", true);
    }

    private void OnEnable()
    {
        if (m_PlayerMap == null) return;

        m_JumpAction.performed += OnJump;
        m_PlayerMap.Enable();

        if (m_HasPlayerControlState && m_Character.Player != null)
        {
            m_Character.Player.IsControllable = false;
        }
    }

    private void Start()
    {
        if (m_Character.Player == null)
        {
            Debug.LogError("PlayerInputHandler requires a Game Creator Character player unit.", this);
            enabled = false;
            return;
        }

        m_PreviousPlayerControllable = m_Character.Player.IsControllable;
        m_HasPlayerControlState = true;
        m_Character.Player.IsControllable = false;
    }

    private void Update()
    {
        if (m_Character.Motion == null) return;

        Vector2 input = m_MoveAction.ReadValue<Vector2>();
        Vector3 direction = GetCameraRelativeDirection(input);
        m_Character.Motion.MoveToDirection(
            direction * m_Character.Motion.LinearSpeed,
            Space.World,
            0
        );
    }

    private void OnDisable()
    {
        if (m_PlayerMap != null)
        {
            m_JumpAction.performed -= OnJump;
            m_PlayerMap.Disable();
        }

        if (!m_HasPlayerControlState || m_Character == null || m_Character.Player == null) return;

        m_Character.Motion?.MoveToDirection(Vector3.zero, Space.World, 0);
        m_Character.Player.IsControllable = m_PreviousPlayerControllable;
    }

    private void OnJump(InputAction.CallbackContext context)
    {
        m_Character.Jump.Do();
    }

    private Vector3 GetCameraRelativeDirection(Vector2 input)
    {
        Transform reference = Camera.main != null ? Camera.main.transform : transform;
        Vector3 forward = Vector3.ProjectOnPlane(reference.forward, Vector3.up).normalized;
        Vector3 right = Vector3.ProjectOnPlane(reference.right, Vector3.up).normalized;

        if (forward.sqrMagnitude == 0f) forward = Vector3.forward;
        if (right.sqrMagnitude == 0f) right = Vector3.right;

        return Vector3.ClampMagnitude(right * input.x + forward * input.y, 1f);
    }
}

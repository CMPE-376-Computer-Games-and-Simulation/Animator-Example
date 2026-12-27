using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class AnimatedCharacterController : MonoBehaviour
{
    
    /// Get Input Asset From Generated Input Scripts
    private MyInputAsset MyInputAsset { get; set; }
    
    
    /// Cache Input Actions in Properties
    private InputAction WalkAction{get;  set;}
    private InputAction SprintAction{get; set;}
    private InputAction JumpAction{get; set;}
    
    /// Cache Animator
    private Animator AnimatorStateCont { get; set; }

    private float Speed { get; set; } = 0;
    private bool IsSprinting { get; set; } = false;

    
    private void Awake()
    {
        MyInputAsset = new MyInputAsset();
        WalkAction = MyInputAsset.Character.Walk;
        SprintAction = MyInputAsset.Character.Sprint;
        JumpAction = MyInputAsset.Character.Jump;
        AnimatorStateCont = GetComponent<Animator>();
    }

    private void OnEnable()
    {
        MyInputAsset.Enable();
        WalkAction.performed += OnWalk;
        SprintAction.performed += OnSprint;
        JumpAction.performed += OnJump;
        WalkAction.canceled += OnWalkCancel;
        SprintAction.canceled += OnSprintCancel;
    }

    private void OnDisable()
    {
        WalkAction.performed -= OnWalk;
        SprintAction.performed -= OnSprint;
        JumpAction.performed -= OnJump;
        WalkAction.canceled -= OnWalkCancel;
        SprintAction.canceled -= OnSprintCancel;
        MyInputAsset.Disable();
    }

    private void OnJump(InputAction.CallbackContext obj)
    {
        AnimatorStateCont.SetTrigger("Jump");
    }

    private void UpdateAnimatorParameter()
    {
        float isSprinting = IsSprinting ? 1 : 0;
        AnimatorStateCont.SetFloat("Speed", Speed+isSprinting);
    }


    private void OnWalk(InputAction.CallbackContext obj)
    {
        Speed = 0.5f * obj.ReadValue<float>();
        UpdateAnimatorParameter();
    }

    private void OnWalkCancel(InputAction.CallbackContext obj)
    {
        Speed = 0;
        UpdateAnimatorParameter();
    }

    private void OnSprint(InputAction.CallbackContext obj)
    {
        IsSprinting = true;
        UpdateAnimatorParameter();
    }
    
    private void OnSprintCancel(InputAction.CallbackContext obj)
    {
        IsSprinting = false;
        UpdateAnimatorParameter();
    }
    
}

using System;
using UnityEngine;

public class PlayerInput : MonoBehaviour
{
    //private InputSystem_Actions controls;
    private PlayerControls controls;
    
    private Player player;
    private PlayerMovement playerMovement;
    private InteractionHUD interactionHUD;
    private CameraController cameraController;

    /// <summary>
    /// Awake is called when the script instance is being loaded.
    /// </summary>
    private void Awake()
    {
        controls = new PlayerControls();

        if (!TryGetComponent(out player))
        {
            Debug.LogError(String.Format("{0}: PlayerInput failed to find Player instance!", gameObject.name));
        }
        if (!TryGetComponent(out playerMovement))
        {
            Debug.LogError(String.Format("{0}: PlayerInput failed to find PlayerMovment instance!", gameObject.name));
        }

        cameraController = GetComponentInChildren<CameraController>();
        if (cameraController == null)
        {
            Debug.LogError(String.Format("{0}: PlayerInput failed to find CameraController instance!", gameObject.name));
        }
        interactionHUD = GetComponentInChildren<InteractionHUD>();
        if (interactionHUD == null)
        {
            Debug.LogError(String.Format("{0}: PlayerInput failed to find InteractionHUD instance!", gameObject.name));
        }

        InitializeActionMaps();
    }

    private void OnEnable()
    {
        controls.Movement.Enable();
        controls.FPS.Enable();
        controls.PauseMenu.Enable();
    }

    private void OnDisable()
    {
        controls.Movement.Disable();
        controls.FPS.Disable();
        controls.PauseMenu.Disable();
    }

    private void InitializeActionMaps()
    {
        // movement controls
        if (playerMovement != null)
        {
            controls.Movement.Move.performed += ctx => playerMovement.move = ctx.ReadValue<Vector2>();
            controls.Movement.Move.canceled += ctx => playerMovement.move = Vector2.zero;

            controls.Movement.Sprint.performed += ctx => playerMovement.Sprint(true);
            controls.Movement.Sprint.canceled += ctx => playerMovement.Sprint(false);

            controls.Movement.Crouch.performed += ctx => playerMovement.Crouch();
            //controls.Player.Jump.performed += ctx => playerMovement.Jump();
        }
        if (cameraController != null)
        {
            controls.Movement.Look.performed += ctx => playerMovement.look = ctx.ReadValue<Vector2>();
            controls.Movement.Look.canceled += ctx => playerMovement.look = Vector2.zero;
        }

        // fps controls
        if (player != null)
        {
            controls.FPS.Shoot.performed += ctx => player.OnShoot();
            controls.FPS.Use.performed += ctx => interactionHUD.Go();
        }

        // pause menu
        controls.PauseMenu.Pause.performed += ctx => PauseMenu.TogglePause();
    }
}
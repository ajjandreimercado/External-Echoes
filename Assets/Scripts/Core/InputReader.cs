using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace EternalEchoes.Core
{
    /// <summary>
    /// ScriptableObject input hub bridging Unity Input System actions to decoupled C# events.
    /// Gameplay systems subscribe here without polling hardware or referencing UI.
    /// </summary>
    [CreateAssetMenu(menuName = "Eternal Echoes/Input/Input Reader")]
    public class InputReader : ScriptableObject, GameInputActions.IPlayerActions, GameInputActions.IUIActions
    {
        private GameInputActions _inputActions;

        public event Action<Vector2> MoveEvent;
        public event Action AttackEvent;
        public event Action DodgeEvent;
        public event Action SkillEvent;
        public event Action PauseEvent;
        public event Action ResumeEvent;

        public Vector2 CurrentMoveInput { get; private set; }

        private void OnEnable()
        {
            EnsureInitialized();
        }

        private void OnDisable()
        {
            DisableAllInput();
        }

        public void EnsureInitialized()
        {
            if (_inputActions != null) return;

            _inputActions = new GameInputActions();
            // Allow the on-screen Pause button (<Gamepad>/start) to also resume when the UI action map is active.
            _inputActions.UI.Cancel.AddBinding("<Gamepad>/start");
            _inputActions.Player.SetCallbacks(this);
            _inputActions.UI.SetCallbacks(this);
        }

        public void EnablePlayerInput()
        {
            EnsureInitialized();
            _inputActions.UI.Disable();
            _inputActions.Player.Enable();
        }

        public void EnableUIInput()
        {
            EnsureInitialized();
            _inputActions.Player.Disable();
            // Clear any held stick input so PlayerMovement does not stay stuck moving across Pause/Resume.
            if (CurrentMoveInput.sqrMagnitude > 0f)
            {
                CurrentMoveInput = Vector2.zero;
                MoveEvent?.Invoke(Vector2.zero);
            }
            _inputActions.UI.Enable();
        }

        public void DisableAllInput()
        {
            if (_inputActions == null) return;
            _inputActions.Player.Disable();
            _inputActions.UI.Disable();
            CurrentMoveInput = Vector2.zero;
        }

        public void OnMove(InputAction.CallbackContext context)
        {
            CurrentMoveInput = context.ReadValue<Vector2>();
            MoveEvent?.Invoke(CurrentMoveInput);
        }

        public void OnAttack(InputAction.CallbackContext context)
        {
            if (context.performed) AttackEvent?.Invoke();
        }

        public void OnDodge(InputAction.CallbackContext context)
        {
            if (context.performed) DodgeEvent?.Invoke();
        }

        public void OnSkill(InputAction.CallbackContext context)
        {
            if (context.performed) SkillEvent?.Invoke();
        }

        public void OnPause(InputAction.CallbackContext context)
        {
            if (context.performed) PauseEvent?.Invoke();
        }

        public void OnNavigate(InputAction.CallbackContext context) { }
        public void OnSubmit(InputAction.CallbackContext context) { }

        public void OnCancel(InputAction.CallbackContext context)
        {
            if (context.performed) ResumeEvent?.Invoke();
        }

        public void OnPoint(InputAction.CallbackContext context) { }
        public void OnClick(InputAction.CallbackContext context) { }
    }
}

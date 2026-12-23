using System;
using UnityEngine;

namespace DeadlineZero.Gameplay
{
    /// <summary>
    /// Port of the Main.gd touch controls: left-side virtual stick (radius 90 px, deadzone 10 px),
    /// double-tap dash window (270 ms, 64 px radius), keyboard dash (Space) and pulse (Q).
    /// Runs independently from pause/menu state (uses unscaled time); consumers decide whether to act.
    /// </summary>
    [DefaultExecutionOrder(-100)]
    public class TouchInput : MonoBehaviour
    {
        public const float TOUCH_STICK_RADIUS = 90f;
        public const float TOUCH_STICK_DEADZONE = 10f;
        public const int DASH_DOUBLE_TAP_WINDOW_MS = 270;
        public const float DASH_DOUBLE_TAP_RADIUS = 64f;
        /// <summary>Godot gate x &lt; 60% of the viewport width.</summary>
        public const float STICK_REGION_WIDTH_RATIO = 0.60f;
        /// <summary>Godot gate y (top-left origin) &gt; 20% of height → Unity y &lt; 80% of height.</summary>
        public const float STICK_REGION_MAX_Y_RATIO = 0.80f;

        private const int NoTouch = -1;
        private const int MouseTouchId = -2;
        private const int NoTapTimeMs = -10000;

        private int _touchId = NoTouch;
        private Vector2 _touchOrigin = Vector2.zero;
        private int _lastDashTapTimeMs = NoTapTimeMs;
        private Vector2 _lastDashTapPosition = Vector2.zero;
        private Vector2 _lastTouchDirection = Vector2.zero;

        /// <summary>Normalized stick vector in [-1, 1] (x right, y up on screen; matches Player touch_move).</summary>
        public Vector2 Move { get; private set; }

        public bool StickActive { get; private set; }

        public Vector2 StickOrigin { get; private set; }

        public Vector2 StickVector { get; private set; }

        public Vector2 LastTouchDirection
        {
            get { return _lastTouchDirection; }
        }

        public int ActiveTouchId
        {
            get { return _touchId; }
        }

        /// <summary>When false, pointer/stick input is ignored but keyboard Space/Q still fires.</summary>
        public bool StickEnabled = true;

        public bool KeyboardEnabled = true;

        /// <summary>Desktop fallback: left mouse button behaves like a touch pointer on the stick side.</summary>
        public bool MouseFallbackEnabled = true;

        public event Action<Vector2> DashRequested;
        public event Action PulseRequested;
        public event Action<Vector2> StickShown;
        public event Action<Vector2, Vector2> StickUpdated;
        public event Action StickHidden;
        public event Action<Vector2> MovementChanged;

        private void Update()
        {
            HandleKeyboard();
            if (!StickEnabled)
            {
                return;
            }
            HandleTouches();
            if (Input.touchCount == 0 && MouseFallbackEnabled && Input.mousePresent)
            {
                HandleMouse();
            }
        }

        private void HandleKeyboard()
        {
            if (!KeyboardEnabled)
            {
                return;
            }
            if (Input.GetKeyDown(KeyCode.Space))
            {
                Action<Vector2> dash = DashRequested;
                if (dash != null)
                {
                    dash(Vector2.zero);
                }
            }
            if (Input.GetKeyDown(KeyCode.Q))
            {
                Action pulse = PulseRequested;
                if (pulse != null)
                {
                    pulse();
                }
            }
        }

        private void HandleTouches()
        {
            int count = Input.touchCount;
            for (int i = 0; i < count; i++)
            {
                Touch touch = Input.GetTouch(i);
                switch (touch.phase)
                {
                    case TouchPhase.Began:
                        if (_touchId == NoTouch && InStickRegion(touch.position))
                        {
                            BeginPointer(touch.fingerId, touch.position);
                        }
                        break;
                    case TouchPhase.Moved:
                    case TouchPhase.Stationary:
                        if (touch.fingerId == _touchId)
                        {
                            DragPointer(touch.position);
                        }
                        break;
                    case TouchPhase.Ended:
                    case TouchPhase.Canceled:
                        if (touch.fingerId == _touchId)
                        {
                            EndPointer();
                        }
                        break;
                }
            }
        }

        private void HandleMouse()
        {
            Vector2 mousePosition = new Vector2(Input.mousePosition.x, Input.mousePosition.y);
            if (_touchId == NoTouch)
            {
                if (Input.GetMouseButtonDown(0) && InStickRegion(mousePosition))
                {
                    BeginPointer(MouseTouchId, mousePosition);
                }
                return;
            }
            if (_touchId == MouseTouchId)
            {
                if (Input.GetMouseButton(0))
                {
                    DragPointer(mousePosition);
                }
                else
                {
                    EndPointer();
                }
            }
        }

        /// <summary>Godot: pressed.x &lt; 60% width AND pressed.y &gt; 20% height (top-left origin).</summary>
        public static bool InStickRegion(Vector2 screenPosition)
        {
            return screenPosition.x < Screen.width * STICK_REGION_WIDTH_RATIO
                && screenPosition.y < Screen.height * STICK_REGION_MAX_Y_RATIO;
        }

        private void BeginPointer(int pointerId, Vector2 position)
        {
            int nowMs = NowMs();
            if (nowMs - _lastDashTapTimeMs <= DASH_DOUBLE_TAP_WINDOW_MS
                && (position - _lastDashTapPosition).magnitude <= DASH_DOUBLE_TAP_RADIUS)
            {
                _lastDashTapTimeMs = NoTapTimeMs;
                Action<Vector2> dash = DashRequested;
                if (dash != null)
                {
                    dash(_lastTouchDirection);
                }
            }
            else
            {
                _lastDashTapTimeMs = nowMs;
                _lastDashTapPosition = position;
            }
            _touchId = pointerId;
            _touchOrigin = position;
            StickActive = true;
            StickOrigin = _touchOrigin;
            StickVector = Vector2.zero;
            Action<Vector2> shown = StickShown;
            if (shown != null)
            {
                shown(_touchOrigin);
            }
        }

        private void DragPointer(Vector2 position)
        {
            Vector2 vector = ComputeStickVector(position);
            StickVector = vector;
            SetMove(vector);
            if (vector.sqrMagnitude > 0.04f)
            {
                _lastTouchDirection = vector;
                _lastDashTapTimeMs = NoTapTimeMs;
            }
            Action<Vector2, Vector2> updated = StickUpdated;
            if (updated != null)
            {
                updated(_touchOrigin, vector);
            }
        }

        private void EndPointer()
        {
            _touchId = NoTouch;
            _touchOrigin = Vector2.zero;
            StickActive = false;
            StickVector = Vector2.zero;
            SetMove(Vector2.zero);
            Action hidden = StickHidden;
            if (hidden != null)
            {
                hidden();
            }
        }

        /// <summary>Godot _touch_input_vector: deadzone-relative strength along the drag direction.</summary>
        public Vector2 ComputeStickVector(Vector2 currentPosition)
        {
            Vector2 delta = currentPosition - _touchOrigin;
            float distance = delta.magnitude;
            if (distance <= TOUCH_STICK_DEADZONE)
            {
                return Vector2.zero;
            }
            float strength = Mathf.Clamp(
                (distance - TOUCH_STICK_DEADZONE) / Mathf.Max(TOUCH_STICK_RADIUS - TOUCH_STICK_DEADZONE, 0.001f),
                0f,
                1f);
            return delta.normalized * strength;
        }

        private void SetMove(Vector2 value)
        {
            if (Move == value)
            {
                return;
            }
            Move = value;
            Action<Vector2> changed = MovementChanged;
            if (changed != null)
            {
                changed(value);
            }
        }

        /// <summary>Cancels the active stick (pause/upgrade panel). Godot sets touch_id = -1 and hides the stick.</summary>
        public void CancelStick()
        {
            if (_touchId != NoTouch)
            {
                EndPointer();
            }
            else if (Move != Vector2.zero)
            {
                SetMove(Vector2.zero);
            }
        }

        public void ResetDoubleTap()
        {
            _lastDashTapTimeMs = NoTapTimeMs;
            _lastTouchDirection = Vector2.zero;
        }

        private static int NowMs()
        {
            return (int)(Time.unscaledTime * 1000f);
        }
    }
}

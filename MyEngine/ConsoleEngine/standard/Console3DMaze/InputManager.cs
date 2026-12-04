using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace Console3DMaze
{
    public enum InputState
    {
        None,
        Pressed,   // 누름 (이번 프레임에 처음 눌림)
        Held,      // 누르는 중 (계속 누르고 있음)
        Released   // 뗌 (Release, 이번 프레임에 떼어짐)
    }

    public static class InputManager
    {
        [DllImport("user32.dll")]
        private static extern short GetAsyncKeyState(int vKey);

        private static readonly Dictionary<ConsoleKey, InputState> _keyStates = new();
        private static readonly ConsoleKey[] _trackedKeys =
        {
            ConsoleKey.W, ConsoleKey.A, ConsoleKey.S, ConsoleKey.D,
            ConsoleKey.UpArrow, ConsoleKey.DownArrow, ConsoleKey.LeftArrow, ConsoleKey.RightArrow,
            ConsoleKey.Enter, ConsoleKey.Spacebar, ConsoleKey.Escape, ConsoleKey.R
        };

        static InputManager()
        {
            foreach (var key in _trackedKeys)
            {
                _keyStates[key] = InputState.None;
            }
        }

        public static void Update()
        {
            foreach (var key in _trackedKeys)
            {
                bool isDown = (GetAsyncKeyState((int)key) & 0x8000) != 0;
                InputState prevState = _keyStates[key];

                if (isDown)
                {
                    if (prevState == InputState.None || prevState == InputState.Released)
                        _keyStates[key] = InputState.Pressed;
                    else
                        _keyStates[key] = InputState.Held;
                }
                else
                {
                    if (prevState == InputState.Pressed || prevState == InputState.Held)
                        _keyStates[key] = InputState.Released;
                    else
                        _keyStates[key] = InputState.None;
                }
            }
        }

        public static InputState GetKeyState(ConsoleKey key)
        {
            return _keyStates.TryGetValue(key, out var state) ? state : InputState.None;
        }

        public static bool IsPressed(ConsoleKey key) => GetKeyState(key) == InputState.Pressed;
        public static bool IsHeld(ConsoleKey key) => GetKeyState(key) == InputState.Held || GetKeyState(key) == InputState.Pressed;
        public static bool IsReleased(ConsoleKey key) => GetKeyState(key) == InputState.Released;
    }
}

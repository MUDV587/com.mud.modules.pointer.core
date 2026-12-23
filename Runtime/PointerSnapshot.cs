using UnityEngine;

namespace MUD.Modules.Pointer
{
    public enum PointerDeviceType
    {
        Unknown = 0,
        Mouse = 1,
        Touch = 2,
        Pen = 3,
    }

    public enum PointerButton
    {
        None = 0,
        Primary = 1,
        Secondary = 2,
        Middle = 3,
    }

    [System.Flags]
    public enum PointerModifiers
    {
        None = 0,
        Shift = 1 << 0,
        Ctrl = 1 << 1,
        Alt = 1 << 2,
    }

    /// <summary>Device-agnostic pointer state. Sources fill what their device provides; the rest stays default.</summary>
    public struct PointerSnapshot
    {
        public int PointerId;
        public Vector2 ScreenPosition;
        /// <summary>Screen-space movement since the previous snapshot, when the source can measure it.</summary>
        public Vector2 Delta;
        public Vector2 ScrollDelta;
        public bool IsPresent;
        public PointerButton Button;
        public bool IsDown;
        public bool IsHeld;
        public bool IsUp;
        public bool CancelRequested;
        public PointerDeviceType DeviceType;
        public PointerModifiers Modifiers;
        public float Pressure;

        public static PointerSnapshot None => default;
    }
}

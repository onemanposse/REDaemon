namespace REDaemon.UI.Input
{
    /// <summary>
    ///     Defines virtual key codes used to represent keyboard keys.
    /// </summary>
    public enum VirtualKey
    {
        /// <summary>Represents no key.</summary>
        None = 0x00,

        /// <summary>Represents the left mouse button.</summary>
        LeftButton = 0x01,

        /// <summary>Represents the right mouse button.</summary>
        RightButton = 0x02,

        /// <summary>Represents the Cancel key.</summary>
        Cancel = 0x03,

        /// <summary>Represents the middle mouse button.</summary>
        MiddleButton = 0x04,

        /// <summary>Represents the first extended mouse button.</summary>
        XButton1 = 0x05,

        /// <summary>Represents the second extended mouse button.</summary>
        XButton2 = 0x06,

        /// <summary>Represents the Backspace key.</summary>
        Backspace = 0x08,

        /// <summary>Represents the Tab key.</summary>
        Tab = 0x09,

        /// <summary>Represents the Clear key.</summary>
        Clear = 0x0C,

        /// <summary>Represents the Enter key.</summary>
        Enter = 0x0D,

        /// <summary>Represents the Shift key.</summary>
        Shift = 0x10,

        /// <summary>Represents the Control key.</summary>
        Control = 0x11,

        /// <summary>Represents the Alt key.</summary>
        Alt = 0x12,

        /// <summary>Represents the Pause key.</summary>
        Pause = 0x13,

        /// <summary>Represents the Caps Lock key.</summary>
        CapsLock = 0x14,

        /// <summary>Represents the IME Kana or Hangul key.</summary>
        Kana = 0x15,

        /// <summary>Represents the IME On key.</summary>
        ImeOn = 0x16,

        /// <summary>Represents the IME Junja key.</summary>
        Junja = 0x17,

        /// <summary>Represents the IME Final key.</summary>
        Final = 0x18,

        /// <summary>Represents the IME Hanja or Kanji key.</summary>
        Hanja = 0x19,

        /// <summary>Represents the IME Off key.</summary>
        ImeOff = 0x1A,

        /// <summary>Represents the Escape key.</summary>
        Escape = 0x1B,

        /// <summary>Represents the IME Convert key.</summary>
        Convert = 0x1C,

        /// <summary>Represents the IME Non-Convert key.</summary>
        NonConvert = 0x1D,

        /// <summary>Represents the IME Accept key.</summary>
        Accept = 0x1E,

        /// <summary>Represents the IME Mode Change key.</summary>
        ModeChange = 0x1F,

        /// <summary>Represents the Space key.</summary>
        Space = 0x20,

        /// <summary>Represents the Page Up key.</summary>
        PageUp = 0x21,

        /// <summary>Represents the Page Down key.</summary>
        PageDown = 0x22,

        /// <summary>Represents the End key.</summary>
        End = 0x23,

        /// <summary>Represents the Home key.</summary>
        Home = 0x24,

        /// <summary>Represents the Left Arrow key.</summary>
        Left = 0x25,

        /// <summary>Represents the Up Arrow key.</summary>
        Up = 0x26,

        /// <summary>Represents the Right Arrow key.</summary>
        Right = 0x27,

        /// <summary>Represents the Down Arrow key.</summary>
        Down = 0x28,

        /// <summary>Represents the Select key.</summary>
        Select = 0x29,

        /// <summary>Represents the Print key.</summary>
        Print = 0x2A,

        /// <summary>Represents the Execute key.</summary>
        Execute = 0x2B,

        /// <summary>Represents the Print Screen key.</summary>
        PrintScreen = 0x2C,

        /// <summary>Represents the Insert key.</summary>
        Insert = 0x2D,

        /// <summary>Represents the Delete key.</summary>
        Delete = 0x2E,

        /// <summary>Represents the Help key.</summary>
        Help = 0x2F,

        /// <summary>Represents the 0 key.</summary>
        D0 = 0x30,

        /// <summary>Represents the 1 key.</summary>
        D1 = 0x31,

        /// <summary>Represents the 2 key.</summary>
        D2 = 0x32,

        /// <summary>Represents the 3 key.</summary>
        D3 = 0x33,

        /// <summary>Represents the 4 key.</summary>
        D4 = 0x34,

        /// <summary>Represents the 5 key.</summary>
        D5 = 0x35,

        /// <summary>Represents the 6 key.</summary>
        D6 = 0x36,

        /// <summary>Represents the 7 key.</summary>
        D7 = 0x37,

        /// <summary>Represents the 8 key.</summary>
        D8 = 0x38,

        /// <summary>Represents the 9 key.</summary>
        D9 = 0x39,

        /// <summary>Represents the A key.</summary>
        A = 0x41,

        /// <summary>Represents the B key.</summary>
        B = 0x42,

        /// <summary>Represents the C key.</summary>
        C = 0x43,

        /// <summary>Represents the D key.</summary>
        D = 0x44,

        /// <summary>Represents the E key.</summary>
        E = 0x45,

        /// <summary>Represents the F key.</summary>
        F = 0x46,

        /// <summary>Represents the G key.</summary>
        G = 0x47,

        /// <summary>Represents the H key.</summary>
        H = 0x48,

        /// <summary>Represents the I key.</summary>
        I = 0x49,

        /// <summary>Represents the J key.</summary>
        J = 0x4A,

        /// <summary>Represents the K key.</summary>
        K = 0x4B,

        /// <summary>Represents the L key.</summary>
        L = 0x4C,

        /// <summary>Represents the M key.</summary>
        M = 0x4D,

        /// <summary>Represents the N key.</summary>
        N = 0x4E,

        /// <summary>Represents the O key.</summary>
        O = 0x4F,

        /// <summary>Represents the P key.</summary>
        P = 0x50,

        /// <summary>Represents the Q key.</summary>
        Q = 0x51,

        /// <summary>Represents the R key.</summary>
        R = 0x52,

        /// <summary>Represents the S key.</summary>
        S = 0x53,

        /// <summary>Represents the T key.</summary>
        T = 0x54,

        /// <summary>Represents the U key.</summary>
        U = 0x55,

        /// <summary>Represents the V key.</summary>
        V = 0x56,

        /// <summary>Represents the W key.</summary>
        W = 0x57,

        /// <summary>Represents the X key.</summary>
        X = 0x58,

        /// <summary>Represents the Y key.</summary>
        Y = 0x59,

        /// <summary>Represents the Z key.</summary>
        Z = 0x5A,

        /// <summary>Represents the left Windows key.</summary>
        LeftWindows = 0x5B,

        /// <summary>Represents the right Windows key.</summary>
        RightWindows = 0x5C,

        /// <summary>Represents the Applications key.</summary>
        Applications = 0x5D,

        /// <summary>Represents the Sleep key.</summary>
        Sleep = 0x5F,

        /// <summary>Represents the numeric keypad 0 key.</summary>
        NumPad0 = 0x60,

        /// <summary>Represents the numeric keypad 1 key.</summary>
        NumPad1 = 0x61,

        /// <summary>Represents the numeric keypad 2 key.</summary>
        NumPad2 = 0x62,

        /// <summary>Represents the numeric keypad 3 key.</summary>
        NumPad3 = 0x63,

        /// <summary>Represents the numeric keypad 4 key.</summary>
        NumPad4 = 0x64,

        /// <summary>Represents the numeric keypad 5 key.</summary>
        NumPad5 = 0x65,

        /// <summary>Represents the numeric keypad 6 key.</summary>
        NumPad6 = 0x66,

        /// <summary>Represents the numeric keypad 7 key.</summary>
        NumPad7 = 0x67,

        /// <summary>Represents the numeric keypad 8 key.</summary>
        NumPad8 = 0x68,

        /// <summary>Represents the numeric keypad 9 key.</summary>
        NumPad9 = 0x69,

        /// <summary>Represents the Multiply key.</summary>
        Multiply = 0x6A,

        /// <summary>Represents the Add key.</summary>
        Add = 0x6B,

        /// <summary>Represents the Separator key.</summary>
        Separator = 0x6C,

        /// <summary>Represents the Subtract key.</summary>
        Subtract = 0x6D,

        /// <summary>Represents the Decimal key.</summary>
        Decimal = 0x6E,

        /// <summary>Represents the Divide key.</summary>
        Divide = 0x6F,

        /// <summary>Represents the F1 key.</summary>
        F1 = 0x70,

        /// <summary>Represents the F2 key.</summary>
        F2 = 0x71,

        /// <summary>Represents the F3 key.</summary>
        F3 = 0x72,

        /// <summary>Represents the F4 key.</summary>
        F4 = 0x73,

        /// <summary>Represents the F5 key.</summary>
        F5 = 0x74,

        /// <summary>Represents the F6 key.</summary>
        F6 = 0x75,

        /// <summary>Represents the F7 key.</summary>
        F7 = 0x76,

        /// <summary>Represents the F8 key.</summary>
        F8 = 0x77,

        /// <summary>Represents the F9 key.</summary>
        F9 = 0x78,

        /// <summary>Represents the F10 key.</summary>
        F10 = 0x79,

        /// <summary>Represents the F11 key.</summary>
        F11 = 0x7A,

        /// <summary>Represents the F12 key.</summary>
        F12 = 0x7B,

        /// <summary>Represents the F13 key.</summary>
        F13 = 0x7C,

        /// <summary>Represents the F14 key.</summary>
        F14 = 0x7D,

        /// <summary>Represents the F15 key.</summary>
        F15 = 0x7E,

        /// <summary>Represents the F16 key.</summary>
        F16 = 0x7F,

        /// <summary>Represents the F17 key.</summary>
        F17 = 0x80,

        /// <summary>Represents the F18 key.</summary>
        F18 = 0x81,

        /// <summary>Represents the F19 key.</summary>
        F19 = 0x82,

        /// <summary>Represents the F20 key.</summary>
        F20 = 0x83,

        /// <summary>Represents the F21 key.</summary>
        F21 = 0x84,

        /// <summary>Represents the F22 key.</summary>
        F22 = 0x85,

        /// <summary>Represents the F23 key.</summary>
        F23 = 0x86,

        /// <summary>Represents the F24 key.</summary>
        F24 = 0x87,

        /// <summary>Represents the Num Lock key.</summary>
        NumLock = 0x90,

        /// <summary>Represents the Scroll Lock key.</summary>
        ScrollLock = 0x91,

        /// <summary>Represents the left Shift key.</summary>
        LeftShift = 0xA0,

        /// <summary>Represents the right Shift key.</summary>
        RightShift = 0xA1,

        /// <summary>Represents the left Control key.</summary>
        LeftControl = 0xA2,

        /// <summary>Represents the right Control key.</summary>
        RightControl = 0xA3,

        /// <summary>Represents the left Alt key.</summary>
        LeftAlt = 0xA4,

        /// <summary>Represents the right Alt key.</summary>
        RightAlt = 0xA5,

        /// <summary>Represents the Browser Back key.</summary>
        BrowserBack = 0xA6,

        /// <summary>Represents the Browser Forward key.</summary>
        BrowserForward = 0xA7,

        /// <summary>Represents the Browser Refresh key.</summary>
        BrowserRefresh = 0xA8,

        /// <summary>Represents the Browser Stop key.</summary>
        BrowserStop = 0xA9,

        /// <summary>Represents the Browser Search key.</summary>
        BrowserSearch = 0xAA,

        /// <summary>Represents the Browser Favorites key.</summary>
        BrowserFavorites = 0xAB,

        /// <summary>Represents the Browser Home key.</summary>
        BrowserHome = 0xAC,

        /// <summary>Represents the Volume Mute key.</summary>
        VolumeMute = 0xAD,

        /// <summary>Represents the Volume Down key.</summary>
        VolumeDown = 0xAE,

        /// <summary>Represents the Volume Up key.</summary>
        VolumeUp = 0xAF,

        /// <summary>Represents the Media Next Track key.</summary>
        MediaNextTrack = 0xB0,

        /// <summary>Represents the Media Previous Track key.</summary>
        MediaPreviousTrack = 0xB1,

        /// <summary>Represents the Media Stop key.</summary>
        MediaStop = 0xB2,

        /// <summary>Represents the Media Play/Pause key.</summary>
        MediaPlayPause = 0xB3,

        /// <summary>Represents the Launch Mail key.</summary>
        LaunchMail = 0xB4,

        /// <summary>Represents the Launch Media Select key.</summary>
        LaunchMediaSelect = 0xB5,

        /// <summary>Represents the Launch Application 1 key.</summary>
        LaunchApplication1 = 0xB6,

        /// <summary>Represents the Launch Application 2 key.</summary>
        LaunchApplication2 = 0xB7,

        /// <summary>Represents the OEM 1 key.</summary>
        Oem1 = 0xBA,

        /// <summary>Represents the OEM Plus key.</summary>
        OemPlus = 0xBB,

        /// <summary>Represents the OEM Comma key.</summary>
        OemComma = 0xBC,

        /// <summary>Represents the OEM Minus key.</summary>
        OemMinus = 0xBD,

        /// <summary>Represents the OEM Period key.</summary>
        OemPeriod = 0xBE,

        /// <summary>Represents the OEM 2 key.</summary>
        Oem2 = 0xBF,

        /// <summary>Represents the OEM 3 key.</summary>
        Oem3 = 0xC0,

        /// <summary>Represents the OEM 4 key.</summary>
        Oem4 = 0xDB,

        /// <summary>Represents the OEM 5 key.</summary>
        Oem5 = 0xDC,

        /// <summary>Represents the OEM 6 key.</summary>
        Oem6 = 0xDD,

        /// <summary>Represents the OEM 7 key.</summary>
        Oem7 = 0xDE,

        /// <summary>Represents the OEM 8 key.</summary>
        Oem8 = 0xDF,

        /// <summary>Represents the OEM 102 key.</summary>
        Oem102 = 0xE2,

        /// <summary>Represents the Process key.</summary>
        ProcessKey = 0xE5,

        /// <summary>Represents the Packet key.</summary>
        Packet = 0xE7,

        /// <summary>Represents the Attn key.</summary>
        Attn = 0xF6,

        /// <summary>Represents the CrSel key.</summary>
        CrSel = 0xF7,

        /// <summary>Represents the ExSel key.</summary>
        ExSel = 0xF8,

        /// <summary>Represents the Erase EOF key.</summary>
        EraseEof = 0xF9,

        /// <summary>Represents the Play key.</summary>
        Play = 0xFA,

        /// <summary>Represents the Zoom key.</summary>
        Zoom = 0xFB,

        /// <summary>Represents the NoName key.</summary>
        NoName = 0xFC,

        /// <summary>Represents the PA1 key.</summary>
        Pa1 = 0xFD,

        /// <summary>Represents the OEM Clear key.</summary>
        OemClear = 0xFE
    }
}

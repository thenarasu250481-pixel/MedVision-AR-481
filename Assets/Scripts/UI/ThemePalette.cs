using UnityEngine;

namespace ARMedicalAnatomy.UI
{
    public static class ThemePalette
    {
        // Primary Dark Medical-Tech Surfaces
        public static readonly Color BackgroundDeep = Hex("#09111E");
        public static readonly Color SurfaceDark = Hex("#111C2F");
        public static readonly Color CardSurface = Hex("#17263F");
        public static readonly Color CardElevated = Hex("#1E3150");
        public static readonly Color TopBarBg = new Color(0.05f, 0.09f, 0.16f, 0.94f);
        public static readonly Color OverlayGlass = new Color(0.08f, 0.14f, 0.24f, 0.88f);

        // Brand & Medical Accents
        public static readonly Color CyanPrimary = Hex("#00D2FF");
        public static readonly Color TealSecondary = Hex("#14F195");
        public static readonly Color CoralAccent = Hex("#FF4D6D");
        public static readonly Color AmberHighlight = Hex("#FFB703");
        public static readonly Color PurpleAccent = Hex("#8B5CF6");

        // Text Hierarchy
        public static readonly Color TextPrimary = Hex("#F4F8FF");
        public static readonly Color TextSecondary = Hex("#9FB3CE");
        public static readonly Color TextMuted = Hex("#6D82A0");

        // Status Colors
        public static readonly Color SuccessGreen = Hex("#10B981");
        public static readonly Color ErrorRed = Hex("#EF4444");
        public static readonly Color BorderSubtle = new Color(0.28f, 0.45f, 0.68f, 0.35f);

        public static Color Hex(string hex)
        {
            if (ColorUtility.TryParseHtmlString(hex, out Color color))
            {
                return color;
            }
            return Color.white;
        }
    }
}

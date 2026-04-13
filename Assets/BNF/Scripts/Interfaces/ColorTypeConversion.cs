using UnityEngine;

namespace BNF.Scripts.Interfaces
{
    public static class ColorTypeConversion
    {
        public static Color32 Conversion(uint hex)
        {
            return new Color32(
                (byte)((hex >> 24) & 0xFF),  // R
                (byte)((hex >> 16) & 0xFF),  // G
                (byte)((hex >>  8) & 0xFF),  // B
                (byte)((hex >>  0) & 0xFF)   // A
            );
        }
    }
}
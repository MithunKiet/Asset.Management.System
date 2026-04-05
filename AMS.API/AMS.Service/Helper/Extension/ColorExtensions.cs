using System;
using System.Reflection;
using QuestPDF.Infrastructure;
using QuestPDF.Helpers;  // ✅ This imports the Colors class


namespace QuestPDF.Helpers
{

    public static class ColorsExtention
    {
        public static readonly Color Black = new(0xFF000000);
        public static readonly Color White = new(0xFFFFFFFF);
        public static readonly Color Transparent = new(0x00000000);

        public static class Grey
        {
            public static readonly Color Lighten6 = new(0xFF6C757D);
            
        }
    }

}
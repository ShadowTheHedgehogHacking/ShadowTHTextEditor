using ShadowFNT;
using System;

namespace ShadowTH_Text_Editor.Helpers
{
    public static class FntHelper
    {
        // retail parse throws on E3 FNTs, retry as E3
        public static FNT Parse(string fileName, ref byte[] file, string filterString = "")
        {
            try
            {
                return FNT.ParseFNTFile(fileName, ref file, filterString);
            }
            catch (ArgumentException)
            {
                return FNT.ParseFNTFile(fileName, ref file, filterString, true);
            }
        }
    }
}

using System;
using System.IO;

namespace ShadowTH_Text_Editor.Helpers
{
    public static class FontHelper
    {
        private const int PlatformIdOffset = 52; // TXDs always indicate their type

        public static void CopyUniversalFont(string pathWithoutExtension, bool xbox)
        {
            string res = AppDomain.CurrentDomain.BaseDirectory + "res/";
            File.Copy(res + (xbox ? "EN_Xbox.txd" : "EN_GC.txd"), pathWithoutExtension + ".txd", true);
            File.Copy(res + "EN00.met", pathWithoutExtension + "00.met", true);
        }

        public static bool? DetectXbox(string fontsDirectory)
        {
            try
            {
                string[] txds = Directory.GetFiles(fontsDirectory, "*.txd", SearchOption.AllDirectories);
                foreach (bool skipEN in new[] { true, false })
                {
                    foreach (string txd in txds)
                    {
                        if (skipEN && txd.EndsWith("_EN.txd", StringComparison.OrdinalIgnoreCase))
                            continue;
                        bool? result = ReadPlatform(txd);
                        if (result != null)
                            return result;
                    }
                }
            }
            catch (Exception){}
            return null;
        }

        private static bool? ReadPlatform(string txdPath)
        {
            byte[] id = new byte[4];
            using (FileStream stream = File.OpenRead(txdPath))
            {
                if (stream.Length < PlatformIdOffset + 4)
                    return null;
                stream.Seek(PlatformIdOffset, SeekOrigin.Begin);
                stream.ReadExactly(id, 0, 4);
            }
            if (id[0] == 5 && id[1] == 0 && id[2] == 0 && id[3] == 0)
                return true;
            if (id[0] == 0 && id[1] == 0 && id[2] == 0 && id[3] == 6)
                return false;
            return null;
        }
    }
}

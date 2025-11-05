using NanoidDotNet;

namespace iPEBGMotionStudio.Service
{
    public class IdFactory
    {
        public static string NewId()
        {
          return  Nanoid.Generate(Nanoid.Alphabets.HexadecimalUppercase, 10);
        }

    }
}

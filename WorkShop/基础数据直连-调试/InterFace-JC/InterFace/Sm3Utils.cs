using Org.BouncyCastle.Crypto.Digests;
using Org.BouncyCastle.Crypto.Macs;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Utilities.Encoders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InterFace
{
    public class Sm3Utils
    {
        public static string encrytHmacSm3(string data, string key)
        {
            byte[] bytes = Encoding.UTF8.GetBytes(data);
            byte[] bytes2 = Encoding.UTF8.GetBytes(key);
            KeyParameter parameters = new KeyParameter(bytes2);
            SM3Digest digest = new SM3Digest();
            HMac hmac = new HMac(digest);
            hmac.Init(parameters);
            hmac.BlockUpdate(bytes, 0, bytes.Length);
            byte[] array = new byte[hmac.GetMacSize()];
            hmac.DoFinal(array, 0);
            return Encoding.UTF8.GetString(Hex.Encode(array));
        }
    }
}

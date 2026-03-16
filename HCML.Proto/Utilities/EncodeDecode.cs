using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace HCML.Utility
{
    public class EncodeDecode
    {
        internal static class Global
        {
            // set password
            public const string StrPassword = "LetMeIn99$";

            // set permutations
            internal const String StrPermutation = "aimsokaylah";
            internal const Int32 BytePermutation1 = 0x19;
            internal const Int32 BytePermutation2 = 0x59;
            internal const Int32 BytePermutation3 = 0x17;
            internal const Int32 BytePermutation4 = 0x41;
        }


        // The console window
        public static void Main(String[] args)
        {

            Console.Title = "Secure Password v2";
            Console.WriteLine("Output---");
            Console.WriteLine("");

            Console.WriteLine("Password:  " + Global.StrPassword);

            string strEncrypted = (Encrypt(Global.StrPassword));
            Console.WriteLine("Encrypted: " + strEncrypted);

            string strDecrypted = (Decrypt(strEncrypted));
            Console.WriteLine("Decrypted: " + strDecrypted);

            Console.ReadKey();
        }




        // encoding
        public static string Encrypt(string strData)
        {

            return Convert.ToBase64String(Encrypt(Encoding.UTF8.GetBytes(strData)));
            // reference https://msdn.microsoft.com/en-us/library/ds4kkd55(v=vs.110).aspx

        }


        // decoding
        public static string Decrypt(string strData)
        {
            return Encoding.UTF8.GetString(Decrypt(Convert.FromBase64String(strData)));
            // reference https://msdn.microsoft.com/en-us/library/system.convert.frombase64string(v=vs.110).aspx

        }

        // encrypt
        public static byte[] Encrypt(byte[] strData)
        {
            PasswordDeriveBytes passbytes =
                new PasswordDeriveBytes(Global.StrPermutation,
                    new byte[] { Global.BytePermutation1,
                        Global.BytePermutation2,
                        Global.BytePermutation3,
                        Global.BytePermutation4
                    });

            MemoryStream memstream = new MemoryStream();
            Aes aes = Aes.Create();
            aes.Key = passbytes.GetBytes(aes.KeySize/8);
            aes.IV = passbytes.GetBytes(aes.BlockSize/8);

            CryptoStream cryptoStream = new CryptoStream(memstream,
                aes.CreateEncryptor(), CryptoStreamMode.Write);
            cryptoStream.Write(strData, 0, strData.Length);
            cryptoStream.Close();
            return memstream.ToArray();
        }

        // decrypt
        public static byte[] Decrypt(byte[] strData)
        {
            PasswordDeriveBytes passbytes =
                new PasswordDeriveBytes(Global.StrPermutation,
                    new byte[] { Global.BytePermutation1,
                        Global.BytePermutation2,
                        Global.BytePermutation3,
                        Global.BytePermutation4
                    });

            MemoryStream memstream = new MemoryStream();
            Aes aes = Aes.Create();
            aes.Key = passbytes.GetBytes(aes.KeySize/8);
            aes.IV = passbytes.GetBytes(aes.BlockSize/8);

            CryptoStream cryptoStream = new CryptoStream(memstream,
                aes.CreateDecryptor(), CryptoStreamMode.Write);
            cryptoStream.Write(strData, 0, strData.Length);
            cryptoStream.Close();
            return memstream.ToArray();
        }
        // reference
        // https://msdn.microsoft.com/en-us/library/system.security.cryptography(v=vs.110).aspx
        // https://msdn.microsoft.com/en-us/library/system.security.cryptography.cryptostream%28v=vs.110%29.aspx?f=255&MSPPError=-2147217396
        // https://msdn.microsoft.com/en-us/library/system.security.cryptography.rfc2898derivebytes(v=vs.110).aspx
        // https://msdn.microsoft.com/en-us/library/system.security.cryptography.aesmanaged%28v=vs.110%29.aspx?f=255&MSPPError=-2147217396
    }
}
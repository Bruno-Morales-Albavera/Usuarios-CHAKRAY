using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace ML
{
    public class Encriptacion
    {
        private static readonly byte[] Clave =
            Encoding.UTF8.GetBytes("ChakraySecretKey1234567890ABCDEF");
        private static readonly byte[] Iv = new byte[16];

        public static string Encriptar(string texto)
        {
            using Aes aes = Aes.Create();
            aes.Key = Clave;
            aes.IV = Iv;
            aes.Mode = CipherMode.CBC;
            aes.Padding = PaddingMode.PKCS7;
            using ICryptoTransform encriptador = aes.CreateEncryptor();
            byte[] bytes = Encoding.UTF8.GetBytes(texto);
            byte[] resultado = encriptador.TransformFinalBlock(bytes, 0, bytes.Length);
            return Convert.ToBase64String(resultado);
        }

        public static string Desencriptar(string textoCifrado)
        {
            using Aes aes = Aes.Create();
            aes.Key = Clave;
            aes.IV = Iv;
            aes.Mode = CipherMode.CBC;
            aes.Padding = PaddingMode.PKCS7;
            using ICryptoTransform desencriptador = aes.CreateDecryptor();
            byte[] bytes = Convert.FromBase64String(textoCifrado);
            byte[] resultado = desencriptador.TransformFinalBlock(bytes, 0, bytes.Length);
            return Encoding.UTF8.GetString(resultado);
        }
    }
}

using System;
using System.IO;
using System.Text;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Security.Cryptography;

namespace StarRECON.App_Class
{
    public class AsymmetricAlgo
    {
        public class AsymmetricKeys{
            public string PrivateKey {get; set;}
            public string PublicKey {get; set;}
        }

        public AsymmetricKeys GenerateKeyPair()
        {
            RSACryptoServiceProvider rsa = new RSACryptoServiceProvider(2048);
            var pubKey = rsa.ToXmlString(false);
            var pvtKey = rsa.ToXmlString(true);
            var pubKeyBytes = System.Text.Encoding.UTF8.GetBytes(pubKey);
            var pvtKeyBytes = System.Text.Encoding.UTF8.GetBytes(pvtKey);

            return new AsymmetricKeys()
            {
                PrivateKey = Convert.ToBase64String(pvtKeyBytes),
                PublicKey = Convert.ToBase64String(pubKeyBytes)
            };
        }

        public string Decrypt(string privateKey,string cipherText)
        {
            string decryptedTxt = "";
            RSACryptoServiceProvider rsa = new RSACryptoServiceProvider(2048);
            var KeyInBytes = Convert.FromBase64String(privateKey);
            var plainKey = Encoding.UTF8.GetString(KeyInBytes);
            rsa.FromXmlString(plainKey);

            var bytesCypherText = Convert.FromBase64String(cipherText);
            var bytesPlainTextData = rsa.Decrypt(bytesCypherText, false);

            decryptedTxt = System.Text.Encoding.UTF8.GetString(bytesPlainTextData);
            return decryptedTxt;
        }

        public string Encrypt(string publicKey, string originalText)
        {
            RSACryptoServiceProvider rsa = new RSACryptoServiceProvider(2048);
            var decryptedBytes = System.Text.Encoding.UTF8.GetBytes(originalText);
            var KeyInBytes = System.Convert.FromBase64String(publicKey);
            var plainKey = System.Text.Encoding.UTF8.GetString(KeyInBytes);
            rsa.FromXmlString(plainKey);
            var encryptedBytes = rsa.Encrypt(decryptedBytes, false);
            var encryptedString = System.Convert.ToBase64String(encryptedBytes);
            return encryptedString;
        } 
    }
}
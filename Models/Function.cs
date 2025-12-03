using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Security.Cryptography;
using System.Text;

namespace Test_Net_Lievee.Models
{
    public class Function
    {

        public string encryption(String password)
        {

            using (MD5 md5 = MD5.Create())
            {
                byte[] inputBytes = Encoding.UTF8.GetBytes(password);
                byte[] hashBytes = md5.ComputeHash(inputBytes);

                StringBuilder sb = new StringBuilder();
                for (int i = 0; i < hashBytes.Length; i++)
                    sb.Append(hashBytes[i].ToString("x2"));

                return sb.ToString();
            }
                //MD5CryptoServiceProvider md5 = new MD5CryptoServiceProvider();
                //byte[] encrypt;
                //UTF8Encoding encode = new UTF8Encoding();
                ////encrypt the given password string into Encrypted data  
                //encrypt = md5.ComputeHash(encode.GetBytes(password));
                //StringBuilder encryptdata = new StringBuilder();
                ////Create a new string by using the encrypted data  
                //for (int i = 0; i < encrypt.Length; i++)
                //{
                //    encryptdata.Append(encrypt[i].ToString());
                //}
                //return encryptdata.ToString();
            }


    }
}
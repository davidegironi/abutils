using AB.Utils.Crypto.RSA;
using NUnit.Framework;
using System;
using System.IO;

namespace AB.Utils.Crypto.Test
{
    [TestFixture]
    public class ABUtilsCryptoTest
    {

        const string privateKey = @"-----BEGIN RSA PRIVATE KEY-----
MIICXAIBAAKBgQDk6rhRYby4HS0LXJfkyDL3YZsjHEpSouWa6ErF7ZRVxTrjbm7L
6dwCdFNIwGF9PJwJiSW0p/P9OlHHUY2c4wUlDplJ2IWDfoep9xSt14A0zBa/DOTi
AKgUTQNR4KSsBouiGvvxAuj4s57/3rVPLiXwoUaEvBvU9s7ZnjQD2VxVXwIDAQAB
AoGAUvNK/xJvlDfeTrOqxthUv5e646ootHEayltKXRaOHdZuVGN7+qAvfSQx2bb8
nKkN0dbEtwX1P9mWMKe4rRUGk4uX0IbyNA11JnDFl1hGGmn84yOzZihqOG/1S/Pp
hlLav0F1x+YgokXn04YYe52kL0o7qmcKXDmwNnXhD+rFmKECQQD0EYZ7IR3HZJeV
fT5+QFtMozJaEDX/VkL2V+MYpfxAONj7DgvpV36X8XKGZka/9duzx1cZu92UbvWp
+bikGzMVAkEA8BuTQcQtJXd1Jae7m1X75/r5vcF2tiiLEtL5Zaqqd4hcPvbOVXSV
KOSZqAlVYC0YsjgGPLDozzQJUOWAa09TowJBALdFobI7/9yGUL1UOuUa9nPp6Blx
Ktr9r3LENCeCHJUtGuIKfi9OICWAjPsXOfFTcRLikSklxRF88MQeXOP9+LECQEFl
oVQWVJ2Rzcx1xPloD/Z9Oyxd1zGCFW8JG3h/ZXKtJ0LXAhfwavf6W4eTEzfg0Isq
CzjYjnBxIeBwwet4bbUCQD0jUKLOA6S3Rxu4PViOD4JLhtBevkD9kxnnYnBQaz1H
yf50eTOjn8TahgkkwtjhCaPtKwjkcMTVxOzneQptXH4=
-----END RSA PRIVATE KEY-----";
        const string publicKey = @"-----BEGIN PUBLIC KEY-----
MIGfMA0GCSqGSIb3DQEBAQUAA4GNADCBiQKBgQDk6rhRYby4HS0LXJfkyDL3YZsj
HEpSouWa6ErF7ZRVxTrjbm7L6dwCdFNIwGF9PJwJiSW0p/P9OlHHUY2c4wUlDplJ
2IWDfoep9xSt14A0zBa/DOTiAKgUTQNR4KSsBouiGvvxAuj4s57/3rVPLiXwoUaE
vBvU9s7ZnjQD2VxVXwIDAQAB
-----END PUBLIC KEY-----";

        const string privateKey2 = @"-----BEGIN RSA PRIVATE KEY-----
MIICXwIBAAKBgQCrBrnwhnUKQYu8pIXqZn2V2LcNtEyUkVaxrt0FVqEw4XDjie80
IlpQa69LowMHDlqhSXIMgtwZOY9FiSRWC4jlw55xG/y8mPj+p8AcobJFUEinbOql
cwHLBhYCguJjbMmk9EFoxuhnHWri8If+xSQldRdTr2ck8O0SOsuyFAmcbQIDAQAB
AoGBAJKgWqu+6vsXBPF/cBxtMEBXI2GJcZpyHIyLaYxZICsjLMC3ki/1P87w88H6
CO90u/jJWhEl5ANwWMf58wAeNYe4XHIbJrbQYU9gCBXTu0i1AU/DMvG4RY2BS7Yg
3nzkLaUpdJzxP+MnEkXON3m2itz/EsiWB1OovMh3lmXjnmPhAkEA1SfsBGl4kQyc
rP+UeYyiJFcHdwCIIAc3Yc0OpZPKZLLt5/Ul1IlJ8tbz2oAuqPULHo3jx/GOtbhq
42rciCIFKQJBAM1m/qdaGohTdrDEJBprLB3QoBAlXlTKe3sXXF9NV2Mek9d6ji36
CXvRWi15u3YUfNIl4FRfGB/EIepbl6QiIaUCQQC88qyGpK/ZdCKWP+BvdrhsGjFl
zbTdH0h6i3kGUWHBrdKyIV8tbZ19hAmZkLLL1pvKs+BMZtYoQ5eMjDd8/RsxAkEA
hmRdOiI6OfhiMEYlWSPGObvG/sl0bwYMxP0D81cnVjMriFEnte1jRyAzYI3FmfzN
rrIZlRqjLiWmCzDihwHOAQJBAMJdbsXqgby+lG/Bfufk0nfhqOsul4NvWQ1oFlaz
F5jG/qErQsVHV+hYXtS1O2QWyY2+OPgwrQXevhOusWo+N5k=
-----END RSA PRIVATE KEY-----";
        const string publicKey2 = @"-----BEGIN PUBLIC KEY-----
MIGfMA0GCSqGSIb3DQEBAQUAA4GNADCBiQKBgQCrBrnwhnUKQYu8pIXqZn2V2LcN
tEyUkVaxrt0FVqEw4XDjie80IlpQa69LowMHDlqhSXIMgtwZOY9FiSRWC4jlw55x
G/y8mPj+p8AcobJFUEinbOqlcwHLBhYCguJjbMmk9EFoxuhnHWri8If+xSQldRdT
r2ck8O0SOsuyFAmcbQIDAQAB
-----END PUBLIC KEY-----";

        const string privateKeyErr = @"j7DgvpV36X8XKGZka/9duzx1cZu92UbvWp
+bikGzMVAkEA8BuTQcQtJXd1Jae7m1X75/r5vcF2tiiLEtL5Zaqqd4hcPvbOVXSV
KOSZqAlVYC0YsjgGPLDozzQJUOWAa09TowJBALdFobI7/9yGUL1UOuUa9nPp6Blx
Ktr9r3LENCeCHJUtGuIKfi9OICWAjPsXOfFTcRLikSklxRF88MQeXOP9+LECQEFl
oVQWVJ2Rzcx1xPloD/Z9Oyxd1zGCFW8JG3h/Z";
        const string publicKeyErr = @"FNIwGF9PJwJiSW0p/P9OlHHUY2c4wUlDplJ
2IWDfoep9xSt14A0zBa/DOTi";

        public ABUtilsCryptoTest()
        {
            Directory.SetCurrentDirectory(TestContext.CurrentContext.TestDirectory);
        }

        [Test]
        public void GetPublicKey1()
        {
            ABRSAHelper.PublicKey key = (ABRSAHelper.PublicKey)ABRSAHelper.GetPublicKey(publicKey);
        }

        [Test]
#if DEBUG
        [Ignore("")]
#endif
        public void GetPublicKey2()
        {
            Assert.That(() => (ABRSAHelper.PublicKey)ABRSAHelper.GetPublicKey(publicKeyErr), Throws.Exception.TypeOf<System.InvalidOperationException>());
        }

        [Test]
        public void GetPrivateKey1()
        {
            ABRSAHelper.PrivateKey key = (ABRSAHelper.PrivateKey)ABRSAHelper.GetPrivateKey(privateKey);
        }

        [Test]
#if DEBUG
        [Ignore("")]
#endif
        public void GetPrivateKey2()
        {
            Assert.That(() => (ABRSAHelper.PrivateKey)ABRSAHelper.GetPrivateKey(privateKeyErr), Throws.Exception.TypeOf<System.InvalidOperationException>());
        }

        [Test]
        public void EncryptDescrypt1()
        {
            string expected = "test";

            ABRSAHelper.PrivateKey key_private = (ABRSAHelper.PrivateKey)ABRSAHelper.GetPrivateKey(privateKey);
            ABRSAHelper.PublicKey key_public = (ABRSAHelper.PublicKey)ABRSAHelper.GetPublicKey(publicKey);

            byte[] enc_textb = ABRSAHelper.Encrypt(key_private, System.Text.Encoding.Unicode.GetBytes(expected));
            string enc_text = Convert.ToBase64String(enc_textb);

            byte[] dec_textb = ABRSAHelper.Decrypt(key_public, Convert.FromBase64String(enc_text));
            string actual = System.Text.Encoding.Unicode.GetString(dec_textb);

            Assert.That(actual, Is.EqualTo(expected));
        }

        [Test]
#if DEBUG
        [Ignore("")]
#endif
        public void EncryptDescrypt2()
        {
            string expected = "test";

            ABRSAHelper.PrivateKey key_private = (ABRSAHelper.PrivateKey)ABRSAHelper.GetPrivateKey(privateKey2);
            ABRSAHelper.PublicKey key_public = (ABRSAHelper.PublicKey)ABRSAHelper.GetPublicKey(publicKey);

            byte[] enc_textb = ABRSAHelper.Encrypt(key_private, System.Text.Encoding.Unicode.GetBytes(expected));
            string enc_text = Convert.ToBase64String(enc_textb);

            Assert.That(() => ABRSAHelper.Decrypt(key_public, Convert.FromBase64String(enc_text)), Throws.Exception.TypeOf<System.ArgumentException>());
        }

        [Test]
#if DEBUG
        [Ignore("")]
#endif
        public void EncryptDescrypt3()
        {
            string expected = "test";

            ABRSAHelper.PrivateKey key_private = (ABRSAHelper.PrivateKey)ABRSAHelper.GetPrivateKey(privateKey);
            ABRSAHelper.PublicKey key_public = (ABRSAHelper.PublicKey)ABRSAHelper.GetPublicKey(publicKey2);

            byte[] enc_textb = ABRSAHelper.Encrypt(key_private, System.Text.Encoding.Unicode.GetBytes(expected));
            string enc_text = Convert.ToBase64String(enc_textb);

            Assert.That(() => ABRSAHelper.Decrypt(key_public, Convert.FromBase64String(enc_text)), Throws.Exception.TypeOf<System.ArgumentException>());
        }
    }
}

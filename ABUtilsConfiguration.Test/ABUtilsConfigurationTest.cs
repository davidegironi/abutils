using NUnit.Framework;
using System;
using System.Configuration;
using System.IO;

namespace AB.Utils.Configuration.Test
{
    [TestFixture]
    public class ABUtilsConfigurationTest
    {
        public ABUtilsConfigurationTest()
        {
            string testDirectory = TestContext.CurrentContext.TestDirectory;
            Directory.SetCurrentDirectory(testDirectory);
            AppDomain.CurrentDomain.SetData("APP_CONFIG_FILE", Path.Combine(testDirectory, "ABUtilsConfiguration.Test.dll.config"));
        }

        [Test]
        public void ABConfiguration_ReadValue1()
        {
            string expected = "Test 1";
            string actual = ABConfiguration.ReadValue("Test1");
            Assert.That(actual, Is.EqualTo(expected));
        }

        [Test]
        public void ABConfiguration_ReadValue2()
        {
            string expected = null;
            string actual = ABConfiguration.ReadValue("Testxxx");
            Assert.That(actual, Is.EqualTo(expected));
        }

        [Test]
        public void ABConfiguration_WriteValue1()
        {
            string expected = "Test 4";
            ABConfiguration.WriteValue("Test2", expected);
            string actual = ABConfiguration.ReadValue("Test2");
            Assert.That(actual, Is.EqualTo(expected));
        }

        [Test]
#if DEBUG
        [Ignore("")]
#endif
        public void ABConfiguration_WriteValue2()
        {
            string expected = "Test 4";
            Assert.That(() => ABConfiguration.WriteValue("Test4", expected), Throws.Exception.TypeOf<System.NullReferenceException>());
        }

        [Test]
        public void ABAppConfig_UseAppConfig()
        {
            Assert.That(ConfigurationManager.AppSettings["Test1"], Is.Not.Null);
            Assert.That(ConfigurationManager.AppSettings["Test10"], Is.Null);
            using (ABAppConfig.UseAppConfig("Test.config"))
            {
                Assert.That(ConfigurationManager.AppSettings["Test1"], Is.Null);
                Assert.That(ConfigurationManager.AppSettings["Test10"], Is.Not.Null);
            }
            Assert.That(ConfigurationManager.AppSettings["Test1"], Is.Not.Null);
            Assert.That(ConfigurationManager.AppSettings["Test10"], Is.Null);
        }
    }
}

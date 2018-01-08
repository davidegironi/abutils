using NUnit.Framework;
using System;
using System.Configuration;
using System.IO;

namespace AB.Utils.Archiver.Test
{
    [TestFixture]
    public class ABUtilsArchiverTest
    {
        private readonly string inputFolder1 = "";
        private readonly string inputFolder2 = "";
        private readonly string archiveFolder1 = "";
        private readonly string archiveFolder2 = "";

        public ABUtilsArchiverTest()
        {
            Directory.SetCurrentDirectory(TestContext.CurrentContext.TestDirectory);

            inputFolder1 = Path.GetFullPath(ConfigurationManager.AppSettings["InputFolder1"]);
            inputFolder2 = Path.GetFullPath(ConfigurationManager.AppSettings["InputFolder2"]);
            archiveFolder1 = Path.GetFullPath(ConfigurationManager.AppSettings["ArchiveFolder1"]);
            archiveFolder2 = Path.GetFullPath(ConfigurationManager.AppSettings["ArchiveFolder2"]);

            try
            {
                new DirectoryInfo(archiveFolder1).Delete(true);
            }
            catch { }
            try
            {
                new DirectoryInfo(archiveFolder2).Delete(true);
            }
            catch { }
            Directory.CreateDirectory(archiveFolder1);
            Directory.CreateDirectory(archiveFolder2);

            string text01input = "test";
            string file01input = inputFolder1 + "\\test.txt";
            File.WriteAllText(file01input, text01input);
        }

        [Test]
        public void ArchiveFiles1()
        {
            string[] messages = new string[] { };
            string[] errors = new string[] { };

            Assert.That(Directory.GetFiles(inputFolder1, "*.*").Length, Is.EqualTo(5 + 1));
            Assert.That(Directory.GetFiles(inputFolder2, "*.*").Length, Is.EqualTo(2));

            ABUtilsArchiver.ArchiveFilesBetween("archive", inputFolder1, archiveFolder1, new DateTime(2013, 08, 01), new DateTime(2013, 09, 01), ref messages, ref errors);
            Assert.That(errors.Length, Is.EqualTo(0));
            Assert.That(Directory.GetFiles(inputFolder1, "*.*").Length, Is.EqualTo(3 + 1));

            ABUtilsArchiver.ArchiveFilesBetween("archive", inputFolder2, archiveFolder2, new DateTime(2013, 08, 01), new DateTime(2013, 09, 01), ref messages, ref errors);
            Assert.That(errors.Length, Is.EqualTo(0));

            ABUtilsArchiver.ArchiveFileOlderThan("archive", inputFolder1, archiveFolder1, DateTime.Now.AddMonths(-1), ref messages, ref errors);
            Assert.That(errors.Length, Is.EqualTo(0));

            ABUtilsArchiver.ArchiveFileOlderThan("archive", inputFolder2, archiveFolder2, DateTime.Now.AddMonths(-1), ref messages, ref errors);
            Assert.That(errors.Length, Is.EqualTo(0));

            Assert.That(Directory.GetFiles(inputFolder1, "*.*").Length, Is.EqualTo(1));
            Assert.That(Directory.GetFiles(inputFolder2, "*.*").Length, Is.EqualTo(0));
            Assert.That(Directory.GetFiles(archiveFolder1, "*.*").Length, Is.EqualTo(2));
            Assert.That(Directory.GetFiles(archiveFolder2, "*.*").Length, Is.EqualTo(1));
        }

    }
}

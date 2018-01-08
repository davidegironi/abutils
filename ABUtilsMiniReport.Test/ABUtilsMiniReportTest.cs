using NUnit.Framework;
using System.Linq;
using System.Threading;

namespace AB.Utils.MiniReport.Test
{
    [TestFixture]
    public class ABUtilsMiniReportTest
    {
        ABUtilsMiniReport miniReportSample = null;
        ABUtilsMiniReportSampleRepository miniReportSampleRepository = null;

        public ABUtilsMiniReportTest()
        {
            miniReportSampleRepository = new ABUtilsMiniReportSampleRepository();
            miniReportSample = new ABUtilsMiniReport(miniReportSampleRepository);
        }

        [Ignore("")]
        [Test]
        public void TestUI()
        {
            ABUtilsMiniReportReturn miniReportReturn = null;

            miniReportReturn = miniReportSample.RunUI();
            Assert.That(miniReportReturn.exitStatus, Is.EqualTo(ABUtilsMiniReportReturn.ExitStatus.OK));
            Assert.That(miniReportReturn.errors.Count(), Is.EqualTo(0));
            Assert.That(miniReportReturn.retText, Is.EqualTo("sample text"));
        }

        [Test]
        public void TestRun1()
        {
            ABUtilsMiniReportReturn miniReportReturn = null;
            string[] errors = new string[] { };

            miniReportReturn = miniReportSample.Run(new ABUtilsMiniReportSampleRepository.Parameters("asd", -1));
            Assert.That(miniReportReturn.exitStatus, Is.EqualTo(ABUtilsMiniReportReturn.ExitStatus.Error));
            Assert.That(miniReportReturn.errors.Count(), Is.EqualTo(1));
            Assert.That(miniReportReturn.retText, Is.EqualTo(null));

            miniReportReturn = miniReportSample.Run(new ABUtilsMiniReportSampleRepository.Parameters("asd", 2));
            Assert.That(miniReportReturn.exitStatus, Is.EqualTo(ABUtilsMiniReportReturn.ExitStatus.OK));
            Assert.That(miniReportReturn.errors.Count(), Is.EqualTo(0));
            Assert.That(miniReportReturn.retText, Is.EqualTo("sample text"));

            miniReportSample.OnRun += miniReportSample_OnRun3;
            miniReportSample.RunAsync(new ABUtilsMiniReportSampleRepository.Parameters("asd", 2));
            Thread.Sleep(1000);
            miniReportSample.StopRun();
            Thread.Sleep(500);
            miniReportSample.OnRun += miniReportSample_OnRun3;
        }

        void miniReportSample_OnRun3(object sender, ABUtilsMiniReport.ABUtilsMiniReportReturnEventArgs e)
        {
            Assert.That(e.miniReportReturn.exitStatus, Is.EqualTo(ABUtilsMiniReportReturn.ExitStatus.Cancel));
            Assert.That(e.miniReportReturn.errors.Count(), Is.EqualTo(0));
            Assert.That(e.miniReportReturn.retText, Is.EqualTo(null));
        }
    }
}

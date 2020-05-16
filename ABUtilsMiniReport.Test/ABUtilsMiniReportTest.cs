using NUnit.Framework;
using System.Linq;
using System.Threading;

namespace AB.Utils.MiniReport.Test
{
    [TestFixture]
    public class ABUtilsMiniReportTest
    {
        public ABUtilsMiniReportTest()
        { }

        [Ignore("")]
        [Test]
        public void TestUI()
        {
            ABUtilsMiniReportSampleRepository miniReportSampleRepository = new ABUtilsMiniReportSampleRepository();
            ABUtilsMiniReport miniReportSample = new ABUtilsMiniReport(miniReportSampleRepository);

            ABUtilsMiniReportReturn miniReportReturn = null;

            miniReportReturn = miniReportSample.RunUI();
            Assert.That(miniReportReturn.exitStatus, Is.EqualTo(ABUtilsMiniReportReturn.ExitStatus.OK));
            Assert.That(miniReportReturn.errors.Count(), Is.EqualTo(0));
            Assert.That(miniReportReturn.retText, Is.EqualTo("sample text"));
        }

        [Test]
        public void TestRun0()
        {
            ABUtilsMiniReportSampleRepository miniReportSampleRepository = new ABUtilsMiniReportSampleRepository();
            ABUtilsMiniReport miniReportSample = new ABUtilsMiniReport(miniReportSampleRepository);

            ABUtilsMiniReportReturn miniReportReturn = null;

            miniReportReturn = miniReportSample.Run(new ABUtilsMiniReportSampleRepository.Parameters("asd", -1));
            Assert.That(miniReportReturn.exitStatus, Is.EqualTo(ABUtilsMiniReportReturn.ExitStatus.Error));
            Assert.That(miniReportReturn.errors.Count(), Is.EqualTo(1));
            Assert.That(miniReportReturn.retText, Is.EqualTo(null));

            miniReportReturn = miniReportSample.Run(new ABUtilsMiniReportSampleRepository.Parameters("asd", 1000));
            Assert.That(miniReportReturn.exitStatus, Is.EqualTo(ABUtilsMiniReportReturn.ExitStatus.OK));
            Assert.That(miniReportReturn.errors.Count(), Is.EqualTo(0));
            Assert.That(miniReportReturn.retText, Is.EqualTo("sample text"));
        }

        [Test]
        public void TestRun1()
        {
            ABUtilsMiniReportSampleRepository miniReportSampleRepository = new ABUtilsMiniReportSampleRepository();
            ABUtilsMiniReport miniReportSample = new ABUtilsMiniReport(miniReportSampleRepository);

            string[] errors = new string[] { };
            miniReportSample.OnRun += miniReportSample_OnRun1;
            miniReportSample.RunAsync(new ABUtilsMiniReportSampleRepository.Parameters("asd", 1000));
            Thread.Sleep(1000);
            miniReportSample.StopRun();
            Thread.Sleep(500);
            miniReportSample.OnRun -= miniReportSample_OnRun1;
        }

        void miniReportSample_OnRun1(object sender, ABUtilsMiniReport.ABUtilsMiniReportReturnEventArgs e)
        {
            Assert.That(e.miniReportReturn.exitStatus, Is.EqualTo(ABUtilsMiniReportReturn.ExitStatus.Cancel));
            Assert.That(e.miniReportReturn.errors.Count(), Is.EqualTo(0));
            Assert.That(e.miniReportReturn.retText, Is.EqualTo(null));
        }

        [Test]
        public void TestRun2()
        {
            ABUtilsMiniReportSampleRepository miniReportSampleRepository = new ABUtilsMiniReportSampleRepository();
            ABUtilsMiniReport miniReportSample = new ABUtilsMiniReport(miniReportSampleRepository, true);
            ABUtilsMiniReport.ForceAbortCancelTimeoutSeconds = 5;

            miniReportSample.OnRun += miniReportSample_OnRun2a;
            miniReportSample.RunAsync(new ABUtilsMiniReportSampleRepository.Parameters("asd", 1000));
            Thread.Sleep(1000);
            miniReportSample.StopRun();
            Thread.Sleep(500);
            miniReportSample.OnRun -= miniReportSample_OnRun2a;

            miniReportSample.OnRun += miniReportSample_OnRun2a;
            miniReportSample.RunAsync(new ABUtilsMiniReportSampleRepository.Parameters("asd", 15000));
            Thread.Sleep(1000);
            miniReportSample.StopRun();
            Thread.Sleep(6000);
            miniReportSample.OnRun -= miniReportSample_OnRun2a;
        }

        void miniReportSample_OnRun2a(object sender, ABUtilsMiniReport.ABUtilsMiniReportReturnEventArgs e)
        {
            Assert.That(e.miniReportReturn.exitStatus, Is.EqualTo(ABUtilsMiniReportReturn.ExitStatus.Cancel));
            Assert.That(e.miniReportReturn.errors.Count(), Is.EqualTo(0));
            Assert.That(e.miniReportReturn.retText, Is.EqualTo(null));
        }
    }
}

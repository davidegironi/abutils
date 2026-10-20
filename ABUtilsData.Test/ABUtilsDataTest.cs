using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml.Serialization;

namespace AB.Utils.Data.Test
{
    [TestFixture]
    public class ABUtilsDataTest
    {
        readonly string abutilsConnectionString = "";
        readonly string abutilsConnectionStringErr1 = "";

        public ABUtilsDataTest()
        {
            AppDomain.CurrentDomain.SetData("APP_CONFIG_FILE", Path.Combine(TestContext.CurrentContext.TestDirectory, "ABUtilsData.Test.dll.config"));
            abutilsConnectionString = ConfigurationManager.AppSettings["abutilsConnectionString"];
            abutilsConnectionStringErr1 = ConfigurationManager.AppSettings["abutilsConnectionStringErr1"];
        }

        private class Post
        {
            public int posts_id { get; set; }
            public string posts_name { get; set; }
            public string posts_description { get; set; }
        }
        private class VPost
        {
            public string posts_name { get; set; }
        }

        [Test]
        public void DataUtils1()
        {
            List<Post> posts = new List<Post>();
            posts.Add(new Post()
            {
                posts_id = 1,
                posts_name = "Post1",
                posts_description = "test description"
            });
            posts.Add(new Post()
            {
                posts_id = 2,
                posts_name = "Post2",
                posts_description = "test description"
            });
            IEnumerable<VPost> posts_enum = posts.Select(r =>
                new VPost()
                {
                    posts_name = r.posts_name
                });

            DataTable dt = ABDataUtils.ToDataTable<VPost>(posts_enum);

            XmlSerializer xmlSerializer = new XmlSerializer(dt.GetType());
            StringWriter textWriter = new StringWriter();
            xmlSerializer.Serialize(textWriter, dt);

            string expected = @"PAA/AHgAbQBsACAAdgBlAHIAcwBpAG8AbgA9ACIAMQAuADAAIgAgAGUAbgBjAG8AZABpAG4AZwA9ACIAdQB0AGYALQAxADYAIgA/AD4ADQAKADwARABhAHQAYQBUAGEAYgBsAGUAPgANAAoAIAAgADwAeABzADoAcwBjAGgAZQBtAGEAIABpAGQAPQAiAE4AZQB3AEQAYQB0AGEAUwBlAHQAIgAgAHgAbQBsAG4AcwA9ACIAIgAgAHgAbQBsAG4AcwA6AHgAcwA9ACIAaAB0AHQAcAA6AC8ALwB3AHcAdwAuAHcAMwAuAG8AcgBnAC8AMgAwADAAMQAvAFgATQBMAFMAYwBoAGUAbQBhACIAIAB4AG0AbABuAHMAOgBtAHMAZABhAHQAYQA9ACIAdQByAG4AOgBzAGMAaABlAG0AYQBzAC0AbQBpAGMAcgBvAHMAbwBmAHQALQBjAG8AbQA6AHgAbQBsAC0AbQBzAGQAYQB0AGEAIgA+AA0ACgAgACAAIAAgADwAeABzADoAZQBsAGUAbQBlAG4AdAAgAG4AYQBtAGUAPQAiAE4AZQB3AEQAYQB0AGEAUwBlAHQAIgAgAG0AcwBkAGEAdABhADoASQBzAEQAYQB0AGEAUwBlAHQAPQAiAHQAcgB1AGUAIgAgAG0AcwBkAGEAdABhADoATQBhAGkAbgBEAGEAdABhAFQAYQBiAGwAZQA9ACIAVgBQAG8AcwB0ACIAIABtAHMAZABhAHQAYQA6AFUAcwBlAEMAdQByAHIAZQBuAHQATABvAGMAYQBsAGUAPQAiAHQAcgB1AGUAIgA+AA0ACgAgACAAIAAgACAAIAA8AHgAcwA6AGMAbwBtAHAAbABlAHgAVAB5AHAAZQA+AA0ACgAgACAAIAAgACAAIAAgACAAPAB4AHMAOgBjAGgAbwBpAGMAZQAgAG0AaQBuAE8AYwBjAHUAcgBzAD0AIgAwACIAIABtAGEAeABPAGMAYwB1AHIAcwA9ACIAdQBuAGIAbwB1AG4AZABlAGQAIgA+AA0ACgAgACAAIAAgACAAIAAgACAAIAAgADwAeABzADoAZQBsAGUAbQBlAG4AdAAgAG4AYQBtAGUAPQAiAFYAUABvAHMAdAAiAD4ADQAKACAAIAAgACAAIAAgACAAIAAgACAAIAAgADwAeABzADoAYwBvAG0AcABsAGUAeABUAHkAcABlAD4ADQAKACAAIAAgACAAIAAgACAAIAAgACAAIAAgACAAIAA8AHgAcwA6AHMAZQBxAHUAZQBuAGMAZQA+AA0ACgAgACAAIAAgACAAIAAgACAAIAAgACAAIAAgACAAIAAgADwAeABzADoAZQBsAGUAbQBlAG4AdAAgAG4AYQBtAGUAPQAiAHAAbwBzAHQAcwBfAG4AYQBtAGUAIgAgAHQAeQBwAGUAPQAiAHgAcwA6AHMAdAByAGkAbgBnACIAIABtAGkAbgBPAGMAYwB1AHIAcwA9ACIAMAAiACAALwA+AA0ACgAgACAAIAAgACAAIAAgACAAIAAgACAAIAAgACAAPAAvAHgAcwA6AHMAZQBxAHUAZQBuAGMAZQA+AA0ACgAgACAAIAAgACAAIAAgACAAIAAgACAAIAA8AC8AeABzADoAYwBvAG0AcABsAGUAeABUAHkAcABlAD4ADQAKACAAIAAgACAAIAAgACAAIAAgACAAPAAvAHgAcwA6AGUAbABlAG0AZQBuAHQAPgANAAoAIAAgACAAIAAgACAAIAAgADwALwB4AHMAOgBjAGgAbwBpAGMAZQA+AA0ACgAgACAAIAAgACAAIAA8AC8AeABzADoAYwBvAG0AcABsAGUAeABUAHkAcABlAD4ADQAKACAAIAAgACAAPAAvAHgAcwA6AGUAbABlAG0AZQBuAHQAPgANAAoAIAAgADwALwB4AHMAOgBzAGMAaABlAG0AYQA+AA0ACgAgACAAPABkAGkAZgBmAGcAcgA6AGQAaQBmAGYAZwByAGEAbQAgAHgAbQBsAG4AcwA6AG0AcwBkAGEAdABhAD0AIgB1AHIAbgA6AHMAYwBoAGUAbQBhAHMALQBtAGkAYwByAG8AcwBvAGYAdAAtAGMAbwBtADoAeABtAGwALQBtAHMAZABhAHQAYQAiACAAeABtAGwAbgBzADoAZABpAGYAZgBnAHIAPQAiAHUAcgBuADoAcwBjAGgAZQBtAGEAcwAtAG0AaQBjAHIAbwBzAG8AZgB0AC0AYwBvAG0AOgB4AG0AbAAtAGQAaQBmAGYAZwByAGEAbQAtAHYAMQAiAD4ADQAKACAAIAAgACAAPABEAG8AYwB1AG0AZQBuAHQARQBsAGUAbQBlAG4AdAA+AA0ACgAgACAAIAAgACAAIAA8AFYAUABvAHMAdAAgAGQAaQBmAGYAZwByADoAaQBkAD0AIgBWAFAAbwBzAHQAMQAiACAAbQBzAGQAYQB0AGEAOgByAG8AdwBPAHIAZABlAHIAPQAiADAAIgAgAGQAaQBmAGYAZwByADoAaABhAHMAQwBoAGEAbgBnAGUAcwA9ACIAaQBuAHMAZQByAHQAZQBkACIAPgANAAoAIAAgACAAIAAgACAAIAAgADwAcABvAHMAdABzAF8AbgBhAG0AZQA+AFAAbwBzAHQAMQA8AC8AcABvAHMAdABzAF8AbgBhAG0AZQA+AA0ACgAgACAAIAAgACAAIAA8AC8AVgBQAG8AcwB0AD4ADQAKACAAIAAgACAAIAAgADwAVgBQAG8AcwB0ACAAZABpAGYAZgBnAHIAOgBpAGQAPQAiAFYAUABvAHMAdAAyACIAIABtAHMAZABhAHQAYQA6AHIAbwB3AE8AcgBkAGUAcgA9ACIAMQAiACAAZABpAGYAZgBnAHIAOgBoAGEAcwBDAGgAYQBuAGcAZQBzAD0AIgBpAG4AcwBlAHIAdABlAGQAIgA+AA0ACgAgACAAIAAgACAAIAAgACAAPABwAG8AcwB0AHMAXwBuAGEAbQBlAD4AUABvAHMAdAAyADwALwBwAG8AcwB0AHMAXwBuAGEAbQBlAD4ADQAKACAAIAAgACAAIAAgADwALwBWAFAAbwBzAHQAPgANAAoAIAAgACAAIAA8AC8ARABvAGMAdQBtAGUAbgB0AEUAbABlAG0AZQBuAHQAPgANAAoAIAAgADwALwBkAGkAZgBmAGcAcgA6AGQAaQBmAGYAZwByAGEAbQA+AA0ACgA8AC8ARABhAHQAYQBUAGEAYgBsAGUAPgA=";
            string actual = Convert.ToBase64String(Encoding.Unicode.GetBytes(textWriter.ToString()));

            Assert.That(actual, Is.EqualTo(expected));
        }

        [Test]
        public void MakeSqlConnection1()
        {
            SqlConnection sqlconn = ABSqlConnectionManager.MakeSqlConnection(abutilsConnectionString);

            Assert.That(sqlconn.State, Is.EqualTo(ConnectionState.Open));
        }

        [Test]
#if DEBUG
        [Ignore("")]
#endif
        public void MakeSqlConnection2()
        {
            Assert.That(() => ABSqlConnectionManager.MakeSqlConnection(abutilsConnectionStringErr1), Throws.Exception.TypeOf<System.Data.SqlClient.SqlException>());
        }

        [Test]
        public void OpenSqlConnection1()
        {
            SqlConnection sqlconn = ABSqlConnectionManager.MakeSqlConnection(abutilsConnectionString, false);
            ABSqlConnectionManager.OpenSqlConnection(sqlconn);

            Assert.That(sqlconn.State, Is.EqualTo(ConnectionState.Open));
        }

        [Test]
        public void CloseSqlConnection1()
        {
            SqlConnection sqlconn = ABSqlConnectionManager.MakeSqlConnection(abutilsConnectionString);
            ABSqlConnectionManager.CloseSqlConnection(sqlconn);

            Assert.That(sqlconn.State, Is.EqualTo(ConnectionState.Closed));
        }
    }
}

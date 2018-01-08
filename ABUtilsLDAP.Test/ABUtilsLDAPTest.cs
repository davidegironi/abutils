using AB.Utils.LDAP.Objects;
using NUnit.Framework;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;

namespace AB.Utils.LDAP.Test
{
    [TestFixture]
    public class ABUtilsLDAPTest
    {
        readonly string lDAPHostname = "";
        readonly string lDAPUsername = "";
        readonly string lDAPPassword = "";
        readonly string lDAPBase = "";

        public ABUtilsLDAPTest()
        {
            Directory.SetCurrentDirectory(TestContext.CurrentContext.TestDirectory);

            lDAPHostname = ConfigurationManager.AppSettings["LDAPHostname"];
            lDAPUsername = ConfigurationManager.AppSettings["LDAPUsername"];
            lDAPPassword = ConfigurationManager.AppSettings["LDAPPassword"];
            lDAPBase = ConfigurationManager.AppSettings["LDAPBase"];
        }

        [Test]
        public void CheckConnection1()
        {
            Assert.IsTrue(ABUtilsLDAP.CheckConnection(lDAPHostname, lDAPUsername, lDAPPassword, lDAPBase));
            Assert.IsFalse(ABUtilsLDAP.CheckConnection(lDAPHostname, lDAPUsername, lDAPPassword + "x", lDAPBase));
        }

        [Test]
        public void ListObjects1()
        {
            List<LDAPObject> ldapobjects = ABUtilsLDAP.ListObjects(lDAPHostname, lDAPUsername, lDAPPassword, lDAPBase).ToList();

            Assert.That(ldapobjects.Count, Is.EqualTo(3));
            Assert.That(ldapobjects.Where(r => r.organizationUnit == "Tests").Count(), Is.EqualTo(1));
            Assert.That(ldapobjects.Where(r => r.organizationUnit == "Groups").Count(), Is.EqualTo(1));
            Assert.That(ldapobjects.Where(r => r.organizationUnit == "Persons").Count(), Is.EqualTo(1));
        }

        [Test]
        public void HasObject1()
        {
            Assert.IsTrue(ABUtilsLDAP.HasObject(lDAPHostname, lDAPUsername, lDAPPassword, lDAPBase, "OU=Tests"));
            Assert.IsTrue(ABUtilsLDAP.HasObject(lDAPHostname, lDAPUsername, lDAPPassword, lDAPBase, "OU=Groups"));
            Assert.IsTrue(ABUtilsLDAP.HasObject(lDAPHostname, lDAPUsername, lDAPPassword, lDAPBase, "OU=Persons"));
            Assert.IsFalse(ABUtilsLDAP.HasObject(lDAPHostname, lDAPUsername, lDAPPassword, lDAPBase, "OU=xxx"));
        }

        [Test]
        public void CreateOU1()
        {
            string ouname = "Test";
            ABUtilsLDAP.DeleteObject(lDAPHostname, lDAPUsername, lDAPPassword, "OU=" + ouname + "," + "OU=Tests," + lDAPBase);

            bool ret = ABUtilsLDAP.CreateOU(lDAPHostname, lDAPUsername, lDAPPassword, "OU=Tests," + lDAPBase, ouname);
            Assert.IsTrue(ret);

            Assert.IsTrue(ABUtilsLDAP.HasObject(lDAPHostname, lDAPUsername, lDAPPassword, "OU=Tests," + lDAPBase, "OU=" + ouname));

            Assert.IsTrue(ABUtilsLDAP.DeleteObject(lDAPHostname, lDAPUsername, lDAPPassword, "OU=" + ouname + "," + "OU=Tests," + lDAPBase));
        }


        [Test]
        public void DeleteObject1()
        {
            string ouname = "Test";
            ABUtilsLDAP.DeleteObject(lDAPHostname, lDAPUsername, lDAPPassword, "OU=" + ouname + "," + "OU=Tests," + lDAPBase);

            Assert.IsTrue(ABUtilsLDAP.CreateOU(lDAPHostname, lDAPUsername, lDAPPassword, "OU=Tests," + lDAPBase, ouname));
            Assert.IsTrue(ABUtilsLDAP.CreateOU(lDAPHostname, lDAPUsername, lDAPPassword, "OU=" + ouname + "," + "OU=Tests," + lDAPBase, ouname));

            Assert.IsTrue(ABUtilsLDAP.HasObject(lDAPHostname, lDAPUsername, lDAPPassword, "OU=Tests," + lDAPBase, "OU=" + ouname));
            Assert.IsTrue(ABUtilsLDAP.HasObject(lDAPHostname, lDAPUsername, lDAPPassword, "OU=" + ouname + "," + "OU=Tests," + lDAPBase, "OU=" + ouname));

            Assert.IsTrue(ABUtilsLDAP.DeleteObject(lDAPHostname, lDAPUsername, lDAPPassword, "OU=" + ouname + "," + "OU=Tests," + lDAPBase));
            Assert.IsFalse(ABUtilsLDAP.HasObject(lDAPHostname, lDAPUsername, lDAPPassword, "OU=Tests," + lDAPBase, "OU=" + ouname));
        }

        [Test]
        public void CreateGroup1()
        {
            string groupname = "TestGroup";
            ABUtilsLDAP.DeleteObject(lDAPHostname, lDAPUsername, lDAPPassword, "CN=" + groupname + "," + "OU=Tests," + lDAPBase);

            Assert.IsTrue(ABUtilsLDAP.CreateGroup(lDAPHostname, lDAPUsername, lDAPPassword, "OU=Tests," + lDAPBase, groupname));
            Assert.IsTrue(ABUtilsLDAP.HasObject(lDAPHostname, lDAPUsername, lDAPPassword, lDAPBase, "OU=Tests"));

            Assert.IsTrue(ABUtilsLDAP.DeleteObject(lDAPHostname, lDAPUsername, lDAPPassword, "CN=" + groupname + "," + "OU=Tests," + lDAPBase));
        }

        [Test]
        public void CreateDistributionGroup1()
        {
            string groupname = "TestGroup";
            ABUtilsLDAP.DeleteObject(lDAPHostname, lDAPUsername, lDAPPassword, "CN=" + groupname + "," + "OU=Tests," + lDAPBase);

            Assert.IsTrue(ABUtilsLDAP.CreateDistributionGroup(lDAPHostname, lDAPUsername, lDAPPassword, "OU=Tests," + lDAPBase, groupname));
            Assert.IsTrue(ABUtilsLDAP.HasObject(lDAPHostname, lDAPUsername, lDAPPassword, lDAPBase, "OU=Tests"));

            Assert.IsTrue(ABUtilsLDAP.DeleteObject(lDAPHostname, lDAPUsername, lDAPPassword, "CN=" + groupname + "," + "OU=Tests," + lDAPBase));
        }

        [Test]
        public void GetUsersMemberOf1()
        {
            List<LDAPUser> ldapusers = null;

            ldapusers = new List<LDAPUser>();
            ABUtilsLDAP.GetUsersMemberOf(lDAPHostname, lDAPUsername, lDAPPassword, "CN=TestDistributionGroup1," + "OU=Groups," + lDAPBase, ref ldapusers, false);
            Assert.That(ldapusers.Count(), Is.EqualTo(1));

            ldapusers = new List<LDAPUser>();
            ABUtilsLDAP.GetUsersMemberOf(lDAPHostname, lDAPUsername, lDAPPassword, "CN=TestDistributionGroup1," + "OU=Groups," + lDAPBase, ref ldapusers, true);
            Assert.That(ldapusers.Count(), Is.EqualTo(3));

            ldapusers = new List<LDAPUser>();
            ABUtilsLDAP.GetUsersMemberOf(lDAPHostname, lDAPUsername, lDAPPassword, "CN=TestDistributionGroup2," + "OU=Groups," + lDAPBase, ref ldapusers, false);
            Assert.That(ldapusers.Count(), Is.EqualTo(1));

            ldapusers = new List<LDAPUser>();
            ABUtilsLDAP.GetUsersMemberOf(lDAPHostname, lDAPUsername, lDAPPassword, "CN=TestSecurityGroup1," + "OU=Groups," + lDAPBase, ref ldapusers, true);
            Assert.That(ldapusers.Count(), Is.EqualTo(2));

            ldapusers = new List<LDAPUser>();
            ABUtilsLDAP.GetUsersMemberOf(lDAPHostname, lDAPUsername, lDAPPassword, "CN=TestSecurityGroup2," + "OU=Groups," + lDAPBase, ref ldapusers, true);
            Assert.That(ldapusers.Count(), Is.EqualTo(0));
        }

        [Test]
        public void GetUsers1()
        {
            List<LDAPUser> ldapusers = null;

            ldapusers = new List<LDAPUser>();
            ABUtilsLDAP.GetUsers(lDAPHostname, lDAPUsername, lDAPPassword, "OU=Groups," + lDAPBase, ref ldapusers, false);
            Assert.That(ldapusers.Count(), Is.EqualTo(0));

            ldapusers = new List<LDAPUser>();
            ABUtilsLDAP.GetUsers(lDAPHostname, lDAPUsername, lDAPPassword, "OU=Persons," + lDAPBase, ref ldapusers, false);
            Assert.That(ldapusers.Count(), Is.EqualTo(3));

            ldapusers = new List<LDAPUser>();
            ABUtilsLDAP.GetUsers(lDAPHostname, lDAPUsername, lDAPPassword, "OU=SubPersons," + "OU=Persons," + lDAPBase, ref ldapusers, true);
            Assert.That(ldapusers.Count(), Is.EqualTo(1));

            ldapusers = new List<LDAPUser>();
            ABUtilsLDAP.GetUsers(lDAPHostname, lDAPUsername, lDAPPassword, "OU=Persons," + lDAPBase, ref ldapusers, true);
            Assert.That(ldapusers.Count(), Is.EqualTo(4));
        }

    }
}

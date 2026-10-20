using AB.Utils.LDAP.Objects;
using NUnit.Framework;
using System;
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
            string testDirectory = TestContext.CurrentContext.TestDirectory;
            Directory.SetCurrentDirectory(testDirectory);
            AppDomain.CurrentDomain.SetData("APP_CONFIG_FILE", Path.Combine(testDirectory, "ABUtilsLDAP.Test.dll.config"));

            lDAPHostname = ConfigurationManager.AppSettings["LDAPHostname"];
            lDAPUsername = ConfigurationManager.AppSettings["LDAPUsername"];
            lDAPPassword = ConfigurationManager.AppSettings["LDAPPassword"];
            lDAPBase = ConfigurationManager.AppSettings["LDAPBase"];
        }

        [Test]
        public void CheckConnection1()
        {
            Assert.That(ABUtilsLDAP.CheckConnection(lDAPHostname, lDAPUsername, lDAPPassword, lDAPBase), Is.EqualTo(true));
            Assert.That(ABUtilsLDAP.CheckConnection(lDAPHostname, lDAPUsername, lDAPPassword + "x", lDAPBase), Is.EqualTo(false));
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
            Assert.That(ABUtilsLDAP.HasObject(lDAPHostname, lDAPUsername, lDAPPassword, lDAPBase, "OU=Tests"), Is.EqualTo(true));
            Assert.That(ABUtilsLDAP.HasObject(lDAPHostname, lDAPUsername, lDAPPassword, lDAPBase, "OU=Groups"), Is.EqualTo(true));
            Assert.That(ABUtilsLDAP.HasObject(lDAPHostname, lDAPUsername, lDAPPassword, lDAPBase, "OU=Persons"), Is.EqualTo(true));
            Assert.That(ABUtilsLDAP.HasObject(lDAPHostname, lDAPUsername, lDAPPassword, lDAPBase, "OU=xxx"), Is.EqualTo(false));
        }

        [Test]
        public void CreateOU1()
        {
            string ouname = "Test";
            ABUtilsLDAP.DeleteObject(lDAPHostname, lDAPUsername, lDAPPassword, "OU=" + ouname + "," + "OU=Tests," + lDAPBase);

            bool ret = ABUtilsLDAP.CreateOU(lDAPHostname, lDAPUsername, lDAPPassword, "OU=Tests," + lDAPBase, ouname);
            Assert.That(ret, Is.EqualTo(true));

            Assert.That(ABUtilsLDAP.HasObject(lDAPHostname, lDAPUsername, lDAPPassword, "OU=Tests," + lDAPBase, "OU=" + ouname), Is.EqualTo(true));

            Assert.That(ABUtilsLDAP.DeleteObject(lDAPHostname, lDAPUsername, lDAPPassword, "OU=" + ouname + "," + "OU=Tests," + lDAPBase), Is.EqualTo(true));
        }


        [Test]
        public void DeleteObject1()
        {
            string ouname = "Test";
            ABUtilsLDAP.DeleteObject(lDAPHostname, lDAPUsername, lDAPPassword, "OU=" + ouname + "," + "OU=Tests," + lDAPBase);

            Assert.That(ABUtilsLDAP.CreateOU(lDAPHostname, lDAPUsername, lDAPPassword, "OU=Tests," + lDAPBase, ouname), Is.EqualTo(true));
            Assert.That(ABUtilsLDAP.CreateOU(lDAPHostname, lDAPUsername, lDAPPassword, "OU=" + ouname + "," + "OU=Tests," + lDAPBase, ouname), Is.EqualTo(true));

            Assert.That(ABUtilsLDAP.HasObject(lDAPHostname, lDAPUsername, lDAPPassword, "OU=Tests," + lDAPBase, "OU=" + ouname), Is.EqualTo(true));
            Assert.That(ABUtilsLDAP.HasObject(lDAPHostname, lDAPUsername, lDAPPassword, "OU=" + ouname + "," + "OU=Tests," + lDAPBase, "OU=" + ouname), Is.EqualTo(true));

            Assert.That(ABUtilsLDAP.DeleteObject(lDAPHostname, lDAPUsername, lDAPPassword, "OU=" + ouname + "," + "OU=Tests," + lDAPBase), Is.EqualTo(true));
            Assert.That(ABUtilsLDAP.HasObject(lDAPHostname, lDAPUsername, lDAPPassword, "OU=Tests," + lDAPBase, "OU=" + ouname), Is.EqualTo(false));
        }

        [Test]
        public void CreateGroup1()
        {
            string groupname = "TestGroup";
            ABUtilsLDAP.DeleteObject(lDAPHostname, lDAPUsername, lDAPPassword, "CN=" + groupname + "," + "OU=Tests," + lDAPBase);

            Assert.That(ABUtilsLDAP.CreateGroup(lDAPHostname, lDAPUsername, lDAPPassword, "OU=Tests," + lDAPBase, groupname), Is.EqualTo(true));
            Assert.That(ABUtilsLDAP.HasObject(lDAPHostname, lDAPUsername, lDAPPassword, lDAPBase, "OU=Tests"), Is.EqualTo(true));

            Assert.That(ABUtilsLDAP.DeleteObject(lDAPHostname, lDAPUsername, lDAPPassword, "CN=" + groupname + "," + "OU=Tests," + lDAPBase), Is.EqualTo(true));
        }

        [Test]
        public void CreateDistributionGroup1()
        {
            string groupname = "TestGroup";
            ABUtilsLDAP.DeleteObject(lDAPHostname, lDAPUsername, lDAPPassword, "CN=" + groupname + "," + "OU=Tests," + lDAPBase);

            Assert.That(ABUtilsLDAP.CreateDistributionGroup(lDAPHostname, lDAPUsername, lDAPPassword, "OU=Tests," + lDAPBase, groupname), Is.EqualTo(true));
            Assert.That(ABUtilsLDAP.HasObject(lDAPHostname, lDAPUsername, lDAPPassword, lDAPBase, "OU=Tests"), Is.EqualTo(true));

            Assert.That(ABUtilsLDAP.DeleteObject(lDAPHostname, lDAPUsername, lDAPPassword, "CN=" + groupname + "," + "OU=Tests," + lDAPBase), Is.EqualTo(true));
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

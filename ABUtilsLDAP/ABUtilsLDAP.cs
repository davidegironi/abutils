#region License
// Copyright (c) 2013 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using System;
using System.Collections.Generic;
using System.DirectoryServices;
using System.Linq;
using System.Text;
using AB.Utils.LDAP.Objects;

namespace AB.Utils.LDAP
{
    public static class ABUtilsLDAP
    {
        private enum ADS_GROUP_TYPE_ENUM : long
        {
            ADS_GROUP_TYPE_GLOBAL_GROUP = 0x00000002,
            ADS_GROUP_TYPE_DOMAIN_LOCAL_GROUP = 0x00000004,
            ADS_GROUP_TYPE_LOCAL_GROUP = 0x00000004,
            ADS_GROUP_TYPE_UNIVERSAL_GROUP = 0x00000008,
            ADS_GROUP_TYPE_SECURITY_ENABLED = 0x80000000
        };


        /// <summary>
        /// Check an LDAP connection
        /// </summary>
        /// <param name="ldapHostname"></param>
        /// <param name="ldapUsername"></param>
        /// <param name="ldapPassword"></param>
        /// <param name="ldapBase"></param>
        /// <returns></returns>
        public static bool CheckConnection(string ldapHostname, string ldapUsername, string ldapPassword, string ldapBase)
        {
            bool ret = false;
            //try ldap connection
            try
            {
                using (DirectoryEntry de = new DirectoryEntry("LDAP://" + ldapHostname + "/" + ldapBase, ldapUsername, ldapPassword, AuthenticationTypes.ReadonlyServer))
                {
                    string dename = de.Name.ToString();
                    ret = true;
                }
            }
            catch { }

            return ret;
        }


        /// <summary>
        /// List all LDAP objects under the LDAP base provided
        /// </summary>
        /// <param name="ldapHostname"></param>
        /// <param name="ldapUsername"></param>
        /// <param name="ldapPassword"></param>
        /// <param name="ldapBase"></param>
        /// <returns></returns>
        public static IList<LDAPObject> ListObjects(string ldapHostname, string ldapUsername, string ldapPassword, string ldapBase)
        {
            List<LDAPObject> ret = new List<LDAPObject>();

            try
            {
                using (DirectoryEntry de = new DirectoryEntry("LDAP://" + ldapHostname + "/" + ldapBase, ldapUsername, ldapPassword, AuthenticationTypes.ReadonlyServer))
                {
                    foreach (DirectoryEntry child in de.Children)
                    {
                        LDAPObject l = new LDAPObject();
                        l.distinguishedName = child.Properties["distinguishedName"].Value.ToString();
                        l.objectGUID = child.Properties["objectGUID"].Value.ToString();
                        try
                        {
                            l.organizationUnit = child.Properties["ou"].Value.ToString();
                        }
                        catch { }
                        try
                        {
                            l.commonName = child.Properties["cn"].Value.ToString();
                        }
                        catch { }
                        ret.Add(l);

                        child.Close();
                        child.Dispose();
                    }
                }
            }
            catch { }

            return ret;
        }


        /// <summary>
        /// Delete an LDAP object
        /// </summary>
        /// <param name="ldapHostname"></param>
        /// <param name="ldapUsername"></param>
        /// <param name="ldapPassword"></param>
        /// <param name="ldapBase"></param>
        /// <returns></returns>
        public static bool DeleteObject(string ldapHostname, string ldapUsername, string ldapPassword, string ldapBase)
        {
            bool ret = false;
            try
            {
                using (DirectoryEntry de = new DirectoryEntry("LDAP://" + ldapHostname + "/" + ldapBase, ldapUsername, ldapPassword, AuthenticationTypes.ReadonlyServer))
                {
                    de.DeleteTree();
                    de.CommitChanges();

                    ret = true;
                }
            }
            catch { }

            return ret;
        }


        /// <summary>
        /// Create an LDAP OU
        /// </summary>
        /// <param name="ldapHostname"></param>
        /// <param name="ldapUsername"></param>
        /// <param name="ldapPassword"></param>
        /// <param name="ldapBase"></param>
        /// <param name="organizationUnit"></param>
        /// <returns></returns>
        public static bool CreateOU(string ldapHostname, string ldapUsername, string ldapPassword, string ldapBase, string organizationUnit)
        {
            bool ret = false;

            try
            {
                using (DirectoryEntry de = new DirectoryEntry("LDAP://" + ldapHostname + "/" + ldapBase, ldapUsername, ldapPassword, AuthenticationTypes.ReadonlyServer))
                {
                    DirectoryEntry deou = de.Children.Add("OU=" + organizationUnit, "OrganizationalUnit");
                    deou.CommitChanges();

                    ret = true;
                }
            }
            catch { }

            return ret;
        }


        /// <summary>
        /// Check if an LDAP Object exists
        /// </summary>
        /// <param name="ldapHostname"></param>
        /// <param name="ldapUsername"></param>
        /// <param name="ldapPassword"></param>
        /// <param name="ldapBase"></param>
        /// <param name="findObject"></param>
        /// <returns></returns>
        public static bool HasObject(string ldapHostname, string ldapUsername, string ldapPassword, string ldapBase, string findObject)
        {
            bool ret = false;

            try
            {
                using (DirectoryEntry de = new DirectoryEntry("LDAP://" + ldapHostname + "/" + ldapBase, ldapUsername, ldapPassword, AuthenticationTypes.ReadonlyServer))
                {
                    try
                    {
                        DirectoryEntry childGroup = de.Children.Find(findObject);
                        ret = true;
                    }
                    catch { }
                }
            }
            catch { }

            return ret;
        }


        /// <summary>
        /// Create an LDAP Group
        /// </summary>
        /// <param name="ldapHostname"></param>
        /// <param name="ldapUsername"></param>
        /// <param name="ldapPassword"></param>
        /// <param name="ldapBase"></param>
        /// <param name="groupname"></param>
        /// <returns></returns>
        public static bool CreateGroup(string ldapHostname, string ldapUsername, string ldapPassword, string ldapBase, string groupname)
        {
            bool ret = false;

            try
            {
                using (DirectoryEntry de = new DirectoryEntry("LDAP://" + ldapHostname + "/" + ldapBase, ldapUsername, ldapPassword, AuthenticationTypes.ReadonlyServer))
                {
                    DirectoryEntry deou = de.Children.Add("CN=" + groupname, "Group");
                    deou.Properties["sAMAccountName"].Value = groupname;

                    deou.CommitChanges();

                    ret = true;
                }
            }
            catch { }

            return ret;
        }


        /// <summary>
        /// Create an LDAP Distribution Group
        /// </summary>
        /// <param name="ldapHostname"></param>
        /// <param name="ldapUsername"></param>
        /// <param name="ldapPassword"></param>
        /// <param name="ldapBase"></param>
        /// <param name="distributionGroup"></param>
        /// <returns></returns>
        public static bool CreateDistributionGroup(string ldapHostname, string ldapUsername, string ldapPassword, string ldapBase, string distributionGroup)
        {
            bool ret = false;

            try
            {
                using (DirectoryEntry de = new DirectoryEntry("LDAP://" + ldapHostname + "/" + ldapBase, ldapUsername, ldapPassword, AuthenticationTypes.ReadonlyServer))
                {
                    DirectoryEntry deou = de.Children.Add("CN=" + distributionGroup, "Group");
                    deou.Properties["sAMAccountName"].Value = distributionGroup;
                    deou.Properties["groupType"].Value = ((long)ADS_GROUP_TYPE_ENUM.ADS_GROUP_TYPE_GLOBAL_GROUP).ToString();

                    deou.CommitChanges();

                    ret = true;
                }
            }
            catch { }

            return ret;
        }


        /// <summary>
        /// Get LDAP Users members of a Group, eventually do it recursively
        /// </summary>
        /// <param name="ldapHostname"></param>
        /// <param name="ldapUsername"></param>
        /// <param name="ldapPassword"></param>
        /// <param name="ldapBase"></param>
        /// <param name="users"></param>
        /// <param name="recursive"></param>
        public static void GetUsersMemberOf(string ldapHostname, string ldapUsername, string ldapPassword, string ldapBase, ref List<LDAPUser> users, bool recursive)
        {
            List<string> traverseddir = new List<string>();
            GetUsersMemberOf(ldapHostname, ldapUsername, ldapPassword, ldapBase, ref users, ref traverseddir, recursive);
        }
        private static void GetUsersMemberOf(string ldapHostname, string ldapUsername, string ldapPassword, string ldapBase, ref List<LDAPUser> users, ref List<string> traverseddir, bool recursive)
        {
            try
            {
                using (DirectoryEntry de = new DirectoryEntry("LDAP://" + ldapHostname + "/" + ldapBase, ldapUsername, ldapPassword, AuthenticationTypes.ReadonlyServer))
                {
                    foreach (object dn in de.Properties["member"])
                    {
                        using (DirectoryEntry de2 = new DirectoryEntry("LDAP://" + ldapHostname + "/" + dn, ldapUsername, ldapPassword, AuthenticationTypes.ReadonlyServer))
                        {
                            string dncurrent = de2.Properties["distinguishedName"].Value.ToString();
                            if (de2.Properties["objectClass"].Contains("user"))
                            {
                                LDAPUser user = new LDAPUser();
                                user.commonName = de2.Properties["cn"].Value.ToString();
                                user.distinguishedName = dncurrent;
                                user.objectGUID = BitConverter.ToString((byte[])de2.Properties["objectGUID"].Value);
                                user.userPrincipalName = de2.Properties["userPrincipalName"].Value.ToString();
                                user.sAMAccountName = de2.Properties["sAMAccountName"].Value.ToString();
                                //user.isDisabled = (
                                //    (de2.Properties["userAccountControl"].Value.ToString() == "512" ||
                                //    de2.Properties["userAccountControl"].Value.ToString() == "2080" ||
                                //    de2.Properties["userAccountControl"].Value.ToString() == "66048" ||
                                //    de2.Properties["userAccountControl"].Value.ToString() == "66080") ? false : true);
                                if (users.Where(r => r.distinguishedName == dncurrent).Count() <= 0)
                                    users.Add(user);
                            }
                            else if (de2.Properties["objectClass"].Contains("group"))
                            {
                                //prevent loop
                                if (!traverseddir.Contains(dncurrent))
                                {
                                    traverseddir.Add(dncurrent);
                                    if (recursive)
                                        GetUsersMemberOf(ldapHostname, ldapUsername, ldapPassword, dncurrent, ref users, ref traverseddir, recursive);

                                }
                            }
                        }
                    }
                }
            }
            catch { }
        }


        /// <summary>
        /// Get LDAP Users, eventually do it recursively
        /// </summary>
        /// <param name="ldapHostname"></param>
        /// <param name="ldapUsername"></param>
        /// <param name="ldapPassword"></param>
        /// <param name="ldapBase"></param>
        /// <param name="users"></param>
        /// <param name="recursive"></param>
        public static void GetUsers(string ldapHostname, string ldapUsername, string ldapPassword, string ldapBase, ref List<LDAPUser> users, bool recursive)
        {
            List<string> traverseddir = new List<string>();
            GetUsers(ldapHostname, ldapUsername, ldapPassword, ldapBase, ref users, ref traverseddir, recursive);
        }
        private static void GetUsers(string ldapHostname, string ldapUsername, string ldapPassword, string ldapBase, ref List<LDAPUser> users, ref List<string> traverseddir, bool recursive)
        {
            try
            {
                using (DirectoryEntry de = new DirectoryEntry("LDAP://" + ldapHostname + "/" + ldapBase, ldapUsername, ldapPassword, AuthenticationTypes.ReadonlyServer))
                {
                    foreach (DirectoryEntry de2 in de.Children)
                    {
                        string dncurrent = de2.Properties["distinguishedName"].Value.ToString();
                        if (de2.Properties["objectClass"].Contains("user"))
                        {
                            LDAPUser user = new LDAPUser();
                            user.commonName = de2.Properties["cn"].Value.ToString();
                            user.distinguishedName = dncurrent;
                            user.objectGUID = BitConverter.ToString((byte[])de2.Properties["objectGUID"].Value);
                            user.userPrincipalName = de2.Properties["userPrincipalName"].Value.ToString();
                            user.sAMAccountName = de2.Properties["sAMAccountName"].Value.ToString();
                            //user.isDisabled = (
                            //    (de2.Properties["userAccountControl"].Value.ToString() == "512" ||
                            //    de2.Properties["userAccountControl"].Value.ToString() == "2080" ||
                            //    de2.Properties["userAccountControl"].Value.ToString() == "66048" ||
                            //    de2.Properties["userAccountControl"].Value.ToString() == "66080") ? false : true);
                            if (users.Where(r => r.distinguishedName == dncurrent).Count() <= 0)
                                users.Add(user);
                        }
                        else if (de2.Properties["objectClass"].Contains("organizationalUnit"))
                        {
                            //prevent loop
                            if (!traverseddir.Contains(dncurrent))
                            {
                                traverseddir.Add(dncurrent);
                                if (recursive)
                                    GetUsers(ldapHostname, ldapUsername, ldapPassword, dncurrent, ref users, ref traverseddir, recursive);

                            }
                        }
                    }
                }
            }
            catch { }
        }
        
    }
}

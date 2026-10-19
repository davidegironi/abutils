#region License
// Copyright (c) 2013 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using AB.Utils.LDAP.Objects;
using System;
using System.Collections.Generic;
using System.DirectoryServices;
using System.Linq;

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
        /// Check if the LDAP server is an Active Directory
        /// </summary>
        private const string ActiveDirectoryCapability = "1.2.840.113556.1.4.800";

        /// <summary>
        /// Active Directory server cache
        /// </summary>
        private static readonly Dictionary<string, bool> activeDirectoryServerCache = new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase);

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
                using (DirectoryEntry de = OpenEntry(ldapHostname, ldapBase, ldapUsername, ldapPassword))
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
                using (DirectoryEntry de = OpenEntry(ldapHostname, ldapBase, ldapUsername, ldapPassword))
                {
                    foreach (DirectoryEntry child in de.Children)
                    {
                        LDAPObject l = new LDAPObject();
                        l.distinguishedName = GetDistinguishedName(child);
                        l.objectGUID = GetPropertyString(child, "objectGUID", "entryUUID");
                        l.organizationUnit = GetPropertyString(child, "ou");
                        l.commonName = GetPropertyString(child, "cn");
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
                if (IsActiveDirectoryServer(ldapHostname, ldapUsername, ldapPassword))
                {
                    using (DirectoryEntry de = OpenEntry(ldapHostname, ldapBase, ldapUsername, ldapPassword))
                    {
                        de.DeleteTree();
                        de.CommitChanges();
                    }
                }
                else
                    DeleteOpenLDAPEntry(ldapHostname, ldapUsername, ldapPassword, ldapBase);

                ret = true;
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
                using (DirectoryEntry de = OpenEntry(ldapHostname, ldapBase, ldapUsername, ldapPassword))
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
                using (DirectoryEntry de = OpenEntry(ldapHostname, ldapBase, ldapUsername, ldapPassword))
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
            bool isActiveDirectory = IsActiveDirectoryServer(ldapHostname, ldapUsername, ldapPassword);

            try
            {
                using (DirectoryEntry de = OpenEntry(ldapHostname, ldapBase, ldapUsername, ldapPassword))
                {
                    DirectoryEntry deou = de.Children.Add("CN=" + groupname, isActiveDirectory ? "Group" : "groupOfNames");
                    if (isActiveDirectory)
                        deou.Properties["sAMAccountName"].Value = groupname;
                    else
                        deou.Properties["member"].Value = "CN=" + groupname + "," + ldapBase;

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
            bool isActiveDirectory = IsActiveDirectoryServer(ldapHostname, ldapUsername, ldapPassword);

            try
            {
                using (DirectoryEntry de = OpenEntry(ldapHostname, ldapBase, ldapUsername, ldapPassword))
                {
                    DirectoryEntry deou = de.Children.Add("CN=" + distributionGroup, isActiveDirectory ? "Group" : "groupOfNames");
                    if (isActiveDirectory)
                    {
                        deou.Properties["sAMAccountName"].Value = distributionGroup;
                        deou.Properties["groupType"].Value = ((long)ADS_GROUP_TYPE_ENUM.ADS_GROUP_TYPE_GLOBAL_GROUP).ToString();
                    }
                    else
                    {
                        deou.Properties["member"].Value = "CN=" + distributionGroup + "," + ldapBase;
                    }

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


        /// <summary>
        /// Get LDAP Users members of a Group, eventually do it recursively
        /// </summary>
        /// <param name="ldapHostname"></param>
        /// <param name="ldapUsername"></param>
        /// <param name="ldapPassword"></param>
        /// <param name="ldapBase"></param>
        /// <param name="users"></param>
        /// <param name="traverseddir"></param>
        /// <param name="recursive"></param>
        private static void GetUsersMemberOf(string ldapHostname, string ldapUsername, string ldapPassword, string ldapBase, ref List<LDAPUser> users, ref List<string> traverseddir, bool recursive)
        {
            try
            {
                using (DirectoryEntry de = OpenEntry(ldapHostname, ldapBase, ldapUsername, ldapPassword))
                {
                    foreach (object dn in de.Properties["member"])
                    {
                        using (DirectoryEntry de2 = OpenEntry(ldapHostname, dn.ToString(), ldapUsername, ldapPassword))
                        {
                            string dncurrent = GetDistinguishedName(de2);
                            if (HasObjectClass(de2, "user", "person", "organizationalPerson", "inetOrgPerson"))
                            {
                                LDAPUser user = CreateLDAPUser(de2, dncurrent);
                                if (users.Where(r => r.distinguishedName == dncurrent).Count() <= 0)
                                    users.Add(user);
                            }
                            else if (HasObjectClass(de2, "group", "groupOfNames", "groupOfUniqueNames", "posixGroup"))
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


        /// <summary>
        /// Get LDAP Users, eventually do it recursively
        /// </summary>
        /// <param name="ldapHostname"></param>
        /// <param name="ldapUsername"></param>
        /// <param name="ldapPassword"></param>
        /// <param name="ldapBase"></param>
        /// <param name="users"></param>
        /// <param name="traverseddir"></param>
        /// <param name="recursive"></param>
        private static void GetUsers(string ldapHostname, string ldapUsername, string ldapPassword, string ldapBase, ref List<LDAPUser> users, ref List<string> traverseddir, bool recursive)
        {
            try
            {
                using (DirectoryEntry de = OpenEntry(ldapHostname, ldapBase, ldapUsername, ldapPassword))
                {
                    foreach (DirectoryEntry de2 in de.Children)
                    {
                        string dncurrent = GetDistinguishedName(de2);
                        if (HasObjectClass(de2, "user", "person", "organizationalPerson", "inetOrgPerson"))
                        {
                            LDAPUser user = CreateLDAPUser(de2, dncurrent);
                            if (users.Where(r => r.distinguishedName == dncurrent).Count() <= 0)
                                users.Add(user);
                        }
                        else if (HasObjectClass(de2, "organizationalUnit"))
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


        /// <summary>
        /// Check if the LDAP server is an Active Directory
        /// </summary>
        /// <param name="ldapHostname"></param>
        /// <param name="ldapUsername"></param>
        /// <param name="ldapPassword"></param>
        /// <returns></returns>
        private static bool IsActiveDirectoryServer(string ldapHostname, string ldapUsername, string ldapPassword)
        {
            string cacheKey = ldapHostname ?? string.Empty;
            lock (activeDirectoryServerCache)
            {
                bool cachedResult;
                if (activeDirectoryServerCache.TryGetValue(cacheKey, out cachedResult))
                    return cachedResult;
            }

            bool isActiveDirectory;
            if (!TryDetectActiveDirectory(ldapHostname, null, null, out isActiveDirectory) &&
                !TryDetectActiveDirectory(ldapHostname, ldapUsername, ldapPassword, out isActiveDirectory))
                return true;

            lock (activeDirectoryServerCache)
            {
                activeDirectoryServerCache[cacheKey] = isActiveDirectory;
            }

            return isActiveDirectory;
        }


        /// <summary>
        /// Try to detect if the LDAP server is an Active Directory
        /// </summary>
        /// <param name="ldapHostname"></param>
        /// <param name="ldapUsername"></param>
        /// <param name="ldapPassword"></param>
        /// <param name="isActiveDirectory"></param>
        /// <returns></returns>
        private static bool TryDetectActiveDirectory(string ldapHostname, string ldapUsername, string ldapPassword, out bool isActiveDirectory)
        {
            isActiveDirectory = false;
            try
            {
                using (DirectoryEntry rootDse = new DirectoryEntry("LDAP://" + ldapHostname + "/RootDSE", ldapUsername, ldapPassword, AuthenticationTypes.None))
                {
                    //get supportedCapabilities
                    foreach (object capability in rootDse.Properties["supportedCapabilities"])
                    {
                        if (String.Equals(capability.ToString(), ActiveDirectoryCapability, StringComparison.OrdinalIgnoreCase))
                        {
                            isActiveDirectory = true;
                            break;
                        }
                    }
                }

                return true;
            }
            catch
            {
                return false;
            }
        }


        /// <summary>
        /// Open a DirectoryEntry for the specified LDAP server and base
        /// </summary>
        /// <param name="ldapHostname"></param>
        /// <param name="ldapBase"></param>
        /// <param name="ldapUsername"></param>
        /// <param name="ldapPassword"></param>
        /// <returns></returns>
        private static DirectoryEntry OpenEntry(string ldapHostname, string ldapBase, string ldapUsername, string ldapPassword)
        {
            AuthenticationTypes authenticationType = IsActiveDirectoryServer(ldapHostname, ldapUsername, ldapPassword)
                ? AuthenticationTypes.ReadonlyServer
                : AuthenticationTypes.None;

            return new DirectoryEntry("LDAP://" + ldapHostname + "/" + ldapBase, ldapUsername, ldapPassword, authenticationType);
        }


        /// <summary>
        /// Get a property value
        /// </summary>
        /// <param name="entry"></param>
        /// <param name="propertyNames"></param>
        /// <returns></returns>
        private static string GetPropertyString(DirectoryEntry entry, params string[] propertyNames)
        {
            foreach (string propertyName in propertyNames)
            {
                try
                {
                    object value = entry.Properties[propertyName].Value;
                    if (value is byte[])
                        return BitConverter.ToString((byte[])value);
                    if (value != null)
                        return value.ToString();
                }
                catch { }
            }

            return null;
        }


        /// <summary>
        /// Get the DN 
        /// </summary>
        /// <param name="entry"></param>
        /// <returns></returns>
        private static string GetDistinguishedName(DirectoryEntry entry)
        {
            string distinguishedName = GetPropertyString(entry, "distinguishedName");
            if (!String.IsNullOrEmpty(distinguishedName))
                return distinguishedName;

            string path = entry.Path;
            int pathSeparator = path.IndexOf('/', 7);
            return pathSeparator >= 0 ? path.Substring(pathSeparator + 1) : path;
        }


        /// <summary>
        /// Check if the DirectoryEntry has one of the specified object classes
        /// </summary>
        /// <param name="entry"></param>
        /// <param name="classNames"></param>
        /// <returns></returns>
        private static bool HasObjectClass(DirectoryEntry entry, params string[] classNames)
        {
            foreach (object objectClass in entry.Properties["objectClass"])
            {
                foreach (string className in classNames)
                {
                    if (String.Equals(objectClass.ToString(), className, StringComparison.OrdinalIgnoreCase))
                        return true;
                }
            }

            return false;
        }


        /// <summary>
        /// Create an LDAPUser object
        /// </summary>
        /// <param name="entry"></param>
        /// <param name="distinguishedName"></param>
        /// <returns></returns>
        private static LDAPUser CreateLDAPUser(DirectoryEntry entry, string distinguishedName)
        {
            LDAPUser user = new LDAPUser();
            user.commonName = GetPropertyString(entry, "cn");
            user.distinguishedName = distinguishedName;
            user.objectGUID = GetPropertyString(entry, "objectGUID", "entryUUID");
            user.userPrincipalName = GetPropertyString(entry, "userPrincipalName", "mail");
            user.sAMAccountName = GetPropertyString(entry, "sAMAccountName", "uid");
            return user;
        }


        /// <summary>
        /// Delete an LDAP entry and all its children recursively
        /// </summary>
        /// <param name="ldapHostname"></param>
        /// <param name="ldapUsername"></param>
        /// <param name="ldapPassword"></param>
        /// <param name="distinguishedName"></param>
        private static void DeleteOpenLDAPEntry(string ldapHostname, string ldapUsername, string ldapPassword, string distinguishedName)
        {
            using (DirectoryEntry entry = OpenEntry(ldapHostname, distinguishedName, ldapUsername, ldapPassword))
            {
                List<string> childDistinguishedNames = new List<string>();
                foreach (DirectoryEntry child in entry.Children)
                {
                    childDistinguishedNames.Add(GetDistinguishedName(child));
                    child.Dispose();
                }

                foreach (string childDistinguishedName in childDistinguishedNames)
                    DeleteOpenLDAPEntry(ldapHostname, ldapUsername, ldapPassword, childDistinguishedName);

                using (DirectoryEntry parent = entry.Parent)
                {
                    parent.Children.Remove(entry);
                    parent.CommitChanges();
                }
            }
        }
    }
}

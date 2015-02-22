#region License
// Copyright (c) 2013 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

namespace AB.Utils.LDAP.Objects
{
    public class LDAPUser
    {
        public string objectGUID { get; set; }
        public string sAMAccountName { get; set; }
        public string commonName { get; set; }
        public string distinguishedName { get; set; }
        public string userPrincipalName { get; set; }
    }
}

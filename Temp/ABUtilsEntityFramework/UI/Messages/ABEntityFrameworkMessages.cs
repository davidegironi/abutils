#region License
// Copyright (c) 2013 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using System.Windows.Forms;

namespace AB.Utils.EntityFramework.UI.Messages
{
    public static class ABEntityFrameworkMessages
    {
        public static void MessageBoxSaveChangesError()
        {
            MessageBox.Show("Error updating data!", "Alert", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}

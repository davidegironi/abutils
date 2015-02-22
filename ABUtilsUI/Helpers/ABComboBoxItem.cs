#region License
// Copyright (c) 2013 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using System;

namespace AB.Utils.UI.Helpers
{
    public class ABComboBoxItem
    {
        public string Id { get; private set; }
        public string Name { get; private set; }

        /// <summary>
        /// ABComboBoxItem constructor
        /// </summary>
        /// <param name="id"></param>
        /// <param name="name"></param>
        public ABComboBoxItem(string id, string name)
        {
            this.Id = id;
            this.Name = name;
        }

        /// <summary>
        /// Return the instance of the Item value as a string
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            if (Name.Length > 70)
                return Name.Substring(0, 70) + "...";
            else
                return Name;
        }

        /// <summary>
        /// Select the active item by Id
        /// </summary>
        /// <param name="combobox"></param>
        /// <param name="id"></param>
        public static void SelectItemById(System.Windows.Forms.ComboBox combobox, Nullable<int> id)
        {
            combobox.SelectedIndex = -1;
            foreach (ABComboBoxItem i in combobox.Items)
            {
                try
                {
                    if (Convert.ToInt32(i.Id) == id)
                    {
                        combobox.SelectedItem = i;
                        break;
                    }
                }
                catch (FormatException) { }
                catch (OverflowException) { }
            }
        }
    }
}

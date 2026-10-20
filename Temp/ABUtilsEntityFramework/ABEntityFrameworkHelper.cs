#region License
// Copyright (c) 2013 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Core.Objects;
using System.Data.Entity.Infrastructure;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;

namespace AB.Utils.EntityFramework
{
    public static class ABEntityFrameworkHelper
    {
        /// <summary>
        /// Undo the changes in the Context level
        /// </summary>
        /// <param name="context"></param>
        public static void UndoChanges(DbContext context)
        {
            //undo all changes
            foreach (DbEntityEntry entry in context.ChangeTracker.Entries())
            {
                switch (entry.State)
                {
                    case EntityState.Modified:
                        entry.Reload();
                        break;
                    case EntityState.Added:
                        entry.State = EntityState.Detached;
                        break;
                    case EntityState.Deleted:
                        entry.Reload();
                        break;
                    default:
                        break;
                }
            }
        }
        
        /// <summary>
        /// Try save changes in the Context level, if error reached undo changes in Context
        /// </summary>
        /// <param name="context"></param>
        public static void SaveChangesWithUndo(DbContext context)
        {
            try
            {
                context.SaveChanges();
            }
            catch
            {
                UndoChanges(context);
            }
        }
        
        /// <summary>
        /// Get the context database name
        /// </summary>
        /// <param name="context"></param>
        /// <returns></returns>
        public static string GetDatabase(DbContext context)
        {
            string connectString = context.Database.Connection.ConnectionString.ToString();
            SqlConnectionStringBuilder builder = new SqlConnectionStringBuilder(connectString);
            return builder.InitialCatalog;
        }

        /// <summary>
        /// Get primary keys of an entity entry
        /// </summary>
        /// <param name="context"></param>
        /// <param name="entityEntry"></param>
        /// <returns></returns>
        public static IDictionary<string, object> GetEntityEntryKeyPairs(DbContext context, DbEntityEntry entityEntry)
        {
            Dictionary<string, object> selectedKeyPair = new Dictionary<string, object>();

            try
            {
                selectedKeyPair = DbContextToObjectContext(context).ObjectStateManager.GetObjectStateEntry(entityEntry.Entity).EntityKey.EntityKeyValues.ToDictionary(kv => kv.Key, kv => kv.Value);
            }
            catch { }

            return selectedKeyPair;
        }

        /// <summary>
        /// Get primary keys of an entity entry
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="context"></param>
        /// <param name="entity"></param>
        /// <returns></returns>
        public static IDictionary<string, object> GetEntityEntryKeyPairs<T>(DbContext context, T entity)
            where T : class
        {
            DbEntityEntry entityEntry = ABEntityFrameworkHelper.EntityToDbEntityEntry<T>(context, entity);

            return GetEntityEntryKeyPairs(context, entityEntry);
        }

        /// <summary>
        /// Get the database table mapped by an entity entry
        /// </summary>
        /// <param name="context"></param>
        /// <param name="entityEntry"></param>
        /// <returns></returns>
        public static string GetEntityEntryTableName(DbContext context, DbEntityEntry entityEntry)
        {
            string table = null;

            try
            {
                Type t = ObjectContext.GetObjectType(entityEntry.Entity.GetType());
                MethodInfo method = typeof(ABEntityFrameworkHelper).GetMethod("GetTableName");
                MethodInfo genericMethod = method.MakeGenericMethod(t);
                table = genericMethod.Invoke(null, new object[] { ((IObjectContextAdapter)context).ObjectContext }).ToString();

                //exclude bracket
                try
                {
                    MatchCollection matches = new Regex("\\[(?<table>.*?)\\]").Matches(table);
                    Match match = matches[matches.Count - 1];
                    table = match.Groups["table"].Value;
                }
                catch { }
            }
            catch { }

            return table;
        }

        /// <summary>
        /// Get the database table mapped by an entity entry
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="context"></param>
        /// <param name="entity"></param>
        /// <returns></returns>
        public static string GetEntityEntryTableName<T>(DbContext context, T entity)
            where T : class
        {
            DbEntityEntry entityEntry = ABEntityFrameworkHelper.EntityToDbEntityEntry<T>(context, entity);

            return GetEntityEntryTableName(context, entityEntry);
        }

        /// <summary>
        /// Get the database table name mapped by an entity entry
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="context"></param>
        /// <returns></returns>
        public static string GetTableName<T>(this ObjectContext context)
            where T : class
        {
            string table = null;

            try
            {
                string sql = context.CreateObjectSet<T>().ToTraceString();
                Regex regex = new Regex("FROM (?<table>.*) AS");
                Match match = regex.Match(sql);

                table = match.Groups["table"].Value;
            }
            catch { }

            return table;
        }

        /// <summary>
        /// Transform a typed entity to DbEntityEntry
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="context"></param>
        /// <param name="entity"></param>
        /// <returns></returns>
        public static DbEntityEntry EntityToDbEntityEntry<T>(this DbContext context, T entity)
            where T : class
        {
            return context.Entry<T>(entity);
        }

        /// <summary>
        /// Convert a DbContext to ObjectContext
        /// </summary>
        /// <param name="context"></param>
        /// <returns></returns>
        public static ObjectContext DbContextToObjectContext(DbContext context)
        {
            return ((IObjectContextAdapter)context).ObjectContext;
        }
    }

}

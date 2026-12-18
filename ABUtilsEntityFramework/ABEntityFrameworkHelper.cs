#region License
// Copyright (c) 2013 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

#if NETFRAMEWORK
using System;
using System.Collections.Generic;
using System.Data.Entity.Core.Objects;
using System.Data.Entity.Infrastructure;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using Context = System.Data.Entity.DbContext;
using ContextEntry = System.Data.Entity.Infrastructure.DbEntityEntry;
using EntityState = System.Data.Entity.EntityState;
using TableContext = System.Data.Entity.Core.Objects.ObjectContext;
#elif NETCOREAPP3_1_OR_GREATER
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Data.Common;
using Context = Microsoft.EntityFrameworkCore.DbContext;
using ContextEntry = Microsoft.EntityFrameworkCore.ChangeTracking.EntityEntry;
using EntityState = Microsoft.EntityFrameworkCore.EntityState;
using TableContext = Microsoft.EntityFrameworkCore.DbContext;
#endif

namespace AB.Utils.EntityFramework
{
    public static class ABEntityFrameworkHelper
    {
        /// <summary>
        /// Undo the changes in the Context level
        /// </summary>
        /// <param name="context"></param>
        public static void UndoChanges(Context context)
        {
            foreach (ContextEntry entry in context.ChangeTracker.Entries())
            {
                switch (entry.State)
                {
                    case EntityState.Modified:
                    case EntityState.Deleted:
                        entry.Reload();
                        break;
                    case EntityState.Added:
                        entry.State = EntityState.Detached;
                        break;
                }
            }
        }

        /// <summary>
        /// Try save changes in the Context level, if error reached undo changes in Context
        /// </summary>
        /// <param name="context"></param>
        public static void SaveChangesWithUndo(Context context)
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
        public static string GetDatabase(Context context)
        {
#if NETFRAMEWORK
            string connectString = context.Database.Connection.ConnectionString;
            SqlConnectionStringBuilder builder = new SqlConnectionStringBuilder(connectString);
            return builder.InitialCatalog;
#elif NETCOREAPP3_1_OR_GREATER
            var connection = context.Database.GetDbConnection();
            if (!string.IsNullOrEmpty(connection.Database))
                return connection.Database;

            var builder = new DbConnectionStringBuilder
            {
                ConnectionString = connection.ConnectionString
            };

            if (builder.TryGetValue("Initial Catalog", out object database))
                return database?.ToString();
            if (builder.TryGetValue("Database", out database))
                return database?.ToString();

            return string.Empty;
#endif
        }

        /// <summary>
        /// Get primary keys of an entity entry
        /// </summary>
        /// <param name="context"></param>
        /// <param name="entityEntry"></param>
        /// <returns></returns>
        public static IDictionary<string, object> GetEntityEntryKeyPairs(Context context, ContextEntry entityEntry)
        {
#if NETFRAMEWORK
            var selectedKeyPair = new Dictionary<string, object>();

            try
            {
                selectedKeyPair = DbContextToObjectContext(context)
                    .ObjectStateManager
                    .GetObjectStateEntry(entityEntry.Entity)
                    .EntityKey.EntityKeyValues
                    .ToDictionary(kv => kv.Key, kv => kv.Value);
            }
            catch { }

            return selectedKeyPair;
#elif NETCOREAPP3_1_OR_GREATER
            var selectedKeyPair = new Dictionary<string, object>();

            try
            {
                var primaryKey = entityEntry.Metadata.FindPrimaryKey();
                if (primaryKey == null)
                    return selectedKeyPair;

                foreach (var property in primaryKey.Properties)
                    selectedKeyPair[property.Name] = entityEntry.Property(property.Name).CurrentValue;
            }
            catch { }

            return selectedKeyPair;
#endif
        }

        /// <summary>
        /// Get primary keys of an entity entry
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="context"></param>
        /// <param name="entity"></param>
        /// <returns></returns>
        public static IDictionary<string, object> GetEntityEntryKeyPairs<T>(Context context, T entity)
            where T : class
        {
            ContextEntry entityEntry = EntityToDbEntityEntry(context, entity);
            return GetEntityEntryKeyPairs(context, entityEntry);
        }

        /// <summary>
        /// Get the database table mapped by an entity entry
        /// </summary>
        /// <param name="context"></param>
        /// <param name="entityEntry"></param>
        /// <returns></returns>
        public static string GetEntityEntryTableName(Context context, ContextEntry entityEntry)
        {
#if NETFRAMEWORK
            string table = null;

            try
            {
                Type entityType = ObjectContext.GetObjectType(entityEntry.Entity.GetType());
                MethodInfo method = typeof(ABEntityFrameworkHelper).GetMethod("GetTableName");
                MethodInfo genericMethod = method.MakeGenericMethod(entityType);
                table = genericMethod.Invoke(null, new object[] { ((IObjectContextAdapter)context).ObjectContext }).ToString();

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
#elif NETCOREAPP3_1_OR_GREATER
            try
            {
                return entityEntry.Metadata.GetTableName();
            }
            catch
            {
                return null;
            }
#endif
        }

        /// <summary>
        /// Get the database table mapped by an entity entry
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="context"></param>
        /// <param name="entity"></param>
        /// <returns></returns>
        public static string GetEntityEntryTableName<T>(Context context, T entity)
            where T : class
        {
            ContextEntry entityEntry = EntityToDbEntityEntry(context, entity);
            return GetEntityEntryTableName(context, entityEntry);
        }

        /// <summary>
        /// Get the database table name mapped by an entity type
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="context"></param>
        /// <returns></returns>
        public static string GetTableName<T>(this TableContext context)
            where T : class
        {
#if NETFRAMEWORK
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
#elif NETCOREAPP3_1_OR_GREATER
            try
            {
                return context.Model.FindEntityType(typeof(T))?.GetTableName();
            }
            catch
            {
                return null;
            }
#endif
        }

        /// <summary>
        /// Transform a typed entity to the corresponding EntityEntry
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="context"></param>
        /// <param name="entity"></param>
        /// <returns></returns>
        public static ContextEntry EntityToDbEntityEntry<T>(this Context context, T entity)
            where T : class
        {
            return context.Entry(entity);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Convert a DbContext to ObjectContext
        /// </summary>
        /// <param name="context"></param>
        /// <returns></returns>
        public static ObjectContext DbContextToObjectContext(Context context)
        {
            return ((IObjectContextAdapter)context).ObjectContext;
        }
#endif
    }
}

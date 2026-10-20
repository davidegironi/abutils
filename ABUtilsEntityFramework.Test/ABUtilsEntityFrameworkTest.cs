#if NETFRAMEWORK
using AB.Utils.EntityFramework.SampleModel.Entity;
#else
using AB.Utils.EntityFramework.SampleModel.Entity.Context;
using AB.Utils.EntityFramework.SampleModel.Entity.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using System.Configuration;
using tst_abutilstestEntities = AB.Utils.EntityFramework.SampleModel.Entity.Context.tst_abutilstestEntitiesContext;
#endif
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace AB.Utils.EntityFramework.Test
{
    [TestFixture]
    public class ABUtilsEntityFrameworkTest
    {
        tst_abutilstestEntities context = null;

        public ABUtilsEntityFrameworkTest()
        {
            Directory.SetCurrentDirectory(TestContext.CurrentContext.TestDirectory);

#if NET8_0_OR_GREATER
            AppContext.SetData("APP_CONFIG_FILE", Path.Combine(TestContext.CurrentContext.TestDirectory, "ABUtilsEntityFramework.Test.dll.config"));
#endif
#if NETCOREAPP3_1
            var options = new DbContextOptionsBuilder<tst_abutilstestEntities>()
                .UseSqlServer(GetConfiguredConnectionString())
                .Options;
            context = new tst_abutilstestEntities(options);
#else
            context = new tst_abutilstestEntities();
#endif
        }

#if !NETFRAMEWORK
        private static string GetConfiguredConnectionString()
        {
#if NETCOREAPP3_1
            string configPath = Path.Combine(TestContext.CurrentContext.TestDirectory, "ABUtilsEntityFramework.Test.dll.config");
            var configuration = ConfigurationManager.OpenMappedExeConfiguration(
                new ExeConfigurationFileMap { ExeConfigFilename = configPath },
                ConfigurationUserLevel.None);
            string connectionString = configuration.AppSettings.Settings["tst_abutilstestEntitiesConnectionString"]?.Value;
#else
            string connectionString = ConfigurationManager.AppSettings["tst_abutilstestEntitiesConnectionString"];
#endif
            if (!string.IsNullOrWhiteSpace(connectionString))
                return connectionString;

            throw new ConfigurationErrorsException("The tst_abutilstestEntitiesConnectionString appSetting is not configured.");
        }
#endif

        public void ClearData()
        {
            context.poststotags.RemoveRange(context.poststotags);
            context.tags.RemoveRange(context.tags);
            context.comments.RemoveRange(context.comments);
            context.posts.RemoveRange(context.posts);
            context.blogs.RemoveRange(context.blogs);

            try
            {
                context.SaveChanges();
            }
            catch { }
        }

        public void AddTestData()
        {
            ClearData();

            blogs _blogs = null;
            posts _posts = null;
            comments _comments = null;
            tags _tags = null;
            poststotags _poststotags = null;


            //add blog
            _blogs = new blogs();
            _blogs.blogs_title = "Blog1";
            _blogs.blogs_description = "test description";
            context.blogs.Add(_blogs);

            try
            {
                context.SaveChanges();
            }
            catch { }

            //add post
            _posts = new posts();
            _posts.blogs_id = context.blogs.Where(a => a.blogs_title == "Blog1").FirstOrDefault().blogs_id;
            _posts.posts_title = "Post1";
            _posts.posts_text = "test text 1";
            _posts.posts_username = "username";
            _posts.posts_email = "username@email.com";
            context.posts.Add(_posts);

            try
            {
                context.SaveChanges();
            }
            catch { }

            //edit post1
            _posts = context.posts.Where(a => a.posts_title == "Post1").FirstOrDefault();
            _posts.blogs_id = context.blogs.Where(a => a.blogs_title == "Blog1").FirstOrDefault().blogs_id;
            _posts.posts_title = "Post1";
            _posts.posts_text = "test text 2";
            _posts.posts_username = "username";
            _posts.posts_email = "username@email.com";

            try
            {
                context.SaveChanges();
            }
            catch { }

            //edit post2
            _posts = context.posts.Where(a => a.posts_title == "Post1").FirstOrDefault();
            _posts.blogs_id = context.blogs.Where(a => a.blogs_title == "Blog1").FirstOrDefault().blogs_id;
            _posts.posts_title = "Post1";
            _posts.posts_text = "test text 3";
            _posts.posts_username = "username";
            _posts.posts_email = "username@email.com";

            try
            {
                context.SaveChanges();
            }
            catch { }

            //add tags
            _tags = new tags();
            _tags.tags_name = "Tag1";
            context.tags.Add(_tags);
            _tags = new tags();
            _tags.tags_name = "Tag2";
            context.tags.Add(_tags);

            try
            {
                context.SaveChanges();
            }
            catch { }

            //add poststotags
            _poststotags = new poststotags();
            _poststotags.posts_id = context.posts.Where(a => a.posts_title == "Post1").FirstOrDefault().posts_id;
            _poststotags.tags_id = context.tags.Where(a => a.tags_name == "Tag1").FirstOrDefault().tags_id;
            context.poststotags.Add(_poststotags);
            _poststotags = new poststotags();
            _poststotags.posts_id = context.posts.Where(a => a.posts_title == "Post1").FirstOrDefault().posts_id;
            _poststotags.tags_id = context.tags.Where(a => a.tags_name == "Tag2").FirstOrDefault().tags_id;
            context.poststotags.Add(_poststotags);

            //add comments
            _comments = new comments();
            _comments.posts_id = context.posts.Where(a => a.posts_title == "Post1").FirstOrDefault().posts_id;
            _comments.comments_text = "test text 1";
            _comments.comments_username = "username";
            _comments.comments_email = "username@email.com";
            context.comments.Add(_comments);

            try
            {
                context.SaveChanges();
            }
            catch { }
        }

        [Test]
        public void UndoChanges1()
        {
            ClearData();

            //add blog
            blogs _blogs = new blogs();
            _blogs.blogs_title = "Blog1";
            _blogs.blogs_description = "test description";
            context.blogs.Add(_blogs);

            ABEntityFrameworkHelper.UndoChanges(context);

            try
            {
                context.SaveChanges();
            }
            catch { }

            int expected = 0;
            int actual = context.blogs.ToList().Count();

            Assert.That(actual, Is.EqualTo(expected));
        }

        [Test]
        public void UndoChanges2()
        {
            ClearData();

            //add blog
            blogs _blogs = new blogs();
            _blogs.blogs_title = "Blog1";
            _blogs.blogs_description = "test description";
            context.blogs.Add(_blogs);

            try
            {
                context.SaveChanges();
            }
            catch { }

            context.blogs.RemoveRange(context.blogs.Where(r => r.blogs_title == "Blog1"));

            ABEntityFrameworkHelper.UndoChanges(context);

            try
            {
                context.SaveChanges();
            }
            catch { }

            int expected = 1;
            int actual = context.blogs.ToList().Count();

            Assert.That(actual, Is.EqualTo(expected));
        }

        [Test]
        public void UndoChanges3()
        {
            ClearData();

            //add blog
            blogs _blogs = new blogs();
            _blogs.blogs_title = "Blog1";
            _blogs.blogs_description = "test description";
            context.blogs.Add(_blogs);

            try
            {
                context.SaveChanges();
            }
            catch { }

            int blogs_id = _blogs.blogs_id;

            context.blogs.Where(r => r.blogs_id == blogs_id).FirstOrDefault().blogs_title = "Blog2";

            ABEntityFrameworkHelper.UndoChanges(context);

            try
            {
                context.SaveChanges();
            }
            catch { }

            string expected = "Blog1";
            string actual = context.blogs.Where(r => r.blogs_id == blogs_id).FirstOrDefault().blogs_title;

            Assert.That(actual, Is.EqualTo(expected));
        }

        [Test]
        public void SaveChangesWithUndo1()
        {
            ClearData();

            posts _posts = null;

            //add blog
            blogs _blogs = new blogs();
            _blogs.blogs_title = "Blog1";
            _blogs.blogs_description = "test description";
            context.blogs.Add(_blogs);

            try
            {
                context.SaveChanges();
            }
            catch { }

            //add post1 (error)
            _posts = new posts();
            _posts.posts_title = "Post1";
            _posts.posts_text = "test text 1";
            _posts.posts_username = "username";
            _posts.posts_email = "username@email.com";
            context.posts.Add(_posts);

            //do this with an undo, or you will encounter problems when saving next record
            ABEntityFrameworkHelper.SaveChangesWithUndo(context);

            int expected = 0;
            int actual = context.posts.ToList().Count();

            Assert.That(actual, Is.EqualTo(expected));

            //add post2
            _posts = new posts();
            _posts.blogs_id = context.blogs.Where(a => a.blogs_title == "Blog1").FirstOrDefault().blogs_id;
            _posts.posts_title = "Post1";
            _posts.posts_text = "test text 1";
            _posts.posts_username = "username";
            _posts.posts_email = "username@email.com";
            context.posts.Add(_posts);

            try
            {
                context.SaveChanges();
            }
            catch { }

            int expected2 = 1;
            int actual2 = context.posts.ToList().Count();

            Assert.That(actual2, Is.EqualTo(expected2));
        }

        [Test]
        public void GetDatabase1()
        {
#if NETFRAMEWORK
            string expected = "tst_abutilstest";
            string actual = ABEntityFrameworkHelper.GetDatabase(context);
#else
            string expected = new SqlConnectionStringBuilder(GetConfiguredConnectionString()).InitialCatalog;
            string actual = ABEntityFrameworkHelper.GetDatabase(context);
#endif

            Assert.That(actual, Is.EqualTo(expected));
        }

        [Test]
        public void GetEntityEntryKeyPairs1()
        {
            blogs _blogs = context.blogs.Where(a => a.blogs_title == "Blog1").FirstOrDefault();

            IDictionary<string, object> expected = new Dictionary<string, object>()
            {
                {"blogs_id", _blogs.blogs_id}
            };

            IDictionary<string, object> actual = ABEntityFrameworkHelper.GetEntityEntryKeyPairs<blogs>(context, _blogs);

            Assert.That(expected, Is.EqualTo(actual));
        }

        [Test]
        public void GetEntityEntryTableName1()
        {
            blogs _blogs = context.blogs.Where(a => a.blogs_title == "Blog1").FirstOrDefault();

            string expected = "blogs";

            string actual = ABEntityFrameworkHelper.GetEntityEntryTableName<blogs>(context, _blogs);

            Assert.That(expected, Is.EqualTo(actual));
        }
    }
}

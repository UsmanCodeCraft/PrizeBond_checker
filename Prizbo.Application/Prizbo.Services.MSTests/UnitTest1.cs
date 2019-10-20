using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;
using AutoMapper;
using Moq;
using System.Linq;
using Prizbo.Data;
using Prizbo.Models;
using Prizbo.Common.Enumerations;
using Prizbo.Services;
using Prizbo.Repositories;
using System.Threading.Tasks;
using System;
using System.Collections.Generic;

namespace Prizbo.Services.MSTests
{
    [TestClass]
    public class UnitTest1
    {
        [TestMethod]
        public void TestMethod1()
        {
            using(var sw = new StringWriter())
            {
                Assert.AreEqual("s", "s");
            }
        }

        [TestMethod]
        public async Task GetByIdAsyncTest()
        {
            try
            {
                var context = new DataContext();
                var mapper = new Mock<IMapper>();
                var repository = new PrizeBondDrawResultRepository(context);
                var manager = new PrizeBondDrawResultManager(repository, mapper.Object);
                var obj = await manager.GetAsync(11);
                Assert.IsTrue(obj != null);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [TestMethod]
        public async Task SearchAsyncTest()
        {
            try
            {
                var context = new DataContext();
                var mapper = new Mock<IMapper>();
                var repository = new PrizeBondDrawResultRepository(context);
                var manager = new PrizeBondDrawResultManager(repository, mapper.Object);
                var obj = await manager.SearchPrizeBondAsync(6, 80 ,new List<string>() { "1694", "1689", "1693" });
                Assert.IsTrue(obj != null);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}

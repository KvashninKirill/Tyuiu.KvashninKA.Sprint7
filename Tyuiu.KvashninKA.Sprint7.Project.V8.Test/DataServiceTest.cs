using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;
using Tyuiu.KvashninKA.Sprint7.Project.V8.Lib;

namespace Tyuiu.KvashninKA.Sprint7.Project.V8.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidLoadFromFile()
        {
            DataService ds = new DataService();

            List<string[]> res = ds.LoadFromFile("InPutFileProjectV8.csv");

            string[] wait =
            {
                "01.04.2026",
                "01.04.2026",
                "А125КТ72",
                "КамАЗ",
                "Иванов И.И.",
                "Тюмень",
                "Тобольск",
                "247",
                "12",
                "76"
            };

            CollectionAssert.AreEqual(wait, res[0]);
        }

        [TestMethod]
        public void ValidSaveToFile()
        {
            DataService ds = new DataService();

            List<string[]> trips = ds.LoadFromFile("InPutFileProjectV8.csv");

            string tempPath = Path.GetTempFileName();

            try
            {
                ds.SaveToFile(tempPath, trips);

                List<string[]> res = ds.LoadFromFile(tempPath);

                Assert.HasCount(trips.Count, res);

                for (int i = 0; i < trips.Count; i++)
                {
                    CollectionAssert.AreEqual(trips[i], res[i]);
                }
            }
            finally
            {
                File.Delete(tempPath);
            }
        }

        [TestMethod]
        public void ValidGetStatistics()
        {
            DataService ds = new DataService();

            List<string[]> trips = ds.LoadFromFile("InPutFileProjectV8.csv");

            decimal[] res = ds.GetStatistics(trips);

            decimal[] wait = { 1789m, 357.8m, 205m, 789m };

            CollectionAssert.AreEqual(wait, res);
        }
        [TestMethod]
        public void ValidSearch()
        {
            DataService ds = new DataService();

            List<string[]> trips = ds.LoadFromFile("InPutFileProjectV8.csv");

            List<string[]> res = ds.Search(trips, "иванов");

            Assert.HasCount(2, res);

            CollectionAssert.AreEqual(trips[0], res[0]);
            CollectionAssert.AreEqual(trips[3], res[1]);
        }
        [TestMethod]
        public void ValidFilter()
        {
            DataService ds = new DataService();

            List<string[]> trips = ds.LoadFromFile("InPutFileProjectV8.csv");

            List<string[]> res = ds.Filter(trips, "Тобольск");

            Assert.HasCount(1, res);

            CollectionAssert.AreEqual(trips[0], res[0]);
        }
        [TestMethod]
        public void ValidSort()
        {
            DataService ds = new DataService();

            List<string[]> trips = ds.LoadFromFile("InPutFileProjectV8.csv");

            ds.Sort(trips, 7, true);

            Assert.AreEqual("205", trips[0][7]);
            Assert.AreEqual("789", trips[4][7]);

            ds.Sort(trips, 7, false);

            Assert.AreEqual("789", trips[0][7]);
            Assert.AreEqual("205", trips[4][7]);
        }
        [TestMethod]
        public void ValidCheckRow()
        {
            DataService ds = new DataService();

            string[] row =
            {
        "01.04.2026",
        "02.04.2026",
        "А125КТ72",
        "КамАЗ",
        "Иванов И.И.",
        "Тюмень",
        "Тобольск",
        "247",
        "12",
        "76"
    };

            Assert.IsTrue(ds.CheckRow(row));

            row[7] = "-100";

            Assert.IsFalse(ds.CheckRow(row));
        }
        [TestMethod]
        public void ValidGetMileage()
        {
            DataService ds = new DataService();

            List<string[]> trips = ds.LoadFromFile("InPutFileProjectV8.csv");

            List<KeyValuePair<string, decimal>> res = ds.GetMileage(trips);

            Assert.HasCount(5, res);

            Assert.AreEqual("Сургут", res[0].Key);

            Assert.AreEqual(789m, res[0].Value);
        }
    }

}


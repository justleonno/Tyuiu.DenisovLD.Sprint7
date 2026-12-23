using Microsoft.VisualStudio.TestTools.UnitTesting;
using Project.V2.Lib;
using System.Text;
namespace Project.V2.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        DataService ds = new DataService();
        [TestMethod]
        public void ShopClassTest()
        {

            string temppath = Path.GetTempFileName();
            string testContent = "Номер;Название;Адрес;Телефон;Выручка\n" +
                                     "101;Продукты 24;ул. Республики, 45;+7 (3452) 55-12-34;1450000\n" +
                                     "102;Свежий Хлеб;ул. Мельникайте, 88;+7 (3452) 44-98-10;890000";
            File.WriteAllText(temppath, testContent, Encoding.UTF8);
            List<Shop> res = ds.LoadFromFile(temppath);
            Assert.AreEqual("Свежий Хлеб", res[2].name);
            if (File.Exists(temppath))
            {
                File.Delete(temppath);
            }
        }
        [TestMethod]
        public void testmethodcount()
        {
            string temppath = Path.GetTempFileName();
            string testContent = "Номер;Название;Адрес;Телефон;Выручка\n" +
                                     "101;Продукты 24;ул. Республики, 45;+7 (3452) 55-12-34;1450000\n" +
                                     "102;Свежий Хлеб;ул. Мельникайте, 88;+7 (3452) 44-98-10;890000";
            File.WriteAllText(temppath, testContent, Encoding.UTF8);
            List<Shop> res = ds.LoadFromFile(temppath);
            Assert.AreEqual(ds.CountShops(res), 2);
            if (File.Exists(temppath))
            {
                File.Delete(temppath);
            }
        }
        [TestMethod]
        public void testmethodsum()
        {
            string temppath = Path.GetTempFileName();
            string testContent = "Номер;Название;Адрес;Телефон;Выручка\n" +
                                     "101;Продукты 24;ул. Республики, 45;+7 (3452) 55-12-34;1450000\n" +
                                     "102;Свежий Хлеб;ул. Мельникайте, 88;+7 (3452) 44-98-10;890000";
            File.WriteAllText(temppath, testContent, Encoding.UTF8);
            List<Shop> res = ds.LoadFromFile(temppath);
            Assert.AreEqual(ds.SumShops(res), 1450000 + 890000);
            if (File.Exists(temppath))
            {
                File.Delete(temppath);
            }
        }
        [TestMethod]
        public void testmethodavg()
        {
            string temppath = Path.GetTempFileName();
            string testContent = "Номер;Название;Адрес;Телефон;Выручка\n" +
                                     "101;Продукты 24;ул. Республики, 45;+7 (3452) 55-12-34;1450000\n" +
                                     "102;Свежий Хлеб;ул. Мельникайте, 88;+7 (3452) 44-98-10;890000";
            File.WriteAllText(temppath, testContent, Encoding.UTF8);
            List<Shop> res = ds.LoadFromFile(temppath);
            Assert.AreEqual(ds.AverageShops(res), (1450000 + 890000) / 2);
            if (File.Exists(temppath))
            {
                File.Delete(temppath);
            }
        }
        [TestMethod]
        public void testmethodmin()
        {
            string temppath = Path.GetTempFileName();
            string testContent = "Номер;Название;Адрес;Телефон;Выручка\n" +
                                     "101;Продукты 24;ул. Республики, 45;+7 (3452) 55-12-34;1450000\n" +
                                     "102;Свежий Хлеб;ул. Мельникайте, 88;+7 (3452) 44-98-10;890000";
            File.WriteAllText(temppath, testContent, Encoding.UTF8);
            List<Shop> res = ds.LoadFromFile(temppath);
            Assert.AreEqual(ds.MinShops(res), 890000);
            if (File.Exists(temppath))
            {
                File.Delete(temppath);
            }
        }
        [TestMethod]
        public void testmethodmax()
        {
            string temppath = Path.GetTempFileName();
            string testContent = "Номер;Название;Адрес;Телефон;Выручка\n" +
                                     "101;Продукты 24;ул. Республики, 45;+7 (3452) 55-12-34;1450000\n" +
                                     "102;Свежий Хлеб;ул. Мельникайте, 88;+7 (3452) 44-98-10;890000";
            File.WriteAllText(temppath, testContent, Encoding.UTF8);
            List<Shop> res = ds.LoadFromFile(temppath);
            Assert.AreEqual(ds.MaxShops(res), 1450000);
            if (File.Exists(temppath))
            {
                File.Delete(temppath);
            }
        }
    }
}

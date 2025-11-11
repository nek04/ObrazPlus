using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Data;
using ОбразПлюс;

namespace UnitTestProject2
{
    [TestClass]
    public class ProductionCalculatorTests
    {
        private DatabaseManager dbManager;
        private string query = $"SELECT M.MaterialName, MT.MaterialTypeName, ISNULL(SUM(MP.RequiredQuantity), 0) AS RequiredQuantity, M.MinCount, M.InStock, M.Price, M.Measurement, M.InPackage FROM Materials AS M\r\nINNER JOIN Material_products AS MP ON M.MaterialID = MP.MaterialID\r\nINNER JOIN Material_type AS MT ON M.MaterialTypeID = MT.MaterialTypeID\r\nGROUP BY M.MaterialID, M.MaterialName, MT.MaterialTypeName, M.MinCount, M.InStock, M.Price, M.Measurement, M.InPackage";

        [TestInitialize]
        public void Setup()
        {
            dbManager = new DatabaseManager();
        }

        private int CalculateProductionQuantity(int productTypeId, int materialTypeId, int materialAmount)
        {
            try
            {
                double param1 = 0;
                double param2 = 0;

                string queryProd = $"SELECT Coefficient FROM product_type WHERE ProductTypeID = {productTypeId}";
                DataTable prodData = dbManager.GetData(queryProd);
                if (prodData.Rows.Count == 0)
                    return -1;
                else
                    param1 = (double)prodData.Rows[0]["Coefficient"];

                string queryMat = $"SELECT Percentage FROM material_type WHERE MaterialTypeID = {materialTypeId}";
                DataTable matData = dbManager.GetData(queryMat);
                if (matData.Rows.Count == 0)
                    return -1;
                else
                    param2 = (double)matData.Rows[0]["Percentage"];

                double effectiveMaterial = materialAmount * (1 - (param2 / 100.0));

                int productCount = (int)Math.Floor(effectiveMaterial / param1);

                return productCount;
            }
            catch
            {
                return -1;
            }
        }

        [TestMethod]
        public void SuccessfulLogin()
        {
            string login = "jdjdjdjd@mail.ru";
            string password = "qwerty1";
            DataTable logins = dbManager.GetData($"SELECT * FROM users WHERE Login = '{login}' AND Password = '{password}'");
            bool result = logins.Rows.Count > 0;

            Assert.AreEqual(true, result);
        }

        [TestMethod]
        public void CalculateProductionQuantity_NonExistingMaterial_ReturnsMinusOne()
        {
            int result = CalculateProductionQuantity(1, 99, 100);

            Assert.AreEqual(-1, result);
        }

        [TestMethod]
        public void CalculateProductionQuantity_ZeroMaterialAmount_ReturnsZero()
        {
            int result = CalculateProductionQuantity(1, 1, 0);

            Assert.AreEqual(0, result);
        }

        [TestMethod]
        public void UserIsAdmin()
        {
            string login = "jdjdjdjd@mail.ru";
            string password = "qwerty1";
            DataTable logins = dbManager.GetData($"SELECT * FROM users WHERE Login = '{login}' AND Password = '{password}' AND Role = 'Администратор'");
            bool result = logins.Rows.Count > 0;

            Assert.AreEqual(true, result);
        }

        [TestMethod]
        public void ApplyFilterAndSort_FindAMaterials()
        {
            string search = "мет";
            DataTable materials = dbManager.GetData(query);
            DataView view = new DataView(materials);
            view.RowFilter = $"MaterialTypeName LIKE '%{search}%'";
            int result = view.Count;

            Assert.AreEqual(true, result > 0);
        }
    }
}

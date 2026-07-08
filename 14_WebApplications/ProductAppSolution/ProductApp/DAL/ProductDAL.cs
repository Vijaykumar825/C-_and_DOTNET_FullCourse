using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Models;
using System.Collections.Generic;

namespace DAL
{
    public class ProductDAL
    {
        private readonly string connectionString;

        public ProductDAL(IConfiguration config)
        {
            connectionString = config.GetConnectionString("DefaultConnection");
        }

        private SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }

        // INSERT
        public void AddProduct(Product product)
        {
            using SqlConnection con = GetConnection();
            using SqlCommand cmd = new SqlCommand("sp_InsertProduct", con);

            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@ProductName", product.ProductName);
            cmd.Parameters.AddWithValue("@Category", product.Category);
            cmd.Parameters.AddWithValue("@Price", product.Price);

            con.Open();
            cmd.ExecuteNonQuery();
        }

        // GET ALL
        public List<Product> GetAllProducts()
        {
            List<Product> list = new List<Product>();

            using SqlConnection con = GetConnection();
            using SqlCommand cmd = new SqlCommand("sp_GetAllProducts", con);

            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            con.Open();
            SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                list.Add(new Product
                {
                    ProductId = (int)reader["ProductId"],
                    ProductName = reader["ProductName"].ToString(),
                    Category = reader["Category"].ToString(),
                    Price = (decimal)reader["Price"]
                });
            }

            return list;
        }

        // UPDATE
        public void UpdateProduct(Product product)
        {
            using SqlConnection con = GetConnection();
            using SqlCommand cmd = new SqlCommand("sp_UpdateProduct", con);

            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@ProductId", product.ProductId);
            cmd.Parameters.AddWithValue("@ProductName", product.ProductName);
            cmd.Parameters.AddWithValue("@Category", product.Category);
            cmd.Parameters.AddWithValue("@Price", product.Price);

            con.Open();
            cmd.ExecuteNonQuery();
        }

        // DELETE
        public void DeleteProduct(int id)
        {
            using SqlConnection con = GetConnection();
            using SqlCommand cmd = new SqlCommand("sp_DeleteProduct", con);

            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ProductId", id);

            con.Open();
            cmd.ExecuteNonQuery();
        }
    }
}
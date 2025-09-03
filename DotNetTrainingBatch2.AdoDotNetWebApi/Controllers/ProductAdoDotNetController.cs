using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace DotNetTrainingBatch2.AdoDotNetWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductAdoDotNetController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        public ProductAdoDotNetController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        [HttpGet]
        public IActionResult GetProducts()
        {
            
            string connectionString = _configuration.GetConnectionString("DbConnection")!;

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string query = "SELECT * FROM Tbl_Product WHERE DeleteFlag = 0;";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    SqlDataReader reader = command.ExecuteReader();
                    List<ProductModel> products = new List<ProductModel>();

                    while (reader.Read())
                    {
                        ProductModel product = new ProductModel
                        {
                            ProductId = Convert.ToInt32(reader["ProductId"]),
                            ProductCode = Convert.ToString(reader["ProductCode"]),
                            ProductName = Convert.ToString(reader["ProductName"]),
                            Price = Convert.ToDecimal(reader["Price"]),
                            DeleteFlag = Convert.ToBoolean(reader["DeleteFlag"])
                        };
                        products.Add(product);
                    }

                    connection.Close();
                    return Ok(products);
                }
            }
        }

        [HttpGet("{id}")]
        public IActionResult GetProductById(int id)
        {
            string connectionString = _configuration.GetConnectionString("DbConnection")!;
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string query = "SELECT * FROM Tbl_Product WHERE ProductId = @ProductId AND DeleteFlag = 0;";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ProductId", id);
                    SqlDataReader reader = command.ExecuteReader();

                    if (reader.Read())
                    {
                        ProductModel product = new ProductModel
                        {
                            ProductId = Convert.ToInt32(reader["ProductId"]),
                            ProductCode = Convert.ToString(reader["ProductCode"]),
                            ProductName = Convert.ToString(reader["ProductName"]),
                            Price = Convert.ToDecimal(reader["Price"]),
                            DeleteFlag = Convert.ToBoolean(reader["DeleteFlag"])
                        };
                        connection.Close();
                        return Ok(product);
                    }
                    else
                    {
                        connection.Close();
                        return NotFound("Product not found.");
                    }
                }
            }
        }

        [HttpPost]
        public IActionResult CreateProduct(ProductRequestModel requestModel)
        {
            string connectionString = _configuration.GetConnectionString("DbConnection")!;
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string query = @"INSERT INTO Tbl_Product (ProductCode, ProductName, Price, DeleteFlag) 
                                 VALUES (@ProductCode, @ProductName, @Price, 0)";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ProductCode", requestModel.ProductCode);
                    command.Parameters.AddWithValue("@ProductName", requestModel.ProductName);
                    command.Parameters.AddWithValue("@Price", requestModel.Price);

                    int result = command.ExecuteNonQuery();
                    connection.Close();

                    return Ok(result > 0 ? "Saving Successful." : "Saving Failed.");
                }
            }
        }

        [HttpPatch("{id}")]
        public IActionResult UpdateProduct(int id, ProductRequestModel requestModel)
        {
            string connectionString = _configuration.GetConnectionString("DbConnection")!;
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string query = @"UPDATE Tbl_Product 
                                 SET ProductCode = @ProductCode, 
                                     ProductName = @ProductName, 
                                     Price = @Price 
                                 WHERE ProductId = @ProductId";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ProductId", id);
                    command.Parameters.AddWithValue("@ProductCode", requestModel.ProductCode);
                    command.Parameters.AddWithValue("@ProductName", requestModel.ProductName);
                    command.Parameters.AddWithValue("@Price", requestModel.Price);

                    int result = command.ExecuteNonQuery();
                    connection.Close();

                    return Ok(result > 0 ? "Updating Successful." : "Updating Failed.");
                }
            }
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteProduct(int id)
        {
            string connectionString = _configuration.GetConnectionString("DbConnection")!;
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string query = "UPDATE Tbl_Product SET DeleteFlag = 1 WHERE ProductId = @ProductId";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ProductId", id);

                    int result = command.ExecuteNonQuery();
                    connection.Close();

                    return Ok(result > 0 ? "Deleting Successful." : "Deleting Failed.");
                }
            }
        }

        public class ProductModel
        {
            public int ProductId { get; set; }
            public string ProductCode { get; set; }
            public string ProductName { get; set; }
            public decimal Price { get; set; }
            public bool DeleteFlag { get; set; }
        }

        public class ProductRequestModel
        {
            public string ProductCode { get; set; }
            public string ProductName { get; set; }
            public decimal Price { get; set; }
        }
    }
}

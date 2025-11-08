using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;

namespace DemoLib.Models.Clients
{
    public class MySQLClientsModel : IClientsModel
    {
        private List<Client> clients = new List<Client>();
        private const string connStr = "server=localhost;user=root;password=vertrigo;port=3306;database=demodb;";

        public int GetClientsCount()
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connStr))
                {
                    connection.Open();

                    string sql = "SELECT COUNT(id) FROM clients;";
                    MySqlCommand command = new MySqlCommand(sql, connection);
                    int result = Convert.ToInt32(command.ExecuteScalar().ToString());

                    return result;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public List<Client> ReadAllClients()
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connStr))
                {
                    connection.Open();

                    string sql = "SELECT id, client_name, phone, mail, description, image_path FROM clients;";
                    MySqlCommand command = new MySqlCommand(sql, connection);

                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Client client = new Client(reader.GetInt32(0));

                            client.Name = reader.GetString(1);
                            client.Phone = reader.GetString(2);
                            client.Mail = reader.GetString(3);
                            client.Description = reader.GetString(4);
                            client.ImagePath = reader.GetString(5);

                            clients.Add(client);
                        }
                    }

                    foreach (Client client in clients)
                    {
                        string orderQuery = "SELECT article, date, price, count FROM orders WHERE client_id = " + client.Id + ";";
                        MySqlCommand orderCommand = new MySqlCommand(orderQuery, connection);
                        using (MySqlDataReader orderReader = orderCommand.ExecuteReader())
                        {
                            while (orderReader.Read())
                            {
                                OrderRecord orderRecord = new OrderRecord();
                                orderRecord.NameProduct = orderReader.GetString(0);
                                orderRecord.SaleDate = orderReader.GetDateTime(1);
                                orderRecord.Price = orderReader.GetDouble(2);
                                orderRecord.Count = orderReader.GetInt32(3);

                                client.Order.AddRecord(orderRecord);
                            }
                        }
                    }

                    return clients;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public int GenerateNextID()
        {
            return clients.Count + 1;
        }

        public void AddClient(Client client)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connStr))
                {

                    connection.Open();
                    string addClientSql = 
                                "INSERT INTO clients (id, client_name, phone, mail, description, image_path)"
                                + " VALUES (@id, @client_name, @phone, @mail, @description, @image_path);";

                    MySqlCommand command = new MySqlCommand(addClientSql, connection);

                    command.Parameters.AddWithValue("@id", client.Id);
                    command.Parameters.AddWithValue("@client_name", client.Name);
                    command.Parameters.AddWithValue("@phone", client.Phone);
                    command.Parameters.AddWithValue("@mail", client.Mail);
                    command.Parameters.AddWithValue("@description", client.Description);
                    command.Parameters.AddWithValue("@image_path", client.ImagePath);

                    command.ExecuteNonQuery();

                }
            }

            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void RemoveClient(Client client)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connStr))
                {
                    connection.Open();
                    string sql = "DELETE FROM clients WHERE id = @id;";
                    MySqlCommand command = new MySqlCommand(sql, connection);

                    command.Parameters.AddWithValue("@id", client.Id);

                    command.ExecuteNonQuery();
                }
            }

            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void EditClient(Client client)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connStr))
                {
                    connection.Open();
                    string sql = "UPDATE clients SET client_name = @client_name, phone = @phone, mail = @mail, " +
                                 "description = @description, imagePath = @image_path WHERE id = @id;";
                    MySqlCommand command = new MySqlCommand(sql, connection);

                    command.Parameters.AddWithValue("@client_name", client.Name);
                    command.Parameters.AddWithValue("@phone", client.Phone);
                    command.Parameters.AddWithValue("@mail", client.Mail);
                    command.Parameters.AddWithValue("@description", client.Description);
                    command.Parameters.AddWithValue("@image_path", client.ImagePath);
                    command.Parameters.AddWithValue("@id", client.Id);

                    command.ExecuteNonQuery();
                }
            }

            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void AddOrder(OrderRecord order, int idClient)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connStr))
                {
                    connection.Open();
                    string sql = "INSERT INTO orders (client_id, article, date, price, count) VALUES (@client_id, @article, @date, @price, @count);";
                    MySqlCommand command = new MySqlCommand(sql, connection);

                    command.Parameters.AddWithValue("@client_id", idClient);
                    command.Parameters.AddWithValue("@article", order.NameProduct);
                    command.Parameters.AddWithValue("@date", order.SaleDate);
                    command.Parameters.AddWithValue("@price", order.Price);
                    command.Parameters.AddWithValue("@count", order.Count);

                    command.ExecuteNonQuery();
                }
            }

            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void DeleteOrder(OrderRecord order)
        {
            try
            { 
                using (MySqlConnection connection = new MySqlConnection(connStr))
                {
                    connection.Open();
                    string sql = "DELETE FROM orders WHERE article = @name;";
                    MySqlCommand command = new MySqlCommand(sql, connection);

                    command.Parameters.AddWithValue("@name", order.NameProduct);

                    command.ExecuteNonQuery();
                }
            }

            catch (Exception ex)
            { 
                throw ex;
            }
        }
    }
}
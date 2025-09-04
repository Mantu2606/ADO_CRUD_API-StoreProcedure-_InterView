using MantuAPi.Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace MantuAPi.DAL
{
    public class UserRepository : IUserRepository
    {
        private readonly string _connectionStrings;

        public UserRepository(IConfiguration config)
        {
            _connectionStrings = config.GetConnectionString("Crud");
        }

        public string delete(int id)
        {
            using SqlConnection con = new SqlConnection(_connectionStrings);
            using SqlCommand cmd = new SqlCommand("sp_CrudUser", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Action", "DELETE");
            cmd.Parameters.AddWithValue("@UserId", id);

            con.Open();
            cmd.ExecuteNonQuery();
            return "Deleted Successfully";
        }

        public List<UserDto> GetAll()
        {
            List<UserDto> users = new();

            using SqlConnection con = new SqlConnection(_connectionStrings);
            using SqlCommand cmd = new SqlCommand("sp_CrudUser", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Action", "GETALL");

            con.Open();
            using SqlDataReader dr = cmd.ExecuteReader(); 
                {
                // 1️⃣ First result: Users with LocationName
                while (dr.Read())
                {
                    users.Add(new UserDto
                    {
                        UserId = Convert.ToInt32(dr["UserId"]),
                        Name = dr["Name"].ToString(),
                        Phone = dr["Phone"].ToString(),
                        Email = dr["Email"].ToString(),
                        Gender = dr["Gender"].ToString(),
                        Address = dr["Address"].ToString(),
                        Salary = Convert.ToDecimal(dr["Salary"]),
                        PhotoUrl = dr["PhotoUrl"].ToString(),
                        Language = dr["Language"].ToString(),
                        Department = dr["Department"].ToString(),
                        LocationID = Convert.ToInt32(dr["LocationID"]),
                        LocationName = dr["LocationName"].ToString(),  // ✅ LocationName
                        HabitIds = new List<int>(),
                        HabitNames = new List<string>()
                    });
                }

                // 2️⃣ Second result: Habits
                if (dr.NextResult())
                {
                    while (dr.Read())
                    {
                        int uid = Convert.ToInt32(dr["UserId"]);
                        int habitId = Convert.ToInt32(dr["HabbitId"]);
                        string habitName = dr["HabitName"].ToString();

                        // Find user in list
                        var user = users.Find(u => u.UserId == uid);
                        if (user != null)
                        {
                            user.HabitIds.Add(habitId);
                            user.HabitNames.Add(habitName);
                        }
                    }
                }
            }

            return users;
        }

        public UserDto GetById(int id)
        {

            UserDto userDTO = null; 
            using SqlConnection con = new SqlConnection(_connectionStrings);
            using SqlCommand cmd = new SqlCommand("sp_CrudUser", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Action", "GET");
            cmd.Parameters.AddWithValue("@UserId", id);

            con.Open();
           using SqlDataReader dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                userDTO = new UserDto
                {
                    UserId = Convert.ToInt32(dr["UserId"]),
                    Name = dr["Name"].ToString(),
                    Phone = dr["Phone"].ToString(),
                    Email = dr["Email"].ToString(),
                    Gender = dr["Gender"].ToString(),
                    Address = dr["Address"].ToString(),
                    Salary = Convert.ToDecimal(dr["Salary"]),
                    PhotoUrl = dr["PhotoUrl"].ToString(),
                    Language = dr["Language"].ToString(),
                    Department = dr["Department"].ToString(),
                    LocationID = Convert.ToInt32(dr["LocationID"]),
                    HabitIds = new List<int>()
                };
            }
            if (dr.NextResult() && userDTO != null)
            {
                while (dr.Read())
                {
                    userDTO.HabitIds.Add(Convert.ToInt32(dr["HabbitId"]));
                }
            }

            return userDTO;
        }

        public string Insert(User user)
        {
            using SqlConnection con = new SqlConnection(_connectionStrings);
            using SqlCommand cmd = new SqlCommand("sp_CrudUser", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Action", "Insert");
            cmd.Parameters.AddWithValue("@Name", user.Name);
            cmd.Parameters.AddWithValue("@Phone", user.Phone);
            cmd.Parameters.AddWithValue("@Email", user.Email);
            cmd.Parameters.AddWithValue("@Password", user.Password);
            cmd.Parameters.AddWithValue("@Gender", user.Gender);
            cmd.Parameters.AddWithValue("@Address", user.Address);
            cmd.Parameters.AddWithValue("@Salary", user.Salary);
            cmd.Parameters.AddWithValue("@PhotoUrl", user.PhotoUrl);
            cmd.Parameters.AddWithValue("@Language", user.Language);
            cmd.Parameters.AddWithValue("@Department", user.Department);
            cmd.Parameters.AddWithValue("@LocationID", user.LocationID);
            cmd.Parameters.AddWithValue("@HabitIds", user.HabbitIds != null && user.HabbitIds.Any()
                                    ? string.Join(",", user.HabbitIds)
                                    : DBNull.Value);
            con.Open(); 
            cmd.ExecuteNonQuery();
            return "Inserted Successfully";
        }

        public string Update(User user)
        {
            using SqlConnection con = new SqlConnection(_connectionStrings);
            using SqlCommand cmd = new SqlCommand("sp_Crud_User", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Action", "Insert");
            cmd.Parameters.AddWithValue("@UserId", user.UserId);
            cmd.Parameters.AddWithValue("@Name", user.Name);
            cmd.Parameters.AddWithValue("@Phone", user.Phone);
            cmd.Parameters.AddWithValue("@Email", user.Email);
            cmd.Parameters.AddWithValue("@Password", user.Password);
            cmd.Parameters.AddWithValue("@Gender", user.Gender);
            cmd.Parameters.AddWithValue("@Address", user.Address);
            cmd.Parameters.AddWithValue("@Salary", user.Salary);
            cmd.Parameters.AddWithValue("@PhotoUrl", user.PhotoUrl);
            cmd.Parameters.AddWithValue("@Language", user.Language);
            cmd.Parameters.AddWithValue("@Department", user.Department);
            cmd.Parameters.AddWithValue("@LocationID", user.LocationID);
            cmd.Parameters.AddWithValue("@HabitIds", user.HabbitIds != null && user.HabbitIds.Any()
                                    ? string.Join(",", user.HabbitIds)
                                    : DBNull.Value);
            con.Open();
            cmd.ExecuteNonQuery();
            return "Updated Successfully";
        }


        public List<Location> GetAllLocations()
        {
            List<Location> deptList = new List<Location>();
            using SqlConnection con = new SqlConnection(_connectionStrings);
            using SqlCommand cmd = new SqlCommand(" select * from OfficeLocation", con);
  
            con.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                deptList.Add(new Location
                {
                    LocationId = Convert.ToInt32(dr["LocationId"]),
                    LocationName = dr["LocationName"].ToString(),
                }
                );
            }
            return deptList;    
        }

        public List<Habbits> GetAllHabbits()
        {
            List<Habbits> HabitList = new List<Habbits>();
            using SqlConnection con = new SqlConnection(_connectionStrings);
            using SqlCommand cmd = new SqlCommand("select * from Habbits", con);
        
            con.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                HabitList.Add(new Habbits
                {
                    HabbitId = Convert.ToInt32(dr["HabbitId"]),
                    HabitName = dr["HabitName"].ToString(),
                }
                );
            }
            return HabitList;
        }
    }
}

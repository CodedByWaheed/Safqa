using Microsoft.Data.SqlClient;
using SAFQA_DL.Interfaces;
using SAFQA_DL.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SAFQA_DL.Repositories
{
    public class UserRepository : IUserRepository
    {
        //private readonly string _connectionString;
        private readonly IDbConnectionFactory _connectionFactory;

        public UserRepository(IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

       

        public async Task<UserDataModel?> GetByIdAsync(int userId)
        {
            const string sql = "USP_User_GetUserById";

            await using var connection = _connectionFactory.CreateConnection();
            await using var command = new SqlCommand(sql, connection);

            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;

            await connection.OpenAsync();

            await using var reader = await command.ExecuteReaderAsync();

            return await reader.ReadAsync() ? MapUser(reader , false) : null;
        }

        public async Task<UserDataModel?> GetByEmailAsync(string email)
        {
            const string sql = "USP_User_GetUserByEmail";

            await using var connection = _connectionFactory.CreateConnection();
            await using var command = new SqlCommand(sql, connection);

            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.Add("@Email", SqlDbType.NVarChar, 254).Value =
                email.Trim();

            await connection.OpenAsync();

            await using var reader = await command.ExecuteReaderAsync();

            return await reader.ReadAsync() ? MapUser(reader) : null;
        }

        public async Task<UserDataModel?> GetByPhoneAsync(string phone)
        {
            const string sql = "USP_User_GetUserByPhone";

            await using var connection = _connectionFactory.CreateConnection();
            await using var command = new SqlCommand(sql, connection);

            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.Add("@Phone", SqlDbType.NVarChar, 20).Value =
                phone.Trim();

            await connection.OpenAsync();

            await using var reader = await command.ExecuteReaderAsync();

            return await reader.ReadAsync()
                ? MapUser(reader)
                : null;
        }
        public async Task<List<UserDataModel>> GetAllAsync()
        {
            const string sql = "USP_User_GetAllUsers";

            var users = new List<UserDataModel>();

            await using var connection = _connectionFactory.CreateConnection();
            await using var command = new SqlCommand(sql, connection);

            command.CommandType = CommandType.StoredProcedure;

            await connection.OpenAsync();

            await using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
                users.Add(MapUser(reader));

            return users;
        }

        public async Task<bool> EmailExistsAsync(string email)
        {
            const string sql = "USP_User_ExistsByEmail";

            await using var connection = _connectionFactory.CreateConnection();
            await using var command = new SqlCommand(sql, connection);

            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.Add("@Email", SqlDbType.NVarChar, 254).Value =
                email.Trim();

            await connection.OpenAsync();

            var result = await command.ExecuteScalarAsync();

            return Convert.ToInt32(result) > 0;

        }

        public async Task<int> CreateAsync(UserDataModel user)
        {
            const string sql = "USP_User_CreateUser";

            await using var connection = _connectionFactory.CreateConnection();
            await using var command = new SqlCommand(sql, connection);

            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.Add("@FullName", SqlDbType.NVarChar, 150).Value =
                user.FullName;

            command.Parameters.Add("@Email", SqlDbType.NVarChar, 254).Value =
                user.Email;

            command.Parameters.Add("@PasswordHash", SqlDbType.NVarChar, 255).Value =
                user.PasswordHash;

            command.Parameters.Add("@Phone", SqlDbType.NVarChar, 20).Value =
                (object?)user.Phone ?? DBNull.Value;

            command.Parameters.Add("@RoleId", SqlDbType.Int).Value = user.RoleId;

            await connection.OpenAsync();

            return Convert.ToInt32(await command.ExecuteScalarAsync());
        }

        public async Task<bool> UpdateAsync(UserDataModel user)
        {
            const string sql = "USP_User_UpdateUser";

            await using var connection = _connectionFactory.CreateConnection();
            await using var command = new SqlCommand(sql, connection);

            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.Add("@UserId", SqlDbType.Int).Value = user.UserId;

            command.Parameters.Add("@FullName", SqlDbType.NVarChar, 150).Value =
                user.FullName;

            command.Parameters.Add("@Email", SqlDbType.NVarChar, 254).Value =
                user.Email;

            command.Parameters.Add("@Phone", SqlDbType.NVarChar, 20).Value =
                (object?)user.Phone ?? DBNull.Value;

            command.Parameters.Add("@RoleId", SqlDbType.Int).Value = user.RoleId;

            SqlParameter returnParam = new SqlParameter
            {
                ParameterName = "@ReturnValue",
                SqlDbType = SqlDbType.Int,
                Direction = ParameterDirection.ReturnValue
            };
            command.Parameters.Add(returnParam);
            await connection.OpenAsync();
            await command.ExecuteNonQueryAsync();
            return (int)returnParam.Value > 0;
        }

        public async Task<bool> UpdateStatusAsync(int userId, bool isActive)
        {
            const string sql = "USP_User_SetUserActiveStatus";

            await using var connection = _connectionFactory.CreateConnection();
            await using var command = new SqlCommand(sql, connection);

            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;

            command.Parameters.Add("@IsActive", SqlDbType.Bit).Value = isActive;
            SqlParameter returnParam = new SqlParameter
            {
                ParameterName = "@ReturnValue",
                SqlDbType = SqlDbType.Int,
                Direction = ParameterDirection.ReturnValue
            };
            command.Parameters.Add(returnParam);
            await connection.OpenAsync();

            await command.ExecuteNonQueryAsync();
            return (int)returnParam.Value > 0;
        }

        private static UserDataModel MapUser(SqlDataReader reader, bool PermissionsIncluded = true)
        {
            //return new UserModel
            //{
            //    UserId = reader.GetInt32(reader.GetOrdinal("UserId")),
            //    FullName = reader.GetString(reader.GetOrdinal("FullName")),
            //    Email = reader.GetString(reader.GetOrdinal("Email")),
            //    PasswordHash = reader.GetString(reader.GetOrdinal("PasswordHash")),
            //    Phone = reader.IsDBNull(reader.GetOrdinal("Phone"))
            //        ? null
            //        : reader.GetString(reader.GetOrdinal("Phone")),
            //    RoleId = reader.GetInt32(reader.GetOrdinal("RoleId")),
            //    IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive")),
            //    CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt"))
            //};
            return new UserDataModel
            {
                UserId = reader.GetInt32(reader.GetOrdinal("UserId")),
                FullName = reader.GetString(reader.GetOrdinal("FullName")),
                Email = reader.GetString(reader.GetOrdinal("Email")),
                PasswordHash = reader.GetString(reader.GetOrdinal("PasswordHash")),
                Phone = reader.IsDBNull(reader.GetOrdinal("Phone")) ? null : reader.GetString(reader.GetOrdinal("Phone")),

                RoleId = reader.GetInt32(reader.GetOrdinal("RoleId")),
                //RoleName = reader.GetString(reader.GetOrdinal("RoleName")),

                // PermissionMask = PermissionsIncluded ?? reader.GetInt64(reader.GetOrdinal("PermissionMask")) : 0,

                PermissionMask = PermissionsIncluded? reader.GetInt64(reader.GetOrdinal("PermissionMask")): 0L,
                IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive")),
                CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt"))
            }; 
        }
        public async Task<string?> GetSecurityStampAsync(int userId)
        {
            const string sql = """
        SELECT CONVERT(NVARCHAR(36), SecurityStamp)
        FROM dbo.Users
        WHERE UserId = @UserId
          AND IsActive = 1;
        """;

            await using var connection = _connectionFactory.CreateConnection();
            await using var command = new SqlCommand(sql, connection);

            command.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;

            await connection.OpenAsync();

            var result = await command.ExecuteScalarAsync();

            return result == null || result == DBNull.Value
                ? null
                : Convert.ToString(result);
        }

    }
}

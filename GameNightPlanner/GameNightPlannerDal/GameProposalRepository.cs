using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GameNightPlannerLogic;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace GameNightPlannerDal
{
    public class GameProposalRepository : IGameProposalRepository
    {
        private readonly string _connectionString;

        public GameProposalRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException(
                    "Connection string was not found.");
        }

        public bool GameProposalExists(int gameNightId, int gameId)
        {
            using SqlConnection connection = new SqlConnection(_connectionString);
            {
                connection.Open();

                string query = "SELECT COUNT(*) FROM GameNight_Game WHERE GameNightId = @GameNightId AND GameId = @GameId";

                using SqlCommand command = new SqlCommand(query, connection);

                command.Parameters.AddWithValue("@GameNightId", gameNightId);
                command.Parameters.AddWithValue("@GameId", gameId);

                int count = (int)command.ExecuteScalar();

                return count > 0;
            }
        }
         public void AddGameProposal(int gameNightId, int gameId)
        {
            using SqlConnection connection = new SqlConnection(_connectionString);
            {
                connection.Open();

                string query = "INSERT INTO GameNight_Game (GameNightId, GameId) VALUES (@GameNightId, @GameId)";

                using SqlCommand command = new SqlCommand(query, connection);

                command.Parameters.AddWithValue("@GameNightId", gameNightId);
                command.Parameters.AddWithValue("@GameId", gameId);

                command.ExecuteNonQuery();
            }
        }
    }
}

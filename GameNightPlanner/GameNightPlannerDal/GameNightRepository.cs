using GameNightPlannerLogic;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace GameNightPlannerDal
{
    public class GameNightRepository : IGameNightRepository
    {
        private readonly string _connectionString;

        public GameNightRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException(
                    "Connection string was not found.");
        }
        //TODO: Check dit goed met echte data en verplaats het naar de juiste plek. Dit is een tijdelijke implementatie.
        public bool IsUserMemberOfGroup(int userId, int groupId)
        {
            return userId == 1 && groupId == 1; //Hardcoded for now
        }
        public int Add(GameNight gameNight, List<int> gameIds)
        {
            using SqlConnection connection = new SqlConnection(_connectionString);

            connection.Open();

            using SqlTransaction transaction = connection.BeginTransaction();
            try
            {
                string query = """
                INSERT INTO GameNight
                    (
                    title,
                    description,
                    proposalDeadline,
                    votingDeadline,
                    Groupid,
                    OrganizerUserid
                    )
                    OUTPUT INSERTED.Id
                    VALUES
                    (
                    @Title,
                    @Description,
                    @ProposalDeadline,
                    @VotingDeadline,
                    @GroupId,
                    @OrganizerUserId
                    )
                """;
                int gameNightId;

                using (SqlCommand command = new SqlCommand(query, connection, transaction))
                {
                    command.Parameters.AddWithValue("@Title", gameNight.Name);
                    command.Parameters.AddWithValue("@Description", (object?)gameNight.Description ?? DBNull.Value);
                    command.Parameters.AddWithValue("@ProposalDeadline", gameNight.ProposalDeadline);
                    command.Parameters.AddWithValue("@VotingDeadline", gameNight.VotingDeadline);
                    command.Parameters.AddWithValue("@GroupId", gameNight.GroupId);
                    command.Parameters.AddWithValue("@OrganizerUserId", gameNight.OrganiserId);

                    gameNightId = Convert.ToInt32(command.ExecuteScalar());
                }

                foreach (int gameId in gameIds)
                {
                    string ProposalQuery = """
                    INSERT INTO GameNight_Game (GameNightId, GameId)    
                    VALUES (@GameNightId, @GameId)
                    """;
                    using SqlCommand proposalCommand = new SqlCommand(ProposalQuery, connection, transaction);
                    proposalCommand.Parameters.AddWithValue("@GameNightId", gameNightId);
                    proposalCommand.Parameters.AddWithValue("@GameId", gameId);
                    proposalCommand.ExecuteNonQuery();
                }

                transaction.Commit();
                return gameNightId;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }
        public List<GameNight> GetAllForUser(int userId)
        {
            List<GameNight> gameNights = new List<GameNight>();

            string query = """  
            SELECT
                gn.id,
                gn.title,
                gn.description,
                gn.proposalDeadline,
                gn.votingDeadline,
                gn.OrganizerUserid,
                gn.Groupid
            FROM GameNight gn
            INNER JOIN User_Group ug ON gn.Groupid = ug.Groupid
            WHERE ug.Userid = @UserId
            ORDER BY gn.proposalDeadline ASC
            """;

            using SqlConnection connection = new SqlConnection(_connectionString);
            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@UserId", userId);

            connection.Open();

            using SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                GameNight gameNight = new GameNight(
                    reader.GetString(reader.GetOrdinal("title")),
                    reader.IsDBNull(reader.GetOrdinal("description"))
                        ? null
                        : reader.GetString(reader.GetOrdinal("description")),
                    reader.GetDateTime(reader.GetOrdinal("proposalDeadline")),
                    reader.GetDateTime(reader.GetOrdinal("votingDeadline")),
                    reader.GetInt32(reader.GetOrdinal("OrganizerUserid")),
                    reader.GetInt32(reader.GetOrdinal("Groupid")),
                    reader.GetInt32(reader.GetOrdinal("id"))
                );

                gameNights.Add(gameNight);
            }

            return gameNights;
        }

        public GameNight? GetByIdForUser(int gameNightId, int userId)
        {
            string query = """
            SELECT
                gn.id,
                gn.title,
                gn.description,
                gn.proposalDeadline,
                gn.votingDeadline,
                gn.OrganizerUserid,
                gn.Groupid
            FROM GameNight gn
            INNER JOIN User_Group ug ON gn.Groupid = ug.Groupid
            WHERE gn.id = @GameNightId
            AND ug.Userid = @UserId
            """;

            using SqlConnection connection = new SqlConnection(_connectionString);
            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@GameNightId", gameNightId);
            command.Parameters.AddWithValue("@UserId", userId);

            connection.Open();

            using SqlDataReader reader = command.ExecuteReader();

            if (!reader.Read())
            {
                return null;
            }

            return new GameNight(
                reader.GetString(reader.GetOrdinal("title")),
                reader.IsDBNull(reader.GetOrdinal("description"))
                    ? null
                    : reader.GetString(reader.GetOrdinal("description")),
                reader.GetDateTime(reader.GetOrdinal("proposalDeadline")),
                reader.GetDateTime(reader.GetOrdinal("votingDeadline")),
                reader.GetInt32(reader.GetOrdinal("OrganizerUserid")),
                reader.GetInt32(reader.GetOrdinal("Groupid")),
                reader.GetInt32(reader.GetOrdinal("id"))
            );
        }

        public List<int> GetGameIdsForGameNight(int gameNightId)
        {
            List<int> gameIds = new List<int>();

            string query = "SELECT GameId FROM GameNight_Game WHERE GameNightId = @GameNightId";

            using SqlConnection connection = new SqlConnection(_connectionString);
            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@GameNightId", gameNightId);

            connection.Open();

            using SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                gameIds.Add(reader.GetInt32(0));
            }

            return gameIds;
        }
    }
}
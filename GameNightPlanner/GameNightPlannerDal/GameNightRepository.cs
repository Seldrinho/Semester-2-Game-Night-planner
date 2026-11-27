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
    }
}
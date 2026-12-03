using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GameNightPlannerLogic;

namespace GameNightPlannerTest
{
    public class GameProposalServiceTests
    {
        private readonly FakeGameNightRepository _gameNightRepository;
        private readonly FakeGameProposalRepository _proposalRepository;
        private readonly GameProposalService _service;

        public GameProposalServiceTests()
        {
            _gameNightRepository = new FakeGameNightRepository();
            _proposalRepository = new FakeGameProposalRepository();
            _service = new GameProposalService(_proposalRepository, _gameNightRepository);
        }

        private GameNight CreateValidGameNight()
        {
            return new GameNight(
                "Board Game Night",
                "A fun evening",
                DateTime.Now.AddDays(7),
                DateTime.Now.AddDays(14),
                1,
                1,
                5
            );
        }

        [Fact]
        public void AddGameProposals_WithValidInput_ShouldAddProposals()
        {
            // Arrange
            GameNight gameNight = CreateValidGameNight();
            List<int> gameIds = new List<int> { 1, 2, 3 };
            int userId = 1;

            _gameNightRepository.GameNightToReturn = gameNight;

            // Act
            _service.AddGameProposals(gameNight.Id, gameIds, userId);

            // Assert
            Assert.Equal(3, _proposalRepository.AddedProposals.Count);
            foreach (int gameId in gameIds)
            {
                Assert.Contains((gameNight.Id, gameId), _proposalRepository.AddedProposals);
            }
        }

        [Fact]
        public void AddGameProposals_WithPastProposalDeadline_ShouldThrowInvalidOperationException()
        {
            // Arrange
            GameNight gameNight = new GameNight(
                "Board Game Night",
                "A fun evening",
                DateTime.Now.AddDays(-2),   // proposal deadline is voorbij
                DateTime.Now.AddDays(5),
                1,
                1,
                5
            );
            List<int> gameIds = new List<int> { 1, 2, 3 };
            int userId = 1;
            _gameNightRepository.GameNightToReturn = gameNight;

            // Act & Assert
            Assert.Throws<InvalidOperationException>(() => _service.AddGameProposals(gameNight.Id, gameIds, userId));
            Assert.Empty(_proposalRepository.AddedProposals);
        }

        [Fact]
        public void AddGameProposals_WhenUserDoesNotHaveAccess_ShouldThrowUnauthorizedAccessException()
        {
            // Arrange
            GameNight gameNight = CreateValidGameNight();
            List<int> gameIds = new List<int> { 1, 2, 3 };
            int userId = 2; //Repository geeft null terug: gebruiker heeft geen toegang
            _gameNightRepository.GameNightToReturn = null; // Simuleer dat de gebruiker geen toegang heeft

            // Act & Assert
            Assert.Throws<UnauthorizedAccessException>(() => _service.AddGameProposals(gameNight.Id, gameIds, userId));
            Assert.Empty(_proposalRepository.AddedProposals);
        }

        [Fact]
        public void AddGameProposals_WithDuplicateGameIds_ShouldThrowInvalidOperationException()
        {
            // Arrange
            GameNight gameNight = CreateValidGameNight();
            List<int> gameIds = new List<int> { 1, 2, 2 }; // Duplicate game ID
            int userId = 1;
            _gameNightRepository.GameNightToReturn = gameNight;

            // Act & Assert
            Assert.Throws<InvalidOperationException>(() => _service.AddGameProposals(gameNight.Id, gameIds, userId));
            Assert.Empty(_proposalRepository.AddedProposals);
        }
        
        [Fact]
        public void AddGameProposals_WithAlreadyProposedGame_ShouldThrowInvalidOperationException()
        {
            // Arrange
            GameNight gameNight = CreateValidGameNight();
            List<int> gameIds = new List<int> { 1, 2, 3 };
            int userId = 1;
            _gameNightRepository.GameNightToReturn = gameNight;

            // Simuleer dat game ID 2 al is voorgesteld
            _proposalRepository.AddedProposals.Add((gameNight.Id, 2));

            // Act & Assert
            Assert.Throws<InvalidOperationException>(() => _service.AddGameProposals(gameNight.Id, gameIds, userId));
            Assert.Single(_proposalRepository.AddedProposals);
        }

        [Fact]
        public void AddGameProposals_WithNoSelectedGames_ShouldThrowInvalidOperationException()
        {
            // Arrange
            GameNight gameNight = CreateValidGameNight();
            List<int> gameIds = new List<int>(); // Geen geselecteerde games
            int userId = 1;
            _gameNightRepository.GameNightToReturn = gameNight;

            // Act & Assert
            Assert.Throws<InvalidOperationException>(() => _service.AddGameProposals(gameNight.Id, gameIds, userId));
        }
    }
}

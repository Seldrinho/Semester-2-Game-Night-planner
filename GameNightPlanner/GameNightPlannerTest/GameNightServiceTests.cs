using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GameNightPlannerLogic;

namespace GameNightPlannerTest
{
    public class GameNightServiceTests
    {
        private readonly GameNightService _gameNightService;
        private readonly FakeGameNightRepository _fakeGameNightRepository;

        public GameNightServiceTests()
        {
            _fakeGameNightRepository = new FakeGameNightRepository();
            _gameNightService = new GameNightService(_fakeGameNightRepository);
        }
        private GameNight CreateValidGameNight()
        {
            return new GameNight(
                "Board Game Night",
                "A fun evening",
                DateTime.Now.AddDays(7),
                DateTime.Now.AddDays(14),
                1,
                1
            );
        }

        [Fact]
        public void CreateGameNight_WithValidInput_ShouldAddGameNight()
        {
            // Arrange
            GameNight gameNight = CreateValidGameNight();

            List<int> selectedGameIds = new List<int> { 1 };

            // Act
            int result = _gameNightService.CreateGameNight(gameNight, selectedGameIds);

            // Assert
            Assert.Equal(10, result);
            Assert.Equal(gameNight, _fakeGameNightRepository.AddedGameNight);
            Assert.Equal(selectedGameIds, _fakeGameNightRepository.AddedGameIds);
        }

        [Fact]
        public void CreateGameNight_WithMultipleSelectedGames_ShouldAddGameNight()
        {
            // Arrange
            GameNight gameNight = CreateValidGameNight();

            List<int> selectedGameIds = new List<int> { 1, 2, 3 };

            // Act
            int result = _gameNightService.CreateGameNight(gameNight, selectedGameIds);
            // Assert
            Assert.Equal(10, result);
            Assert.Equal(gameNight, _fakeGameNightRepository.AddedGameNight);
            Assert.Equal(selectedGameIds, _fakeGameNightRepository.AddedGameIds);
        }

        [Fact]
        public void CreateGameNight_WithNoSelectedGames_ShouldThrowArgumentException()
        {
            // Arrange
            GameNight gameNight = CreateValidGameNight();

            List<int> selectedGameIds = new List<int>();

            // Act & Assert
            Assert.Throws<ArgumentException>(() => _gameNightService.CreateGameNight(gameNight, selectedGameIds));
        }

        [Fact]
        public void CreateGameNight_WithDuplicateSelectedGames_ShouldThrowArgumentException()
        {
            // Arrange
            GameNight gameNight = CreateValidGameNight();

            List<int> selectedGameIds = new List<int> { 1, 1 };

            // Act & Assert
            Assert.Throws<ArgumentException>(() => _gameNightService.CreateGameNight(gameNight, selectedGameIds));
        }

        [Fact]
        public void CreateGameNight_UserNotMemberOfGroup_ShouldThrowUnauthorizedAccessException()
        {
            // Arrange
            _fakeGameNightRepository.IsMember = false;
            GameNight gameNight = CreateValidGameNight();

            List<int> selectedGameIds = new List<int> { 1 };

            // Act & Assert
            Assert.Throws<UnauthorizedAccessException>(() => _gameNightService.CreateGameNight(gameNight, selectedGameIds));
        }

        [Fact]
        public void CreateGameNight_UserNotMemberOfGroup_ShouldNotSaveGameNight()
        {
            // Arrange
            _fakeGameNightRepository.IsMember = false;
            GameNight gameNight = CreateValidGameNight();

            List<int> selectedGameIds = new List<int> { 1 };

            // Act & Assert
            Assert.Throws<UnauthorizedAccessException>(() => _gameNightService.CreateGameNight(gameNight, selectedGameIds));
            Assert.Null(_fakeGameNightRepository.AddedGameNight);
        }
    }
}

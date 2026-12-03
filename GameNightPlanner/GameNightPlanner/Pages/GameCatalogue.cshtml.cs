using GameNightPlannerLogic;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;

namespace GameNightPlannerUI.Pages
{
    public class GameCatalogueModel : PageModel
    {
        private readonly GameService _gameService;
        private readonly GameNightService _gameNightService;
        private readonly GameProposalService _gameProposalService;

        public List<Game> Games { get; private set; } = new List<Game>();

        [BindProperty]
        public List<int> SelectedGameIds { get; set; } = new();

        // Set when the catalogue is opened from a game night; null in the create flow.
        [BindProperty(SupportsGet = true)]
        public int? GameNightId { get; set; }

        public bool IsProposalMode => GameNightId.HasValue;

        public GameCatalogueModel(GameService gameService, GameNightService gameNightService, GameProposalService gameProposalService)
        {
            _gameService = gameService;
            _gameNightService = gameNightService;
            _gameProposalService = gameProposalService;
        }

        public IActionResult OnGet()
        {
            return IsProposalMode ? LoadProposalMode() : LoadCreateMode();
        }

        public IActionResult OnPostSaveSelection()
        {
            return IsProposalMode ? SaveProposals() : SaveCreateSelection();
        }

        // ---------- Create flow ----------
        private IActionResult LoadCreateMode()
        {
            Games = _gameService.GetAllGames();

            // Haal eerder geselecteerde games uit Session.
            string? savedIds = HttpContext.Session.GetString("SelectedGameIds");

            if (!string.IsNullOrEmpty(savedIds))
            {
                SelectedGameIds = JsonSerializer.Deserialize<List<int>>(savedIds) ?? new();
            }

            return Page();
        }

        private IActionResult SaveCreateSelection()
        {
            // Bewaar de geselecteerde game-ID's tijdelijk.
            HttpContext.Session.SetString(
                "SelectedGameIds",
                JsonSerializer.Serialize(SelectedGameIds));

            return RedirectToPage("/Index");
        }

        // ---------- Proposal flow ----------
        private IActionResult LoadProposalMode()
        {
            // TODO: Haal de Id van de ingelogde gebruiker op in plaats van een hardcoded waarde.
            int userId = 1;

            GameNight? gameNight = _gameNightService.GetGameNightForUser(GameNightId!.Value, userId);

            if (gameNight == null)
            {
                return NotFound();
            }

            List<int> existingIds = _gameNightService.GetGameIdsForGameNight(gameNight.Id);

            Games = _gameService.GetAllGames()
                .Where(game => !existingIds.Contains(game.Id))
                .ToList();

            return Page();
        }

        private IActionResult SaveProposals()
        {
            // TODO: Haal de Id van de ingelogde gebruiker op in plaats van een hardcoded waarde.
            int userId = 1;

            try
            {
                _gameProposalService.AddGameProposals(GameNightId!.Value, SelectedGameIds, userId);
            }
            catch (UnauthorizedAccessException)
            {
                return NotFound();
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return LoadProposalMode();
            }

            return RedirectToPage("/GameNightDetails", new { id = GameNightId });
        }
    }
}

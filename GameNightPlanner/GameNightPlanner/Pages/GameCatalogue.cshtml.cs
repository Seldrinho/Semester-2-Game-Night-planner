using GameNightPlannerLogic;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;

namespace GameNightPlannerUI.Pages
{
    public class GameCatalogueModel : PageModel
    {
        private readonly GameService _gameService;

        public List<Game> Games { get; private set; } = new List<Game>();

        [BindProperty]
        public List<int> SelectedGameIds { get; set; } = new();

        public GameCatalogueModel(GameService gameService)
        {
            _gameService = gameService;
        }
        public void OnGet()
        {
            Games = _gameService.GetAllGames();

            // Haal eerder geselecteerde games uit Session.
            string? savedIds = HttpContext.Session.GetString("SelectedGameIds");

            if (!string.IsNullOrEmpty(savedIds))
            {
                SelectedGameIds =
                    JsonSerializer.Deserialize<List<int>>(savedIds) ?? new();
            }
        }

        public IActionResult OnPostSaveSelection()
        {
            // Bewaar de geselecteerde game-ID's tijdelijk.
            HttpContext.Session.SetString(
                "SelectedGameIds",
                JsonSerializer.Serialize(SelectedGameIds));

            return RedirectToPage("/Index");
        }
    }
}

using System.Text.Json;
using GameDeals.Models;
using GameDeals.ViewModels;

namespace GameDeals.Services;

public class CheapSharkService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<CheapSharkService> _logger;
    private readonly int _dealsPageSize;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public CheapSharkService(
        HttpClient httpClient,
        IConfiguration configuration,
        ILogger<CheapSharkService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
        _dealsPageSize = configuration.GetValue("CheapShark:DealsPageSize", 60);
    }

    public async Task<HomeViewModel> GetHomeViewModelAsync()
    {
        var viewModel = new HomeViewModel();

        try
        {
            var dealsTask = GetDealsAsync();
            var storesTask = GetStoresAsync();

            await Task.WhenAll(dealsTask, storesTask);

            var deals = await dealsTask;
            var stores = await storesTask;

            var storeNames = stores.ToDictionary(s => s.StoreId, s => s.StoreName);

            viewModel.DealCards = deals
                .Select(deal =>
                {
                    var card = MapToDealCard(deal, storeNames);
                    if (string.IsNullOrWhiteSpace(card.RawSalePrice) || string.IsNullOrWhiteSpace(card.GameId))
                    {
                        _logger.LogWarning(
                            "Oferta incompleta mapeada: title={Title}, gameId={GameId}, dealId={DealId}, sale={SalePrice}, store={Store}",
                            card.Title,
                            card.GameId,
                            card.DealId,
                            card.RawSalePrice,
                            card.StoreName);
                    }

                    return card;
                })
                .Where(card => !string.IsNullOrWhiteSpace(card.GameId))
                .ToList();

            _logger.LogDebug("Home: {DealCount} ofertas mapeadas desde CheapShark.", viewModel.DealCards.Count);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener datos de CheapShark para la página de inicio.");
            viewModel.ErrorMessage = "No se pudieron cargar las ofertas en este momento. Intenta de nuevo más tarde.";
        }

        return viewModel;
    }

    public async Task<List<Deal>> GetDealsAsync()
    {
        var response = await _httpClient.GetAsync($"deals?pageSize={_dealsPageSize}&sortBy=Savings");
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<List<Deal>>(json, JsonOptions) ?? new List<Deal>();
    }

    public async Task<List<Game>> GetGamesByTitleAsync(string title)
    {
        var response = await _httpClient.GetAsync($"games?title={Uri.EscapeDataString(title)}&limit=20");
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync();
        var games = JsonSerializer.Deserialize<List<Game>>(json, JsonOptions) ?? new List<Game>();

        _logger.LogDebug("Búsqueda '{Title}': {GameCount} juegos recibidos de CheapShark.", title, games.Count);

        return games;
    }

    public async Task<Game?> GetGameByIdAsync(string gameId)
    {
        var response = await _httpClient.GetAsync($"games?id={Uri.EscapeDataString(gameId)}");
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync();

        if (json.TrimStart().StartsWith('['))
        {
            var games = JsonSerializer.Deserialize<List<Game>>(json, JsonOptions);
            return games?.FirstOrDefault();
        }

        var details = JsonSerializer.Deserialize<GameDetailsApiResponse>(json, JsonOptions);
        if (details?.Info is null)
        {
            _logger.LogWarning("Detalle de juego vacío para gameId={GameId}.", gameId);
            return null;
        }

        _logger.LogDebug(
            "Detalle gameId={GameId}, título={Title}, ofertas={DealCount}.",
            gameId,
            details.Info.Title,
            details.Deals.Count);

        return MapGameDetailsResponse(gameId, details);
    }

    public async Task<List<Store>> GetStoresAsync()
    {
        var response = await _httpClient.GetAsync("stores");
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<List<Store>>(json, JsonOptions) ?? new List<Store>();
    }

    public static string GetDealRedirectUrl(string dealId)
    {
        return $"https://www.cheapshark.com/redirect?dealID={dealId}";
    }

    public static string ResolveImageUrl(string? thumb, string? steamAppId = null)
    {
        var imageUrl = GetImageUrl(thumb);
        if (!string.IsNullOrEmpty(imageUrl))
        {
            return imageUrl;
        }

        if (!string.IsNullOrWhiteSpace(steamAppId) && steamAppId != "0")
        {
            return $"https://shared.fastly.steamstatic.com/store_item_assets/steam/apps/{steamAppId}/capsule_231x87.jpg";
        }

        return string.Empty;
    }

    public static string GetImageUrl(string? thumb)
    {
        if (string.IsNullOrWhiteSpace(thumb))
        {
            return string.Empty;
        }

        var normalizedThumb = thumb.Trim();

        if (normalizedThumb.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
            normalizedThumb.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
        {
            return normalizedThumb;
        }

        return $"https://cdn.cheapshark.com/{normalizedThumb.TrimStart('/')}";
    }

    private static Game MapGameDetailsResponse(string gameId, GameDetailsApiResponse details)
    {
        var sortedDeals = details.Deals
            .OrderBy(deal => ParseDecimal(deal.GetResolvedSalePrice()))
            .ToList();

        var cheapestDeal = sortedDeals.FirstOrDefault();

        return new Game
        {
            GameId = gameId,
            External = details.Info!.Title,
            Thumb = details.Info.Thumb,
            SteamAppId = details.Info.SteamAppId,
            Cheapest = cheapestDeal?.GetResolvedSalePrice(),
            CheapestDealId = cheapestDeal?.DealId,
            Deals = details.Deals
        };
    }

    public static DealCardViewModel BuildDealCard(
        string dealId,
        string gameId,
        string title,
        string storeName,
        string rawSalePrice,
        string rawNormalPrice,
        string rawSavings,
        string thumb,
        string? steamAppId)
    {
        return new DealCardViewModel
        {
            DealId = dealId?.Trim() ?? string.Empty,
            GameId = gameId?.Trim() ?? string.Empty,
            Title = title?.Trim() ?? string.Empty,
            StoreName = string.IsNullOrWhiteSpace(storeName) ? "Tienda desconocida" : storeName.Trim(),
            RawSalePrice = rawSalePrice?.Trim() ?? string.Empty,
            SalePrice = FormatPrice(rawSalePrice),
            NormalPrice = FormatPrice(rawNormalPrice),
            Savings = FormatSavings(rawSavings),
            Thumb = thumb?.Trim() ?? string.Empty,
            SteamAppId = steamAppId,
            ImageUrl = ResolveImageUrl(thumb, steamAppId),
            DealRedirectUrl = !string.IsNullOrWhiteSpace(dealId)
                ? GetDealRedirectUrl(dealId.Trim())
                : string.Empty
        };
    }

    private static DealCardViewModel MapToDealCard(Deal deal, Dictionary<string, string> storeNames)
    {
        storeNames.TryGetValue(deal.StoreId, out var storeName);

        return BuildDealCard(
            dealId: deal.DealId,
            gameId: deal.GetResolvedGameId(),
            title: deal.Title,
            storeName: storeName ?? "Tienda desconocida",
            rawSalePrice: deal.GetResolvedSalePrice(),
            rawNormalPrice: deal.GetResolvedNormalPrice(),
            rawSavings: deal.Savings,
            thumb: deal.Thumb,
            steamAppId: deal.SteamAppId);
    }

    private static decimal ParseDecimal(string? value)
    {
        return decimal.TryParse(value, System.Globalization.NumberStyles.Any,
            System.Globalization.CultureInfo.InvariantCulture, out var parsed)
            ? parsed
            : decimal.MaxValue;
    }

    private static string FormatPrice(string? price)
    {
        if (string.IsNullOrWhiteSpace(price))
        {
            return "N/D";
        }

        if (decimal.TryParse(price, System.Globalization.NumberStyles.Any,
            System.Globalization.CultureInfo.InvariantCulture, out var value))
        {
            return $"${value:F2}";
        }

        return $"${price}";
    }

    private static string FormatSavings(string? savings)
    {
        if (string.IsNullOrWhiteSpace(savings))
        {
            return "0%";
        }

        if (decimal.TryParse(savings, System.Globalization.NumberStyles.Any,
            System.Globalization.CultureInfo.InvariantCulture, out var value))
        {
            return $"-{Math.Round(value)}%";
        }

        return savings;
    }
}

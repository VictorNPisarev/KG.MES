using KG.MES.Shared.Models.Dto;
using KG.MES.Shared.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Logging;

namespace KG.MES.UI.Shared.Components;

public partial class LumberCalculationDetails
{
	[Parameter] public Guid CalculationId { get; set; }
	[Parameter] public EventCallback OnClose { get; set; }

	[Inject] private ProductionApiService ApiService { get; set; } = null!;
	[Inject] private ILogger<LumberCalculationDetails> Logger { get; set; } = null!;

	private LumberCalculationDto? calculation;
	private bool isLoading;
	private string? error;

	protected override async Task OnInitializedAsync()
	{
		await Load();
	}

	private async Task Load()
	{
		isLoading = true;
		error = null;
		StateHasChanged();

		try
		{
			calculation = await ApiService.GetLumberCalculationAsync(CalculationId);
			if (calculation == null)
				error = "Задание не найдено";
		}
		catch (Exception ex)
		{
			Logger.LogError(ex, "Ошибка загрузки задания {Id}", CalculationId);
			error = ex.Message;
		}
		finally
		{
			isLoading = false;
			StateHasChanged();
		}
	}

	private List<LumberCalculationItemDto> LumberItems =>
		calculation?.Items.Where(i => i.SectionType == "Lumber").ToList() ?? [];

	private List<LumberCalculationItemDto> BeadItems =>
		calculation?.Items.Where(i => i.SectionType == "GlazingBead").ToList() ?? [];

	private string FormatPeriod()
	{
		if (calculation == null) return "—";
		if (calculation.ProductionPeriodStart == null && calculation.ProductionPeriodEnd == null)
			return "—";

		var start = calculation.ProductionPeriodStart?.ToString("dd.MM.yyyy") ?? "…";
		var end = calculation.ProductionPeriodEnd?.ToString("dd.MM.yyyy") ?? "…";
		return $"{start} — {end}";
	}

	private async Task Close()
	{
		await OnClose.InvokeAsync();
	}
}
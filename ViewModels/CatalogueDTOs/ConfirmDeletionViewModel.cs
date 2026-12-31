namespace DarElkotb.ViewModels.CatalogueDTOs;

/// <summary>The page that asks before deleting, or says why the deletion was refused.</summary>
public record ConfirmDeletionViewModel(int Id, string Name, string Heading, string? Refusal = null);

using System.ComponentModel.DataAnnotations;

namespace WorkerService;

public sealed class WorkerOptions
{
    public const string SectionName = "Worker";

    [Range(1, int.MaxValue)]
    public int IntervalSeconds { get; init; } = 10;

    [Required]
    public string JobName { get; init; } = "DefaultJob";
}

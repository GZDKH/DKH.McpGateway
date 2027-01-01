using System.Text.Json.Serialization;
using DKH.BroadcastService.Contracts.Broadcast.Models.v1;

namespace DKH.McpGateway.Application.Tools.Broadcast;

internal sealed class BroadcastResponse(BroadcastModel model)
{
    [JsonPropertyName("id")]
    public string? Id { get; } = model.Id?.Value;

    [JsonPropertyName("storefrontId")]
    public string? StorefrontId { get; } = model.StorefrontId?.Value;

    [JsonPropertyName("targetType")]
    public string TargetType { get; } = model.TargetType;

    [JsonPropertyName("targetConfig")]
    public string TargetConfig { get; } = model.TargetConfig;

    [JsonPropertyName("text")]
    public string Text { get; } = model.Text;

    [JsonPropertyName("parseMode")]
    public string? ParseMode { get; } = model.ParseMode;

    [JsonPropertyName("scheduledAt")]
    public string? ScheduledAt { get; } = model.ScheduledAt?.ToDateTimeOffset().ToString("O");

    [JsonPropertyName("timeZoneId")]
    public string TimeZoneId { get; } = model.TimeZoneId;

    [JsonPropertyName("status")]
    public string Status { get; } = model.Status.ToString();

    [JsonPropertyName("executedAt")]
    public string? ExecutedAt { get; } = model.ExecutedAt?.ToDateTimeOffset().ToString("O");

    [JsonPropertyName("errorMessage")]
    public string? ErrorMessage { get; } = model.ErrorMessage;

    [JsonPropertyName("externalMessageId")]
    public string? ExternalMessageId { get; } = model.ExternalMessageId;

    [JsonPropertyName("recurrence")]
    public string Recurrence { get; } = model.Recurrence.ToString();

    [JsonPropertyName("cronExpression")]
    public string? CronExpression { get; } = model.CronExpression;

    [JsonPropertyName("recurrenceEndAt")]
    public string? RecurrenceEndAt { get; } = model.RecurrenceEndAt?.ToDateTimeOffset().ToString("O");

    [JsonPropertyName("parentBroadcastId")]
    public string? ParentBroadcastId { get; } = model.ParentBroadcastId?.Value;

    [JsonPropertyName("retryCount")]
    public int RetryCount { get; } = model.RetryCount;

    [JsonPropertyName("createdAt")]
    public string? CreatedAt { get; } = model.CreatedAt?.ToDateTimeOffset().ToString("O");

    [JsonPropertyName("updatedAt")]
    public string? UpdatedAt { get; } = model.UpdatedAt?.ToDateTimeOffset().ToString("O");

    [JsonPropertyName("deliveryAttemptId")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? DeliveryAttemptId { get; } = model.DeliveryAttemptId?.Value;

    public static BroadcastResponse FromProto(BroadcastModel source) => new(source);
}

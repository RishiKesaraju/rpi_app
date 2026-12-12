using Rpi.Entities.Models;

namespace Rpi.Services.Contracts;

public sealed record GoalStatusResponse(byte GoalStatusId, string Code, string Name, string? Description, byte SortOrder)
{
    public static GoalStatusResponse From(GoalStatus status) =>
        new(status.GoalStatusId, status.Code, status.Name, status.Description, status.SortOrder);
}

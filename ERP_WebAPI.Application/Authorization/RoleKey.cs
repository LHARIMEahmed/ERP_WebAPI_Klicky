using System;

namespace ERP_WebAPI.Application.Authorization;

public static class RoleKey
{
    private const string Prefix= "e";

    public static string ForCompany(int entrepriseId , string roleName)
    {
        if (entrepriseId <= 0)
            throw new ArgumentOutOfRangeException(nameof(entrepriseId));

        if (string.IsNullOrWhiteSpace(roleName))
            throw new ArgumentException(
                "Role name is required.",
                nameof(roleName));

        var trimmedName = roleName.Trim();

        return $"{Prefix}:{entrepriseId}:{trimmedName}";
    }

    public static bool TryParse(string? scopedName,
        out int entrepriseId,
        out string roleName)
    {
        entrepriseId = default;
        roleName = string.Empty;

        if (string.IsNullOrWhiteSpace(scopedName))
            return false;

        var parts = scopedName.Split(':', 3, StringSplitOptions.None);

        if (parts.Length != 3)
            return false;

        if (!string.Equals(
                parts[0],
                Prefix,
                StringComparison.OrdinalIgnoreCase))
            return false;

        if (!int.TryParse(parts[1], out entrepriseId) || entrepriseId <= 0)
            return false;

        roleName = parts[2].Trim();

        return !string.IsNullOrWhiteSpace(roleName);
    }

    public static bool BelongsToCompany(
        string? scopedName,
        int entrepriseId)
    {
        return TryParse(scopedName, out var parsedEntrepriseId, out _)
               && parsedEntrepriseId == entrepriseId;
    }
    public static string GetDisplayName(string? scopedName)
    {
        if (TryParse(scopedName, out _, out var displayName))
            return displayName;

        return scopedName ?? string.Empty;
    }
}


using System;
using System.Reflection;
using ERP_WebAPI.API.Authorization;
using ERP_WebAPI.Application.Authorization;
using Microsoft.AspNetCore.Authorization;

namespace ERP_WebAPI.API.Extensions;

public static class PermissionPolicyExtensions
{
    /// Registers authorization policies for all permissions
    /// defined in the Permissions class.
    public static IServiceCollection AddPermissionPolicies(
        this IServiceCollection services)
    {
        services.AddScoped<IAuthorizationHandler, PermissionHandler>();

        var permissionValues = GetAllPermissionValues();

        services.AddAuthorization(options =>
        {
            foreach (var permission in permissionValues)
            {
                options.AddPolicy(permission, policy =>
                {
                    policy.RequireAuthenticatedUser();
                    policy.AddRequirements(
                        new PermissionRequirement(permission));
                });
            }
        });

        return services;
    }

    /// Retrieves all permission constants from Permissions.
    private static IEnumerable<string> GetAllPermissionValues()
    {
        return typeof(Permissions)
        .GetNestedTypes(
            BindingFlags.Public |
            BindingFlags.Static)
        .SelectMany(GetPermissionValuesFromType)
        .Distinct(StringComparer.OrdinalIgnoreCase);
    }

    private static IEnumerable<string> GetPermissionValuesFromType(Type type)
    {
        var fields = type.GetFields(
            BindingFlags.Public |
            BindingFlags.Static |
            BindingFlags.DeclaredOnly);

        foreach (var field in fields)
        {
            if (field.IsLiteral &&
                !field.IsInitOnly &&
                field.FieldType == typeof(string))
            {
                var value = field.GetRawConstantValue() as string;

                if (!string.IsNullOrWhiteSpace(value))
                    yield return value;
            }
        }

        foreach (var nestedType in type.GetNestedTypes(
                     BindingFlags.Public |
                     BindingFlags.Static))
        {
            foreach (var permission in GetPermissionValuesFromType(nestedType))
            {
                yield return permission;
            }
        }
    }
}
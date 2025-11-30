using Microsoft.Extensions.DependencyInjection;
using MediatR;
using FluentValidation;
using System.Reflection;
using VendorRisk.Domain.Abstractions.Services;
using VendorRisk.Domain.Rules;
using VendorRisk.Domain.Rules.Financial;
using VendorRisk.Domain.Rules.Operational;
using VendorRisk.Domain.Rules.SecurityCompliance;
using VendorRisk.Domain.Services;
using VendorRisk.Domain.ValueObjects;

namespace VendorRisk.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));

        services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

        services.AddScoped<IRiskEngine, RuleEngineService>();

        services.AddSingleton<IRiskRule<VendorProfile>, LowFinancialHealthRule>();
        services.AddSingleton<IRiskRule<VendorProfile>, StrongFinancialHealthRule>();
        services.AddSingleton<IRiskRule<VendorProfile>, LowSlaRule>();
        services.AddSingleton<IRiskRule<VendorProfile>, HighIncidentRule>();
        services.AddSingleton<IRiskRule<VendorProfile>, FailedPentestRule>();
        services.AddSingleton<IRiskRule<VendorProfile>, MissingIsoRule>();
        services.AddSingleton<IRiskRule<VendorProfile>, ExpiredPrivacyPolicyRule>();
        services.AddSingleton<IRiskRule<VendorProfile>, MissingContractRule>();

        return services;
    }
}

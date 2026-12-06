namespace PaymentProviders.Api.Braintree.Models;

/// <summary>Values of the <c>DisputeProtectionLevel</c> enum.</summary>
public static class DisputeProtectionLevel
{
	public const string ChargebackProtectionTool = "CHARGEBACK_PROTECTION_TOOL";

	public const string EffortlessChargebackProtectionTool = "EFFORTLESS_CHARGEBACK_PROTECTION_TOOL";

	public const string NoProtection = "NO_PROTECTION";
}

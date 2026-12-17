namespace PaymentProviders.Api.Braintree.Models;

/// <summary>Values of the <c>FraudServiceProvider</c> enum.</summary>
public static class FraudServiceProvider
{
	public const string ChargebackProtection = "CHARGEBACK_PROTECTION";

	public const string EffortlessChargebackProtection = "EFFORTLESS_CHARGEBACK_PROTECTION";

	public const string FraudProtection = "FRAUD_PROTECTION";

	public const string FraudProtectionAdvanced = "FRAUD_PROTECTION_ADVANCED";

	public const string FraudProtectionEnterprise = "FRAUD_PROTECTION_ENTERPRISE";

	public const string FraudProtectionExternal = "FRAUD_PROTECTION_EXTERNAL";

	public const string FraudProtectionLite = "FRAUD_PROTECTION_LITE";

	public const string Kount = "KOUNT";
}

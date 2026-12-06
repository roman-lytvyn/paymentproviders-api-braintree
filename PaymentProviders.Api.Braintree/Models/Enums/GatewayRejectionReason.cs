namespace PaymentProviders.Api.Braintree.Models;

/// <summary>Values of the <c>GatewayRejectionReason</c> enum.</summary>
public static class GatewayRejectionReason
{
	public const string ApplicationIncomplete = "APPLICATION_INCOMPLETE";

	public const string Avs = "AVS";

	public const string AvsAndCvv = "AVS_AND_CVV";

	public const string Cvv = "CVV";

	public const string Duplicate = "DUPLICATE";

	public const string ExcessiveRetry = "EXCESSIVE_RETRY";

	public const string Fraud = "FRAUD";

	public const string ManualTransactionsDisabled = "MANUAL_TRANSACTIONS_DISABLED";

	public const string PaymentMethodBlocked = "PAYMENT_METHOD_BLOCKED";

	public const string RiskThreshold = "RISK_THRESHOLD";

	public const string ThreeDSecure = "THREE_D_SECURE";

	public const string TokenIssuance = "TOKEN_ISSUANCE";

	public const string TooManyConfirmationAttempts = "TOO_MANY_CONFIRMATION_ATTEMPTS";

	public const string UnionPayEnrollmentRequired = "UNION_PAY_ENROLLMENT_REQUIRED";
}

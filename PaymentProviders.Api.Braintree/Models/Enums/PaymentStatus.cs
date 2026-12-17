namespace PaymentProviders.Api.Braintree.Models;

/// <summary>Values of the <c>PaymentStatus</c> enum.</summary>
public static class PaymentStatus
{
	public const string AuthorizationExpired = "AUTHORIZATION_EXPIRED";

	public const string Authorized = "AUTHORIZED";

	public const string Authorizing = "AUTHORIZING";

	public const string Failed = "FAILED";

	public const string GatewayRejected = "GATEWAY_REJECTED";

	public const string ProcessorDeclined = "PROCESSOR_DECLINED";

	public const string Settled = "SETTLED";

	public const string SettlementConfirmed = "SETTLEMENT_CONFIRMED";

	public const string SettlementDeclined = "SETTLEMENT_DECLINED";

	public const string SettlementPending = "SETTLEMENT_PENDING";

	public const string Settling = "SETTLING";

	public const string SubmittedForSettlement = "SUBMITTED_FOR_SETTLEMENT";

	public const string Voided = "VOIDED";
}

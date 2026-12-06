namespace PaymentProviders.Api.Braintree.Models;

/// <summary>Values of the <c>RiskDecision</c> enum.</summary>
public static class RiskDecision
{
	public const string Approve = "APPROVE";

	public const string Decline = "DECLINE";

	public const string NotEvaluated = "NOT_EVALUATED";

	public const string Review = "REVIEW";
}

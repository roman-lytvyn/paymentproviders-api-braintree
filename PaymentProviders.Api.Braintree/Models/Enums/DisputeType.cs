namespace PaymentProviders.Api.Braintree.Models;

/// <summary>Values of the <c>DisputeType</c> enum.</summary>
public static class DisputeType
{
	public const string Chargeback = "CHARGEBACK";

	public const string PreArbitration = "PRE_ARBITRATION";

	public const string Retrieval = "RETRIEVAL";
}

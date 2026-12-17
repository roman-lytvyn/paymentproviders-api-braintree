namespace PaymentProviders.Api.Braintree.Models;

/// <summary>Values of the <c>AccountUpdaterStatus</c> enum.</summary>
public static class AccountUpdaterStatus
{
	public const string CallCustomer = "CALL_CUSTOMER";

	public const string CallIssuer = "CALL_ISSUER";

	public const string Closed = "CLOSED";

	public const string UpdatedExpiry = "UPDATED_EXPIRY";

	public const string UpdatedNumber = "UPDATED_NUMBER";
}

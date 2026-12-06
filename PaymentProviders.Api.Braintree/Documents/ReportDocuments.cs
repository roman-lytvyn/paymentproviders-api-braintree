namespace PaymentProviders.Api.Braintree.Documents;

internal static class ReportDocuments
{
	public const string PaymentLevelFees = "query PaymentLevelFees($date: Date!, $merchantAccountId: ID) { report { paymentLevelFees(date: $date, merchantAccountId: $merchantAccountId)";

	public const string PaymentLevelFeesSelection =
		@"url";
}

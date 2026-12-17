namespace PaymentProviders.Api.Braintree.Models;

/// <summary>Values of the <c>PaymentInitiator</c> enum.</summary>
public static class PaymentInitiator
{
	public const string Estimated = "ESTIMATED";

	public const string EstimatedMoto = "ESTIMATED_MOTO";

	public const string Installment = "INSTALLMENT";

	public const string InstallmentFirst = "INSTALLMENT_FIRST";

	public const string Moto = "MOTO";

	public const string Recurring = "RECURRING";

	public const string RecurringFirst = "RECURRING_FIRST";

	public const string Unscheduled = "UNSCHEDULED";
}

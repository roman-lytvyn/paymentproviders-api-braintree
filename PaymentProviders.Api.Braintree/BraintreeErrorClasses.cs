namespace PaymentProviders.Api.Braintree;

/// <summary>Values of <c>errorClass</c>.</summary>
public static class BraintreeErrorClasses
{
	public const string Authentication = "AUTHENTICATION";

	public const string Authorization = "AUTHORIZATION";

	public const string Internal = "INTERNAL";

	public const string UnsupportedClient = "UNSUPPORTED_CLIENT";

	public const string NotFound = "NOT_FOUND";

	public const string NotImplemented = "NOT_IMPLEMENTED";

	public const string ResourceLimit = "RESOURCE_LIMIT";

	public const string ServiceAvailability = "SERVICE_AVAILABILITY";

	public const string Validation = "VALIDATION";
}

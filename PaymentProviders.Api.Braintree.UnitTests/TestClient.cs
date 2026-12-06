namespace PaymentProviders.Api.Braintree.UnitTests;

public static class TestClient
{
	public static BraintreeApiClient Create(StubHandler stub) =>
		new(new BraintreeApiSettings { PublicKey = "test-public", PrivateKey = "test-private" }, innerHandler: stub);
}

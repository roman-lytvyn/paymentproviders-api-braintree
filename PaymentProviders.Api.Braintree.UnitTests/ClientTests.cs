using System.Text;

namespace PaymentProviders.Api.Braintree.UnitTests;

public class ClientTests
{
	[Test]
	public async Task SendsCredentialsAndVersionToTheSandbox()
	{
		var stub = new StubHandler();

		await TestClient.Create(stub).Account.PingAsync();

		var request = stub.Requests.Single();
		var credentials = Encoding.UTF8.GetString(Convert.FromBase64String(request.Headers.Authorization!.Parameter!));
		Assert.Multiple(() =>
		{
			Assert.That(request.RequestUri!.AbsoluteUri, Is.EqualTo("https://payments.sandbox.braintree-api.com/graphql"));
			Assert.That(request.Headers.Authorization.Scheme, Is.EqualTo("Basic"));
			Assert.That(credentials, Is.EqualTo("test-public:test-private"));
			Assert.That(request.Headers.GetValues("Braintree-Version").Single(), Is.EqualTo("2026-11-10"));
			Assert.That(stub.ContentTypes.Single(), Does.StartWith("application/json"));
		});
	}

	[Test]
	public async Task UsesTheProductionAddress()
	{
		var stub = new StubHandler();
		var client = new BraintreeApiClient(
			new BraintreeApiSettings { PublicKey = "a", PrivateKey = "b", Environment = BraintreeEnvironment.Production },
			innerHandler: stub);

		await client.Account.PingAsync();

		Assert.That(stub.Requests.Single().RequestUri!.Host, Is.EqualTo("payments.braintree-api.com"));
	}

	[TestCase("", "private")]
	[TestCase("public", " ")]
	public void RequiresBothKeys(string publicKey, string privateKey) =>
		Assert.Throws<ArgumentException>(() => BraintreeApiClient.Create(publicKey, privateKey));

	[Test]
	public void WaitsSixtySecondsByDefault() =>
		Assert.That(new BraintreeApiSettings().Timeout, Is.EqualTo(TimeSpan.FromSeconds(60)));
}

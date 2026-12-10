namespace PaymentProviders.Api.Braintree.IntegrationTests;

public class WebhookLimitsTests
{
	[Test]
	public void EveryKindOfTheLibraryIsDeliveredOrHasAReason()
	{
		var covered = WebhookLimits.Delivered.Concat(WebhookLimits.Reasons.Keys);
		Assert.That(WebhookLimits.LibraryKinds().Where(kind => !covered.Contains(kind)), Is.Empty);
	}

	[Test]
	public void NoKindIsBothDeliveredAndLimited() =>
		Assert.That(WebhookLimits.Delivered.Where(WebhookLimits.Reasons.ContainsKey), Is.Empty);

	[Test]
	public void EveryLimitedOperationExists()
	{
		var all = Operations.All();
		Assert.That(SandboxLimits.Reasons.Keys.Concat(SandboxLimits.DependingOnData.Keys).Where(key => !all.Contains(key)), Is.Empty);
	}
}

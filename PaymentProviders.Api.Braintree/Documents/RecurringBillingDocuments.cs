namespace PaymentProviders.Api.Braintree.Documents;

internal static class RecurringBillingDocuments
{
	public const string CreateRecurringBillingSubscription = "mutation CreateRecurringBillingSubscription($input: CreateRecurringBillingSubscriptionInput!) { createRecurringBillingSubscription(input: $input)";

	public const string CreateRecurringBillingSubscriptionSelection =
		@"clientMutationId
subscription {
  id
  legacyId
  payPalDescription
  status
  price
  balance
  billingDayOfMonth
  currentBillingCycle
  numberOfBillingCycles
  failureCount
  daysPastDue
  timeline {
    firstBillingDate
    nextBillingDate
    billingPeriodStartDate
    billingPeriodEndDate
    paidThroughDate
    createdAt
    updatedAt
  }
  nextBillingPeriodAmount
  trial {
    duration
    durationUnit
  }
  descriptor {
    companyName
    phoneNumber
    url
  }
  planId
  paymentMethodId
  merchantAccountId
  addOns {
    amount
    quantity
    currentBillingCycle
    numberOfBillingCycles
    addOnId
  }
  discounts {
    amount
    quantity
    currentBillingCycle
    numberOfBillingCycles
    discountId
  }
  transactionIds
  statusHistory {
    status
    balance
    price
    subscriptionSource
    timestamp
    planId
    currencyIsoCode
  }
}";

	public const string UpdateRecurringBillingSubscription = "mutation UpdateRecurringBillingSubscription($input: UpdateRecurringBillingSubscriptionInput!) { updateRecurringBillingSubscription(input: $input)";

	public const string UpdateRecurringBillingSubscriptionSelection =
		@"clientMutationId
subscription {
  id
  legacyId
  payPalDescription
  status
  price
  balance
  billingDayOfMonth
  currentBillingCycle
  numberOfBillingCycles
  failureCount
  daysPastDue
  timeline {
    firstBillingDate
    nextBillingDate
    billingPeriodStartDate
    billingPeriodEndDate
    paidThroughDate
    createdAt
    updatedAt
  }
  nextBillingPeriodAmount
  trial {
    duration
    durationUnit
  }
  descriptor {
    companyName
    phoneNumber
    url
  }
  planId
  paymentMethodId
  merchantAccountId
  addOns {
    amount
    quantity
    currentBillingCycle
    numberOfBillingCycles
    addOnId
  }
  discounts {
    amount
    quantity
    currentBillingCycle
    numberOfBillingCycles
    discountId
  }
  transactionIds
  statusHistory {
    status
    balance
    price
    subscriptionSource
    timestamp
    planId
    currencyIsoCode
  }
}";

	public const string CancelRecurringBillingSubscription = "mutation CancelRecurringBillingSubscription($input: CancelRecurringBillingSubscriptionInput!) { cancelRecurringBillingSubscription(input: $input)";

	public const string CancelRecurringBillingSubscriptionSelection =
		@"clientMutationId
subscription {
  id
  legacyId
  payPalDescription
  status
  price
  balance
  billingDayOfMonth
  currentBillingCycle
  numberOfBillingCycles
  failureCount
  daysPastDue
  timeline {
    firstBillingDate
    nextBillingDate
    billingPeriodStartDate
    billingPeriodEndDate
    paidThroughDate
    createdAt
    updatedAt
  }
  nextBillingPeriodAmount
  trial {
    duration
    durationUnit
  }
  descriptor {
    companyName
    phoneNumber
    url
  }
  planId
  paymentMethodId
  merchantAccountId
  addOns {
    amount
    quantity
    currentBillingCycle
    numberOfBillingCycles
    addOnId
  }
  discounts {
    amount
    quantity
    currentBillingCycle
    numberOfBillingCycles
    discountId
  }
  transactionIds
  statusHistory {
    status
    balance
    price
    subscriptionSource
    timestamp
    planId
    currencyIsoCode
  }
}";

	public const string ChargeRecurringBillingSubscription = "mutation ChargeRecurringBillingSubscription($input: ChargeRecurringBillingSubscriptionInput!) { chargeRecurringBillingSubscription(input: $input)";

	public const string ChargeRecurringBillingSubscriptionSelection =
		@"clientMutationId
transaction {
  id
  legacyId
  createdAt
  paymentMethodSnapshot {
    __typename
    ... on CustomActionsPaymentMethodDetails {
      actionName
    }
    ... on CreditCardDetails {
      brandCode
      last4
      bin
      expirationMonth
      expirationYear
      cardholderName
      uniqueNumberIdentifier
      cardOnFileNetworkTokenized
      paymentAccountReference
    }
    ... on PayPalTransactionDetails {
      authorizationId
      captureId
      customField
      payerStatus
      paymentId
      sellerProtectionStatus
      taxId
      taxIdType
      description
      appUsedForScanning
      recipientEmail
    }
    ... on VenmoAccountDetails {
      username
      venmoUserId
    }
    ... on UsBankAccountDetails {
      accountholderName
      accountType_as_UsBankAccountDetails: accountType
      ownershipType
      bankName
      last4
      routingNumber
      verified
    }
    ... on LocalPaymentDetails {
      type
      displayName
      implicitlyVaultedPaymentMethodId
    }
    ... on CreditCardTransactionDetails {
      networkTransactionId
      accountType_as_CreditCardTransactionDetails: accountType
      acquirerReferenceNumber
      processedWithCardOnFileNetworkToken
    }
    ... on SEPADirectDebitTransactionDetails {
      captureId
      paymentId
    }
    ... on UsBankAccountTransactionDetails {
      achType
      requestedAchType
    }
  }
  paymentMethod {
    id
    legacyId
    usage
    createdAt
  }
  amount {
    value
    currencyCode
  }
  initialRequestedAuthorizationAmount {
    value
    currencyCode
  }
  customFields {
    name
    value
  }
  merchantId
  merchantAccountId
  merchantName
  merchantAddress {
    company
    addressLine1
    addressLine2
    fullName
    adminArea2
    adminArea1
    postalCode
    countryCode
  }
  orderId
  purchaseOrderNumber
  status
  processorAuthorizationResponse {
    legacyCode
    message
    cvvResponse
    avsPostalCodeResponse
    avsStreetAddressResponse
    authorizationId
    additionalInformation
    retrievalReferenceNumber
    emvData
    mastercardTransactionLinkId
  }
  processorSettlementResponse {
    legacyCode
    message
    achReturnCode
    achRejectReason
  }
  riskData {
    id
    decision
    decisionReasons
    deviceDataCaptured
    fraudServiceProvider
    score
  }
  descriptor {
    name
    phone
    url
  }
  statusHistory {
    __typename
    ... on AuthorizationExpiredEvent {
      status
      timestamp
      source
      terminal
    }
    ... on AuthorizedEvent {
      status
      timestamp
      source
      riskDecision
      terminal
      authorizationExpiresAt
      userName
    }
    ... on FailedEvent {
      status
      timestamp
      source
      riskDecision
      terminal
      userName
    }
    ... on GatewayRejectedEvent {
      status
      timestamp
      source
      gatewayRejectionReason
      riskDecision
      terminal
      userName
    }
    ... on ProcessorDeclinedEvent {
      status
      timestamp
      source
      declineType
      riskDecision
      terminal
      userName
    }
    ... on SettledEvent {
      status
      timestamp
      source
      terminal
      settlementBatchId
    }
    ... on SettlementConfirmedEvent {
      status
      timestamp
      source
      terminal
    }
    ... on SettlementDeclinedEvent {
      status
      timestamp
      source
      terminal
    }
    ... on SettlementPendingEvent {
      status
      timestamp
      source
      terminal
      userName
    }
    ... on SettlingEvent {
      status
      timestamp
      source
      terminal
    }
    ... on SubmittedForSettlementEvent {
      status
      timestamp
      source
      terminal
      userName
    }
    ... on VoidedEvent {
      status
      timestamp
      source
      terminal
      userName
    }
  }
  channel
  source
  customer {
    id
    legacyId
    company
    createdAt
    email
    firstName
    lastName
    phoneNumber
    fax
    website
  }
  shipping {
    shippingAmount
    shipsFromPostalCode
    shippingMethod
    shippingTaxAmount
  }
  tax {
    taxAmount
    taxExempt
  }
  scaExemptionRequested
  discountAmount
  surchargeAmount
  lineItems {
    name
    kind
    quantity
    unitAmount
    totalAmount
    unitTaxAmount
    taxAmount
    discountAmount
    unitOfMeasure
    productCode
    commodityCode
    description
    url
    itemType
    imageUrl
  }
  refunds {
    id
    legacyId
    createdAt
    orderId
    status
    merchantAccountId
    source
    surchargeAmount
    paymentInitiatedAt
    merchantId
  }
  partialCaptureDetails {
    __typename
  }
  disputes {
    id
    legacyId
    caseNumber
    createdAt
    receivedDate
    referenceNumber
    responseDeadline
    replyByDate
    type
    status
    protectionLevel
    preDisputeProgram
    remainingFileEvidenceStorage
  }
  disbursementDetails {
    date
    exchangeRate
    fundsHeld
  }
  billingAddress {
    company
    addressLine1
    addressLine2
    fullName
    adminArea2
    adminArea1
    postalCode
    countryCode
  }
  authorizationAdjustments {
    successful
    timestamp
  }
  retried
  upcomingRetryDate
  installmentDetails {
    count
  }
  paymentInitiatedAt
  processingMode
  partiallyAuthorized
}";

	public const string RecurringBillingSubscriptions = "query RecurringBillingSubscriptions($input: RecurringBillingSubscriptionSearchInput!, $first: Int, $after: String) { recurringBillingSubscriptions(input: $input, first: $first, after: $after)";

	public const string RecurringBillingSubscriptionsSelection =
		@"edges {
  cursor
  node {
    id
    legacyId
    payPalDescription
    status
    price
    balance
    billingDayOfMonth
    currentBillingCycle
    numberOfBillingCycles
    failureCount
    daysPastDue
    timeline {
      firstBillingDate
      nextBillingDate
      billingPeriodStartDate
      billingPeriodEndDate
      paidThroughDate
      createdAt
      updatedAt
    }
    nextBillingPeriodAmount
    trial {
      duration
      durationUnit
    }
    descriptor {
      companyName
      phoneNumber
      url
    }
    planId
    paymentMethodId
    merchantAccountId
    addOns {
      amount
      quantity
      currentBillingCycle
      numberOfBillingCycles
      addOnId
    }
    discounts {
      amount
      quantity
      currentBillingCycle
      numberOfBillingCycles
      discountId
    }
    transactionIds
    statusHistory {
      status
      balance
      price
      subscriptionSource
      timestamp
      planId
      currencyIsoCode
    }
  }
}
pageInfo {
  hasNextPage
  hasPreviousPage
  startCursor
  endCursor
}";

	public const string CreateRecurringBillingSubscriptionPlan = "mutation CreateRecurringBillingSubscriptionPlan($input: CreateRecurringBillingSubscriptionPlanInput!) { createRecurringBillingSubscriptionPlan(input: $input)";

	public const string CreateRecurringBillingSubscriptionPlanSelection =
		@"clientMutationId
plan {
  id
  legacyId
  name
  description
  price {
    value
    currencyCode
  }
  billingFrequency
  billingDayOfMonth
  numberOfBillingCycles
  trial {
    duration
    durationUnit
  }
  addOns {
    id
    legacyId
    name
    description
    amount
    numberOfBillingCycles
    createdAt
    updatedAt
  }
  discounts {
    id
    legacyId
    name
    description
    amount
    numberOfBillingCycles
    createdAt
    updatedAt
  }
  createdAt
  updatedAt
}";

	public const string UpdateRecurringBillingSubscriptionPlan = "mutation UpdateRecurringBillingSubscriptionPlan($input: UpdateRecurringBillingSubscriptionPlanInput!) { updateRecurringBillingSubscriptionPlan(input: $input)";

	public const string UpdateRecurringBillingSubscriptionPlanSelection =
		@"clientMutationId
plan {
  id
  legacyId
  name
  description
  price {
    value
    currencyCode
  }
  billingFrequency
  billingDayOfMonth
  numberOfBillingCycles
  trial {
    duration
    durationUnit
  }
  addOns {
    id
    legacyId
    name
    description
    amount
    numberOfBillingCycles
    createdAt
    updatedAt
  }
  discounts {
    id
    legacyId
    name
    description
    amount
    numberOfBillingCycles
    createdAt
    updatedAt
  }
  createdAt
  updatedAt
}";

	public const string DeleteRecurringBillingSubscriptionPlan = "mutation DeleteRecurringBillingSubscriptionPlan($input: DeleteRecurringBillingSubscriptionPlanInput!) { deleteRecurringBillingSubscriptionPlan(input: $input)";

	public const string DeleteRecurringBillingSubscriptionPlanSelection =
		@"clientMutationId";

	public const string RecurringBillingSubscriptionPlans = "query RecurringBillingSubscriptionPlans { recurringBillingSubscriptionPlans";

	public const string RecurringBillingSubscriptionPlansSelection =
		@"plans {
  id
  legacyId
  name
  description
  price {
    value
    currencyCode
  }
  billingFrequency
  billingDayOfMonth
  numberOfBillingCycles
  trial {
    duration
    durationUnit
  }
  addOns {
    id
    legacyId
    name
    description
    amount
    numberOfBillingCycles
    createdAt
    updatedAt
  }
  discounts {
    id
    legacyId
    name
    description
    amount
    numberOfBillingCycles
    createdAt
    updatedAt
  }
  createdAt
  updatedAt
}";

	public const string CreateRecurringBillingSubscriptionPlanAddOnTemplate = "mutation CreateRecurringBillingSubscriptionPlanAddOnTemplate($input: CreateRecurringBillingSubscriptionPlanAddOnTemplateInput!) { createRecurringBillingSubscriptionPlanAddOnTemplate(input: $input)";

	public const string CreateRecurringBillingSubscriptionPlanAddOnTemplateSelection =
		@"clientMutationId
addOn {
  id
  legacyId
  name
  description
  amount
  numberOfBillingCycles
  createdAt
  updatedAt
}";

	public const string UpdateRecurringBillingSubscriptionPlanAddOnTemplate = "mutation UpdateRecurringBillingSubscriptionPlanAddOnTemplate($input: UpdateRecurringBillingSubscriptionPlanAddOnTemplateInput!) { updateRecurringBillingSubscriptionPlanAddOnTemplate(input: $input)";

	public const string UpdateRecurringBillingSubscriptionPlanAddOnTemplateSelection =
		@"clientMutationId
addOn {
  id
  legacyId
  name
  description
  amount
  numberOfBillingCycles
  createdAt
  updatedAt
}";

	public const string DeleteRecurringBillingSubscriptionPlanAddOnTemplate = "mutation DeleteRecurringBillingSubscriptionPlanAddOnTemplate($input: DeleteRecurringBillingSubscriptionPlanAddOnTemplateInput!) { deleteRecurringBillingSubscriptionPlanAddOnTemplate(input: $input)";

	public const string DeleteRecurringBillingSubscriptionPlanAddOnTemplateSelection =
		@"clientMutationId";

	public const string RecurringBillingSubscriptionPlanAddOns = "query RecurringBillingSubscriptionPlanAddOns { recurringBillingSubscriptionPlanAddOns";

	public const string RecurringBillingSubscriptionPlanAddOnsSelection =
		@"addOns {
  id
  legacyId
  name
  description
  amount
  numberOfBillingCycles
  createdAt
  updatedAt
}";

	public const string CreateRecurringBillingSubscriptionPlanDiscountTemplate = "mutation CreateRecurringBillingSubscriptionPlanDiscountTemplate($input: CreateRecurringBillingSubscriptionPlanDiscountTemplateInput!) { createRecurringBillingSubscriptionPlanDiscountTemplate(input: $input)";

	public const string CreateRecurringBillingSubscriptionPlanDiscountTemplateSelection =
		@"clientMutationId
discount {
  id
  legacyId
  name
  description
  amount
  numberOfBillingCycles
  createdAt
  updatedAt
}";

	public const string UpdateRecurringBillingSubscriptionPlanDiscountTemplate = "mutation UpdateRecurringBillingSubscriptionPlanDiscountTemplate($input: UpdateRecurringBillingSubscriptionPlanDiscountTemplateInput!) { updateRecurringBillingSubscriptionPlanDiscountTemplate(input: $input)";

	public const string UpdateRecurringBillingSubscriptionPlanDiscountTemplateSelection =
		@"clientMutationId
discount {
  id
  legacyId
  name
  description
  amount
  numberOfBillingCycles
  createdAt
  updatedAt
}";

	public const string DeleteRecurringBillingSubscriptionPlanDiscountTemplate = "mutation DeleteRecurringBillingSubscriptionPlanDiscountTemplate($input: DeleteRecurringBillingSubscriptionPlanDiscountTemplateInput!) { deleteRecurringBillingSubscriptionPlanDiscountTemplate(input: $input)";

	public const string DeleteRecurringBillingSubscriptionPlanDiscountTemplateSelection =
		@"clientMutationId";

	public const string RecurringBillingSubscriptionPlanDiscounts = "query RecurringBillingSubscriptionPlanDiscounts { recurringBillingSubscriptionPlanDiscounts";

	public const string RecurringBillingSubscriptionPlanDiscountsSelection =
		@"discounts {
  id
  legacyId
  name
  description
  amount
  numberOfBillingCycles
  createdAt
  updatedAt
}";
}

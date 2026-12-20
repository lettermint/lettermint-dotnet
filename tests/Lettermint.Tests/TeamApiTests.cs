using System.Net;
using System.Text.Json;
using System.Text.Json.Nodes;
using Lettermint.Internal;
using Lettermint.Models;

namespace Lettermint.Tests;

public class TeamApiTests
{
    private static readonly Dictionary<string, string> Ids = new()
    {
        ["domainId"] = "domain/1",
        ["recordId"] = "record 1",
        ["messageId"] = "message?1",
        ["projectId"] = "project#1",
        ["routeId"] = "route_1",
        ["ruleId"] = "rule/1",
        ["suppressionId"] = "suppression_1",
        ["userId"] = "user/id",
        ["webhookId"] = "webhook_1",
        ["deliveryId"] = "delivery_1",
        ["inviteId"] = "invite/1",
        ["roleId"] = "role/1",
        ["tokenId"] = "token/1",
    };

    private static string Id(string name) => Ids[name];

    /// <summary>Every operation of the API, called through its public SDK method.</summary>
    private static readonly Dictionary<string, Func<LettermintClient, Task>> Calls = new()
    {
        ["DELETE /domains/{domainId}"] = l => l.Domains.DeleteAsync(Id("domainId")),
        ["DELETE /domains/{domainId}/dkim/upgrade"] = l => l.Domains.CancelDkimUpgradeAsync(Id("domainId")),
        ["DELETE /projects/{projectId}"] = l => l.Projects.DeleteAsync(Id("projectId")),
        ["DELETE /projects/{projectId}/api-tokens/{tokenId}"] = l => l.Projects.ApiTokens.DeleteAsync(Id("projectId"), Id("tokenId")),
        ["DELETE /projects/{projectId}/report-forwarding"] = l => l.Projects.ReportForwarding.DeleteAsync(Id("projectId")),
        ["DELETE /projects/{projectId}/tracking-domain"] = l => l.Projects.TrackingDomain.DeleteAsync(Id("projectId")),
        ["DELETE /routes/{routeId}"] = l => l.Routes.DeleteAsync(Id("routeId")),
        ["DELETE /routes/{routeId}/inbound-rules/{ruleId}"] = l => l.Routes.InboundRules.DeleteAsync(Id("routeId"), Id("ruleId")),
        ["DELETE /team/api-tokens/{tokenId}"] = l => l.Team.ApiTokens.DeleteAsync(Id("tokenId")),
        ["DELETE /team/invites/{inviteId}"] = l => l.Team.Invites.RevokeAsync(Id("inviteId")),
        ["DELETE /team/roles/{roleId}"] = l => l.Team.DeleteRoleAsync(Id("roleId")),
        ["DELETE /team/members/{userId}"] = l => l.Team.Members.RemoveAsync(Id("userId")),
        ["DELETE /suppressions/{suppressionId}"] = l => l.Suppressions.DeleteAsync(Id("suppressionId")),
        ["DELETE /webhooks/{webhookId}"] = l => l.Webhooks.DeleteAsync(Id("webhookId")),
        ["GET /blocked-file-types"] = l => l.BlockedFileTypesAsync(),
        ["GET /domains"] = l => l.Domains.ListAsync(),
        ["GET /domains/{domainId}"] = l => l.Domains.RetrieveAsync(Id("domainId")),
        ["GET /messages"] = l => l.Messages.ListAsync(),
        ["GET /messages/{messageId}"] = l => l.Messages.RetrieveAsync(Id("messageId")),
        ["GET /messages/{messageId}/events"] = l => l.Messages.EventsAsync(Id("messageId")),
        ["GET /messages/{messageId}/html"] = l => l.Messages.HtmlAsync(Id("messageId")),
        ["GET /messages/{messageId}/source"] = l => l.Messages.SourceAsync(Id("messageId")),
        ["GET /messages/{messageId}/text"] = l => l.Messages.TextAsync(Id("messageId")),
        ["GET /ping"] = l => l.PingAsync(),
        ["GET /projects"] = l => l.Projects.ListAsync(),
        ["GET /projects/{projectId}"] = l => l.Projects.RetrieveAsync(Id("projectId")),
        ["GET /projects/{projectId}/api-tokens"] = l => l.Projects.ApiTokens.ListAsync(Id("projectId")),
        ["GET /projects/{projectId}/report-forwarding"] = l => l.Projects.ReportForwarding.RetrieveAsync(Id("projectId")),
        ["GET /projects/{projectId}/routes"] = l => l.Routes.ListAsync(Id("projectId")),
        ["GET /projects/{projectId}/tracking-domain"] = l => l.Projects.TrackingDomain.RetrieveAsync(Id("projectId")),
        ["GET /routes/{routeId}"] = l => l.Routes.RetrieveAsync(Id("routeId")),
        ["GET /routes/{routeId}/inbound-rules"] = l => l.Routes.InboundRules.ListAsync(Id("routeId")),
        ["GET /stats"] = l => l.Stats.RetrieveAsync(new GetStatsQuery { From = "2026-01-01", To = "2026-01-31" }),
        ["GET /suppressions"] = l => l.Suppressions.ListAsync(),
        ["GET /team"] = l => l.Team.RetrieveAsync(),
        ["GET /team/api-tokens"] = l => l.Team.ApiTokens.ListAsync(),
        ["GET /team/invites"] = l => l.Team.Invites.ListAsync(),
        ["GET /team/invites/{inviteId}"] = l => l.Team.Invites.RetrieveAsync(Id("inviteId")),
        ["GET /team/members"] = l => l.Team.Members.ListAsync(),
        ["GET /team/members/{userId}"] = l => l.Team.Members.RetrieveAsync(Id("userId")),
        ["GET /team/roles"] = l => l.Team.RolesAsync(),
        ["GET /team/roles/{roleId}"] = l => l.Team.RetrieveRoleAsync(Id("roleId")),
        ["GET /team/usage"] = l => l.Team.UsageAsync(),
        ["GET /webhooks"] = l => l.Webhooks.ListAsync(),
        ["GET /webhooks/{webhookId}"] = l => l.Webhooks.RetrieveAsync(Id("webhookId")),
        ["GET /webhooks/{webhookId}/deliveries"] = l => l.Webhooks.Deliveries.ListAsync(Id("webhookId")),
        ["GET /webhooks/{webhookId}/deliveries/{deliveryId}"] = l => l.Webhooks.Deliveries.RetrieveAsync(Id("webhookId"), Id("deliveryId")),
        ["PATCH /messages/{messageId}"] = l => l.Messages.RescheduleAsync(Id("messageId"), new RescheduleMessageRequest { ScheduledAt = "2026-10-01T09:00:00Z" }),
        ["PATCH /routes/{routeId}/inbound-rules/{ruleId}"] = l => l.Routes.InboundRules.UpdateAsync(Id("routeId"), Id("ruleId"), new UpdateInboundRuleRequest { Action = InboundRuleAction.Quarantine }),
        ["POST /analytics"] = l => l.AnalyticsAsync(new AnalyticsQuery { Metrics = [AnalyticsMetric.Accepted] }),
        ["POST /domains"] = l => l.Domains.CreateAsync(new StoreDomainData { Domain = "example.test" }),
        ["POST /domains/{domainId}/dkim/rotate"] = l => l.Domains.RotateDkimKeyAsync(Id("domainId")),
        ["POST /domains/{domainId}/dkim/upgrade"] = l => l.Domains.StartDkimUpgradeAsync(Id("domainId")),
        ["POST /domains/{domainId}/dkim/upgrade/activate"] = l => l.Domains.ActivateDkimUpgradeAsync(Id("domainId")),
        ["POST /domains/{domainId}/dns-records/verify"] = l => l.Domains.VerifyDnsRecordsAsync(Id("domainId")),
        ["POST /domains/{domainId}/dns-records/{recordId}/verify"] = l => l.Domains.VerifyDnsRecordAsync(Id("domainId"), Id("recordId")),
        ["POST /domains/{domainId}/reactivate"] = l => l.Domains.ReactivateAsync(Id("domainId")),
        ["POST /messages/{messageId}/cancel"] = l => l.Messages.CancelAsync(Id("messageId")),
        ["POST /messages/{messageId}/process"] = l => l.Messages.ProcessAsync(Id("messageId")),
        ["POST /messages/{messageId}/resend"] = l => l.Messages.ResendAsync(Id("messageId"), new ResendMessageRequest { Recipients = ["jane@example.test"] }),
        ["POST /projects"] = l => l.Projects.CreateAsync(new StoreProjectData { Name = "Production" }),
        ["POST /projects/{projectId}/api-tokens"] = l => l.Projects.ApiTokens.CreateAsync(Id("projectId"), new StoreProjectApiTokenData { Name = "Production" }),
        ["POST /projects/{projectId}/report-forwarding/resend-code"] = l => l.Projects.ReportForwarding.ResendCodeAsync(Id("projectId")),
        ["POST /projects/{projectId}/report-forwarding/verify"] = l => l.Projects.ReportForwarding.VerifyAsync(Id("projectId"), new VerifyReportForwardingRequest { Code = "123456" }),
        ["POST /projects/{projectId}/rotate-token"] = l => l.Projects.RotateTokenAsync(Id("projectId")),
        ["POST /projects/{projectId}/routes"] = l => l.Routes.CreateAsync(Id("projectId"), new StoreRouteData { Name = "Inbound", RouteType = RouteType.Inbound }),
        ["POST /projects/{projectId}/tracking-domain/verify"] = l => l.Projects.TrackingDomain.VerifyAsync(Id("projectId")),
        ["POST /routes/{routeId}/inbound-rules"] = l => l.Routes.InboundRules.CreateAsync(Id("routeId"), new CreateInboundRuleRequest { Action = InboundRuleAction.Allow, Senders = ["partner.example.test"] }),
        ["POST /routes/{routeId}/verify-inbound-domain"] = l => l.Routes.VerifyInboundDomainAsync(Id("routeId")),
        ["POST /send"] = l => l.Emails.SendAsync(Fake.Message()),
        ["POST /send/batch"] = l => l.Emails.SendBatchAsync([Fake.Message()]),
        ["POST /suppressions"] = l => l.Suppressions.CreateAsync(new StoreSuppressionData { Reason = SuppressionCreateReason.Manual, Scope = SuppressionCreateScope.Team, Emails = new[] { "blocked@example.test" } }),
        ["POST /team/api-tokens"] = l => l.Team.ApiTokens.CreateAsync(new StoreTeamApiTokenData { Name = "Terraform", Abilities = ["read:projects"] }),
        ["POST /team/invites"] = l => l.Team.Invites.CreateAsync(new CreateTeamInviteData { Email = "jane@example.test", RoleId = "role_1", ProjectAccess = new CreateTeamInviteDataProjectAccess { Scope = ProjectAccessScope.All } }),
        ["POST /team/roles"] = l => l.Team.CreateRoleAsync(new CreateTeamRoleData { Name = "Support", Permissions = [RbacPermission.MembersRead] }),
        ["POST /team/roles/{roleId}/duplicate"] = l => l.Team.DuplicateRoleAsync(Id("roleId"), new DuplicateTeamRoleData { Name = "Support copy" }),
        ["POST /webhooks"] = l => l.Webhooks.CreateAsync(new StoreWebhookData { Name = "Hook", Url = "https://example.test/hook", Events = [WebhookEvent.MessageSent] }),
        ["POST /webhooks/{webhookId}/deliveries/{deliveryId}/retry"] = l => l.Webhooks.Deliveries.RetryAsync(Id("webhookId"), Id("deliveryId")),
        ["POST /webhooks/{webhookId}/regenerate-secret"] = l => l.Webhooks.RegenerateSecretAsync(Id("webhookId")),
        ["POST /webhooks/{webhookId}/test"] = l => l.Webhooks.TestAsync(Id("webhookId")),
        ["PUT /domains/{domainId}/projects"] = l => l.Domains.UpdateProjectsAsync(Id("domainId"), new UpdateDomainProjectsData { ProjectIds = ["p"] }),
        ["PUT /projects/{projectId}"] = l => l.Projects.UpdateAsync(Id("projectId"), new UpdateProjectData { Name = "Renamed" }),
        ["PUT /projects/{projectId}/report-forwarding"] = l => l.Projects.ReportForwarding.UpdateAsync(Id("projectId"), new ReportForwardingRequest { Destination = "reports@example.test" }),
        ["PUT /projects/{projectId}/tracking-domain"] = l => l.Projects.TrackingDomain.UpdateAsync(Id("projectId"), new UpdateProjectTrackingDomainData { Domain = "track.example.test" }),
        ["PUT /routes/{routeId}"] = l => l.Routes.UpdateAsync(Id("routeId"), new UpdateRouteData { Name = "Renamed" }),
        ["PUT /team"] = l => l.Team.UpdateAsync(new UpdateTeamData { Name = "Acme" }),
        ["PUT /team/api-tokens/{tokenId}"] = l => l.Team.ApiTokens.UpdateAsync(Id("tokenId"), new UpdateTeamApiTokenData { Name = "Renamed" }),
        ["PUT /team/invites/{inviteId}"] = l => l.Team.Invites.UpdateAsync(Id("inviteId"), new UpdateTeamInviteData { Email = "jane@example.test", RoleId = "role_1", ProjectAccess = new UpdateTeamInviteDataProjectAccess { Scope = ProjectAccessScope.All } }),
        ["PUT /team/roles/{roleId}"] = l => l.Team.UpdateRoleAsync(Id("roleId"), new UpdateTeamRoleData { Name = "Support", Permissions = [RbacPermission.MembersRead] }),
        ["PUT /team/members/{userId}/assignment"] = l => l.Team.Members.UpdateAssignmentAsync(Id("userId"), new UpdateTeamMemberAssignmentData { RoleId = "role_1", ProjectAccess = new UpdateTeamMemberAssignmentDataProjectAccess { Scope = ProjectAccessScope.All } }),
        ["PUT /webhooks/{webhookId}"] = l => l.Webhooks.UpdateAsync(Id("webhookId"), new UpdateWebhookData { BasicAuth = null }),
    };

    public static TheoryData<string> OperationKeys => new(Operations.All.Keys.Order());

    [Fact]
    public void HasAnSdkMethodForEveryOperationInTheGeneratedTable()
    {
        Assert.Equal(Operations.All.Keys.Order(), Calls.Keys.Order());
        Assert.Equal(91, Operations.All.Count);
    }

    private static HttpResponseMessage ResponseFor(OperationDefinition operation) => operation.ResponseKind switch
    {
        ResponseKind.Empty => new HttpResponseMessage(HttpStatusCode.NoContent),
        ResponseKind.Text => Fake.Text(200, "pong"),
        _ when operation.ResponseType.IsGenericType => Fake.Json(operation.ResponseStatus[0], Array.Empty<object>()),
        _ when operation.Pagination is not null => Fake.Json(operation.ResponseStatus[0], new { data = Array.Empty<object>(), next_cursor = (string?)null }),
        _ => Fake.Json(operation.ResponseStatus[0], new { }),
    };

    [Theory]
    [MemberData(nameof(OperationKeys))]
    public async Task CallsTheOperation(string key)
    {
        var operation = Operations.All[key];
        var (client, handler) = Fake.Client((_, _) => ResponseFor(operation));
        await Calls[key](client);
        var request = Assert.Single(handler.Requests);
        var path = operation.Path;
        foreach (var name in operation.PathParams)
        {
            path = path.Replace("{" + name + "}", Uri.EscapeDataString(Ids[name]));
        }
        Assert.Equal(operation.Method, request.Method);
        Assert.Equal("https://api.lettermint.co/v1" + path, request.Url.GetLeftPart(UriPartial.Path));
        if (operation.Auth == AuthSurface.Sending)
        {
            Assert.Equal(Fake.SendingToken, request.Header("x-lettermint-token"));
            Assert.Null(request.Header("Authorization"));
        }
        else
        {
            Assert.Equal("Bearer " + Fake.TeamToken, request.Header("Authorization"));
            Assert.Null(request.Header("x-lettermint-token"));
        }
        Assert.Equal("application/json", request.Header("Accept"));
        if (operation.RequestType is not null && (operation.RequestRequired || request.Body is not null))
        {
            Assert.Equal("application/json", request.Header("Content-Type"));
            Assert.NotNull(request.Body);
        }
        else
        {
            // No request body, or an optional one that the call leaves out (Webhooks.TestAsync).
            Assert.Null(request.Body);
            Assert.Null(request.Header("Content-Type"));
        }
    }

    [Fact]
    public void FollowsTheSharedLayout()
    {
        var layout = new Dictionary<Type, string[]>
        {
            [typeof(LettermintClient)] = ["AnalyticsAsync", "AnalyticsPagesAsync", "BlockedFileTypesAsync", "PingAsync"],
            [typeof(Emails)] = ["Compose", "PingAsync", "SendAsync", "SendBatchAsync"],
            [typeof(Domains)] = ["ActivateDkimUpgradeAsync", "CancelDkimUpgradeAsync", "CreateAsync", "DeleteAsync", "IterateAsync", "ListAsync", "ReactivateAsync", "RetrieveAsync", "RotateDkimKeyAsync", "StartDkimUpgradeAsync", "UpdateProjectsAsync", "VerifyDnsRecordAsync", "VerifyDnsRecordsAsync"],
            [typeof(Messages)] = ["CancelAsync", "EventsAsync", "HtmlAsync", "IterateAsync", "IterateEventsAsync", "ListAsync", "ProcessAsync", "RescheduleAsync", "ResendAsync", "RetrieveAsync", "SourceAsync", "TextAsync"],
            [typeof(Projects)] = ["CreateAsync", "DeleteAsync", "IterateAsync", "ListAsync", "RetrieveAsync", "RotateTokenAsync", "UpdateAsync"],
            [typeof(ProjectApiTokens)] = ["CreateAsync", "DeleteAsync", "IterateAsync", "ListAsync"],
            [typeof(ReportForwarding)] = ["DeleteAsync", "ResendCodeAsync", "RetrieveAsync", "UpdateAsync", "VerifyAsync"],
            [typeof(TrackingDomain)] = ["DeleteAsync", "RetrieveAsync", "UpdateAsync", "VerifyAsync"],
            [typeof(Routes)] = ["CreateAsync", "DeleteAsync", "IterateAsync", "ListAsync", "RetrieveAsync", "UpdateAsync", "VerifyInboundDomainAsync"],
            [typeof(RouteInboundRules)] = ["CreateAsync", "DeleteAsync", "ListAsync", "UpdateAsync"],
            [typeof(Stats)] = ["RetrieveAsync"],
            [typeof(Suppressions)] = ["CreateAsync", "DeleteAsync", "IterateAsync", "ListAsync"],
            [typeof(Team)] = ["CreateRoleAsync", "DeleteRoleAsync", "DuplicateRoleAsync", "RetrieveAsync", "RetrieveRoleAsync", "RolesAsync", "UpdateAsync", "UpdateRoleAsync", "UsageAsync"],
            [typeof(TeamMembers)] = ["IterateAsync", "ListAsync", "RemoveAsync", "RetrieveAsync", "UpdateAssignmentAsync"],
            [typeof(TeamInvites)] = ["CreateAsync", "IterateAsync", "ListAsync", "RetrieveAsync", "RevokeAsync", "UpdateAsync"],
            [typeof(TeamApiTokens)] = ["CreateAsync", "DeleteAsync", "IterateAsync", "ListAsync", "UpdateAsync"],
            [typeof(Webhooks)] = ["CreateAsync", "DeleteAsync", "IterateAsync", "ListAsync", "RegenerateSecretAsync", "RetrieveAsync", "TestAsync", "UpdateAsync"],
            [typeof(WebhookDeliveries)] = ["IterateAsync", "ListAsync", "RetrieveAsync", "RetryAsync"],
        };
        foreach (var (type, expected) in layout)
        {
            var methods = type.GetMethods(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.DeclaredOnly)
                .Where(method => !method.IsSpecialName && method.Name is not ("ToString" or "Dispose"))
                .Select(method => method.Name)
                .Distinct()
                .Order();
            Assert.Equal(expected, methods);
        }
        Assert.Equal(typeof(ReportForwarding), typeof(Projects).GetProperty("ReportForwarding")!.PropertyType);
        Assert.Equal(typeof(ProjectApiTokens), typeof(Projects).GetProperty("ApiTokens")!.PropertyType);
        Assert.Equal(typeof(TrackingDomain), typeof(Projects).GetProperty("TrackingDomain")!.PropertyType);
        Assert.Equal(typeof(RouteInboundRules), typeof(Routes).GetProperty("InboundRules")!.PropertyType);
        Assert.Equal(typeof(TeamMembers), typeof(Team).GetProperty("Members")!.PropertyType);
        Assert.Equal(typeof(TeamInvites), typeof(Team).GetProperty("Invites")!.PropertyType);
        Assert.Equal(typeof(TeamApiTokens), typeof(Team).GetProperty("ApiTokens")!.PropertyType);
        Assert.Equal(typeof(WebhookDeliveries), typeof(Webhooks).GetProperty("Deliveries")!.PropertyType);
    }

    [Fact]
    public async Task SendsRequestBodiesAsJson()
    {
        var (client, handler) = Fake.Client((_, _) => Fake.Json(200, new { }));
        await client.Team.Members.UpdateAssignmentAsync("user/id", new UpdateTeamMemberAssignmentData { RoleId = "role_123", ProjectAccess = new() { Scope = ProjectAccessScope.All } });
        Assert.True(JsonNode.DeepEquals(JsonNode.Parse("""{"role_id":"role_123","project_access":{"scope":"all"}}"""), handler.Requests[0].Json), handler.Requests[0].Body);
        await client.Messages.RescheduleAsync("message/id", new RescheduleMessageRequest { ScheduledAt = "2026-08-27T09:00:00Z" });
        Assert.Equal("""{"scheduled_at":"2026-08-27T09:00:00Z"}""", handler.Requests[1].Body);
    }

    [Fact]
    public async Task SendsAnIdempotencyKeyForProcessingAnInboundMessage()
    {
        var (client, handler) = Fake.Client((_, _) => Fake.Json(202, new { data = new { message_id = "m" } }));
        await client.Messages.ProcessAsync("m", new IdempotentRequestOptions { IdempotencyKey = "process-1" });
        await client.Messages.ProcessAsync("m");
        Assert.Equal("process-1", handler.Requests[0].Header("Idempotency-Key"));
        Assert.Null(handler.Requests[1].Header("Idempotency-Key"));
    }

    [Fact]
    public async Task ResendsAMessage()
    {
        var (client, handler) = Fake.Client((_, _) => Fake.Json(202, new { message_id = "msg_new", status = "pending" }));
        var result = await client.Messages.ResendAsync("message/id", new ResendMessageRequest { Recipients = ["jane@example.test", "john@example.test"] }, new IdempotentRequestOptions { IdempotencyKey = "resend-1" });
        Assert.Equal("msg_new", result.MessageId);
        Assert.Equal("pending", result.Status);
        var request = handler.Requests[0];
        Assert.Equal("POST", request.Method);
        Assert.Equal("https://api.lettermint.co/v1/messages/message%2Fid/resend", request.Url.ToString());
        Assert.Equal("Bearer " + Fake.TeamToken, request.Header("Authorization"));
        Assert.Null(request.Header("x-lettermint-token"));
        Assert.Equal("resend-1", request.Header("Idempotency-Key"));
        Assert.Equal("application/json", request.Header("Content-Type"));
        Assert.Equal("""{"recipients":["jane@example.test","john@example.test"]}""", request.Body);
    }

    [Fact]
    public async Task ResendsToEveryOriginalRecipientWithoutRecipients()
    {
        var (client, handler) = Fake.Client((_, _) => Fake.Json(202, new { message_id = "msg_new", status = "pending" }));
        await client.Messages.ResendAsync("m");
        await client.Messages.ResendAsync("m", new ResendMessageRequest());
        Assert.Null(handler.Requests[0].Body);
        Assert.Null(handler.Requests[0].Header("Content-Type"));
        Assert.Null(handler.Requests[0].Header("Idempotency-Key"));
        Assert.Equal("{}", handler.Requests[1].Body);
        await Assert.ThrowsAsync<LettermintConfigException>(() => client.Messages.ResendAsync(""));
        Assert.Equal(2, handler.Requests.Count);
    }

    [Fact]
    public async Task ResendUsesTheSendingTokenWithoutATeamToken()
    {
        var (client, handler) = Fake.Client((_, _) => Fake.Json(202, new { message_id = "msg_new", status = "pending" }), team: false);
        await client.Messages.ResendAsync("m");
        Assert.Equal(Fake.SendingToken, handler.Requests[0].Header("x-lettermint-token"));
        Assert.Null(handler.Requests[0].Header("Authorization"));
    }

    [Fact]
    public async Task AResendWithoutRetainedContentThrowsAnApiException()
    {
        var (client, _) = Fake.Client((_, _) => Fake.Json(410, new { error = new { code = "MESSAGE_CONTENT_UNAVAILABLE", message = "The content of this message is no longer available." } }));
        var error = await Assert.ThrowsAsync<LettermintApiException>(() => client.Messages.ResendAsync("m"));
        Assert.Equal(HttpStatusCode.Gone, error.StatusCode);
        Assert.Equal("MESSAGE_CONTENT_UNAVAILABLE", error.Code);
        Assert.Equal("The content of this message is no longer available.", error.Message);
    }

    [Theory]
    [InlineData("msg_original", true)]
    [InlineData(null, true)]
    [InlineData(null, false)]
    public async Task KeepsTheMessageAResendCameFrom(string? original, bool present)
    {
        var message = new JsonObject { ["id"] = "msg_new" };
        if (present)
        {
            message["resent_from_message_id"] = original;
        }
        var (client, _) = Fake.Client((_, _) => Fake.Text(200, message.ToJsonString(), "application/json"));
        var result = await client.Messages.RetrieveAsync("msg_new");
        Assert.Equal(original, result.ResentFromMessageId);
    }

    [Fact]
    public async Task RetriesAWebhookDelivery()
    {
        var (client, handler) = Fake.Client((_, _) => Fake.Json(202, new { message = "Webhook delivery retry queued.", delivery_id = "delivery_1" }));
        RetryWebhookDeliveryResponse result = await client.Webhooks.Deliveries.RetryAsync("webhook/1", "delivery?1");
        Assert.Equal("Webhook delivery retry queued.", result.Message);
        Assert.Equal("delivery_1", result.DeliveryId);
        var request = Assert.Single(handler.Requests);
        Assert.Equal("POST", request.Method);
        Assert.Equal("https://api.lettermint.co/v1/webhooks/webhook%2F1/deliveries/delivery%3F1/retry", request.Url.AbsoluteUri);
        Assert.Equal("Bearer " + Fake.TeamToken, request.Header("Authorization"));
        Assert.Null(request.Header("x-lettermint-token"));
        Assert.Null(request.Header("Idempotency-Key"));
        Assert.Null(request.Header("Content-Type"));
        Assert.Null(request.Body);
    }

    [Fact]
    public async Task TestsAWebhookWithoutABody()
    {
        var (client, handler) = Fake.Client((_, _) => Fake.Json(200, new { message = "Test webhook queued.", delivery_id = "delivery_1" }));
        TestWebhookResponse result = await client.Webhooks.TestAsync("webhook/1");
        Assert.Equal("Test webhook queued.", result.Message);
        Assert.Equal("delivery_1", result.DeliveryId);
        await client.Webhooks.TestAsync("webhook/1", null);
        await client.Webhooks.TestAsync("webhook/1", default);
        await client.Webhooks.TestAsync("webhook/1", null, CancellationToken.None);
        await client.Webhooks.TestAsync("webhook/1", options: new RequestOptions { Timeout = TimeSpan.FromSeconds(5) });
        await client.Webhooks.TestAsync("webhook/1", (TestWebhookData?)null, null, CancellationToken.None);
        Assert.Equal(6, handler.Requests.Count);
        foreach (var request in handler.Requests)
        {
            Assert.Equal("POST", request.Method);
            Assert.Equal("https://api.lettermint.co/v1/webhooks/webhook%2F1/test", request.Url.AbsoluteUri);
            Assert.Equal("Bearer " + Fake.TeamToken, request.Header("Authorization"));
            Assert.Null(request.Header("x-lettermint-token"));
            Assert.Null(request.Header("Idempotency-Key"));
            Assert.Null(request.Header("Content-Type"));
            Assert.Null(request.Body);
        }
    }

    [Fact]
    public async Task SendsASampleEventToAWebhook()
    {
        var (client, handler) = Fake.Client((_, _) => Fake.Json(200, new { message = "Test webhook queued.", delivery_id = "delivery_1" }));
        TestWebhookResponse result = await client.Webhooks.TestAsync("webhook/1", new TestWebhookData { Event = WebhookEvent.MessageDelivered, Email = "jane@example.test" });
        Assert.Equal("delivery_1", result.DeliveryId);
        await client.Webhooks.TestAsync("webhook_1", new TestWebhookData { Event = WebhookEvent.SuppressionAdded }, new RequestOptions { Timeout = TimeSpan.FromSeconds(5) }, CancellationToken.None);
        await client.Webhooks.TestAsync("webhook_1", new TestWebhookData { Email = null }, cancellationToken: CancellationToken.None);
        await client.Webhooks.TestAsync("webhook_1", new TestWebhookData());

        var request = handler.Requests[0];
        Assert.Equal("POST", request.Method);
        Assert.Equal("https://api.lettermint.co/v1/webhooks/webhook%2F1/test", request.Url.AbsoluteUri);
        Assert.Equal("Bearer " + Fake.TeamToken, request.Header("Authorization"));
        Assert.Null(request.Header("x-lettermint-token"));
        Assert.Null(request.Header("Idempotency-Key"));
        Assert.Equal("application/json", request.Header("Content-Type"));
        Assert.Equal("""{"event":"message.delivered","email":"jane@example.test"}""", request.Body);
        Assert.Equal("""{"event":"suppression.added"}""", handler.Requests[1].Body);
        Assert.Equal("""{"email":null}""", handler.Requests[2].Body);
        Assert.Equal("{}", handler.Requests[3].Body);
        Assert.All(handler.Requests, sent => Assert.Equal("application/json", sent.Header("Content-Type")));
    }

    [Fact]
    public async Task ARejectedWebhookTestThrowsAValidationException()
    {
        var (client, _) = Fake.Client((_, _) => Fake.Json(422, new { message = "The selected event is invalid.", errors = new Dictionary<string, string[]> { ["event"] = ["The selected event is invalid."] } }));
        var error = await Assert.ThrowsAsync<ValidationException>(() => client.Webhooks.TestAsync("w", new TestWebhookData { Event = WebhookEvent.MessageOpened }));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, error.StatusCode);
        Assert.Equal(["The selected event is invalid."], error.Errors!["event"]);

        var (missing, _) = Fake.Client((_, _) => Fake.Json(404, new { error = new { code = "RESOURCE_NOT_FOUND", message = "Not found." } }));
        await Assert.ThrowsAsync<NotFoundException>(() => missing.Webhooks.TestAsync("gone", new TestWebhookData { Event = WebhookEvent.WebhookTest }));

        var (sendingOnly, handler) = Fake.Client(team: false);
        var config = await Assert.ThrowsAsync<LettermintConfigException>(() => sendingOnly.Webhooks.TestAsync("w", new TestWebhookData()));
        Assert.Equal("Webhooks.TestAsync needs TeamToken; set LettermintOptions.TeamToken.", config.Message);
        Assert.Empty(handler.Requests);
    }

    [Fact]
    public async Task RetryingAWebhookDeliveryNeedsTheTeamToken()
    {
        var (client, handler) = Fake.Client(team: false);
        var error = await Assert.ThrowsAsync<LettermintConfigException>(() => client.Webhooks.Deliveries.RetryAsync("w", "d"));
        Assert.Equal("Webhooks.Deliveries.RetryAsync needs TeamToken; set LettermintOptions.TeamToken.", error.Message);
        Assert.Empty(handler.Requests);
    }

    [Theory]
    [InlineData("WEBHOOK_DELIVERY_NOT_RETRYABLE")]
    [InlineData("WEBHOOK_DELIVERY_PAYLOAD_NOT_RETAINED")]
    [InlineData("WEBHOOK_DELIVERY_RETRY_IN_PROGRESS")]
    [InlineData("WEBHOOK_DISABLED")]
    public async Task ARejectedWebhookDeliveryRetryThrowsAConflictException(string code)
    {
        var (client, _) = Fake.Client((_, _) => Fake.Json(409, new { error = new { code, message = "This delivery cannot be retried." } }));
        LettermintApiException error = await Assert.ThrowsAsync<ConflictException>(() => client.Webhooks.Deliveries.RetryAsync("w", "d"));
        Assert.Equal(HttpStatusCode.Conflict, error.StatusCode);
        Assert.Equal(code, error.Code);
        Assert.Equal("This delivery cannot be retried.", error.Message);
    }

    [Fact]
    public async Task ReadsBothErrorBodyShapesFromTheWebhookDeliveryEndpoints()
    {
        var bodies = new object[]
        {
            new { message = "Too many requests." },
            new { error = new { code = "RATE_LIMITED", message = "Too many requests." } },
        };
        foreach (var body in bodies)
        {
            var (client, _) = Fake.Client((_, _) =>
            {
                var response = Fake.Json(429, body);
                response.Headers.Add("Retry-After", "3");
                return response;
            });
            var error = await Assert.ThrowsAsync<RateLimitException>(() => client.Webhooks.Deliveries.RetryAsync("w", "d"));
            Assert.Equal("Too many requests.", error.Message);
            Assert.Equal(TimeSpan.FromSeconds(3), error.RetryAfter);
        }
        var (unauthenticated, _) = Fake.Client((_, _) => Fake.Json(401, new { error = new { code = "UNAUTHENTICATED", message = "Unauthenticated." } }));
        var authError = await Assert.ThrowsAsync<AuthenticationException>(() => unauthenticated.Webhooks.Deliveries.RetrieveAsync("w", "d"));
        Assert.Equal("UNAUTHENTICATED", authError.Code);
        Assert.Equal("Unauthenticated.", authError.Message);
    }

    [Theory]
    [InlineData("2026-10-18T12:05:00Z", true)]
    [InlineData(null, true)]
    [InlineData(null, false)]
    public async Task KeepsTheNextAutomaticRetryOfAWebhookDelivery(string? next, bool present)
    {
        var delivery = new JsonObject { ["id"] = "delivery_1" };
        if (present)
        {
            delivery["next_retry_at"] = next;
        }
        var (client, _) = Fake.Client((_, _) => Fake.Text(200, delivery.ToJsonString(), "application/json"));
        var result = await client.Webhooks.Deliveries.RetrieveAsync("w", "delivery_1");
        Assert.Equal(next, result.NextRetryAt);
        var page = new JsonObject { ["data"] = new JsonArray(delivery.DeepClone()), ["next_cursor"] = null };
        var (listClient, _) = Fake.Client((_, _) => Fake.Text(200, page.ToJsonString(), "application/json"));
        var list = await listClient.Webhooks.Deliveries.ListAsync("w");
        Assert.Equal(next, Assert.Single(list.Data).NextRetryAt);
    }

    private static object InviteJson(string id = "invite_1") => new
    {
        id,
        email = "jane@example.test",
        role = new { id = "role_1", name = "Developer" },
        project_access = new { scope = "selected", projects = new[] { new { id = "project_1", name = "Production" } } },
        created_at = "2026-10-20T09:00:00Z",
    };

    [Fact]
    public async Task ListsAndRetrievesTeamInvites()
    {
        var (client, handler) = Fake.Client((request, _) => request.Url.AbsolutePath.EndsWith("/invites")
            ? Fake.Json(200, new { data = new[] { InviteJson() }, next_cursor = "c2" })
            : Fake.Json(200, InviteJson()));
        ListTeamInvitesResponse page = await client.Team.Invites.ListAsync(new ListTeamInvitesQuery { PageSize = 10, PageCursor = "c1" });
        var listed = Assert.Single(page.Data);
        Assert.Equal("c2", page.NextCursor);
        Assert.Equal("invite_1", listed.Id);
        Assert.Equal("jane@example.test", listed.Email);
        Assert.Equal("Developer", listed.Role.Name);
        Assert.Equal(ProjectAccessScope.Selected, listed.ProjectAccess.Scope);
        Assert.Equal("Production", Assert.Single(listed.ProjectAccess.Projects).Name);
        Assert.Equal("2026-10-20T09:00:00Z", listed.CreatedAt);
        var list = handler.Requests[0];
        Assert.Equal("GET", list.Method);
        Assert.Equal("https://api.lettermint.co/v1/team/invites", list.Url.GetLeftPart(UriPartial.Path));
        Assert.Equal(new Dictionary<string, string> { ["page[size]"] = "10", ["page[cursor]"] = "c1" }, list.QueryMap);
        Assert.Equal("Bearer " + Fake.TeamToken, list.Header("Authorization"));
        Assert.Null(list.Header("x-lettermint-token"));

        TeamInviteData invite = await client.Team.Invites.RetrieveAsync("invite/1");
        Assert.Equal("role_1", invite.Role.Id);
        var retrieve = handler.Requests[1];
        Assert.Equal("GET", retrieve.Method);
        Assert.Equal("https://api.lettermint.co/v1/team/invites/invite%2F1", retrieve.Url.AbsoluteUri);
        Assert.Equal("Bearer " + Fake.TeamToken, retrieve.Header("Authorization"));
        Assert.Null(retrieve.Body);
    }

    [Fact]
    public async Task CreatesUpdatesAndRevokesTeamInvites()
    {
        var (client, handler) = Fake.Client((request, _) => request.Method switch
        {
            "POST" => Fake.Json(201, InviteJson()),
            "DELETE" => Fake.Json(200, new { message = "Invite revoked." }),
            _ => Fake.Json(200, InviteJson()),
        });
        var created = await client.Team.Invites.CreateAsync(new CreateTeamInviteData
        {
            Email = "jane@example.test",
            RoleId = "role_1",
            ProjectAccess = new CreateTeamInviteDataProjectAccess { Scope = ProjectAccessScope.Selected, ProjectIds = ["project_1"] },
        });
        Assert.Equal("invite_1", created.Id);
        var create = handler.Requests[0];
        Assert.Equal("POST", create.Method);
        Assert.Equal("https://api.lettermint.co/v1/team/invites", create.Url.AbsoluteUri);
        Assert.Equal("Bearer " + Fake.TeamToken, create.Header("Authorization"));
        Assert.Equal("application/json", create.Header("Content-Type"));
        Assert.Null(create.Header("Idempotency-Key"));
        Assert.True(JsonNode.DeepEquals(JsonNode.Parse("""{"email":"jane@example.test","role_id":"role_1","project_access":{"scope":"selected","project_ids":["project_1"]}}"""), create.Json), create.Body);

        var updated = await client.Team.Invites.UpdateAsync("invite/1", new UpdateTeamInviteData
        {
            Email = "john@example.test",
            RoleId = "role_2",
            ProjectAccess = new UpdateTeamInviteDataProjectAccess { Scope = ProjectAccessScope.All },
        });
        Assert.Equal("jane@example.test", updated.Email);
        var update = handler.Requests[1];
        Assert.Equal("PUT", update.Method);
        Assert.Equal("https://api.lettermint.co/v1/team/invites/invite%2F1", update.Url.AbsoluteUri);
        Assert.Equal("Bearer " + Fake.TeamToken, update.Header("Authorization"));
        Assert.True(JsonNode.DeepEquals(JsonNode.Parse("""{"email":"john@example.test","role_id":"role_2","project_access":{"scope":"all"}}"""), update.Json), update.Body);

        MessageResponse revoked = await client.Team.Invites.RevokeAsync("invite/1");
        Assert.Equal("Invite revoked.", revoked.Message);
        var revoke = handler.Requests[2];
        Assert.Equal("DELETE", revoke.Method);
        Assert.Equal("https://api.lettermint.co/v1/team/invites/invite%2F1", revoke.Url.AbsoluteUri);
        Assert.Equal("Bearer " + Fake.TeamToken, revoke.Header("Authorization"));
        Assert.Null(revoke.Body);
        Assert.Null(revoke.Header("Content-Type"));
    }

    [Fact]
    public async Task TeamInvitesNeedTheTeamToken()
    {
        var (client, handler) = Fake.Client(team: false);
        var error = await Assert.ThrowsAsync<LettermintConfigException>(() => client.Team.Invites.ListAsync());
        Assert.Equal("Team.Invites.ListAsync needs TeamToken; set LettermintOptions.TeamToken.", error.Message);
        Assert.Empty(handler.Requests);
    }

    [Fact]
    public async Task ARejectedTeamInviteThrowsConflictAndValidationExceptions()
    {
        var (conflict, _) = Fake.Client((_, _) => Fake.Json(409, new { error = new { code = "stale_resource", message = "The invite changed." } }));
        LettermintApiException error = await Assert.ThrowsAsync<ConflictException>(() => conflict.Team.Invites.UpdateAsync("i", new UpdateTeamInviteData { Email = "e@example.test", RoleId = "r", ProjectAccess = new() { Scope = ProjectAccessScope.All } }));
        Assert.Equal(HttpStatusCode.Conflict, error.StatusCode);
        Assert.Equal(RbacConflictCode.StaleResource.ToString(), error.Code);
        Assert.Equal("The invite changed.", error.Message);

        var (invalid, _) = Fake.Client((_, _) => Fake.Json(422, new { message = "The email field must be a valid email address.", errors = new { email = new[] { "The email field must be a valid email address." } } }));
        var validation = await Assert.ThrowsAsync<ValidationException>(() => invalid.Team.Invites.CreateAsync(new CreateTeamInviteData { Email = "nope", RoleId = "r", ProjectAccess = new() { Scope = ProjectAccessScope.All } }));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, validation.StatusCode);
        Assert.Equal(["The email field must be a valid email address."], validation.Errors!["email"]);
    }

    private static object ProjectTokenJson(string? token = null) => token is null
        ? new { id = "token_1", project_id = "project_1", name = "Production", short_token = false, created_via = "api", allowed_ips = Array.Empty<string>(), last_used_at = (string?)null, created_at = "2026-10-20T09:00:00Z" }
        : new { id = "token_1", project_id = "project_1", name = "Production", short_token = false, created_via = "api", allowed_ips = Array.Empty<string>(), last_used_at = (string?)null, created_at = "2026-10-20T09:00:00Z", token };

    [Fact]
    public async Task ListsAndIteratesProjectApiTokens()
    {
        var (client, handler) = Fake.Client((_, index) => Fake.Json(200, index switch
        {
            0 => new { data = new[] { ProjectTokenJson() }, next_cursor = (string?)"c2" },
            1 => new { data = new[] { ProjectTokenJson() }, next_cursor = (string?)"c3" },
            _ => new { data = Array.Empty<object>(), next_cursor = (string?)null },
        }));
        ListProjectApiTokensResponse page = await client.Projects.ApiTokens.ListAsync("project/1", new ListProjectApiTokensQuery { PageSize = 10, PageCursor = "c1", Sort = [ListProjectApiTokensQuerySortItem.Name] });
        var token = Assert.Single(page.Data);
        Assert.Equal("c2", page.NextCursor);
        Assert.Equal("token_1", token.Id);
        Assert.Equal("project_1", token.ProjectId);
        Assert.Equal("Production", token.Name);
        Assert.False(token.ShortToken);
        Assert.Equal(ApiTokenSource.Api, token.CreatedVia);
        Assert.Empty(token.AllowedIps);
        Assert.Null(token.LastUsedAt);
        Assert.Equal("2026-10-20T09:00:00Z", token.CreatedAt);
        var list = handler.Requests[0];
        Assert.Equal("GET", list.Method);
        Assert.Equal("https://api.lettermint.co/v1/projects/project%2F1/api-tokens", list.Url.GetLeftPart(UriPartial.Path));
        Assert.Equal(new Dictionary<string, string> { ["page[size]"] = "10", ["page[cursor]"] = "c1", ["sort"] = "name" }, list.QueryMap);
        Assert.Equal("Bearer " + Fake.TeamToken, list.Header("Authorization"));
        Assert.Null(list.Header("x-lettermint-token"));
        Assert.Null(list.Body);

        var ids = new List<string>();
        await foreach (var item in client.Projects.ApiTokens.IterateAsync("project_1", new ListProjectApiTokensQuery { PageSize = 1 }))
        {
            ids.Add(item.Id);
        }
        Assert.Equal(["token_1"], ids);
        Assert.Equal(new Dictionary<string, string> { ["page[size]"] = "1", ["page[cursor]"] = "c3" }, handler.Requests[2].QueryMap);
        Assert.Equal("https://api.lettermint.co/v1/projects/project_1/api-tokens", handler.Requests[2].Url.GetLeftPart(UriPartial.Path));
    }

    [Fact]
    public async Task CreatesAndDeletesProjectApiTokens()
    {
        var (client, handler) = Fake.Client((request, index) => request.Method switch
        {
            "POST" when index == 0 => Fake.Json(201, new { data = ProjectTokenJson("lm_projectTokenSecret123"), smtp = new { host = "smtp.lettermint.co", ports = new[] { 465, 587 }, username = "lettermint" }, message = "Token created." }),
            "POST" => Fake.Json(201, new { data = ProjectTokenJson("lm_short123"), smtp = (object?)null, message = "Token created." }),
            _ => Fake.Json(200, new { message = "Token deleted." }),
        });
        ProjectApiTokenCreatedResponse created = await client.Projects.ApiTokens.CreateAsync("project/1", new StoreProjectApiTokenData { Name = "Production" });
        Assert.Equal("token_1", created.Data.Id);
        Assert.Equal("lm_projectTokenSecret123", created.Data.Token);
        Assert.Equal("smtp.lettermint.co", created.Smtp!.Host);
        Assert.Equal([465L, 587L], created.Smtp.Ports);
        Assert.Equal("lettermint", created.Smtp.Username);
        Assert.Equal("Token created.", created.Message);
        Assert.DoesNotContain("lm_projectTokenSecret123", created.ToString());
        var create = handler.Requests[0];
        Assert.Equal("POST", create.Method);
        Assert.Equal("https://api.lettermint.co/v1/projects/project%2F1/api-tokens", create.Url.AbsoluteUri);
        Assert.Equal("Bearer " + Fake.TeamToken, create.Header("Authorization"));
        Assert.Null(create.Header("x-lettermint-token"));
        Assert.Equal("application/json", create.Header("Content-Type"));
        Assert.Null(create.Header("Idempotency-Key"));
        Assert.True(JsonNode.DeepEquals(JsonNode.Parse("""{"name":"Production"}"""), create.Json), create.Body);

        var shortToken = await client.Projects.ApiTokens.CreateAsync("project_1", new StoreProjectApiTokenData { Name = "Printer", ShortToken = true });
        Assert.Null(shortToken.Smtp);
        Assert.True(JsonNode.DeepEquals(JsonNode.Parse("""{"name":"Printer","short_token":true}"""), handler.Requests[1].Json), handler.Requests[1].Body);

        MessageResponse deleted = await client.Projects.ApiTokens.DeleteAsync("project/1", "token/1");
        Assert.Equal("Token deleted.", deleted.Message);
        var delete = handler.Requests[2];
        Assert.Equal("DELETE", delete.Method);
        Assert.Equal("https://api.lettermint.co/v1/projects/project%2F1/api-tokens/token%2F1", delete.Url.AbsoluteUri);
        Assert.Equal("Bearer " + Fake.TeamToken, delete.Header("Authorization"));
        Assert.Null(delete.Body);
        Assert.Null(delete.Header("Content-Type"));
    }

    [Fact]
    public async Task ProjectApiTokensNeedTheTeamToken()
    {
        var (client, handler) = Fake.Client(team: false);
        var error = await Assert.ThrowsAsync<LettermintConfigException>(() => client.Projects.ApiTokens.CreateAsync("p", new StoreProjectApiTokenData { Name = "n" }));
        Assert.Equal("Projects.ApiTokens.CreateAsync needs TeamToken; set LettermintOptions.TeamToken.", error.Message);
        Assert.Empty(handler.Requests);
    }

    [Fact]
    public async Task ARejectedProjectApiTokenThrowsValidationAndNotFoundExceptions()
    {
        var (invalid, _) = Fake.Client((_, _) => Fake.Json(422, new { message = "The name field is required.", errors = new { name = new[] { "The name field is required." } } }));
        var validation = await Assert.ThrowsAsync<ValidationException>(() => invalid.Projects.ApiTokens.CreateAsync("p", new StoreProjectApiTokenData { Name = "" }));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, validation.StatusCode);
        Assert.Equal(["The name field is required."], validation.Errors!["name"]);

        var (missing, _) = Fake.Client((_, _) => Fake.Json(404, new { message = "Not found." }));
        await Assert.ThrowsAsync<NotFoundException>(() => missing.Projects.ApiTokens.DeleteAsync("p", "gone"));
    }

    private static JsonObject TeamTokenJson(string? token = null)
    {
        var json = new JsonObject
        {
            ["id"] = "token_1",
            ["name"] = "Terraform",
            ["abilities"] = new JsonArray("read:projects", "write:projects"),
            ["allowed_ips"] = new JsonArray("203.0.113.0/24"),
            ["created_via"] = "api",
            ["expires_at"] = "2027-01-01T00:00:00Z",
            ["last_used_at"] = null,
            ["created_at"] = "2026-10-20T09:00:00Z",
        };
        if (token is not null)
        {
            json["token"] = token;
        }
        return json;
    }

    [Fact]
    public async Task ListsAndIteratesTeamApiTokens()
    {
        var (client, handler) = Fake.Client((_, index) => index switch
        {
            0 => Fake.Json(200, new { data = new[] { TeamTokenJson() }, next_cursor = (string?)"c2" }),
            1 => Fake.Json(200, new { data = new[] { TeamTokenJson() }, next_cursor = (string?)"c3" }),
            _ => Fake.Json(200, new { data = Array.Empty<object>(), next_cursor = (string?)null }),
        });
        ListTeamApiTokensResponse page = await client.Team.ApiTokens.ListAsync(new ListTeamApiTokensQuery { PageSize = 10, PageCursor = "c1", Sort = [ListTeamApiTokensQuerySortItem.CreatedAtDescending] });
        var token = Assert.Single(page.Data);
        Assert.Equal("c2", page.NextCursor);
        Assert.Equal("token_1", token.Id);
        Assert.Equal("Terraform", token.Name);
        Assert.Equal(["read:projects", "write:projects"], token.Abilities);
        Assert.Equal(["203.0.113.0/24"], token.AllowedIps);
        Assert.Equal(ApiTokenSource.Api, token.CreatedVia);
        Assert.Equal("2027-01-01T00:00:00Z", token.ExpiresAt);
        Assert.Null(token.LastUsedAt);
        var list = handler.Requests[0];
        Assert.Equal("GET", list.Method);
        Assert.Equal("https://api.lettermint.co/v1/team/api-tokens", list.Url.GetLeftPart(UriPartial.Path));
        Assert.Equal(new Dictionary<string, string> { ["page[size]"] = "10", ["page[cursor]"] = "c1", ["sort"] = "-created_at" }, list.QueryMap);
        Assert.Equal("Bearer " + Fake.TeamToken, list.Header("Authorization"));
        Assert.Null(list.Header("x-lettermint-token"));
        Assert.Null(list.Body);

        var ids = new List<string>();
        await foreach (var item in client.Team.ApiTokens.IterateAsync(new ListTeamApiTokensQuery { PageSize = 1 }))
        {
            ids.Add(item.Id);
        }
        Assert.Equal(["token_1"], ids);
        Assert.Equal(new Dictionary<string, string> { ["page[size]"] = "1", ["page[cursor]"] = "c3" }, handler.Requests[2].QueryMap);
    }

    [Fact]
    public async Task CreatesAndDeletesTeamApiTokens()
    {
        var (client, handler) = Fake.Client((request, _) => request.Method switch
        {
            "POST" => Fake.Json(201, new JsonObject { ["data"] = TeamTokenJson("lm_team_newTokenSecret123"), ["message"] = "Token created." }),
            _ => Fake.Json(200, new { message = "Token deleted." }),
        });
        TeamApiTokenCreatedResponse created = await client.Team.ApiTokens.CreateAsync(new StoreTeamApiTokenData
        {
            Name = "Terraform",
            Abilities = ["read:projects", "write:projects"],
            ExpiresAt = "2027-01-01T00:00:00Z",
        });
        Assert.Equal("token_1", created.Data.Id);
        Assert.Equal("lm_team_newTokenSecret123", created.Data.Token);
        Assert.Equal(["read:projects", "write:projects"], created.Data.Abilities);
        Assert.Equal(["203.0.113.0/24"], created.Data.AllowedIps);
        Assert.Equal("2027-01-01T00:00:00Z", created.Data.ExpiresAt);
        Assert.Equal("Token created.", created.Message);
        Assert.DoesNotContain("lm_team_newTokenSecret123", created.ToString());
        var create = handler.Requests[0];
        Assert.Equal("POST", create.Method);
        Assert.Equal("https://api.lettermint.co/v1/team/api-tokens", create.Url.AbsoluteUri);
        Assert.Equal("Bearer " + Fake.TeamToken, create.Header("Authorization"));
        Assert.Null(create.Header("x-lettermint-token"));
        Assert.Equal("application/json", create.Header("Content-Type"));
        Assert.Null(create.Header("Idempotency-Key"));
        Assert.True(JsonNode.DeepEquals(JsonNode.Parse("""{"name":"Terraform","abilities":["read:projects","write:projects"],"expires_at":"2027-01-01T00:00:00Z"}"""), create.Json), create.Body);

        await client.Team.ApiTokens.CreateAsync(new StoreTeamApiTokenData { Name = "CI", Abilities = ["*"] });
        Assert.True(JsonNode.DeepEquals(JsonNode.Parse("""{"name":"CI","abilities":["*"]}"""), handler.Requests[1].Json), handler.Requests[1].Body);
        await client.Team.ApiTokens.CreateAsync(new StoreTeamApiTokenData { Name = "CI", Abilities = [], ExpiresAt = null });
        Assert.True(JsonNode.DeepEquals(JsonNode.Parse("""{"name":"CI","abilities":[],"expires_at":null}"""), handler.Requests[2].Json), handler.Requests[2].Body);

        MessageResponse deleted = await client.Team.ApiTokens.DeleteAsync("token/1");
        Assert.Equal("Token deleted.", deleted.Message);
        var delete = handler.Requests[3];
        Assert.Equal("DELETE", delete.Method);
        Assert.Equal("https://api.lettermint.co/v1/team/api-tokens/token%2F1", delete.Url.AbsoluteUri);
        Assert.Equal("Bearer " + Fake.TeamToken, delete.Header("Authorization"));
        Assert.Null(delete.Body);
        Assert.Null(delete.Header("Content-Type"));
    }

    [Fact]
    public async Task UpdatesATeamApiToken()
    {
        var (client, handler) = Fake.Client((_, _) => Fake.Json(200, TeamTokenJson()));
        TeamApiToken updated = await client.Team.ApiTokens.UpdateAsync("token/1", new UpdateTeamApiTokenData
        {
            Name = "Terraform",
            Abilities = ["read:projects", "write:projects"],
        });
        Assert.Equal("token_1", updated.Id);
        Assert.Equal("Terraform", updated.Name);
        Assert.Equal(["read:projects", "write:projects"], updated.Abilities);
        Assert.Equal(["203.0.113.0/24"], updated.AllowedIps);
        Assert.Equal(ApiTokenSource.Api, updated.CreatedVia);
        Assert.Equal("2027-01-01T00:00:00Z", updated.ExpiresAt);
        var update = handler.Requests[0];
        Assert.Equal("PUT", update.Method);
        Assert.Equal("https://api.lettermint.co/v1/team/api-tokens/token%2F1", update.Url.AbsoluteUri);
        Assert.Equal("Bearer " + Fake.TeamToken, update.Header("Authorization"));
        Assert.Null(update.Header("x-lettermint-token"));
        Assert.Equal("application/json", update.Header("Content-Type"));
        Assert.Null(update.Header("Idempotency-Key"));
        Assert.True(JsonNode.DeepEquals(JsonNode.Parse("""{"name":"Terraform","abilities":["read:projects","write:projects"]}"""), update.Json), update.Body);

        await client.Team.ApiTokens.UpdateAsync("token_1", new UpdateTeamApiTokenData { Name = "CI" });
        Assert.True(JsonNode.DeepEquals(JsonNode.Parse("""{"name":"CI"}"""), handler.Requests[1].Json), handler.Requests[1].Body);
        await client.Team.ApiTokens.UpdateAsync("token_1", new UpdateTeamApiTokenData { Abilities = ["read:domains"] });
        Assert.True(JsonNode.DeepEquals(JsonNode.Parse("""{"abilities":["read:domains"]}"""), handler.Requests[2].Json), handler.Requests[2].Body);
        await client.Team.ApiTokens.UpdateAsync("token_1", new UpdateTeamApiTokenData { Abilities = [] });
        Assert.True(JsonNode.DeepEquals(JsonNode.Parse("""{"abilities":[]}"""), handler.Requests[3].Json), handler.Requests[3].Body);
        await client.Team.ApiTokens.UpdateAsync("token_1", new UpdateTeamApiTokenData());
        Assert.Equal("{}", handler.Requests[4].Body);
    }

    [Fact]
    public async Task UpdatingATeamApiTokenNeedsTheTeamToken()
    {
        var (client, handler) = Fake.Client(team: false);
        var error = await Assert.ThrowsAsync<LettermintConfigException>(() => client.Team.ApiTokens.UpdateAsync("token_1", new UpdateTeamApiTokenData { Name = "CI" }));
        Assert.Equal("Team.ApiTokens.UpdateAsync needs TeamToken; set LettermintOptions.TeamToken.", error.Message);
        Assert.Empty(handler.Requests);
    }

    [Fact]
    public async Task ARejectedTeamApiTokenUpdateThrowsValidationAndNotFoundExceptions()
    {
        var (invalid, _) = Fake.Client((_, _) => Fake.Json(422, new { message = "The token can't have abilities you don't have.", errors = new { abilities = new[] { "The token can't have abilities you don't have." } } }));
        var validation = await Assert.ThrowsAsync<ValidationException>(() => invalid.Team.ApiTokens.UpdateAsync("token_1", new UpdateTeamApiTokenData { Abilities = ["write:team"] }));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, validation.StatusCode);
        Assert.Equal(["The token can't have abilities you don't have."], validation.Errors!["abilities"]);

        var (missing, _) = Fake.Client((_, _) => Fake.Json(404, new { message = "Not found." }));
        await Assert.ThrowsAsync<NotFoundException>(() => missing.Team.ApiTokens.UpdateAsync("gone", new UpdateTeamApiTokenData { Name = "CI" }));
    }

    private static JsonObject DkimDomainJson(string type, string? state, string? completesAfter = null) => new()
    {
        ["data"] = new JsonObject
        {
            ["id"] = "domain_1",
            ["domain"] = "example.test",
            ["dkim_transition"] = state is null ? null : new JsonObject { ["type"] = type, ["state"] = state, ["completes_after"] = completesAfter },
            ["dns_records"] = new JsonArray(new JsonObject { ["id"] = "record_1", ["type"] = "CNAME", ["hostname"] = "lm2._domainkey.example.test" }),
        },
        ["message"] = "DKIM updated.",
    };

    public static TheoryData<string, string, string, int> DkimCalls => new()
    {
        { "start upgrade", "POST", "/domains/domain%2F1/dkim/upgrade", 202 },
        { "cancel upgrade", "DELETE", "/domains/domain%2F1/dkim/upgrade", 200 },
        { "activate upgrade", "POST", "/domains/domain%2F1/dkim/upgrade/activate", 200 },
        { "rotate key", "POST", "/domains/domain%2F1/dkim/rotate", 202 },
    };

    private static readonly string[] DkimChanges = ["start upgrade", "cancel upgrade", "activate upgrade", "rotate key"];

    public static TheoryData<string> DkimNames => new(DkimChanges);

    private static Task<DomainMutationResponse> CallDkim(LettermintClient client, string name, string domainId) => name switch
    {
        "start upgrade" => client.Domains.StartDkimUpgradeAsync(domainId),
        "cancel upgrade" => client.Domains.CancelDkimUpgradeAsync(domainId),
        "activate upgrade" => client.Domains.ActivateDkimUpgradeAsync(domainId),
        "rotate key" => client.Domains.RotateDkimKeyAsync(domainId),
        _ => throw new ArgumentOutOfRangeException(nameof(name)),
    };

    [Theory]
    [MemberData(nameof(DkimCalls))]
    public async Task ChangesTheDkimSetupOfADomain(string name, string method, string path, int status)
    {
        var (client, handler) = Fake.Client((_, _) => Fake.Json(status, DkimDomainJson("rotation", "preparing")));
        DomainMutationResponse result = await CallDkim(client, name, "domain/1");
        Assert.Equal("DKIM updated.", result.Message);
        Assert.Equal("domain_1", result.Data.Id);
        Assert.Equal(DkimTransitionType.Rotation, result.Data.DkimTransition!.Type);
        Assert.Equal(DkimTransitionPhase.Preparing, result.Data.DkimTransition.State);
        Assert.Null(result.Data.DkimTransition.CompletesAfter);
        Assert.Equal("lm2._domainkey.example.test", Assert.Single(result.Data.DnsRecords!).Hostname);
        var request = Assert.Single(handler.Requests);
        Assert.Equal(method, request.Method);
        Assert.Equal("https://api.lettermint.co/v1" + path, request.Url.AbsoluteUri);
        Assert.Equal("Bearer " + Fake.TeamToken, request.Header("Authorization"));
        Assert.Null(request.Header("x-lettermint-token"));
        Assert.Null(request.Header("Idempotency-Key"));
        Assert.Null(request.Body);
        Assert.Null(request.Header("Content-Type"));
    }

    [Fact]
    public async Task ReadsTheDkimUpgradeStates()
    {
        var (client, _) = Fake.Client((_, index) => index switch
        {
            0 => Fake.Json(200, DkimDomainJson("legacy_upgrade", "ready_to_activate")),
            1 => Fake.Json(200, DkimDomainJson("legacy_upgrade", "grace_period", "2026-12-01T00:00:00Z")),
            2 => Fake.Json(200, DkimDomainJson("legacy_upgrade", null)),
            _ => Fake.Json(202, DkimDomainJson("migration", "paused")),
        });
        var ready = await client.Domains.StartDkimUpgradeAsync("domain_1");
        Assert.Equal(DkimTransitionType.LegacyUpgrade, ready.Data.DkimTransition!.Type);
        Assert.Equal(DkimTransitionPhase.ReadyToActivate, ready.Data.DkimTransition.State);
        var grace = await client.Domains.ActivateDkimUpgradeAsync("domain_1");
        Assert.Equal(DkimTransitionPhase.GracePeriod, grace.Data.DkimTransition!.State);
        Assert.Equal("2026-12-01T00:00:00Z", grace.Data.DkimTransition.CompletesAfter);
        var cancelled = await client.Domains.CancelDkimUpgradeAsync("domain_1");
        Assert.Null(cancelled.Data.DkimTransition);
        var unknown = await client.Domains.RotateDkimKeyAsync("domain_1");
        Assert.False(unknown.Data.DkimTransition!.Type.IsKnown);
        Assert.Equal("paused", unknown.Data.DkimTransition.State.ToString());
    }

    [Fact]
    public async Task DkimChangesNeedTheTeamToken()
    {
        var (client, handler) = Fake.Client(team: false);
        var error = await Assert.ThrowsAsync<LettermintConfigException>(() => client.Domains.RotateDkimKeyAsync("domain_1"));
        Assert.Equal("Domains.RotateDkimKeyAsync needs TeamToken; set LettermintOptions.TeamToken.", error.Message);
        Assert.Empty(handler.Requests);
    }

    [Theory]
    [MemberData(nameof(DkimNames))]
    public async Task ADkimChangeInTheWrongStateThrowsAValidationException(string name)
    {
        var (client, _) = Fake.Client((_, _) => Fake.Json(422, new { error = new { code = "DKIM_UPGRADE_NOT_READY", message = "The DKIM records are not verified yet." } }));
        var error = await Assert.ThrowsAsync<ValidationException>(() => CallDkim(client, name, "domain_1"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, error.StatusCode);
        Assert.Equal("DKIM_UPGRADE_NOT_READY", error.Code);
        Assert.Equal("The DKIM records are not verified yet.", error.Message);

        var (missing, _) = Fake.Client((_, _) => Fake.Json(404, new { error = new { code = "RESOURCE_NOT_FOUND", message = "Not found." } }));
        await Assert.ThrowsAsync<NotFoundException>(() => CallDkim(missing, name, "gone"));
    }

    [Fact]
    public async Task ReactivatesADomain()
    {
        var (client, handler) = Fake.Client((_, _) => Fake.Json(200, new JsonObject
        {
            ["data"] = new JsonObject
            {
                ["id"] = "domain_1",
                ["domain"] = "example.test",
                ["dkim_mode"] = "managed_cname",
                ["dkim_selector_prefix"] = "acme",
                ["deactivated_at"] = null,
                ["dns_records"] = new JsonArray(
                    new JsonObject { ["id"] = "record_1", ["type"] = "CNAME", ["hostname"] = "acme1._domainkey.example.test" },
                    new JsonObject { ["id"] = "record_2", ["type"] = "CNAME", ["hostname"] = "acme2._domainkey.example.test" }),
            },
            ["message"] = "Domain reactivated.",
        }));
        DomainMutationResponse result = await client.Domains.ReactivateAsync("domain/1");
        Assert.Equal("Domain reactivated.", result.Message);
        Assert.Equal("domain_1", result.Data.Id);
        Assert.Equal(DkimMode.ManagedCname, result.Data.DkimMode);
        Assert.Null(result.Data.DeactivatedAt);
        Assert.Equal("acme", result.Data.DkimSelectorPrefix);
        Assert.Equal(["acme1._domainkey.example.test", "acme2._domainkey.example.test"], result.Data.DnsRecords!.Select(record => record.Hostname));
        var request = Assert.Single(handler.Requests);
        Assert.Equal("POST", request.Method);
        Assert.Equal("https://api.lettermint.co/v1/domains/domain%2F1/reactivate", request.Url.AbsoluteUri);
        Assert.Equal("Bearer " + Fake.TeamToken, request.Header("Authorization"));
        Assert.Null(request.Header("x-lettermint-token"));
        Assert.Null(request.Header("Idempotency-Key"));
        Assert.Null(request.Body);
        Assert.Null(request.Header("Content-Type"));
    }

    [Fact]
    public async Task DomainReactivationNeedsTheTeamToken()
    {
        var (client, handler) = Fake.Client(team: false);
        var error = await Assert.ThrowsAsync<LettermintConfigException>(() => client.Domains.ReactivateAsync("domain_1"));
        Assert.Equal("Domains.ReactivateAsync needs TeamToken; set LettermintOptions.TeamToken.", error.Message);
        Assert.Empty(handler.Requests);
    }

    [Fact]
    public async Task ARejectedDomainReactivationThrows()
    {
        var (client, _) = Fake.Client((_, _) => Fake.Json(422, new { error = new { code = "DOMAIN_REACTIVATION_UNAVAILABLE", message = "This domain cannot be reactivated." } }));
        var error = await Assert.ThrowsAsync<ValidationException>(() => client.Domains.ReactivateAsync("domain_1"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, error.StatusCode);
        Assert.Equal("DOMAIN_REACTIVATION_UNAVAILABLE", error.Code);
        Assert.Equal("This domain cannot be reactivated.", error.Message);

        var (missing, _) = Fake.Client((_, _) => Fake.Json(404, new { error = new { code = "RESOURCE_NOT_FOUND", message = "Not found." } }));
        await Assert.ThrowsAsync<NotFoundException>(() => missing.Domains.ReactivateAsync("gone"));
    }

    [Fact]
    public async Task VerifyingTheDnsRecordsOfAnInactiveDomainThrowsAConflictException()
    {
        var (client, _) = Fake.Client((_, _) => Fake.Json(409, new { error = new { code = "DOMAIN_INACTIVE", message = "Reactivate the domain first." } }));
        var all = await Assert.ThrowsAsync<ConflictException>(() => client.Domains.VerifyDnsRecordsAsync("domain_1"));
        Assert.Equal("DOMAIN_INACTIVE", all.Code);
        var one = await Assert.ThrowsAsync<ConflictException>(() => client.Domains.VerifyDnsRecordAsync("domain_1", "record_1"));
        Assert.Equal("DOMAIN_INACTIVE", one.Code);
    }

    [Fact]
    public async Task ReadsWhenADomainBecameInactive()
    {
        var (client, _) = Fake.Client((request, _) => request.Url.AbsolutePath.EndsWith("/domains", StringComparison.Ordinal)
            ? Fake.Json(200, new JsonObject
            {
                ["data"] = new JsonArray(
                    new JsonObject { ["id"] = "domain_1", ["domain"] = "old.example.test", ["status"] = "pending_verification", ["deactivated_at"] = "2026-12-01T00:00:00Z" },
                    new JsonObject { ["id"] = "domain_2", ["domain"] = "new.example.test", ["status"] = "verified" }),
                ["next_cursor"] = null,
            })
            : Fake.Json(200, new JsonObject { ["id"] = "domain_1", ["domain"] = "old.example.test", ["deactivated_at"] = "2026-12-01T00:00:00Z", ["dkim_selector_prefix"] = "lm" }));
        var page = await client.Domains.ListAsync();
        Assert.Equal("2026-12-01T00:00:00Z", page.Data[0].DeactivatedAt);
        Assert.Null(page.Data[1].DeactivatedAt);
        var domain = await client.Domains.RetrieveAsync("domain_1");
        Assert.Equal("2026-12-01T00:00:00Z", domain.DeactivatedAt);
        Assert.Equal("lm", domain.DkimSelectorPrefix);
    }

    [Fact]
    public async Task SendsTheDkimSelectorPrefixOfANewDomain()
    {
        var (client, handler) = Fake.Client((_, _) => Fake.Json(201, new { id = "domain_1", domain = "example.test", dkim_selector_prefix = "acme" }));
        var created = await client.Domains.CreateAsync(new StoreDomainData { Domain = "example.test", DkimSelectorPrefix = "acme" });
        Assert.Equal("acme", created.DkimSelectorPrefix);
        await client.Domains.CreateAsync(new StoreDomainData { Domain = "example.test" });
        Assert.Equal("""{"domain":"example.test","dkim_selector_prefix":"acme"}""", handler.Requests[0].Body);
        Assert.Equal("""{"domain":"example.test"}""", handler.Requests[1].Body);
    }

    [Fact]
    public async Task SendsTheExceptScopesOfAWebhook()
    {
        var (client, handler) = Fake.Client((_, _) => Fake.Json(200, new { }));
        await client.Webhooks.CreateAsync(new StoreWebhookData { Name = "Hook", Url = "https://example.test/hook", Events = [WebhookEvent.MessageSent], Scope = WebhookScope.ExceptProjects, ProjectIds = ["project_1"] });
        await client.Webhooks.UpdateAsync("webhook_1", new UpdateWebhookData { Scope = WebhookScope.ExceptRoutes, RouteIds = ["route_1"] });
        Assert.True(JsonNode.DeepEquals(JsonNode.Parse("""{"name":"Hook","url":"https://example.test/hook","events":["message.sent"],"scope":"except_projects","project_ids":["project_1"]}"""), handler.Requests[0].Json), handler.Requests[0].Body);
        Assert.True(JsonNode.DeepEquals(JsonNode.Parse("""{"scope":"except_routes","route_ids":["route_1"]}"""), handler.Requests[1].Json), handler.Requests[1].Body);
        Assert.True(WebhookScope.ExceptProjects.IsKnown);
        Assert.True(WebhookDeliveryStatus.ConnectionError.IsKnown);
    }

    private static JsonObject TrackingDomainJson(string? domain, bool verified) => new()
    {
        ["domain"] = domain,
        ["verified"] = verified,
        ["active"] = verified,
        ["verified_at"] = verified ? "2026-11-20T09:00:00Z" : null,
        ["last_verification_at"] = verified ? "2026-11-20T09:00:00Z" : null,
        ["cname_target"] = "track.lettermint.co",
    };

    private static JsonObject TrackingVerificationJson(bool verified, string? found, bool temporaryError = false) => new()
    {
        ["data"] = new JsonObject
        {
            ["domain"] = "track.example.test",
            ["verified"] = verified,
            ["verified_at"] = verified ? "2026-11-20T09:00:00Z" : null,
            ["expected_cname"] = "track.lettermint.co",
            ["found_cname"] = found,
            ["temporary_error"] = temporaryError,
        },
        ["message"] = verified ? "Tracking domain verified." : "The CNAME record does not point to track.lettermint.co.",
    };

    [Fact]
    public async Task RetrievesAndSetsTheTrackingDomainOfAProject()
    {
        var (client, handler) = Fake.Client((request, _) => request.Method switch
        {
            "GET" => Fake.Json(200, TrackingDomainJson(null, false)),
            _ => Fake.Json(200, new JsonObject { ["data"] = TrackingDomainJson("track.example.test", false), ["message"] = "Tracking domain saved." }),
        });
        ProjectTrackingDomain current = await client.Projects.TrackingDomain.RetrieveAsync("project/1");
        Assert.Null(current.Domain);
        Assert.False(current.Verified);
        Assert.False(current.Active);
        Assert.Null(current.VerifiedAt);
        Assert.Equal("track.lettermint.co", current.CnameTarget);
        var retrieve = handler.Requests[0];
        Assert.Equal("GET", retrieve.Method);
        Assert.Equal("https://api.lettermint.co/v1/projects/project%2F1/tracking-domain", retrieve.Url.AbsoluteUri);
        Assert.Equal("Bearer " + Fake.TeamToken, retrieve.Header("Authorization"));
        Assert.Null(retrieve.Header("x-lettermint-token"));
        Assert.Null(retrieve.Body);

        ProjectTrackingDomainMutationResponse updated = await client.Projects.TrackingDomain.UpdateAsync("project/1", new UpdateProjectTrackingDomainData { Domain = "track.example.test" });
        Assert.Equal("Tracking domain saved.", updated.Message);
        Assert.Equal("track.example.test", updated.Data.Domain);
        Assert.Equal("track.lettermint.co", updated.Data.CnameTarget);
        var update = handler.Requests[1];
        Assert.Equal("PUT", update.Method);
        Assert.Equal("https://api.lettermint.co/v1/projects/project%2F1/tracking-domain", update.Url.AbsoluteUri);
        Assert.Equal("Bearer " + Fake.TeamToken, update.Header("Authorization"));
        Assert.Equal("application/json", update.Header("Content-Type"));
        Assert.Null(update.Header("Idempotency-Key"));
        Assert.Equal("""{"domain":"track.example.test"}""", update.Body);
    }

    [Fact]
    public async Task DeletesTheTrackingDomainOfAProject()
    {
        var (client, handler) = Fake.Client((_, _) => Fake.Empty(204));
        await client.Projects.TrackingDomain.DeleteAsync("project/1");
        var delete = Assert.Single(handler.Requests);
        Assert.Equal("DELETE", delete.Method);
        Assert.Equal("https://api.lettermint.co/v1/projects/project%2F1/tracking-domain", delete.Url.AbsoluteUri);
        Assert.Equal("Bearer " + Fake.TeamToken, delete.Header("Authorization"));
        Assert.Null(delete.Body);
        Assert.Null(delete.Header("Content-Type"));
    }

    [Fact]
    public async Task VerifiesTheTrackingDomainOfAProject()
    {
        var (client, handler) = Fake.Client((_, _) => Fake.Json(200, TrackingVerificationJson(true, "track.lettermint.co")));
        ProjectTrackingDomainVerificationResponse result = await client.Projects.TrackingDomain.VerifyAsync("project/1");
        Assert.Equal("Tracking domain verified.", result.Message);
        Assert.True(result.Data.Verified);
        Assert.Equal("2026-11-20T09:00:00Z", result.Data.VerifiedAt);
        Assert.Equal("track.lettermint.co", result.Data.ExpectedCname);
        Assert.Equal("track.lettermint.co", result.Data.FoundCname);
        Assert.False(result.Data.TemporaryError);
        var verify = Assert.Single(handler.Requests);
        Assert.Equal("POST", verify.Method);
        Assert.Equal("https://api.lettermint.co/v1/projects/project%2F1/tracking-domain/verify", verify.Url.AbsoluteUri);
        Assert.Equal("Bearer " + Fake.TeamToken, verify.Header("Authorization"));
        Assert.Null(verify.Header("x-lettermint-token"));
        Assert.Null(verify.Body);
        Assert.Null(verify.Header("Content-Type"));
    }

    [Theory]
    [InlineData("other.example.test", false)]
    [InlineData(null, true)]
    public async Task AFailedTrackingDomainCheckThrowsAValidationExceptionWithTheOutcome(string? found, bool temporaryError)
    {
        var (client, _) = Fake.Client((_, _) => Fake.Json(422, TrackingVerificationJson(false, found, temporaryError)));
        var error = await Assert.ThrowsAsync<ValidationException>(() => client.Projects.TrackingDomain.VerifyAsync("project_1"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, error.StatusCode);
        Assert.Equal("The CNAME record does not point to track.lettermint.co.", error.Message);
        var outcome = error.Body!.Value.Deserialize<ProjectTrackingDomainVerificationResponse>()!;
        Assert.False(outcome.Data.Verified);
        Assert.Equal(found, outcome.Data.FoundCname);
        Assert.Equal(temporaryError, outcome.Data.TemporaryError);
        Assert.Equal("track.lettermint.co", outcome.Data.ExpectedCname);
    }

    [Fact]
    public async Task TrackingDomainsNeedTheTeamToken()
    {
        var (client, handler) = Fake.Client(team: false);
        var error = await Assert.ThrowsAsync<LettermintConfigException>(() => client.Projects.TrackingDomain.RetrieveAsync("project_1"));
        Assert.Equal("Projects.TrackingDomain.RetrieveAsync needs TeamToken; set LettermintOptions.TeamToken.", error.Message);
        Assert.Empty(handler.Requests);
    }

    [Fact]
    public async Task ARejectedTrackingDomainThrowsValidationAndPermissionExceptions()
    {
        var (invalid, _) = Fake.Client((_, _) => Fake.Json(422, new { message = "The domain is already used by another team.", errors = new { domain = new[] { "The domain is already used by another team." } } }));
        var validation = await Assert.ThrowsAsync<ValidationException>(() => invalid.Projects.TrackingDomain.UpdateAsync("project_1", new UpdateProjectTrackingDomainData { Domain = "track.example.test" }));
        Assert.Equal(["The domain is already used by another team."], validation.Errors!["domain"]);

        var (forbidden, _) = Fake.Client((_, _) => Fake.Json(403, new { error = new { code = "forbidden", message = "Your plan does not include custom tracking domains." } }));
        var permission = await Assert.ThrowsAsync<PermissionException>(() => forbidden.Projects.TrackingDomain.UpdateAsync("project_1", new UpdateProjectTrackingDomainData { Domain = "track.example.test" }));
        Assert.Equal("Your plan does not include custom tracking domains.", permission.Message);

        var (missing, _) = Fake.Client((_, _) => Fake.Json(404, new { message = "Not found." }));
        await Assert.ThrowsAsync<NotFoundException>(() => missing.Projects.TrackingDomain.DeleteAsync("gone"));
    }

    [Fact]
    public async Task ReadsTheTrackingDomainOfARetrievedProject()
    {
        var (client, _) = Fake.Client((_, _) => Fake.Json(200, new JsonObject { ["id"] = "project_1", ["tracking_domain"] = TrackingDomainJson("track.example.test", true) }));
        ProjectData project = await client.Projects.RetrieveAsync("project_1");
        Assert.Equal("track.example.test", project.TrackingDomain!.Domain);
        Assert.True(project.TrackingDomain.Active);
    }

    [Fact]
    public async Task SuppressesWholeDomains()
    {
        var (client, handler) = Fake.Client((_, _) => Fake.Json(201, new { message = "Added.", data = new { created = new[] { "example.test" }, skipped = Array.Empty<string>() } }));
        SuppressionStoreResponse stored = await client.Suppressions.CreateAsync(new StoreSuppressionData { Reason = SuppressionCreateReason.Manual, Scope = SuppressionCreateScope.Team, Domain = "example.test" });
        Assert.Equal(["example.test"], stored.Data.Created);
        Assert.Empty(stored.Data.Skipped);
        Assert.True(JsonNode.DeepEquals(JsonNode.Parse("""{"reason":"manual","scope":"team","domain":"example.test"}"""), handler.Requests[0].Json), handler.Requests[0].Body);
        await client.Suppressions.CreateAsync(new StoreSuppressionData { Reason = SuppressionCreateReason.HardBounce, Scope = SuppressionCreateScope.Team, Domains = new[] { "example.test", "example.org" } });
        Assert.True(JsonNode.DeepEquals(JsonNode.Parse("""{"reason":"hard_bounce","scope":"team","domains":["example.test","example.org"]}"""), handler.Requests[1].Json), handler.Requests[1].Body);
    }

    [Fact]
    public async Task SendsAnEmptyProjectListForADomain()
    {
        var (client, handler) = Fake.Client((_, _) => Fake.Json(200, new { }));
        await client.Domains.UpdateProjectsAsync("domain_1", new UpdateDomainProjectsData { ProjectIds = [] });
        Assert.Equal("""{"project_ids":[]}""", handler.Requests[0].Body);
    }

    [Fact]
    public async Task TeamApiTokensNeedTheTeamToken()
    {
        var (client, handler) = Fake.Client(team: false);
        var error = await Assert.ThrowsAsync<LettermintConfigException>(() => client.Team.ApiTokens.ListAsync());
        Assert.Equal("Team.ApiTokens.ListAsync needs TeamToken; set LettermintOptions.TeamToken.", error.Message);
        Assert.Empty(handler.Requests);
    }

    [Fact]
    public async Task ARejectedTeamApiTokenThrowsValidationAndPermissionExceptions()
    {
        var (invalid, _) = Fake.Client((_, _) => Fake.Json(422, new { message = "The token can't have abilities you don't have.", errors = new { abilities = new[] { "The token can't have abilities you don't have." } } }));
        var validation = await Assert.ThrowsAsync<ValidationException>(() => invalid.Team.ApiTokens.CreateAsync(new StoreTeamApiTokenData { Name = "CI", Abilities = ["write:team"] }));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, validation.StatusCode);
        Assert.Equal(["The token can't have abilities you don't have."], validation.Errors!["abilities"]);

        var (forbidden, _) = Fake.Client((_, _) => Fake.Json(403, new { error = new { code = "forbidden", message = "This action is unauthorized." } }));
        var permission = await Assert.ThrowsAsync<PermissionException>(() => forbidden.Team.ApiTokens.DeleteAsync("token_1"));
        Assert.Equal(HttpStatusCode.Forbidden, permission.StatusCode);
        Assert.Equal("This action is unauthorized.", permission.Message);

        var (missing, _) = Fake.Client((_, _) => Fake.Json(404, new { message = "Not found." }));
        await Assert.ThrowsAsync<NotFoundException>(() => missing.Team.ApiTokens.DeleteAsync("gone"));
    }

    private static JsonObject RoleJson(string? description, bool present = true)
    {
        var role = new JsonObject
        {
            ["id"] = "role_1",
            ["name"] = "Support",
            ["system_key"] = null,
            ["permissions"] = new JsonArray("members:read", "domains:read"),
            ["assignable"] = true,
        };
        if (present)
        {
            role["description"] = description;
        }
        return role;
    }

    [Theory]
    [InlineData("Handles customer questions.", true)]
    [InlineData(null, true)]
    [InlineData(null, false)]
    public async Task RetrievesATeamRoleWithItsDescription(string? description, bool present)
    {
        var (client, handler) = Fake.Client((_, _) => Fake.Text(200, RoleJson(description, present).ToJsonString(), "application/json"));
        TeamRoleData role = await client.Team.RetrieveRoleAsync("role/1");
        Assert.Equal("role_1", role.Id);
        Assert.Equal("Support", role.Name);
        Assert.Equal(description, role.Description);
        Assert.Null(role.SystemKey);
        Assert.Equal([RbacPermission.MembersRead, RbacPermission.DomainsRead], role.Permissions);
        Assert.True(role.Assignable);
        var request = Assert.Single(handler.Requests);
        Assert.Equal("GET", request.Method);
        Assert.Equal("https://api.lettermint.co/v1/team/roles/role%2F1", request.Url.AbsoluteUri);
        Assert.Equal("Bearer " + Fake.TeamToken, request.Header("Authorization"));
        Assert.Null(request.Header("x-lettermint-token"));
        Assert.Null(request.Body);
    }

    [Fact]
    public async Task CreatesUpdatesAndDuplicatesTeamRoles()
    {
        var (client, handler) = Fake.Client((request, _) => Fake.Text(request.Method == "POST" ? 201 : 200, RoleJson("Handles customer questions.").ToJsonString(), "application/json"));
        var created = await client.Team.CreateRoleAsync(new CreateTeamRoleData
        {
            Name = "Support",
            Description = "Handles customer questions.",
            Permissions = [RbacPermission.MembersRead, RbacPermission.DomainsRead],
        });
        Assert.Equal("Handles customer questions.", created.Description);
        await client.Team.CreateRoleAsync(new CreateTeamRoleData { Name = "Support", Permissions = [RbacPermission.MembersRead] });
        var updated = await client.Team.UpdateRoleAsync("role/1", new UpdateTeamRoleData { Name = "Support", Description = null, Permissions = [RbacPermission.MembersRead] });
        Assert.Equal("role_1", updated.Id);
        var duplicated = await client.Team.DuplicateRoleAsync("role/1", new DuplicateTeamRoleData { Name = "Support copy" });
        Assert.Equal("Support", duplicated.Name);
        await client.Team.DuplicateRoleAsync("role/1", new DuplicateTeamRoleData { Name = "Support copy", Description = "A copy." });

        Assert.Equal(["POST", "POST", "PUT", "POST", "POST"], handler.Requests.Select(r => r.Method));
        Assert.Equal(
            [
                "https://api.lettermint.co/v1/team/roles",
                "https://api.lettermint.co/v1/team/roles",
                "https://api.lettermint.co/v1/team/roles/role%2F1",
                "https://api.lettermint.co/v1/team/roles/role%2F1/duplicate",
                "https://api.lettermint.co/v1/team/roles/role%2F1/duplicate",
            ],
            handler.Requests.Select(r => r.Url.AbsoluteUri));
        Assert.All(handler.Requests, request =>
        {
            Assert.Equal("Bearer " + Fake.TeamToken, request.Header("Authorization"));
            Assert.Null(request.Header("x-lettermint-token"));
            Assert.Null(request.Header("Idempotency-Key"));
            Assert.Equal("application/json", request.Header("Content-Type"));
        });
        Assert.Equal("""{"name":"Support","description":"Handles customer questions.","permissions":["members:read","domains:read"]}""", handler.Requests[0].Body);
        Assert.Equal("""{"name":"Support","permissions":["members:read"]}""", handler.Requests[1].Body);
        Assert.Equal("""{"name":"Support","description":null,"permissions":["members:read"]}""", handler.Requests[2].Body);
        Assert.Equal("""{"name":"Support copy"}""", handler.Requests[3].Body);
        Assert.Equal("""{"name":"Support copy","description":"A copy."}""", handler.Requests[4].Body);
    }

    [Fact]
    public async Task DeletesATeamRoleWithAnOptionalReplacementRole()
    {
        var (client, handler) = Fake.Client((_, _) => Fake.Json(200, new { message = "Role deleted." }));
        MessageResponse deleted = await client.Team.DeleteRoleAsync("role/1");
        Assert.Equal("Role deleted.", deleted.Message);
        await client.Team.DeleteRoleAsync("role/1", new DeleteTeamRoleQuery());
        await client.Team.DeleteRoleAsync("role/1", new DeleteTeamRoleQuery { ReplacementRoleId = "role_2" });
        Assert.All(handler.Requests, request =>
        {
            Assert.Equal("DELETE", request.Method);
            Assert.Equal("https://api.lettermint.co/v1/team/roles/role%2F1", request.Url.GetLeftPart(UriPartial.Path));
            Assert.Equal("Bearer " + Fake.TeamToken, request.Header("Authorization"));
            Assert.Null(request.Body);
            Assert.Null(request.Header("Content-Type"));
        });
        Assert.Equal("https://api.lettermint.co/v1/team/roles/role%2F1", handler.Requests[0].Url.AbsoluteUri);
        Assert.Equal("https://api.lettermint.co/v1/team/roles/role%2F1", handler.Requests[1].Url.AbsoluteUri);
        Assert.Equal(new Dictionary<string, string> { ["replacement_role_id"] = "role_2" }, handler.Requests[2].QueryMap);
    }

    [Fact]
    public async Task TeamRolesNeedTheTeamToken()
    {
        var (client, handler) = Fake.Client(team: false);
        var error = await Assert.ThrowsAsync<LettermintConfigException>(() => client.Team.DeleteRoleAsync("r"));
        Assert.Equal("Team.DeleteRoleAsync needs TeamToken; set LettermintOptions.TeamToken.", error.Message);
        Assert.Empty(handler.Requests);
    }

    [Fact]
    public async Task ARejectedTeamRoleChangeThrowsAConflictException()
    {
        var (client, _) = Fake.Client((_, _) => Fake.Json(409, new { error = new { code = "built_in_role_immutable", message = "Built-in roles cannot be changed." } }));
        LettermintApiException error = await Assert.ThrowsAsync<ConflictException>(() => client.Team.UpdateRoleAsync("role_owner", new UpdateTeamRoleData { Name = "Owner", Permissions = [] }));
        Assert.Equal(HttpStatusCode.Conflict, error.StatusCode);
        Assert.Equal(RbacConflictCode.BuiltInRoleImmutable.ToString(), error.Code);
        Assert.Equal("Built-in roles cannot be changed.", error.Message);
        await Assert.ThrowsAsync<ConflictException>(() => client.Team.DeleteRoleAsync("role_owner"));
        await Assert.ThrowsAsync<ConflictException>(() => client.Team.CreateRoleAsync(new CreateTeamRoleData { Name = "Support", Permissions = [] }));
    }

    [Fact]
    public async Task RemovesATeamMember()
    {
        var (client, handler) = Fake.Client((_, _) => Fake.Json(200, new { message = "Member removed." }));
        MessageResponse removed = await client.Team.Members.RemoveAsync("user/id");
        Assert.Equal("Member removed.", removed.Message);
        var request = Assert.Single(handler.Requests);
        Assert.Equal("DELETE", request.Method);
        Assert.Equal("https://api.lettermint.co/v1/team/members/user%2Fid", request.Url.AbsoluteUri);
        Assert.Equal("Bearer " + Fake.TeamToken, request.Header("Authorization"));
        Assert.Null(request.Header("x-lettermint-token"));
        Assert.Null(request.Header("Idempotency-Key"));
        Assert.Null(request.Header("Content-Type"));
        Assert.Null(request.Body);
    }

    [Fact]
    public async Task RemovingATeamMemberNeedsTheTeamToken()
    {
        var (client, handler) = Fake.Client(team: false);
        var error = await Assert.ThrowsAsync<LettermintConfigException>(() => client.Team.Members.RemoveAsync("u"));
        Assert.Equal("Team.Members.RemoveAsync needs TeamToken; set LettermintOptions.TeamToken.", error.Message);
        Assert.Empty(handler.Requests);
    }

    [Fact]
    public async Task RemovingTheOwnerThrowsAConflictException()
    {
        var (client, _) = Fake.Client((_, _) => Fake.Json(409, new { error = new { code = "owner_protected", message = "The Owner cannot be removed." } }));
        LettermintApiException error = await Assert.ThrowsAsync<ConflictException>(() => client.Team.Members.RemoveAsync("owner"));
        Assert.Equal(HttpStatusCode.Conflict, error.StatusCode);
        Assert.Equal(RbacConflictCode.OwnerProtected.ToString(), error.Code);
        Assert.Equal("The Owner cannot be removed.", error.Message);
        var (missing, _) = Fake.Client((_, _) => Fake.Json(404, new { message = "Not found." }));
        await Assert.ThrowsAsync<NotFoundException>(() => missing.Team.Members.RemoveAsync("gone"));
    }

    [Fact]
    public async Task FiltersTeamMembersByProject()
    {
        var (client, handler) = Fake.Client((_, index) => Fake.Json(200, index == 1
            ? new { data = new[] { new { id = "u1" } }, next_cursor = (string?)"c2" }
            : new { data = Array.Empty<object>(), next_cursor = (string?)null }));
        await client.Team.Members.ListAsync(new ListTeamMembersQuery { FilterProjectId = "0f9c2c4e-7d0a-4b8e-9a51-3c1b2d4e5f60", PageSize = 25 });
        Assert.Equal(new Dictionary<string, string> { ["page[size]"] = "25", ["filter[project_id]"] = "0f9c2c4e-7d0a-4b8e-9a51-3c1b2d4e5f60" }, handler.Requests[0].QueryMap);
        var ids = new List<string>();
        await foreach (var member in client.Team.Members.IterateAsync(new ListTeamMembersQuery { FilterProjectId = "project_1" }))
        {
            ids.Add(member.Id);
        }
        Assert.Equal(["u1"], ids);
        Assert.Equal(new Dictionary<string, string> { ["filter[project_id]"] = "project_1" }, handler.Requests[1].QueryMap);
        Assert.Equal(new Dictionary<string, string> { ["filter[project_id]"] = "project_1", ["page[cursor]"] = "c2" }, handler.Requests[2].QueryMap);
        await client.Team.Members.ListAsync();
        Assert.Empty(handler.Requests[3].Query);
    }

    [Fact]
    public async Task KeepsTheWebhookBasicAuthState()
    {
        var (client, handler) = Fake.Client((_, _) => Fake.Json(200, new { data = new { has_basic_auth = true } }));
        await client.Webhooks.UpdateAsync("w", new UpdateWebhookData());
        await client.Webhooks.UpdateAsync("w", new UpdateWebhookData { BasicAuth = new WebhookBasicAuthData { Username = " fixture user ", Password = "" } });
        await client.Webhooks.UpdateAsync("w", new UpdateWebhookData { BasicAuth = null });
        Assert.Equal("{}", handler.Requests[0].Body);
        Assert.Equal("""{"basic_auth":{"username":" fixture user ","password":""}}""", handler.Requests[1].Body);
        Assert.Equal("""{"basic_auth":null}""", handler.Requests[2].Body);
    }

    [Fact]
    public async Task SendsAnalyticsQueries()
    {
        var (client, handler) = Fake.Client((_, _) => Fake.Json(200, new
        {
            data = new { summary = new { metrics = new { accepted = 12, delivery_rate = (double?)null } } },
            meta = new { timezone = "UTC" },
        }));
        var result = await client.AnalyticsAsync(new AnalyticsQuery
        {
            Metrics = [AnalyticsMetric.Accepted, AnalyticsMetric.Delivered],
            Include = [AnalyticsSection.Summary, AnalyticsSection.TimeSeries],
            Interval = AnalyticsInterval.Day,
            GroupBy = [AnalyticsCatalogueGroupDimension.ProjectId, "tag:campaign"],
            Limit = 10,
        });
        Assert.Equal(12, result.Data.Summary!.Metrics.Accepted);
        Assert.Null(result.Data.Summary.Metrics.DeliveryRate);
        Assert.True(JsonNode.DeepEquals(JsonNode.Parse("""
            {"metrics":["accepted","delivered"],"include":["summary","time_series"],"interval":"day","group_by":["project_id","tag:campaign"],"limit":10}
            """), handler.Requests[0].Json), handler.Requests[0].Body);
    }

    [Theory]
    [InlineData("incoming.example.com")]
    [InlineData(null)]
    public async Task KeepsAnInboundRouteDomain(string? domain)
    {
        var route = new JsonObject
        {
            ["id"] = "route_1",
            ["project_id"] = "project_1",
            ["slug"] = "incoming",
            ["name"] = "Incoming",
            ["route_type"] = "inbound",
            ["is_default"] = false,
            ["created_at"] = "2026-10-01T12:00:00Z",
            ["updated_at"] = "2026-10-01T12:00:00Z",
            ["inbound_route_domain"] = domain,
        };
        var (client, _) = Fake.Client((_, _) => Fake.Text(200, route.ToJsonString(), "application/json"));
        var result = await client.Routes.RetrieveAsync("route_1");
        Assert.Equal(domain, result.InboundRouteDomain);
        Assert.Equal(RouteType.Inbound, result.RouteType);
    }

    [Fact]
    public async Task SendsTheMalwareQuarantineAndUnmatchedActionOfAnInboundRoute()
    {
        var (client, handler) = Fake.Client((_, _) => Fake.Json(200, new { data = new { id = "route_1" }, message = "Route saved." }));
        await client.Routes.CreateAsync("project/1", new StoreRouteData
        {
            Name = "Inbound",
            RouteType = RouteType.Inbound,
            InboundQuarantineMalware = false,
            InboundUnmatchedAction = InboundUnmatchedAction.Reject,
        });
        var create = handler.Requests[0];
        Assert.Equal("POST", create.Method);
        Assert.Equal("https://api.lettermint.co/v1/projects/project%2F1/routes", create.Url.AbsoluteUri);
        Assert.Equal("Bearer " + Fake.TeamToken, create.Header("Authorization"));
        Assert.True(JsonNode.DeepEquals(JsonNode.Parse("""{"name":"Inbound","route_type":"inbound","inbound_quarantine_malware":false,"inbound_unmatched_action":"reject"}"""), create.Json), create.Body);

        await client.Routes.CreateAsync("project_1", new StoreRouteData
        {
            Name = "Inbound",
            RouteType = RouteType.Inbound,
            InboundSettings = new UpdateRouteInboundSettingsData { InboundQuarantineMalware = true, InboundUnmatchedAction = InboundUnmatchedAction.Quarantine },
        });
        Assert.True(JsonNode.DeepEquals(JsonNode.Parse("""{"name":"Inbound","route_type":"inbound","inbound_settings":{"inbound_quarantine_malware":true,"inbound_unmatched_action":"quarantine"}}"""), handler.Requests[1].Json), handler.Requests[1].Body);

        await client.Routes.UpdateAsync("route_1", new UpdateRouteData { InboundQuarantineMalware = true, InboundUnmatchedAction = InboundUnmatchedAction.SpamFilter });
        var update = handler.Requests[2];
        Assert.Equal("PUT", update.Method);
        Assert.Equal("https://api.lettermint.co/v1/routes/route_1", update.Url.AbsoluteUri);
        Assert.Equal("Bearer " + Fake.TeamToken, update.Header("Authorization"));
        Assert.True(JsonNode.DeepEquals(JsonNode.Parse("""{"inbound_quarantine_malware":true,"inbound_unmatched_action":"spam_filter"}"""), update.Json), update.Body);

        await client.Routes.UpdateAsync("route_1", new UpdateRouteData
        {
            InboundSettings = new UpdateRouteInboundSettingsData { InboundQuarantineMalware = false, InboundUnmatchedAction = InboundUnmatchedAction.Reject },
        });
        Assert.True(JsonNode.DeepEquals(JsonNode.Parse("""{"inbound_settings":{"inbound_quarantine_malware":false,"inbound_unmatched_action":"reject"}}"""), handler.Requests[3].Json), handler.Requests[3].Body);

        await client.Routes.UpdateAsync("route_1", new UpdateRouteData { InboundUnmatchedAction = null });
        Assert.Equal("""{"inbound_unmatched_action":null}""", handler.Requests[4].Body);
        await client.Routes.UpdateAsync("route_1", new UpdateRouteData { Name = "Renamed" });
        Assert.Equal("""{"name":"Renamed"}""", handler.Requests[5].Body);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task ReadsTheMalwareQuarantineAndUnmatchedActionOfARoute(bool present)
    {
        var route = new JsonObject { ["id"] = "route_1", ["route_type"] = "inbound" };
        if (present)
        {
            route["inbound_quarantine_malware"] = false;
            route["inbound_unmatched_action"] = "quarantine";
        }
        var (client, _) = Fake.Client((_, _) => Fake.Text(200, route.ToJsonString(), "application/json"));
        RouteData result = await client.Routes.RetrieveAsync("route_1");
        Assert.Equal(present ? false : (bool?)null, result.InboundQuarantineMalware);
        Assert.Equal(present ? InboundUnmatchedAction.Quarantine : (InboundUnmatchedAction?)null, result.InboundUnmatchedAction);
    }

    private static JsonObject InboundRuleJson(string action, long position, string? lastMatchedAt = null) => new()
    {
        ["id"] = "rule_1",
        ["position"] = position,
        ["action"] = action,
        ["senders"] = new JsonArray(
            new JsonObject { ["type"] = "domain", ["value"] = "partner.example.test" },
            new JsonObject { ["type"] = "email", ["value"] = "ceo@client.example.test" }),
        ["last_matched_at"] = lastMatchedAt,
        ["created_at"] = "2026-12-01T09:00:00Z",
    };

    [Fact]
    public async Task ListsTheInboundRulesOfARoute()
    {
        var (client, handler) = Fake.Client((_, _) => Fake.Json(200, new JsonObject { ["data"] = new JsonArray(InboundRuleJson("allow", 1, "2026-12-01T10:00:00Z"), InboundRuleJson("reject", 2)) }));
        InboundRuleListResponse rules = await client.Routes.InboundRules.ListAsync("route/1");
        Assert.Equal(2, rules.Data.Count);
        var first = rules.Data[0];
        Assert.Equal("rule_1", first.Id);
        Assert.Equal(1, first.Position);
        Assert.Equal(InboundRuleAction.Allow, first.Action);
        Assert.Equal(InboundSenderType.Domain, first.Senders[0].Type);
        Assert.Equal("partner.example.test", first.Senders[0].Value);
        Assert.Equal(InboundSenderType.Email, first.Senders[1].Type);
        Assert.Equal("ceo@client.example.test", first.Senders[1].Value);
        Assert.Equal("2026-12-01T10:00:00Z", first.LastMatchedAt);
        Assert.Equal("2026-12-01T09:00:00Z", first.CreatedAt);
        Assert.Equal(InboundRuleAction.Reject, rules.Data[1].Action);
        Assert.Null(rules.Data[1].LastMatchedAt);
        var list = Assert.Single(handler.Requests);
        Assert.Equal("GET", list.Method);
        Assert.Equal("https://api.lettermint.co/v1/routes/route%2F1/inbound-rules", list.Url.AbsoluteUri);
        Assert.Equal("Bearer " + Fake.TeamToken, list.Header("Authorization"));
        Assert.Null(list.Header("x-lettermint-token"));
        Assert.Null(list.Body);
    }

    [Fact]
    public async Task CreatesAnInboundRule()
    {
        var (client, handler) = Fake.Client((_, _) => Fake.Json(201, new JsonObject { ["data"] = InboundRuleJson("quarantine", 1), ["message"] = "Inbound rule created." }));
        InboundRuleMutationResponse created = await client.Routes.InboundRules.CreateAsync("route/1", new CreateInboundRuleRequest
        {
            Action = InboundRuleAction.Quarantine,
            Senders = ["partner.example.test", "ceo@client.example.test"],
            Position = 1,
        });
        Assert.Equal("Inbound rule created.", created.Message);
        Assert.Equal("rule_1", created.Data.Id);
        Assert.Equal(InboundRuleAction.Quarantine, created.Data.Action);
        Assert.Equal(1, created.Data.Position);
        var create = handler.Requests[0];
        Assert.Equal("POST", create.Method);
        Assert.Equal("https://api.lettermint.co/v1/routes/route%2F1/inbound-rules", create.Url.AbsoluteUri);
        Assert.Equal("Bearer " + Fake.TeamToken, create.Header("Authorization"));
        Assert.Null(create.Header("x-lettermint-token"));
        Assert.Equal("application/json", create.Header("Content-Type"));
        Assert.Null(create.Header("Idempotency-Key"));
        Assert.True(JsonNode.DeepEquals(JsonNode.Parse("""{"action":"quarantine","senders":["partner.example.test","ceo@client.example.test"],"position":1}"""), create.Json), create.Body);

        await client.Routes.InboundRules.CreateAsync("route_1", new CreateInboundRuleRequest { Action = InboundRuleAction.Reject, Senders = ["spam.example.test"] });
        Assert.True(JsonNode.DeepEquals(JsonNode.Parse("""{"action":"reject","senders":["spam.example.test"]}"""), handler.Requests[1].Json), handler.Requests[1].Body);
    }

    [Fact]
    public async Task UpdatesAnInboundRuleWithPatch()
    {
        var (client, handler) = Fake.Client((_, _) => Fake.Json(200, new JsonObject { ["data"] = InboundRuleJson("allow", 2), ["message"] = "Inbound rule updated." }));
        InboundRuleMutationResponse updated = await client.Routes.InboundRules.UpdateAsync("route/1", "rule/1", new UpdateInboundRuleRequest
        {
            Action = InboundRuleAction.Allow,
            Senders = ["partner.example.test"],
            Position = 2,
        });
        Assert.Equal("Inbound rule updated.", updated.Message);
        Assert.Equal(InboundRuleAction.Allow, updated.Data.Action);
        Assert.Equal(2, updated.Data.Position);
        var update = handler.Requests[0];
        Assert.Equal("PATCH", update.Method);
        Assert.Equal("https://api.lettermint.co/v1/routes/route%2F1/inbound-rules/rule%2F1", update.Url.AbsoluteUri);
        Assert.Equal("Bearer " + Fake.TeamToken, update.Header("Authorization"));
        Assert.Null(update.Header("x-lettermint-token"));
        Assert.Equal("application/json", update.Header("Content-Type"));
        Assert.Null(update.Header("Idempotency-Key"));
        Assert.True(JsonNode.DeepEquals(JsonNode.Parse("""{"action":"allow","senders":["partner.example.test"],"position":2}"""), update.Json), update.Body);

        await client.Routes.InboundRules.UpdateAsync("route_1", "rule_1", new UpdateInboundRuleRequest { Position = 1 });
        Assert.Equal("""{"position":1}""", handler.Requests[1].Body);
        await client.Routes.InboundRules.UpdateAsync("route_1", "rule_1", new UpdateInboundRuleRequest());
        Assert.Equal("{}", handler.Requests[2].Body);
    }

    [Fact]
    public async Task DeletesAnInboundRule()
    {
        var (client, handler) = Fake.Client((_, _) => Fake.Json(200, new { message = "Inbound rule deleted." }));
        MessageResponse deleted = await client.Routes.InboundRules.DeleteAsync("route/1", "rule/1");
        Assert.Equal("Inbound rule deleted.", deleted.Message);
        var delete = Assert.Single(handler.Requests);
        Assert.Equal("DELETE", delete.Method);
        Assert.Equal("https://api.lettermint.co/v1/routes/route%2F1/inbound-rules/rule%2F1", delete.Url.AbsoluteUri);
        Assert.Equal("Bearer " + Fake.TeamToken, delete.Header("Authorization"));
        Assert.Null(delete.Body);
        Assert.Null(delete.Header("Content-Type"));
    }

    [Fact]
    public async Task InboundRulesNeedTheTeamToken()
    {
        var (client, handler) = Fake.Client(team: false);
        var error = await Assert.ThrowsAsync<LettermintConfigException>(() => client.Routes.InboundRules.UpdateAsync("route_1", "rule_1", new UpdateInboundRuleRequest { Position = 1 }));
        Assert.Equal("Routes.InboundRules.UpdateAsync needs TeamToken; set LettermintOptions.TeamToken.", error.Message);
        Assert.Empty(handler.Requests);
    }

    [Fact]
    public async Task ARejectedInboundRuleThrowsValidationAndNotFoundExceptions()
    {
        const string duplicate = "partner.example.test is already in another allow rule.";
        var (invalid, _) = Fake.Client((_, _) => Fake.Json(422, new { message = duplicate, errors = new Dictionary<string, string[]> { ["senders.0"] = [duplicate] } }));
        var validation = await Assert.ThrowsAsync<ValidationException>(() => invalid.Routes.InboundRules.CreateAsync("route_1", new CreateInboundRuleRequest { Action = InboundRuleAction.Allow, Senders = ["partner.example.test"] }));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, validation.StatusCode);
        Assert.Equal([duplicate], validation.Errors!["senders.0"]);
        await Assert.ThrowsAsync<ValidationException>(() => invalid.Routes.InboundRules.UpdateAsync("route_1", "rule_1", new UpdateInboundRuleRequest { Senders = ["partner.example.test"] }));

        var (missing, _) = Fake.Client((_, _) => Fake.Json(404, new { message = "Not found." }));
        await Assert.ThrowsAsync<NotFoundException>(() => missing.Routes.InboundRules.DeleteAsync("route_1", "gone"));
    }

    [Fact]
    public async Task ReadsTheMalwareFoundInAnInboundMessage()
    {
        var message = new JsonObject
        {
            ["id"] = "message_1",
            ["malware"] = new JsonObject
            {
                ["signatures"] = new JsonArray("Win.Trojan.Agent-1", "Eicar-Signature"),
                ["detections"] = new JsonArray(
                    new JsonObject { ["signature"] = "Win.Trojan.Agent-1", ["kind"] = "trojan", ["platform"] = "Win", ["family"] = "Agent" },
                    new JsonObject { ["signature"] = "Eicar-Signature", ["kind"] = "test", ["platform"] = null, ["family"] = null }),
            },
        };
        var (client, _) = Fake.Client((_, _) => Fake.Text(200, message.ToJsonString(), "application/json"));
        MessageData result = await client.Messages.RetrieveAsync("message_1");
        Assert.Equal(["Win.Trojan.Agent-1", "Eicar-Signature"], result.Malware!.Signatures);
        Assert.Equal(2, result.Malware.Detections.Count);
        Assert.Equal(InboundMalwareKind.Trojan, result.Malware.Detections[0].Kind);
        Assert.Equal("Win", result.Malware.Detections[0].Platform);
        Assert.Equal("Agent", result.Malware.Detections[0].Family);
        Assert.Equal(InboundMalwareKind.Test, result.Malware.Detections[1].Kind);
        Assert.Null(result.Malware.Detections[1].Platform);
        Assert.Null(result.Malware.Detections[1].Family);

        var (clean, _) = Fake.Client((_, _) => Fake.Text(200, """{"id":"message_2"}""", "application/json"));
        Assert.Null((await clean.Messages.RetrieveAsync("message_2")).Malware);
    }

    [Fact]
    public async Task ReadsTheMalwareDetectedEventOfAMessage()
    {
        var (client, _) = Fake.Client((_, _) => Fake.Json(200, new { data = new[] { new { message_id = "message_1", @event = "inbound_malware_detected", timestamp = "2026-12-01T09:00:00Z" } }, next_cursor = (string?)null }));
        var events = await client.Messages.EventsAsync("message_1");
        Assert.Equal(MessageEventType.InboundMalwareDetected, Assert.Single(events.Data).Event);
        Assert.True(events.Data[0].Event.IsKnown);
    }

    [Theory]
    [InlineData("0.002", 0.002)]
    [InlineData("null", null)]
    [InlineData(null, null)]
    public async Task ReadsTheComplaintRateOfTheStats(string? json, double? expected)
    {
        var rate = json is null ? string.Empty : $",\"complaint_rate\":{json}";
        var body = $$"""{"from":"2026-11-01","to":"2026-11-30","totals":{"sent":1000,"delivered":990,"hard_bounced":3,"spam_complaints":2{{rate}},"opened":null,"clicked":null,"inbound":{"received":0},"transactional":null,"broadcast":null},"daily":[]}""";
        var (client, handler) = Fake.Client((_, _) => Fake.Text(200, body, "application/json"));
        StatsData stats = await client.Stats.RetrieveAsync(new GetStatsQuery { From = "2026-11-01", To = "2026-11-30" });
        Assert.Equal(expected, stats.Totals.ComplaintRate);
        Assert.Equal(2, stats.Totals.SpamComplaints);
        Assert.Equal("GET", handler.Requests[0].Method);
    }

    [Fact]
    public async Task SerializesQueryObjectsToTheBracketSyntax()
    {
        var (client, handler) = Fake.Client();
        await client.Domains.ListAsync(new ListDomainsQuery
        {
            PageSize = 10,
            PageCursor = "abc",
            FilterStatus = DomainStatus.Verified,
            FilterDomain = "acme",
            Sort = [ListDomainsQuerySortItem.CreatedAtDescending, ListDomainsQuerySortItem.Domain],
        });
        Assert.Equal(
            new Dictionary<string, string> { ["page[size]"] = "10", ["page[cursor]"] = "abc", ["sort"] = "-created_at,domain", ["filter[status]"] = "verified", ["filter[domain]"] = "acme" },
            handler.Requests[0].QueryMap);
        Assert.Equal(5, handler.Requests[0].Query.Count);
    }

    [Fact]
    public async Task SerializesBooleansTagPairsAndSkipsNulls()
    {
        var (client, handler) = Fake.Client();
        await client.Messages.ListAsync(new ListMessagesQuery
        {
            Filter = new ListMessagesQueryFilter
            {
                Tags = [new() { Name = "campaign", Value = "welcome" }, new() { Name = "tier", Value = "gold" }],
            },
            FilterStatus = null,
            FilterSearch = "hello world",
        });
        Assert.Contains("filter%5Bsearch%5D=hello+world", handler.Requests[0].Url.AbsoluteUri);
        Assert.Equal(
            new Dictionary<string, string>
            {
                ["filter[search]"] = "hello world",
                ["filter[tags][0][name]"] = "campaign",
                ["filter[tags][0][value]"] = "welcome",
                ["filter[tags][1][name]"] = "tier",
                ["filter[tags][1][value]"] = "gold",
            },
            handler.Requests[0].QueryMap);
        await client.Webhooks.ListAsync(new ListWebhooksQuery { FilterEnabled = false, Cursor = "c1", PageSize = 5 });
        Assert.Equal(new Dictionary<string, string> { ["filter[enabled]"] = "0", ["cursor"] = "c1", ["page[size]"] = "5" }, handler.Requests[1].QueryMap);
        await client.Messages.EventsAsync("m", new ListMessageEventsQuery { IncludeMachineEvents = true, PageSize = 2 });
        Assert.Equal(new Dictionary<string, string> { ["include_machine_events"] = "1", ["page[size]"] = "2" }, handler.Requests[2].QueryMap);
        await client.Domains.RetrieveAsync("d", new GetDomainQuery { Include = [GetDomainQueryIncludeItem.DnsRecords, GetDomainQueryIncludeItem.Projects] });
        Assert.Equal(new Dictionary<string, string> { ["include"] = "dnsRecords,projects" }, handler.Requests[3].QueryMap);
        await client.Stats.RetrieveAsync(new GetStatsQuery { From = "2026-01-01", To = "2026-01-31", ProjectId = null });
        Assert.Equal(new Dictionary<string, string> { ["from"] = "2026-01-01", ["to"] = "2026-01-31" }, handler.Requests[4].QueryMap);
        Assert.Equal("https://api.lettermint.co/v1/stats?from=2026-01-01&to=2026-01-31", handler.Requests[4].Url.AbsoluteUri);
    }

    [Fact]
    public async Task FollowsNextCursorInPageCursorUntilItIsNull()
    {
        var pages = new Dictionary<string, object>
        {
            ["first"] = new { data = new[] { new { id = "d1" }, new { id = "d2" } }, next_cursor = "c2" },
            ["c2"] = new { data = new[] { new { id = "d3" } }, next_cursor = "c3" },
            ["c3"] = new { data = Array.Empty<object>(), next_cursor = (string?)null },
        };
        var (client, handler) = Fake.Client((request, _) => Fake.Json(200, pages[request.QueryMap.GetValueOrDefault("page[cursor]", "first")]));
        var ids = new List<string>();
        await foreach (var domain in client.Domains.IterateAsync(new ListDomainsQuery { PageSize = 2, FilterStatus = DomainStatus.Verified }))
        {
            ids.Add(domain.Id);
        }
        Assert.Equal(["d1", "d2", "d3"], ids);
        Assert.Equal(
            ["page[size]=2&filter[status]=verified", "page[size]=2&filter[status]=verified&page[cursor]=c2", "page[size]=2&filter[status]=verified&page[cursor]=c3"],
            handler.Requests.Select(r => string.Join("&", r.Query.Select(p => $"{p.Key}={p.Value}"))));
    }

    [Fact]
    public async Task UsesTheCursorParameterWhereTheTableSaysSo()
    {
        var (client, handler) = Fake.Client((request, _) => Fake.Json(200, request.QueryMap.ContainsKey("cursor")
            ? new { data = new[] { new { id = "w2" } }, next_cursor = (string?)null }
            : new { data = new[] { new { id = "w1" } }, next_cursor = (string?)"next" }));
        var ids = new List<string>();
        await foreach (var delivery in client.Webhooks.Deliveries.IterateAsync("hook/1"))
        {
            ids.Add(delivery.Id);
        }
        Assert.Equal(["w1", "w2"], ids);
        Assert.Equal("https://api.lettermint.co/v1/webhooks/hook%2F1/deliveries?cursor=next", handler.Requests[1].Url.AbsoluteUri);
        Assert.Equal("cursor", Operations.ListWebhookDeliveries.Definition.Pagination!.CursorParam);
    }

    public static TheoryData<string> Iterators => new("domains", "messages", "message events", "projects", "project API tokens", "routes", "suppressions", "team API tokens", "team invites", "team members", "webhooks", "webhook deliveries");

    private static IAsyncEnumerable<object> Iterate(LettermintClient client, string name) => name switch
    {
        "domains" => client.Domains.IterateAsync(),
        "messages" => client.Messages.IterateAsync(),
        "message events" => client.Messages.IterateEventsAsync("m"),
        "projects" => client.Projects.IterateAsync(),
        "project API tokens" => client.Projects.ApiTokens.IterateAsync("p"),
        "routes" => client.Routes.IterateAsync("p"),
        "suppressions" => client.Suppressions.IterateAsync(),
        "team API tokens" => client.Team.ApiTokens.IterateAsync(),
        "team invites" => client.Team.Invites.IterateAsync(),
        "team members" => client.Team.Members.IterateAsync(),
        "webhooks" => client.Webhooks.IterateAsync(),
        _ => client.Webhooks.Deliveries.IterateAsync("w"),
    };

    [Theory]
    [MemberData(nameof(Iterators))]
    public async Task Iterates(string name)
    {
        var (client, handler) = Fake.Client((_, index) => Fake.Json(200, index == 0
            ? new { data = new[] { new { id = "1" } }, next_cursor = (string?)"n" }
            : new { data = new[] { new { id = "2" } }, next_cursor = (string?)null }));
        var items = new List<object>();
        await foreach (var item in Iterate(client, name))
        {
            items.Add(item);
        }
        Assert.Equal(2, items.Count);
        Assert.Equal(2, handler.Requests.Count);
    }

    [Fact]
    public async Task StopsWhenTheApiRepeatsACursorAndWhenTheCallerBreaks()
    {
        var (client, handler) = Fake.Client((_, _) => Fake.Json(200, new { data = new[] { new { id = "x" } }, next_cursor = "same" }));
        var count = 0;
        await foreach (var _ in client.Projects.IterateAsync())
        {
            count++;
        }
        Assert.Equal(2, count);
        Assert.Equal(2, handler.Requests.Count);

        var (other, otherHandler) = Fake.Client((_, _) => Fake.Json(200, new { data = new[] { new { id = "x" }, new { id = "y" } }, next_cursor = "n" }));
        await foreach (var _ in other.Suppressions.IterateAsync())
        {
            break;
        }
        Assert.Single(otherHandler.Requests);
    }

    [Fact]
    public async Task EncodesPathParameters()
    {
        var (client, handler) = Fake.Client((_, _) => Fake.Json(200, new { }));
        await client.Domains.VerifyDnsRecordAsync("domain/../x", "record?a=b#c");
        Assert.Equal("https://api.lettermint.co/v1/domains/domain%2F..%2Fx/dns-records/record%3Fa%3Db%23c/verify", handler.Requests[0].Url.AbsoluteUri);
    }

    [Theory]
    [InlineData("")]
    [InlineData(".")]
    [InlineData("..")]
    [InlineData(null)]
    public async Task RejectsInvalidPathParametersBeforeAnyRequest(string? id)
    {
        var (client, handler) = Fake.Client();
        var error = await Assert.ThrowsAsync<LettermintConfigException>(() => client.Domains.RetrieveAsync(id!));
        Assert.Equal("Domains.RetrieveAsync: domainId must be a non-empty string other than \".\" and \"..\".", error.Message);
        var nested = await Assert.ThrowsAsync<LettermintConfigException>(() => client.Webhooks.Deliveries.RetrieveAsync("w", id!));
        Assert.StartsWith("Webhooks.Deliveries.RetrieveAsync: deliveryId", nested.Message);
        var retryWebhook = await Assert.ThrowsAsync<LettermintConfigException>(() => client.Webhooks.Deliveries.RetryAsync(id!, "d"));
        Assert.StartsWith("Webhooks.Deliveries.RetryAsync: webhookId", retryWebhook.Message);
        var retryDelivery = await Assert.ThrowsAsync<LettermintConfigException>(() => client.Webhooks.Deliveries.RetryAsync("w", id!));
        Assert.StartsWith("Webhooks.Deliveries.RetryAsync: deliveryId", retryDelivery.Message);
        var invite = await Assert.ThrowsAsync<LettermintConfigException>(() => client.Team.Invites.RetrieveAsync(id!));
        Assert.StartsWith("Team.Invites.RetrieveAsync: inviteId", invite.Message);
        var updateInvite = await Assert.ThrowsAsync<LettermintConfigException>(() => client.Team.Invites.UpdateAsync(id!, new UpdateTeamInviteData { Email = "e", RoleId = "r", ProjectAccess = new() { Scope = ProjectAccessScope.All } }));
        Assert.StartsWith("Team.Invites.UpdateAsync: inviteId", updateInvite.Message);
        var revokeInvite = await Assert.ThrowsAsync<LettermintConfigException>(() => client.Team.Invites.RevokeAsync(id!));
        Assert.StartsWith("Team.Invites.RevokeAsync: inviteId", revokeInvite.Message);
        var removeMember = await Assert.ThrowsAsync<LettermintConfigException>(() => client.Team.Members.RemoveAsync(id!));
        Assert.StartsWith("Team.Members.RemoveAsync: userId", removeMember.Message);
        var role = await Assert.ThrowsAsync<LettermintConfigException>(() => client.Team.RetrieveRoleAsync(id!));
        Assert.StartsWith("Team.RetrieveRoleAsync: roleId", role.Message);
        var updateRole = await Assert.ThrowsAsync<LettermintConfigException>(() => client.Team.UpdateRoleAsync(id!, new UpdateTeamRoleData { Name = "n", Permissions = [] }));
        Assert.StartsWith("Team.UpdateRoleAsync: roleId", updateRole.Message);
        var deleteRole = await Assert.ThrowsAsync<LettermintConfigException>(() => client.Team.DeleteRoleAsync(id!, new DeleteTeamRoleQuery { ReplacementRoleId = "r" }));
        Assert.StartsWith("Team.DeleteRoleAsync: roleId", deleteRole.Message);
        var duplicateRole = await Assert.ThrowsAsync<LettermintConfigException>(() => client.Team.DuplicateRoleAsync(id!, new DuplicateTeamRoleData { Name = "n" }));
        Assert.StartsWith("Team.DuplicateRoleAsync: roleId", duplicateRole.Message);
        var projectTokens = await Assert.ThrowsAsync<LettermintConfigException>(() => client.Projects.ApiTokens.ListAsync(id!));
        Assert.StartsWith("Projects.ApiTokens.ListAsync: projectId", projectTokens.Message);
        var createProjectToken = await Assert.ThrowsAsync<LettermintConfigException>(() => client.Projects.ApiTokens.CreateAsync(id!, new StoreProjectApiTokenData { Name = "n" }));
        Assert.StartsWith("Projects.ApiTokens.CreateAsync: projectId", createProjectToken.Message);
        var deleteProjectTokenProject = await Assert.ThrowsAsync<LettermintConfigException>(() => client.Projects.ApiTokens.DeleteAsync(id!, "t"));
        Assert.StartsWith("Projects.ApiTokens.DeleteAsync: projectId", deleteProjectTokenProject.Message);
        var deleteProjectToken = await Assert.ThrowsAsync<LettermintConfigException>(() => client.Projects.ApiTokens.DeleteAsync("p", id!));
        Assert.StartsWith("Projects.ApiTokens.DeleteAsync: tokenId", deleteProjectToken.Message);
        var deleteTeamToken = await Assert.ThrowsAsync<LettermintConfigException>(() => client.Team.ApiTokens.DeleteAsync(id!));
        Assert.StartsWith("Team.ApiTokens.DeleteAsync: tokenId", deleteTeamToken.Message);
        var updateTeamToken = await Assert.ThrowsAsync<LettermintConfigException>(() => client.Team.ApiTokens.UpdateAsync(id!, new UpdateTeamApiTokenData { Name = "n" }));
        Assert.StartsWith("Team.ApiTokens.UpdateAsync: tokenId", updateTeamToken.Message);
        var trackingRetrieve = await Assert.ThrowsAsync<LettermintConfigException>(() => client.Projects.TrackingDomain.RetrieveAsync(id!));
        Assert.StartsWith("Projects.TrackingDomain.RetrieveAsync: projectId", trackingRetrieve.Message);
        var trackingUpdate = await Assert.ThrowsAsync<LettermintConfigException>(() => client.Projects.TrackingDomain.UpdateAsync(id!, new UpdateProjectTrackingDomainData { Domain = "d" }));
        Assert.StartsWith("Projects.TrackingDomain.UpdateAsync: projectId", trackingUpdate.Message);
        var trackingDelete = await Assert.ThrowsAsync<LettermintConfigException>(() => client.Projects.TrackingDomain.DeleteAsync(id!));
        Assert.StartsWith("Projects.TrackingDomain.DeleteAsync: projectId", trackingDelete.Message);
        var trackingVerify = await Assert.ThrowsAsync<LettermintConfigException>(() => client.Projects.TrackingDomain.VerifyAsync(id!));
        Assert.StartsWith("Projects.TrackingDomain.VerifyAsync: projectId", trackingVerify.Message);
        foreach (var dkim in DkimChanges)
        {
            var dkimError = await Assert.ThrowsAsync<LettermintConfigException>(() => CallDkim(client, dkim, id!));
            Assert.Matches(@"^Domains\.(StartDkimUpgrade|CancelDkimUpgrade|ActivateDkimUpgrade|RotateDkimKey)Async: domainId", dkimError.Message);
        }
        var reactivate = await Assert.ThrowsAsync<LettermintConfigException>(() => client.Domains.ReactivateAsync(id!));
        Assert.StartsWith("Domains.ReactivateAsync: domainId", reactivate.Message);
        var testWebhook = await Assert.ThrowsAsync<LettermintConfigException>(() => client.Webhooks.TestAsync(id!, new TestWebhookData { Event = WebhookEvent.WebhookTest }));
        Assert.StartsWith("Webhooks.TestAsync: webhookId", testWebhook.Message);
        var testWebhookWithOptions = await Assert.ThrowsAsync<LettermintConfigException>(() => client.Webhooks.TestAsync(id!, new TestWebhookData(), new RequestOptions()));
        Assert.StartsWith("Webhooks.TestAsync: webhookId", testWebhookWithOptions.Message);
        var listRules = await Assert.ThrowsAsync<LettermintConfigException>(() => client.Routes.InboundRules.ListAsync(id!));
        Assert.StartsWith("Routes.InboundRules.ListAsync: routeId", listRules.Message);
        var createRule = await Assert.ThrowsAsync<LettermintConfigException>(() => client.Routes.InboundRules.CreateAsync(id!, new CreateInboundRuleRequest { Action = InboundRuleAction.Reject, Senders = ["s"] }));
        Assert.StartsWith("Routes.InboundRules.CreateAsync: routeId", createRule.Message);
        var updateRuleRoute = await Assert.ThrowsAsync<LettermintConfigException>(() => client.Routes.InboundRules.UpdateAsync(id!, "r", new UpdateInboundRuleRequest()));
        Assert.StartsWith("Routes.InboundRules.UpdateAsync: routeId", updateRuleRoute.Message);
        var updateRule = await Assert.ThrowsAsync<LettermintConfigException>(() => client.Routes.InboundRules.UpdateAsync("r", id!, new UpdateInboundRuleRequest()));
        Assert.StartsWith("Routes.InboundRules.UpdateAsync: ruleId", updateRule.Message);
        var deleteRuleRoute = await Assert.ThrowsAsync<LettermintConfigException>(() => client.Routes.InboundRules.DeleteAsync(id!, "r"));
        Assert.StartsWith("Routes.InboundRules.DeleteAsync: routeId", deleteRuleRoute.Message);
        var deleteRule = await Assert.ThrowsAsync<LettermintConfigException>(() => client.Routes.InboundRules.DeleteAsync("r", id!));
        Assert.StartsWith("Routes.InboundRules.DeleteAsync: ruleId", deleteRule.Message);
        Assert.Empty(handler.Requests);
    }
}

using Lettermint.Internal;
using Lettermint.Models;

namespace Lettermint;

/// <summary>
/// Inbound rules of an inbound route. Needs the team token. Rules are checked in order, and the first rule that matches
/// the From address of a message decides it. Messages that no rule matches follow the route's
/// <c>InboundUnmatchedAction</c>.
/// </summary>
public sealed class RouteInboundRules : ApiResource
{
    internal RouteInboundRules(Transport transport)
        : base(transport)
    {
    }

    /// <summary>
    /// Lists the inbound rules of a route in the order they are checked. A route has up to 50 rules, so the list is not
    /// paginated.
    /// </summary>
    public Task<InboundRuleListResponse> ListAsync(string routeId, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => Transport.CallAsync(Operations.ListRouteInboundRules, "Routes.InboundRules.ListAsync", [routeId], default, default, options, cancellationToken);

    /// <summary>
    /// Adds an inbound rule that allows, quarantines or rejects the email of its senders: email addresses, or domains
    /// that also cover their subdomains. <c>Allow</c> skips the spam threshold, but only for senders that pass DMARC, or
    /// aligned DKIM or SPF; <c>Quarantine</c> holds the message; <c>Reject</c> refuses it during the SMTP transaction
    /// with a 550 reply, and it is not stored or billed. Without a <c>Position</c> the rule goes below the other rules.
    /// A route has up to 50 rules and 1,000 senders together. A sender that is already in a rule with the same action
    /// throws <see cref="ValidationException"/> (422).
    /// </summary>
    public Task<InboundRuleMutationResponse> CreateAsync(string routeId, CreateInboundRuleRequest body, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => Transport.CallAsync(Operations.CreateRouteInboundRule, "Routes.InboundRules.CreateAsync", [routeId], default, body, options, cancellationToken);

    /// <summary>
    /// Changes an inbound rule (HTTP PATCH). Fields left null are not sent. <c>Senders</c> replaces the rule's senders,
    /// and a new <c>Position</c> moves the other rules to make room. A sender that is already in a rule with the same
    /// action throws <see cref="ValidationException"/> (422).
    /// </summary>
    public Task<InboundRuleMutationResponse> UpdateAsync(string routeId, string ruleId, UpdateInboundRuleRequest body, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => Transport.CallAsync(Operations.UpdateRouteInboundRule, "Routes.InboundRules.UpdateAsync", [routeId, ruleId], default, body, options, cancellationToken);

    /// <summary>Deletes an inbound rule. The rules below it move up one position.</summary>
    public Task<MessageResponse> DeleteAsync(string routeId, string ruleId, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => Transport.CallAsync(Operations.DeleteRouteInboundRule, "Routes.InboundRules.DeleteAsync", [routeId, ruleId], default, default, options, cancellationToken);
}

/// <summary>Routes of a project. Needs the team token.</summary>
public sealed class Routes : ApiResource
{
    internal Routes(Transport transport)
        : base(transport)
    {
        InboundRules = new RouteInboundRules(transport);
    }

    /// <summary>Inbound rules of an inbound route.</summary>
    public RouteInboundRules InboundRules { get; }

    /// <summary>Lists the routes of a project, one page at a time.</summary>
    public Task<ListRoutesResponse> ListAsync(string projectId, ListRoutesQuery? query = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => Transport.CallAsync(Operations.ListRoutes, "Routes.ListAsync", [projectId], query, default, options, cancellationToken);

    /// <summary>Iterates over every route of a project, following <c>next_cursor</c>.</summary>
    public IAsyncEnumerable<RouteListData> IterateAsync(string projectId, ListRoutesQuery? query = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => Transport.PaginateAsync<ListRoutesQuery, ListRoutesResponse, RouteListData>(Operations.ListRoutes, "Routes.IterateAsync", [projectId], query, options, cancellationToken);

    /// <summary>
    /// Creates a route in a project. For an inbound route, <c>InboundQuarantineMalware</c> (on by default) holds messages
    /// that contain malware in quarantine, and <c>InboundUnmatchedAction</c> decides what happens to messages that no
    /// inbound rule matches.
    /// </summary>
    public Task<RouteMutationResponse> CreateAsync(string projectId, StoreRouteData body, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => Transport.CallAsync(Operations.CreateRoute, "Routes.CreateAsync", [projectId], default, body, options, cancellationToken);

    /// <summary>Retrieves a route.</summary>
    public Task<RouteData> RetrieveAsync(string routeId, GetRouteQuery? query = null, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => Transport.CallAsync(Operations.GetRoute, "Routes.RetrieveAsync", [routeId], query, default, options, cancellationToken);

    /// <summary>
    /// Updates a route. Fields left unset are not sent. <c>InboundQuarantineMalware</c> and <c>InboundUnmatchedAction</c>
    /// only apply to inbound routes.
    /// </summary>
    public Task<RouteMutationResponse> UpdateAsync(string routeId, UpdateRouteData body, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => Transport.CallAsync(Operations.UpdateRoute, "Routes.UpdateAsync", [routeId], default, body, options, cancellationToken);

    /// <summary>Deletes a route.</summary>
    public Task<MessageResponse> DeleteAsync(string routeId, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => Transport.CallAsync(Operations.DeleteRoute, "Routes.DeleteAsync", [routeId], default, default, options, cancellationToken);

    /// <summary>Checks the DNS of the route's inbound domain.</summary>
    public Task<InboundDomainVerificationResponse> VerifyInboundDomainAsync(string routeId, RequestOptions? options = null, CancellationToken cancellationToken = default)
        => Transport.CallAsync(Operations.VerifyRouteInboundDomain, "Routes.VerifyInboundDomainAsync", [routeId], default, default, options, cancellationToken);
}

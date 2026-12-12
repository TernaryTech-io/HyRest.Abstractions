namespace HyRest
{
    /// <summary>Signs in to Hyland Identity Server and supplies access tokens for API requests.</summary>
    public interface IHylandAuthClient
    {
        /// <summary>The last token obtained, if any.</summary>
        IAuthenticationToken? AuthToken { get; }

        /// <summary>Whether there is a token that is not about to expire.</summary>
        bool IsAuthenticated { get; }

        /// <summary>Whether a new token is needed.</summary>
        bool IsExpired { get; }

        /// <summary>The identity the client authenticates as, used to tell users' cached data apart.</summary>
        UserInfo? UserInfo { get; }

        /// <summary>Returns a valid access token, signing in first if necessary.</summary>
        Task<string> GetAccessTokenAsync(CancellationToken token = default);

        /// <summary>Returns a valid access token, signing in first if necessary.</summary>
        string GetAccessToken();

        /// <summary>Signs in and stores the new token.</summary>
        Task<IAuthenticationToken> AuthenticateAsync();
    }
}

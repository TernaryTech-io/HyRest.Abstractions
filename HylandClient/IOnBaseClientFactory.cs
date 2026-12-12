using System.Net;

namespace HyRest;
/// <summary>Creates the clients for the OnBase REST API server.</summary>
public interface IOnBaseClientFactory : IHylandClientFactory
{
    /// <summary>The API server client, which carries the OnBase session cookie.</summary>
    new IOnBaseApiClient ApiClient  { get; }
    IHylandApiClient IHylandClientFactory.ApiClient => ApiClient;
}
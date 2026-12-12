using Refit;

namespace HyRest.API;

public partial interface IOnBaseAdministrationAPI : IHylandRestAPI
{               
    /// <summary>Performs a healthcheck for the REST APIs</summary>
    /// <returns>The response; it succeeds when the Administration API is reachable and healthy.</returns>
    /// <exception cref="ApiException">Thrown when the request returns a non-success status code.</exception>
    [Get("/onbase/administration/healthcheck")]
    Task<IApiResponse> Healthcheck();
}


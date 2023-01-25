namespace BuddyBackendApi.ApplicationServices.Interfaces;

public interface IOrganizationLogoUploadService
{
    /// <summary>
    /// Uploads an organization logo to a persistant storage
    /// </summary>
    /// <param name="organizationId">Organization Id</param>
    /// <param name="data">Data you want to upload</param>
    /// <param name="contentType">MIME content type</param>
    /// <returns></returns>
    Task UploadLogo(Guid organizationId, Stream data, string contentType);

    /// <summary>
    /// Retrieves the URL of the logo
    /// </summary>
    /// <param name="organizationId">Organization Id</param>
    /// <returns></returns>
    string? GetLogoUrl(Guid organizationId);
}

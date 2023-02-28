namespace BuddyBackendApi.ApplicationServices.Interfaces;

public interface IOrganizationLogoUploadService
{
    /// <summary>
    /// Uploads an organization logo to a persistant storage
    /// </summary>
    /// <param name="data">Data you want to upload</param>
    /// <param name="contentType">MIME content type</param>
    /// <returns>New logo id</returns>
    Task<Guid> UploadLogo(Stream data, string contentType);

    /// <summary>
    /// Deletes a logo from the persistent storage
    /// </summary>
    /// <param name="logoId">Logo id</param>
    /// <returns></returns>
    Task DeleteLogo(Guid logoId);

    /// <summary>
    /// Retrieves the URL of the logo
    /// </summary>
    /// <param name="logoId">Logo Id</param>
    /// <returns></returns>
    string? GetLogoUrl(Guid logoId);
}

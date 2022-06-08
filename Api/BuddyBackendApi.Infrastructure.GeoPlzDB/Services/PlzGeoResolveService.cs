using System.Globalization;
using System.Reflection;
using BuddyBackendApi.DomainModel;
using BuddyBackendApi.DomainServices.ApplicationServices;
using CsvHelper;
using CsvHelper.Configuration.Attributes;

namespace BuddyBackendApi.Infrastructure.GeoPlzDB.Services;

/// <summary>
/// A resolve service that resolves a postal code (PLZ) into geo coordinates
/// based on an embedded CSV file.
/// This file is taken from https://github.com/WZBSocialScienceCenter/plz_geocoord/blob/master/plz_geocoord.csv
/// </summary>
public class PlzGeoResolveService : IGeoResolveService
{
    private class PlzRecord
    {
        [Index(0)]
        public int Plz { get; set; }
        [Index(1)]
        public double Lat { get; set; }
        [Index(2)]
        public double Lng { get; set; }
    }

    private readonly IDictionary<int, (double, double)> _plzMapping;

    public PlzGeoResolveService()
    {
        // Read file from embedded resource to avoid any path issues
        using var stream = Assembly.GetExecutingAssembly()
            .GetManifestResourceStream("BuddyBackendApi.Infrastructure.GeoPlzDB.plz_geocoord.csv");
        using var reader = new StreamReader(stream!);
        using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);

        // Parse csv file into dictionary
        // This is pretty much unoptimized, but performs good enough for now.
        _plzMapping = new Dictionary<int, (double, double)>(
            csv.GetRecords<PlzRecord>().Select(record =>
                new KeyValuePair<int, (double, double)>(record.Plz, (record.Lat, record.Lng))));
    }

    /// <summary>
    /// Resolves a PLZ address into geo coordinates
    /// </summary>
    /// <param name="address">Postal code</param>
    /// <returns></returns>
    /// <exception cref="InvalidPostalAddressException">If the passed PLZ address was invalid in some way</exception>
    public Task<GeoPosition> ResolveAddress(string address)
    {
        try
        {
            var coords = _plzMapping[int.Parse(address)];
            return Task.FromResult(new GeoPosition(coords.Item1, coords.Item2));
        }
        catch (FormatException)
        {
            throw new InvalidPostalAddressException();
        }
        catch (KeyNotFoundException)
        {
            throw new InvalidPostalAddressException();
        }
    }
}

using ArtistHub.Web.Interfaces;
using ArtistHub.Web.Models;
using System.Text.Json;

public class JsonArtistRepository : IArtistStore
{
    //Internal variables
    private static readonly JsonSerializerOptions Options = new() { WriteIndented = true};
    private readonly SemaphoreSlim _lock = new SemaphoreSlim(1, 1);
    private readonly string _path;

    //Constructor
    public JsonArtistRepository(IConfiguration config)
    {
        _path = Path.GetFullPath(config["Storage:ArtistFile"] ?? "Data/artists.json");
    }



    //methods
    async Task<List<Artist>> IArtistStore.GetAllAsync()
    {
        await _lock.WaitAsync();
        try
        {
            return await ReadAsync();
        }
        finally  
        {
            _lock.Release(); 
        }
    }

    public async Task AddAsync(Artist artist)
    {
        await _lock.WaitAsync();
        try
        {
            var artists = await ReadAsync();
            artists.Add(artist);

            Directory.CreateDirectory(Path.GetDirectoryName(_path)!);
            await File.WriteAllTextAsync(_path + ".tmp", JsonSerializer.Serialize(artists, Options));
            File.Move(_path + ".tmp", _path, overwrite: true);
        }
        finally 
        {
            _lock.Release(); 
        }
    }

    private async Task<List<Artist>> ReadAsync()
    {
        if (!File.Exists(_path)) return [];

        var json = await File.ReadAllTextAsync(_path);
        return JsonSerializer.Deserialize<List<Artist>>(json) ?? [];
    }

    public async Task UpdateAsync(Artist artist)
    {
        await _lock.WaitAsync();
        try
        {
            var artists = await ReadAsync();
            var index = artists.FindIndex(a => a.ID == artist.ID);
            if (index < 0) return;

            artists[index] = artist;
            await WriteAsync(artists);
        }
        finally
        {
            _lock.Release();
        }
    }
     
    public async Task DeleteAsync(Guid guid)
    {
        await _lock.WaitAsync();
        try
        {
            var artists = await ReadAsync();
            artists.RemoveAll(a => a.ID == guid);
            await WriteAsync(artists);
        }
        finally
        {
            _lock.Release();
        }
    }

    //internal Methods
    private async Task WriteAsync(List<Artist> artists)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(_path)!);
        await File.WriteAllTextAsync(_path + ".tmp", JsonSerializer.Serialize(artists, Options));
        File.Move(_path + ".tmp", _path, overwrite: true);
    }
}
using GameStore.Data.AzureBlob;
using GameStore.WebApi.DTOs.Interfaces;
using Microsoft.Extensions.Caching.Memory;

namespace GameStore.WebApi.DTOs;

public class MappingService(
    IGameMapper gameMapper,
    IGenreMapper genreMapper,
    IPlatformMapper platformMapper,
    IPublisherMapper publisherMapper,
    ICommentMapper commentMapper,
    IBlobStorageService blobStorageService,
    IMemoryCache cache)
{
    public IGameMapper GameMapper { get; } = gameMapper;

    public IGenreMapper GenreMapper { get; } = genreMapper;

    public IPlatformMapper PlatformMapper { get; } = platformMapper;

    public IPublisherMapper PublisherMapper { get; } = publisherMapper;

    public ICommentMapper CommentMapper { get; } = commentMapper;

    public IBlobStorageService BlobStorageService { get; } = blobStorageService;

    public IMemoryCache Cache { get; } = cache;
}
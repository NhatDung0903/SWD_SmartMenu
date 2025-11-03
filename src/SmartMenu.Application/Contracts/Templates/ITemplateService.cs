using System;
using System.Threading;
using System.Threading.Tasks;
using SmartMenu.Domain.DomainModel.Templates;

namespace SmartMenu.Application.Contracts.Templates;

public interface ITemplateService
{
    Task<MenuTemplate> CreateTemplateAsync(string name, string layoutJson, string metadataJson, CancellationToken cancellationToken = default);
    Task<MenuTemplate> UpdateTemplateAsync(Guid templateId, string name, string layoutJson, string metadataJson, CancellationToken cancellationToken = default);
    Task ArchiveTemplateAsync(Guid templateId, CancellationToken cancellationToken = default);
    Task<TemplateInstance> CreateInstanceAsync(Guid templateId, string name, string dataJson, string version, TemplateInstanceState state, CancellationToken cancellationToken = default);
    Task<TemplateInstance> UpdateInstanceAsync(Guid instanceId, string name, string dataJson, string version, TemplateInstanceState state, CancellationToken cancellationToken = default);
    Task<TemplatePreviewModel> BuildPreviewAsync(Guid instanceId, CancellationToken cancellationToken = default);
}

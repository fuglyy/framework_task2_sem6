using Microsoft.Extensions.DependencyInjection;
using Pr2.ModulesAndDi.Core;
using Pr2.ModulesAndDi.Services;

namespace Pr2.ModulesAndDi.Modules;

public sealed class ListNotesModule : IAppModule
{
    public string Name => "List";

    public IReadOnlyCollection<string> Requires => new[] { "Core" };

    public void RegisterServices(IServiceCollection services)
    {
        services.AddSingleton<IAppAction, ListAction>();
    }

    public Task InitializeAsync(IServiceProvider sp, CancellationToken ct)
        => Task.CompletedTask;

    private sealed class ListAction : IAppAction
    {
        private readonly IStorage _storage;

        public ListAction(IStorage storage) => _storage = storage;

        public string Title => "Просмотр заметок";

        public Task ExecuteAsync(CancellationToken ct)
        {
            var notes = _storage.GetAll();

            Console.WriteLine("=== СПИСОК ЗАМЕТОК ===");

            foreach (var note in notes)
                Console.WriteLine(note);

            return Task.CompletedTask;
        }
    }
}
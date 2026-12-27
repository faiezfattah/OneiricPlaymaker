using UnityEngine;
using VContainer;
using VContainer.Unity;
using Yarn.Unity;
using Oneiric.Yarnball;
using Oneiric.Moment;
using Yarn;
using Oneiric.TheaterModule;

public class GameLifetimeScope : LifetimeScope {
    [SerializeField] DialogueRunner _dialogueRunner;
    [SerializeField] BackgroundManager _backgroundManager;
    [SerializeField] Canvas _canvas;
    protected override void Configure(IContainerBuilder b) {
        b.RegisterInstance(_canvas);

        var input = new InputSystem_Actions();
        input.Enable();
        b.RegisterInstance(input);

        b.RegisterEntryPoint<GameStartup>(Lifetime.Singleton)
            .WithParameter("First");
        b.RegisterEntryPoint<RegisterCommand>(Lifetime.Singleton);

        b.RegisterComponentInHierarchy<Camera>();
        b.Register<DialogueRunner>(c => c.Instantiate(_dialogueRunner), Lifetime.Scoped);
        
        b.RegisterComponentInHierarchy<YarnballRunner>();
        b.RegisterComponentInNewPrefab<BackgroundManager>(_backgroundManager, Lifetime.Scoped).UnderTransform(_canvas.transform);
        b.Register<LayoutManager>(Lifetime.Scoped);
        b.RegisterEntryPoint<DecorationManager>(Lifetime.Scoped);

        b.RegisterComponentInHierarchy<InterludeManager>();

        // b.Register<BackgroundAssetProvider>(Lifetime.Scoped);
        // b.Register<LayoutAssetProvider>(Lifetime.Scoped);

        b.Register<MomentPlayer>(Lifetime.Scoped);
    }
}

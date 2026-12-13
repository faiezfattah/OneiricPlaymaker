using UnityEngine;
using VContainer;
using VContainer.Unity;
using Yarn.Unity;
using Oneiric.Yarnball;
using Oneiric.Moment;

public class GameLifetimeScope : LifetimeScope
{
    [SerializeField] DialogueRunner _dialogueRunner;
    [SerializeField] BackgroundManager _backgroundManager;
    [SerializeField] Canvas _canvas;
    protected override void Configure(IContainerBuilder b)
    {
        b.RegisterInstance(_canvas);
        
        b.RegisterEntryPoint<GameStartup>(Lifetime.Singleton)
            .WithParameter("First");
        b.RegisterEntryPoint<RegisterCommand>(Lifetime.Singleton);

        b.RegisterComponentInHierarchy<Camera>();
        b.RegisterComponentInNewPrefab<DialogueRunner>(_dialogueRunner, Lifetime.Scoped);
        b.RegisterComponentInNewPrefab<BackgroundManager>(_backgroundManager, Lifetime.Scoped)
            .UnderTransform(_canvas.transform);

        b.Register<BackgroundAssetProvider>(Lifetime.Scoped);

        b.Register<MomentPlayer>(Lifetime.Scoped);
    }
}

using UnityEngine;
using VContainer;       
using VContainer.Unity; 

public class Scope : LifetimeScope
{
    [SerializeField] private Grid _grid;

    protected override void Configure(IContainerBuilder builder)
    {
        builder.Register<Matrix>(Lifetime.Singleton);
        builder.RegisterComponent(_grid);
        builder.RegisterEntryPoint<Controller>();
    }
}

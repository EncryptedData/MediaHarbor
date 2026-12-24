using Autofac;
using MediaHarbor.Models.Persistence;

namespace MediaHarbor;

public class MediaHarborModule : Module
{
    protected override void Load(ContainerBuilder builder)
    {
        builder.RegisterInstance(TimeProvider.System)
            .As<TimeProvider>()
            .SingleInstance();

        builder.RegisterModule<PersistenceModelsModule>();
        
        base.Load(builder);
    }
}
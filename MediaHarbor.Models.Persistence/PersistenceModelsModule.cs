using Autofac;
using MediaHarbor.Models.Persistence.Config;

namespace MediaHarbor.Models.Persistence;

public class PersistenceModelsModule : Module
{
    protected override void Load(ContainerBuilder builder)
    {
        builder.RegisterType<NullHarborUserEmailSender>()
            .AsImplementedInterfaces()
            .SingleInstance();
        
        base.Load(builder);
    }
}
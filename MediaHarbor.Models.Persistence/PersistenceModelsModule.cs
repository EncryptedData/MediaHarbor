using Autofac;
using MediaHarbor.Models.Persistence.Config;
using MediaHarbor.Models.Persistence.Repositories;

namespace MediaHarbor.Models.Persistence;

public class PersistenceModelsModule : Module
{
    protected override void Load(ContainerBuilder builder)
    {
        builder.RegisterType<NullHarborUserEmailSender>()
            .AsImplementedInterfaces()
            .SingleInstance();

        builder.RegisterType<UnitOfWork>()
            .AsImplementedInterfaces()
            .InstancePerRequest();
        
        base.Load(builder);
    }
}
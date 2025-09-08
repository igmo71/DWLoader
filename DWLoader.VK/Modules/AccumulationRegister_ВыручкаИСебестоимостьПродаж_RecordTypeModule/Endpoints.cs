namespace DWLoader.VK.Modules.AccumulationRegister_ВыручкаИСебестоимостьПродаж_RecordTypeModule
{
    internal static class Endpoints
    {
        public static IEndpointConventionBuilder MapAccumulationRegister_ВыручкаИСебестоимостьПродаж_RecordTypeModule(
            this IEndpointRouteBuilder builder)
        {
            var routeGroup = builder.MapGroup("/AccumulationRegister");

            return routeGroup;
        }
    }
}

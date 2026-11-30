using HotChocolate.Data.Filters;

namespace Web.GraphQL.Types.FilterTypes;

public class CustomIntOperationFilterType : IntOperationFilterInputType
{
    protected override void Configure(IFilterInputTypeDescriptor descriptor)
    {
        descriptor
            .AllowAnd(false)
            .AllowOr(false)
            .Operation(DefaultFilterOperations.In)
            .Type<IntType>()
            .Operation(DefaultFilterOperations.NotIn)
            .Type<IntType>()
            .Operation(DefaultFilterOperations.GreaterThan)
            .Type<IntType>()
            .Operation(DefaultFilterOperations.NotGreaterThan)
            .Type<IntType>()
            .Operation(DefaultFilterOperations.GreaterThanOrEquals)
            .Type<IntType>()
            .Operation(DefaultFilterOperations.NotGreaterThanOrEquals)
            .Type<IntType>()
            .Operation(DefaultFilterOperations.LowerThan)
            .Type<IntType>()
            .Operation(DefaultFilterOperations.NotLowerThan)
            .Type<IntType>()
            .Operation(DefaultFilterOperations.LowerThanOrEquals)
            .Type<IntType>()
            .Operation(DefaultFilterOperations.NotLowerThanOrEquals)
            .Type<IntType>()
            .Operation(DefaultFilterOperations.NotEquals)
            .Type<IntType>()
            .Operation(DefaultFilterOperations.Equals)
            .Type<IntType>();
    }
}
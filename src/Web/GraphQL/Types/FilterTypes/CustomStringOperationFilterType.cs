using HotChocolate.Data.Filters;

namespace Web.GraphQL.Types.FilterTypes;

public class CustomStringOperationFilterType : StringOperationFilterInputType
{
    protected override void Configure(IFilterInputTypeDescriptor descriptor)
    {
        descriptor
            .AllowAnd(false)
            .AllowOr(false)
            .Operation(DefaultFilterOperations.In)
            .Type<StringType>()
            .Operation(DefaultFilterOperations.NotIn)
            .Type<StringType>()
            .Operation(DefaultFilterOperations.GreaterThan)
            .Type<StringType>()
            .Operation(DefaultFilterOperations.NotGreaterThan)
            .Type<StringType>()
            .Operation(DefaultFilterOperations.GreaterThanOrEquals)
            .Type<StringType>()
            .Operation(DefaultFilterOperations.NotGreaterThanOrEquals)
            .Type<StringType>()
            .Operation(DefaultFilterOperations.LowerThan)
            .Type<StringType>()
            .Operation(DefaultFilterOperations.NotLowerThan)
            .Type<StringType>()
            .Operation(DefaultFilterOperations.LowerThanOrEquals)
            .Type<StringType>()
            .Operation(DefaultFilterOperations.NotLowerThanOrEquals)
            .Type<StringType>()
            .Operation(DefaultFilterOperations.NotEquals)
            .Type<StringType>()
            .Operation(DefaultFilterOperations.Equals)
            .Type<StringType>()
            .Operation(DefaultFilterOperations.Contains)
            .Type<StringType>()
            .Operation(DefaultFilterOperations.StartsWith)
            .Type<StringType>()
            .Operation(DefaultFilterOperations.EndsWith)
            .Type<StringType>()
            .Operation(DefaultFilterOperations.NotContains)
            .Type<StringType>();
    }
}
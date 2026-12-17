
using Microsoft.Data.SqlClient;

namespace SAFQA_BL.Exceptions;

public static class SqlExceptionMapper
{
    public static ApiException? Map(SqlException exception)
    {
        foreach (SqlError error in exception.Errors)
        {
            switch (error.Number)
            {
                // Duplicate key / unique constraint
                case 2601:
                case 2627:
                    return new ResourceConflictException("DUPLICATE_RESOURCE","A record with the same unique value already exists.");

                // Foreign key / check constraint
                case 547:
                    return new ResourceConflictException("RELATED_RESOURCE_CONFLICT","The operation conflicts with related records.");

                // Required database value
                case 515:
                    return new ValidationException("A required value is missing.");

                // String truncation
                case 2628:
                case 8152:
                    return new ValidationException("One or more values exceed the allowed length.");
            }
        }

        // Unknown errors must remain server errors.
        return null;
    }
}

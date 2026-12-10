using Microsoft.EntityFrameworkCore;

namespace UrbanFood.API.Shared.Infrastructure.Persistence.EFC.Configuration.Extensions;

/// <summary>
/// Provides database model naming conventions.
/// </summary>
/// <remarks>Author: Carlos Paredes u202321613.</remarks>
public static class ModelBuilderExtensions
{
    /// <summary>
    /// Applies plural table names and snake case
    /// to relational database objects.
    /// </summary>
    /// <param name="builder">The EF Core model builder.</param>
    public static void UseSnakeCaseNamingConvention(
        this ModelBuilder builder)
    {
        foreach (var entity in builder.Model.GetEntityTypes())
        {
            var tableName = entity.GetTableName();

            if (!string.IsNullOrEmpty(tableName))
            {
                entity.SetTableName(
                    tableName.ToPlural().ToSnakeCase());
            }

            foreach (var property in entity.GetProperties())
            {
                var columnName =
                    property.GetColumnName() ?? property.Name;

                property.SetColumnName(
                    columnName.ToSnakeCase());
            }
        }

        foreach (var entity in builder.Model.GetEntityTypes())
        {
            foreach (var key in entity.GetKeys())
            {
                var keyName = key.GetName();

                if (!string.IsNullOrEmpty(keyName))
                    key.SetName(keyName.ToSnakeCase());
            }

            foreach (var foreignKey in entity.GetForeignKeys())
            {
                var foreignKeyName =
                    foreignKey.GetConstraintName();

                if (!string.IsNullOrEmpty(foreignKeyName))
                {
                    foreignKey.SetConstraintName(
                        foreignKeyName.ToSnakeCase());
                }
            }

            foreach (var index in entity.GetIndexes())
            {
                var indexName = index.GetDatabaseName();

                if (!string.IsNullOrEmpty(indexName))
                    index.SetDatabaseName(
                        indexName.ToSnakeCase());
            }
        }
    }
}
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace FitnessApp.Api.Data;

public class UtcDateTimeConverter() : ValueConverter<DateTime, DateTime>(
    value => value.ToUniversalTime(),
    value => DateTime.SpecifyKind(value, DateTimeKind.Utc));

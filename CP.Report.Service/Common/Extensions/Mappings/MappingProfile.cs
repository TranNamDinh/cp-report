using CP.Report.Persistence;
using Newtonsoft.Json;
using System.Reflection;

namespace CP.Report.Service.Common.Extensions.Mappings
{
    /// <summary>
    /// Automatic mapper for mapping between entities and DTOs using reflection
    /// </summary>
    public static class EntityMapper
    {
        #region Generic Auto Mapper

        /// <summary>
        /// Automatically map source object to destination type by matching property names
        /// </summary>
        public static TDestination MapTo<TDestination>(this object source) where TDestination : new()
        {
            if (source == null) return default;

            var destination = new TDestination();
            MapProperties(source, destination);
            return destination;
        }

        /// <summary>
        /// Automatically map source object to existing destination object
        /// </summary>
        public static TDestination MapTo<TDestination>(this object source, TDestination destination)
        {
            if (source == null || destination == null) return destination;

            MapProperties(source, destination);
            return destination;
        }

        /// <summary>
        /// Core mapping logic using reflection
        /// </summary>
        private static void MapProperties(object source, object destination)
        {
            var sourceObjType = source.GetType();
            var destinationType = destination.GetType();

            var sourceProperties = sourceObjType.GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .Where(p => p.CanRead)
                .ToDictionary(p => p.Name, StringComparer.OrdinalIgnoreCase);

            var destinationProperties = destinationType.GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .Where(p => p.CanWrite);

            foreach (var destProp in destinationProperties)
            {
                if (sourceProperties.TryGetValue(destProp.Name, out var sourceProp))
                {
                    try
                    {
                        var sourceValue = sourceProp.GetValue(source);

                        // Handle nullable types
                        if (sourceValue != null || Nullable.GetUnderlyingType(destProp.PropertyType) != null)
                        {
                            var destType = Nullable.GetUnderlyingType(destProp.PropertyType) ?? destProp.PropertyType;
                            var srcType = Nullable.GetUnderlyingType(sourceProp.PropertyType) ?? sourceProp.PropertyType;

                            // Direct assignment if types match
                            if (destType.IsAssignableFrom(srcType))
                            {
                                destProp.SetValue(destination, sourceValue);
                            }
                            // Try conversion for compatible types
                            else if (sourceValue != null && destType != srcType)
                            {
                                try
                                {
                                    var convertedValue = Convert.ChangeType(sourceValue, destType);
                                    destProp.SetValue(destination, convertedValue);
                                }
                                catch
                                {
                                    // Skip if conversion fails
                                }
                            }
                        }
                    }
                    catch
                    {
                        // Skip properties that can't be mapped
                    }
                }
            }
        }

        #endregion

        #region List Mappings

        /// <summary>
        /// Map list of entities to list of DTOs
        /// </summary>
        public static List<TDestination> MapToList<TSource, TDestination>(this IEnumerable<TSource> sources)
            where TDestination : new()
        {
            if (sources == null) return new List<TDestination>();
            return sources.Select(s => s.MapTo<TDestination>()).ToList();
        }

        /// <summary>
        /// Map list with custom mapper function
        /// </summary>
        public static List<TDestination> MapToList<TSource, TDestination>(this IEnumerable<TSource> sources, Func<TSource, TDestination> mapper)
        {
            if (sources == null) return new List<TDestination>();
            return sources.Select(mapper).ToList();
        }

        #endregion


        #region Advanced Mapping Configuration

        /// <summary>
        /// Map with custom configuration action
        /// </summary>
        public static TDestination MapTo<TDestination>(this object source, Action<TDestination> configure) where TDestination : new()
        {
            var destination = source.MapTo<TDestination>();
            configure?.Invoke(destination);
            return destination;
        }

        /// <summary>
        /// Map with ignore properties
        /// </summary>
        public static TDestination MapTo<TDestination>(this object source, params string[] ignoreProperties) where TDestination : new()
        {
            if (source == null) return default;

            var destination = new TDestination();
            var sourceType = source.GetType();
            var destinationType = destination.GetType();

            var ignoreSet = new HashSet<string>(ignoreProperties, StringComparer.OrdinalIgnoreCase);

            var sourceProperties = sourceType.GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .Where(p => p.CanRead && !ignoreSet.Contains(p.Name))
                .ToDictionary(p => p.Name, StringComparer.OrdinalIgnoreCase);

            var destinationProperties = destinationType.GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .Where(p => p.CanWrite && !ignoreSet.Contains(p.Name));

            foreach (var destProp in destinationProperties)
            {
                if (sourceProperties.TryGetValue(destProp.Name, out var sourceProp))
                {
                    try
                    {
                        var sourceValue = sourceProp.GetValue(source);
                        if (sourceValue != null || Nullable.GetUnderlyingType(destProp.PropertyType) != null)
                        {
                            destProp.SetValue(destination, sourceValue);
                        }
                    }
                    catch
                    {
                        // Skip problematic properties
                    }
                }
            }

            return destination;
        }

        #endregion
    }
}

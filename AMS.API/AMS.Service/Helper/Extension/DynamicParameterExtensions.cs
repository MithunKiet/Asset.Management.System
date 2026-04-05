using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Service.Helper.Extension
{
    public static class DynamicParameterExtensions
    {


        public static void RemoveUnused(this DynamicParameters parameters, IEnumerable<string> names)
        {
            if (parameters == null || names == null)
                return;

            try
            {
                // 🔹 Try to access Dapper's internal dictionary (handles all known versions)
                var fieldInfo =
                    typeof(DynamicParameters).GetField("parameters", BindingFlags.NonPublic | BindingFlags.Instance)
                    ?? typeof(DynamicParameters).GetField("_parameters", BindingFlags.NonPublic | BindingFlags.Instance)
                    ?? typeof(DynamicParameters).GetField("parametersLookup", BindingFlags.NonPublic | BindingFlags.Instance);

                if (fieldInfo == null)
                    return;

                var dict = fieldInfo.GetValue(parameters) as IDictionary<string, object>;
                if (dict == null)
                    return;

                foreach (var name in names)
                {
                    if (dict.ContainsKey(name))
                        dict.Remove(name);
                }
            }
            catch
            {
                // fails silently if Dapper changes internal structure in future versions
            }
        }
        public static DynamicParameters RemoveParams(this DynamicParameters source, params string[] keysToRemove)
        {
            var result = new DynamicParameters();

            // Use a HashSet for efficient and case-insensitive lookup
            var keysToRemoveSet = new HashSet<string>(keysToRemove, StringComparer.OrdinalIgnoreCase);

            foreach (var name in source.ParameterNames)
            {
                // Check if the current parameter name is NOT in the set of keys to remove
                if (!keysToRemoveSet.Contains(name))
                {
                    // *** FIX: Copy the parameter with ALL its metadata (DbType, Direction, Size, etc.) ***
                    // This is necessary to prevent the "key '_dbtype' was not present" error.
                    // The line inside your corrected RemoveParams method's loop:
                    result.Add(
                        name,
                        source.Get<object>(name),
                        source.Get<DbType?>(name + "_dbtype"),         // Correctly retrieves and copies DbType metadata
                        source.Get<ParameterDirection?>(name + "_direction"), // Correctly retrieves and copies Direction metadata
                        source.Get<int?>(name + "_size"),
                        source.Get<byte?>(name + "_precision"),
                        source.Get<byte?>(name + "_scale")
                    );
                }
            }
            return result;
        }
        public static DynamicParameters RemoveParams1(this DynamicParameters source, params string[] keysToRemove)
        {
            var result = new DynamicParameters();
            foreach (var name in source.ParameterNames)
            {
                if (!keysToRemove.Contains(name))
                    result.Add(name, source.Get<dynamic>(name));
            }
            return result;
        }

     }

}


using System;
#if NET10_0_OR_GREATER
using System.Collections.Frozen;
#endif
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security;

namespace EasyRegistry
{
#pragma warning disable CA1416 // Проверка совместимости платформы
#if NET10_0_OR_GREATER
#nullable enable
#endif

    /// <summary>
    /// Base registry entity (can be key or value)
    /// </summary>
    public abstract class RegistryEntity : IEquatable<RegistryEntity>
    {

#if NET10_0_OR_GREATER
        public string? Name { get; }
#else
        public string Name { get; }
#endif
        public string Path { get; }
        private string _fullPath;
        public string FullPath => _fullPath is null
            ? (_fullPath = Name is null ? Path : $"{Path}\\{Name}")
            : _fullPath;
#if NET10_0_OR_GREATER
        public RegistryKey? Parent =>
          Name is null
              ? null
              : RegistryKey.FromPath(Path);
#else
        public RegistryKey Parent =>
           Name is null
               ? null
               : RegistryKey.FromPath(Path);
#endif
        public bool IsRoot => Parent is null;

#if NET10_0_OR_GREATER
        internal RegistryEntity(string? name, string path)
#else
        internal RegistryEntity(string name, string path)
#endif
        {
            this.Name = name;
            this.Path = RegistryHelper.NormalizePath(path);
        }

        public override string ToString() => FullPath;

#if NET10_0_OR_GREATER
        public bool Equals(RegistryEntity? other) => other is not null && other.FullPath == this.FullPath;
#else
        public bool Equals(RegistryEntity other) => other != null && other.FullPath.ToUpperInvariant() == this.FullPath.ToUpperInvariant();
#endif

#if NET10_0_OR_GREATER
        public override bool Equals(object? obj) => obj is RegistryEntity other && Equals(other);
#else
        public override bool Equals(object obj) => obj is RegistryEntity other && Equals(other);
#endif

        public override int GetHashCode() => this.FullPath.ToUpperInvariant().GetHashCode();
    }

    /// <summary>
    /// Registry value
    /// </summary>
    public class RegistryValue : RegistryEntity
    {
#if NET10_0_OR_GREATER
        public object? Value { get; }
#else
        public object Value { get; }
#endif

        public RegistryValueType ValueType { get; }

#if NET10_0_OR_GREATER
        internal RegistryValue(string name, string path, object? value, RegistryValueType valueType) : base(name, path)
#else
        internal RegistryValue(string name, string path, object value, RegistryValueType valueType) : base(name, path)
#endif
        {
            this.Value = value;
            ValueType = valueType;
        }

        public RegistryValue SetValue(object value) => RegistryHelper.SetValue(this, value);

#if NET10_0_OR_GREATER
        public string? ReadAsString() => this.Value?.ToString();
#else
        public string ReadAsString() => this.Value?.ToString();
#endif

#if NET10_0_OR_GREATER
        public int? ReadAsInt32() => this.Value is null ? null : (int)this.Value;
#else
        public Nullable<int> ReadAsInt32() => this.Value == null ? null : (int?)this.Value;
#endif

        public override string ToString()
        {
            if (this.Value is null) return $"{this.ValueType} {this.FullPath} = null";
            return $"{this.ValueType} {this.FullPath} = {this.Value}";
        }
    }

    /// <summary>
    /// Registry key
    /// </summary>
    public class RegistryKey : RegistryEntity
    {
#if NET10_0_OR_GREATER
        internal RegistryKey(string? name, string path) : base(name, path)
#else
        internal RegistryKey(string name, string path) : base(name, path)
#endif
        {
        }

        public RegistryKey CreateSubKey(string name) => RegistryHelper.CreateSubKey(this, name);

        public IEnumerable<RegistryEntity> GetEntities() => RegistryHelper.GetEntities(this.FullPath);
        public IEnumerable<RegistryEntity> GetEntitiesRecursive() => RegistryHelper.GetEntitiesRecursive(this.FullPath);
        public IEnumerable<RegistryKey> GetSubKeys() => RegistryHelper.GetKeys(this.FullPath);
        public IEnumerable<RegistryKey> GetSubKeys(Func<string, bool> filter) => RegistryHelper.GetKeys(this.FullPath, filter);
        public IEnumerable<RegistryValue> GetValues() => RegistryHelper.GetValues(this.FullPath);
        public IEnumerable<RegistryValue> GetValues(Func<string, bool> filter) => RegistryHelper.GetValues(this.FullPath, filter);
        public IEnumerable<RegistryValue> GetValuesOfType(RegistryValueType valueType) => RegistryHelper.GetValuesOfType(this.FullPath, valueType);

        public static RegistryKey FromPath(string fullPath)
        {
            int lastSeparatorIndex = fullPath.LastIndexOf('\\');
            if (lastSeparatorIndex == -1) return new RegistryKey(null, fullPath);
#if NET10_0_OR_GREATER
            return new RegistryKey(fullPath[(lastSeparatorIndex+1)..], fullPath[..lastSeparatorIndex]);
#else
            return new RegistryKey(fullPath.Slice(lastSeparatorIndex + 1), fullPath.Slice(0, lastSeparatorIndex));
#endif
        }

        public static RegistryKey Combine(RegistryKey key, params string[] subKey)
        {
#if NET10_0_OR_GREATER
            ArgumentOutOfRangeException.ThrowIfLessThan(subKey.Length, 1);
#else
            _ArgumentOutOfRangeException.ThrowIfLessThan(subKey.Length, 1);
#endif

            if (subKey.Length == 1) return new RegistryKey(subKey[0], key.FullPath);

#if NET10_0_OR_GREATER
            var path = RegistryHelper.NormalizePath($"{key.FullPath}\\{string.Join('\\', subKey[..^1])}");
            return new RegistryKey(subKey[^1], path);
#else
            var path = RegistryHelper.NormalizePath($"{key.FullPath}\\{string.Join("\\", subKey.Take(subKey.Length - 1).ToArray())}");
            return new RegistryKey(subKey[subKey.Length - 1], path);
#endif
        }

        public static RegistryKey Combine(params string[] subKey)
        {
#if NET10_0_OR_GREATER
            ArgumentOutOfRangeException.ThrowIfLessThan(subKey.Length, 1);
#else
            _ArgumentOutOfRangeException.ThrowIfLessThan(subKey.Length, 1);
#endif

            if (subKey.Length == 1) return new RegistryKey(null, subKey[0]);

#if NET10_0_OR_GREATER
            var path = RegistryHelper.NormalizePath(string.Join('\\', subKey[..^1]));
            return new RegistryKey(subKey[^1], path);
#else
            var path = RegistryHelper.NormalizePath(string.Join("\\", subKey.Take(subKey.Length - 1).ToArray()));
            return new RegistryKey(subKey[subKey.Length - 1], path);
#endif
        }

        public override string ToString() => this.FullPath;
    }

    internal static class RegistryHelper
    {
#if NET10_0_OR_GREATER
        private static readonly FrozenDictionary<string, string> Aliases =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["HKEY_CURRENT_USER"] = "HKEY_CURRENT_USER",
                ["CURRENTUSER"] = "HKEY_CURRENT_USER",
                ["HKCU"] = "HKEY_CURRENT_USER",
                ["HKEY_LOCAL_MACHINE"] = "HKEY_LOCAL_MACHINE",
                ["LOCALMACHINE"] = "HKEY_LOCAL_MACHINE",
                ["HKLM"] = "HKEY_LOCAL_MACHINE",
                ["HKEY_USERS"] = "HKEY_USERS",
                ["HKU"] = "HKEY_USERS",
                ["HKEY_CLASSES_ROOT"] = "HKEY_CLASSES_ROOT",
                ["HKCR"] = "HKEY_CLASSES_ROOT",
                ["HKEY_CURRENT_CONFIG"] = "HKEY_CURRENT_CONFIG",
                ["HKCC"] = "HKEY_CURRENT_CONFIG",
            }.ToFrozenDictionary(StringComparer.OrdinalIgnoreCase);
#else
private static readonly Dictionary<string, string> Aliases =
    new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
    {
        ["HKEY_CURRENT_USER"] = "HKEY_CURRENT_USER",
        ["CURRENTUSER"] = "HKEY_CURRENT_USER",
        ["HKCU"] = "HKEY_CURRENT_USER",
        ["HKEY_LOCAL_MACHINE"] = "HKEY_LOCAL_MACHINE",
        ["LOCALMACHINE"] = "HKEY_LOCAL_MACHINE",
        ["HKLM"] = "HKEY_LOCAL_MACHINE",
        ["HKEY_USERS"] = "HKEY_USERS",
        ["HKU"] = "HKEY_USERS",
        ["HKEY_CLASSES_ROOT"] = "HKEY_CLASSES_ROOT",
        ["HKCR"] = "HKEY_CLASSES_ROOT",
        ["HKEY_CURRENT_CONFIG"] = "HKEY_CURRENT_CONFIG",
        ["HKCC"] = "HKEY_CURRENT_CONFIG",
    };
#endif

        internal static string NormalizePath(string path)
        {
#if NET10_0_OR_GREATER
            var parts = path.Split('\\', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
#else
            var parts = path.Split('\\').Where(x => !string.IsNullOrEmpty(x)).ToArray();
#endif
            if (parts.Length == 0)
                throw new ArgumentException("Путь пуст", nameof(path));

            if (!Aliases.TryGetValue(parts[0], out var canonicalRoot))
                throw new NotImplementedException(parts[0]);

            parts[0] = canonicalRoot;
            return string.Join("\\", parts);
        }

        public static IEnumerable<RegistryEntity> GetEntitiesRecursive(string key)
        {
#if NET10_0_OR_GREATER
            ArgumentException.ThrowIfNullOrEmpty(key);
#else
            _ArgumentException.ThrowIfNullOrEmpty(key);
#endif

            foreach (RegistryEntity entity in GetEntities(key))
            {
                yield return entity;

                if (entity is RegistryKey)
                {
                    foreach (RegistryEntity child in GetEntitiesRecursive(entity.FullPath))
                    {
                        yield return child;
                    }
                }
            }
        }

        public static IEnumerable<RegistryEntity> GetEntities(string key)
        {
#if NET10_0_OR_GREATER
            ArgumentException.ThrowIfNullOrEmpty(key);
#else
            _ArgumentException.ThrowIfNullOrEmpty(key);
#endif

            using (var reg = GetRegistryKey(key))
            {

                if (reg is null) yield break;

                foreach (string subKey in reg.GetSubKeyNames())
                {
                    yield return new RegistryKey(subKey, key);
                }
                foreach (string valueName in reg.GetValueNames())
                {
                    yield return new RegistryValue(valueName, key, reg.GetValue(valueName),
                        Kind2Type(reg.GetValueKind(valueName)));
                }
            }
        }

        public static IEnumerable<RegistryKey> GetKeys(string key)
        {
#if NET10_0_OR_GREATER
            ArgumentException.ThrowIfNullOrEmpty(key);
#else
            _ArgumentException.ThrowIfNullOrEmpty(key);
#endif

            using (var reg = GetRegistryKey(key))
            {
                if (reg is null) yield break;

                foreach (string subKey in reg.GetSubKeyNames())
                {
                    yield return new RegistryKey(subKey, key);
                }
            }
        }

        public static IEnumerable<RegistryKey> GetKeys(string key, Func<string, bool> filter)
        {
#if NET10_0_OR_GREATER
            ArgumentException.ThrowIfNullOrEmpty(key);
#else
            _ArgumentException.ThrowIfNullOrEmpty(key);
#endif

            using (var reg = GetRegistryKey(key))
            {
                if (reg is null) yield break;

                foreach (string subKey in reg.GetSubKeyNames())
                {
                    if (!filter(subKey)) continue;
                    yield return new RegistryKey(subKey, key);
                }
            }
        }

        public static IEnumerable<RegistryValue> GetValues(string key)
        {
#if NET10_0_OR_GREATER
            ArgumentException.ThrowIfNullOrEmpty(key);
#else
            _ArgumentException.ThrowIfNullOrEmpty(key);
#endif

            using (var reg = GetRegistryKey(key))
            {
                if (reg is null) yield break;

                foreach (string valueName in reg.GetValueNames())
                {
                    yield return new RegistryValue(valueName, key, reg.GetValue(valueName),
                        Kind2Type(reg.GetValueKind(valueName)));
                }
            }
        }

        public static IEnumerable<RegistryValue> GetValues(string key, Func<string, bool> filter)
        {
#if NET10_0_OR_GREATER
            ArgumentException.ThrowIfNullOrEmpty(key);
#else
            _ArgumentException.ThrowIfNullOrEmpty(key);
#endif

            using (var reg = GetRegistryKey(key))
            {
                if (reg is null) yield break;

                foreach (string valueName in reg.GetValueNames())
                {
                    if (!filter(valueName)) continue;
                    yield return new RegistryValue(valueName, key, reg.GetValue(valueName),
                        Kind2Type(reg.GetValueKind(valueName)));
                }
            }
        }

        public static IEnumerable<RegistryValue> GetValuesOfType(string key, RegistryValueType valueType)
        {
#if NET10_0_OR_GREATER
            ArgumentException.ThrowIfNullOrEmpty(key);
#else
            _ArgumentException.ThrowIfNullOrEmpty(key);
#endif

            using (var reg = GetRegistryKey(key))
            {
                if (reg is null) yield break;

                foreach (string valueName in reg.GetValueNames())
                {
                    var vType = Kind2Type(reg.GetValueKind(valueName));
                    if (vType != valueType) continue;
                    yield return new RegistryValue(valueName, key, reg.GetValue(valueName), vType);
                }
            }
        }

        public static RegistryValue SetValue(RegistryValue regValue, object value)
        {
            using (var reg = GetRegistryKey(regValue.Path, true))
            {
                if (reg is null) throw new InvalidOperationException();

                reg.SetValue(regValue.Name, value, Type2Kind(regValue.ValueType));

                return new RegistryValue(regValue.Name, regValue.Path, value, regValue.ValueType);
            }
        }

        public static RegistryKey CreateSubKey(RegistryKey regValue, string name)
        {
            using (var reg = GetRegistryKey(regValue.FullPath, true))
            {
                if (reg is null) throw new InvalidOperationException();

                if (reg.CreateSubKey(name) is null) throw new InvalidOperationException();

                return new RegistryKey(name, regValue.FullPath);
            }
        }

#if NET10_0_OR_GREATER
        private static Microsoft.Win32.RegistryKey? GetRegistryKey(string key, bool writable = false)
#else
        private static Microsoft.Win32.RegistryKey GetRegistryKey(string key, bool writable = false)
#endif
        {
            int firstSeparatorIndex = key.IndexOf('\\');

            if (firstSeparatorIndex == -1) return Path2Root(key);

            try
            {
#if NET10_0_OR_GREATER
                string firstPart = key[..firstSeparatorIndex];
                string otherPath = key[(firstSeparatorIndex + 1)..];
#else
                string firstPart = key.Slice(0, firstSeparatorIndex);
                string otherPath = key.Slice(firstSeparatorIndex + 1);
#endif
                return Path2Root(firstPart).OpenSubKey(otherPath, writable);
            }
            catch (SecurityException)
            {
                return null;
            }
            catch (UnauthorizedAccessException)
            {
                return null;
            }
        }

        public static Microsoft.Win32.RegistryKey Path2Root(string path)
        {
#if NET10_0_OR_GREATER
            return path switch
            {
                "HKEY_CURRENT_USER" or "CurrentUser" or "HKCU" => Microsoft.Win32.Registry.CurrentUser,
                "HKEY_LOCAL_MACHINE" or "LocalMachine" or "HKLM" => Microsoft.Win32.Registry.LocalMachine,
                "HKEY_USERS" or "HKU" => Microsoft.Win32.Registry.Users,
                "HKEY_CLASSES_ROOT" or "HKCR" => Microsoft.Win32.Registry.ClassesRoot,
                "HKEY_CURRENT_CONFIG" or "HKCC" => Microsoft.Win32.Registry.CurrentConfig,
                _ => throw new NotImplementedException(path)
            };
#else
                if (Ops.Or(path, "HKEY_CURRENT_USER", "CurrentUser", "HKCU")) return Microsoft.Win32.Registry.CurrentUser;
                else if (Ops.Or(path, "HKEY_LOCAL_MACHINE", "LocalMachine", "HKLM")) return Microsoft.Win32.Registry.LocalMachine;
                else if (Ops.Or(path, "HKEY_USERS", "HKU")) return Microsoft.Win32.Registry.Users;
                else if (Ops.Or(path, "HKEY_CLASSES_ROOT", "HKCR")) return Microsoft.Win32.Registry.ClassesRoot;
                else if (Ops.Or(path, "HKEY_CURRENT_CONFIG", "HKCC")) return Microsoft.Win32.Registry.CurrentConfig;
                else throw new NotImplementedException(path);
#endif
        }

        private static RegistryValueType Kind2Type(Microsoft.Win32.RegistryValueKind registryValueKind)
        {
#if NET10_0_OR_GREATER
            return registryValueKind switch
            {
                Microsoft.Win32.RegistryValueKind.None         => RegistryValueType.None,
                Microsoft.Win32.RegistryValueKind.Unknown      => RegistryValueType.Unknown,
                Microsoft.Win32.RegistryValueKind.String       => RegistryValueType.String,
                Microsoft.Win32.RegistryValueKind.ExpandString => RegistryValueType.ExpandString,
                Microsoft.Win32.RegistryValueKind.Binary       => RegistryValueType.Bytes,
                Microsoft.Win32.RegistryValueKind.DWord        => RegistryValueType.Int32,
                Microsoft.Win32.RegistryValueKind.MultiString  => RegistryValueType.StringArray,
                Microsoft.Win32.RegistryValueKind.QWord        => RegistryValueType.Int64,
                _ => throw new NotImplementedException()
            };
#else
            switch (registryValueKind)
            {
                case Microsoft.Win32.RegistryValueKind.String:
                    return RegistryValueType.String;
                case Microsoft.Win32.RegistryValueKind.ExpandString:
                    return RegistryValueType.ExpandString;
                case Microsoft.Win32.RegistryValueKind.Binary:
                    return RegistryValueType.Bytes;
                case Microsoft.Win32.RegistryValueKind.DWord:
                    return RegistryValueType.Int32;
                case Microsoft.Win32.RegistryValueKind.MultiString:
                    return RegistryValueType.StringArray;
                case Microsoft.Win32.RegistryValueKind.QWord:
                    return RegistryValueType.Int64;
                case Microsoft.Win32.RegistryValueKind.Unknown:
                    return RegistryValueType.Unknown;
                case Microsoft.Win32.RegistryValueKind.None:
                    return RegistryValueType.None;
                default:
                    throw new NotImplementedException();
            }
#endif
        }

        private static Microsoft.Win32.RegistryValueKind Type2Kind(RegistryValueType registryValueKind)
        {
#if NET10_0_OR_GREATER
            return registryValueKind switch
            {
                RegistryValueType.None         => Microsoft.Win32.RegistryValueKind.None,
                RegistryValueType.Unknown      => Microsoft.Win32.RegistryValueKind.Unknown,
                RegistryValueType.String       => Microsoft.Win32.RegistryValueKind.String,
                RegistryValueType.ExpandString => Microsoft.Win32.RegistryValueKind.ExpandString,
                RegistryValueType.Bytes        => Microsoft.Win32.RegistryValueKind.Binary,
                RegistryValueType.Int32        => Microsoft.Win32.RegistryValueKind.DWord,
                RegistryValueType.StringArray  => Microsoft.Win32.RegistryValueKind.MultiString,
                RegistryValueType.Int64        => Microsoft.Win32.RegistryValueKind.QWord,
                _ => throw new NotImplementedException()
            };   
#else
            switch (registryValueKind)
            {
                case RegistryValueType.None:
                    return Microsoft.Win32.RegistryValueKind.None;
                case RegistryValueType.Unknown:
                    return Microsoft.Win32.RegistryValueKind.Unknown;
                case RegistryValueType.String:
                    return Microsoft.Win32.RegistryValueKind.String;
                case RegistryValueType.ExpandString:
                    return Microsoft.Win32.RegistryValueKind.ExpandString;
                case RegistryValueType.StringArray:
                    return Microsoft.Win32.RegistryValueKind.MultiString;
                case RegistryValueType.Bytes:
                    return Microsoft.Win32.RegistryValueKind.Binary;
                case RegistryValueType.Int32:
                    return Microsoft.Win32.RegistryValueKind.DWord;
                case RegistryValueType.Int64:
                    return Microsoft.Win32.RegistryValueKind.QWord;
                default:
                    throw new NotImplementedException();
            }
#endif
        }
    }

    public enum RegistryValueType : byte
    {
        None,
        Unknown,
        String,
        ExpandString,
        StringArray,
        Bytes,
        Int32,
        Int64
    }

#if NET48
    internal static class Ops
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool Or(string s, string a, string b) => s == a || s == b;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool Or(string s, string a, string b, string c) => s == a || s == b || s == c;
    }

    internal static class StringEx48
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static char FromEnd(this string s, int index)
        {
            return s[s.Length - index];
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static string Slice(this string s, int start, int end)
        {
            return s.Substring(start, end - start);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static string Slice(this string s, int start)
        {
            return s.Substring(start);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static string SliceFromEnd(this string s, int end)
        {
            return s.Substring(0, end);
        }
    }

    internal static class _ArgumentException 
    {
         public static void ThrowIfNullOrEmpty(string arg)
         {
            if (string.IsNullOrEmpty(arg)) throw new ArgumentNullException(nameof(arg));
         }
    }

    internal static class _ArgumentOutOfRangeException
    {
        public static void ThrowIfLessThan(int arg, int i)
        {
            if (arg < i) throw new ArgumentOutOfRangeException(nameof(arg));
        }
    }
#endif


#pragma warning restore CA1416 // Проверка совместимости платформы
}
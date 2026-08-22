using System;
using System.Reflection;
using UnityEngine;

namespace GuardLighthouse.Phase1
{
    public static class Phase1EconomyBridge
    {
        private static readonly string[] GoldMemberNames = { "Gold", "CurrentGold", "gold", "currentGold", "playerGold" };
        private static readonly string[] GoldMethodNames = { "GetGold", "GetCurrentGold" };
        private static readonly string[] SpendMethodNames = { "TrySpendGold", "SpendGold", "TryBuy", "RemoveGold" };
        private static readonly string[] AddMethodNames = { "AddGold", "GainGold" };

        public static int CurrentGold
        {
            get
            {
                object manager = GetLegacyGameManager();
                int gold;
                if (manager != null)
                {
                    if (TryReadInt(manager, GoldMemberNames, out gold))
                    {
                        return gold;
                    }

                    if (TryReadIntFromMethod(manager, GoldMethodNames, out gold))
                    {
                        return gold;
                    }
                }

                return Phase1TestEconomy.Instance == null ? 0 : Phase1TestEconomy.Instance.CurrentGold;
            }
        }

        public static bool TrySpend(int amount)
        {
            amount = Mathf.Max(0, amount);
            object manager = GetLegacyGameManager();
            if (manager != null)
            {
                MethodInfo method = FindIntMethod(manager.GetType(), SpendMethodNames);
                if (method != null)
                {
                    if (method.ReturnType == typeof(bool))
                    {
                        return (bool)method.Invoke(manager, new object[] { amount });
                    }

                    int current;
                    if (TryReadInt(manager, GoldMemberNames, out current) && current < amount)
                    {
                        return false;
                    }

                    method.Invoke(manager, new object[] { amount });
                    return true;
                }

                if (TryChangeGoldMember(manager, -amount, true))
                {
                    return true;
                }
            }

            return Phase1TestEconomy.Instance != null && Phase1TestEconomy.Instance.TrySpendGold(amount);
        }

        public static void Add(int amount)
        {
            amount = Mathf.Max(0, amount);
            object manager = GetLegacyGameManager();
            if (manager != null)
            {
                MethodInfo method = FindIntMethod(manager.GetType(), AddMethodNames);
                if (method != null)
                {
                    method.Invoke(manager, new object[] { amount });
                    return;
                }

                if (TryChangeGoldMember(manager, amount, false))
                {
                    return;
                }
            }

            if (Phase1TestEconomy.Instance != null)
            {
                Phase1TestEconomy.Instance.AddGold(amount);
            }
        }

        private static object GetLegacyGameManager()
        {
            Type managerType = FindTypeByName("GameManager");
            if (managerType == null)
            {
                return null;
            }

            const BindingFlags staticFlags = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static;
            PropertyInfo instanceProperty = managerType.GetProperty("Instance", staticFlags);
            if (instanceProperty != null)
            {
                object value = instanceProperty.GetValue(null, null);
                if (value != null)
                {
                    return value;
                }
            }

            FieldInfo instanceField = managerType.GetField("Instance", staticFlags);
            if (instanceField != null)
            {
                object value = instanceField.GetValue(null);
                if (value != null)
                {
                    return value;
                }
            }

            return UnityEngine.Object.FindObjectOfType(managerType);
        }

        private static Type FindTypeByName(string shortName)
        {
            Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
            for (int i = 0; i < assemblies.Length; i++)
            {
                Type direct = assemblies[i].GetType(shortName);
                if (direct != null)
                {
                    return direct;
                }

                Type[] types;
                try
                {
                    types = assemblies[i].GetTypes();
                }
                catch (ReflectionTypeLoadException exception)
                {
                    types = exception.Types;
                }

                for (int j = 0; j < types.Length; j++)
                {
                    if (types[j] != null && types[j].Name == shortName)
                    {
                        return types[j];
                    }
                }
            }

            return null;
        }

        private static MethodInfo FindIntMethod(Type type, string[] names)
        {
            const BindingFlags flags = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance;
            for (int i = 0; i < names.Length; i++)
            {
                MethodInfo method = type.GetMethod(names[i], flags, null, new[] { typeof(int) }, null);
                if (method != null)
                {
                    return method;
                }
            }

            return null;
        }

        private static bool TryReadInt(object target, string[] names, out int result)
        {
            const BindingFlags flags = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance;
            Type type = target.GetType();
            for (int i = 0; i < names.Length; i++)
            {
                PropertyInfo property = type.GetProperty(names[i], flags);
                if (property != null && property.PropertyType == typeof(int) && property.CanRead)
                {
                    result = (int)property.GetValue(target, null);
                    return true;
                }

                FieldInfo field = type.GetField(names[i], flags);
                if (field != null && field.FieldType == typeof(int))
                {
                    result = (int)field.GetValue(target);
                    return true;
                }
            }

            result = 0;
            return false;
        }

        private static bool TryReadIntFromMethod(object target, string[] names, out int result)
        {
            const BindingFlags flags = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance;
            Type type = target.GetType();
            for (int i = 0; i < names.Length; i++)
            {
                MethodInfo method = type.GetMethod(names[i], flags, null, Type.EmptyTypes, null);
                if (method != null && method.ReturnType == typeof(int))
                {
                    result = (int)method.Invoke(target, null);
                    return true;
                }
            }

            result = 0;
            return false;
        }

        private static bool TryChangeGoldMember(object target, int delta, bool requireEnough)
        {
            const BindingFlags flags = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance;
            Type type = target.GetType();
            for (int i = 0; i < GoldMemberNames.Length; i++)
            {
                PropertyInfo property = type.GetProperty(GoldMemberNames[i], flags);
                if (property != null && property.PropertyType == typeof(int) && property.CanRead && property.CanWrite)
                {
                    int current = (int)property.GetValue(target, null);
                    if (requireEnough && current + delta < 0)
                    {
                        return false;
                    }
                    property.SetValue(target, current + delta, null);
                    return true;
                }

                FieldInfo field = type.GetField(GoldMemberNames[i], flags);
                if (field != null && field.FieldType == typeof(int))
                {
                    int current = (int)field.GetValue(target);
                    if (requireEnough && current + delta < 0)
                    {
                        return false;
                    }
                    field.SetValue(target, current + delta);
                    return true;
                }
            }

            return false;
        }
    }
}

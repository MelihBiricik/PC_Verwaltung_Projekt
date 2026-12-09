using System;
using System.Linq;
using System.Reflection;
using System.Windows.Input;
using Avalonia.Input;

namespace PCVerwaltung
{
    /// <summary>
    /// Statische Hilfsklasse für die Verwaltung von Tastenkürzeln und Befehlen.
    /// </summary>
    public static class Tastenkuerzel
    {
        /// <summary>
        /// Führt einen Befehl aus, wenn er existiert und ausführbar ist.
        /// </summary>
        /// <param name="datenkontext">Das Objekt, das den Befehl enthalten soll.</param>
        /// <param name="befehlsname">Der Name der Eigenschaft, die den Befehl darstellt.</param>
        /// <returns>True, wenn der Befehl gefunden und ausgeführt wurde, sonst False.</returns>
        public static bool BefehlAusfuehren(object? datenkontext, string befehlsname)
        {
            if (datenkontext == null)
            {
                return false;
            }

            PropertyInfo? propertyInfo = datenkontext.GetType().GetProperty(
                befehlsname,
                BindingFlags.Public | BindingFlags.Instance);

            if (propertyInfo == null)
            {
                return false;
            }

            object? commandObject = propertyInfo.GetValue(datenkontext);
            if (commandObject is ICommand command)
            {
                if (command.CanExecute(null))
                {
                    command.Execute(null);
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Prüft, ob ein Befehl für den angegebenen Namen existiert.
        /// </summary>
        /// <param name="datenkontext">Das Objekt, das den Befehl enthalten soll.</param>
        /// <param name="befehlsname">Der Name der Eigenschaft.</param>
        /// <returns>True, wenn die Eigenschaft existiert und einen Befehl darstellt, sonst False.</returns>
        public static bool HatBefehl(object? datenkontext, string befehlsname)
        {
            if (datenkontext == null)
            {
                return false;
            }

            PropertyInfo? propertyInfo = datenkontext.GetType().GetProperty(
                befehlsname,
                BindingFlags.Public | BindingFlags.Instance);

            if (propertyInfo == null)
            {
                return false;
            }

            object? commandObject = propertyInfo.GetValue(datenkontext);
            return commandObject is ICommand;
        }

        /// <summary>
        /// Prüft, ob Eingaben vorhanden sind, die sich von den Standardwerten unterscheiden.
        /// </summary>
        /// <param name="datenkontext">Das Objekt, das die Eingaben enthalten soll.</param>
        /// <returns>True, wenn Eingaben vorhanden sind, sonst False.</returns>
        public static bool HatEingaben(object? datenkontext)
        {
            if (datenkontext == null)
            {
                return true;
            }

            Type type = datenkontext.GetType();
            object? defaultInstance = null;

            try
            {
                defaultInstance = Activator.CreateInstance(type);
            }
            catch
            {
                return true;
            }

            var properties = type.GetProperties(BindingFlags.Public | BindingFlags.Instance);
            foreach (var property in properties)
            {
                if (property.CanRead && property.CanWrite)
                {
                    Type propertyType = property.PropertyType;
                    if (IstUnterstuetzterTyp(propertyType))
                    {
                        object? currentValue = property.GetValue(datenkontext);
                        object? defaultValue = property.GetValue(defaultInstance);

                        if (!Equals(currentValue, defaultValue))
                        {
                            // Sonderfall: String null ist gleich leerer String
                            if (propertyType == typeof(string) && currentValue == null && defaultValue is string defaultStr && defaultStr == "")
                            {
                                continue;
                            }
                            return true;
                        }
                    }
                }
            }

            return false;
        }

        private static bool IstUnterstuetzterTyp(Type type)
        {
            if (type.IsEnum)
            {
                return true;
            }

            if (type == typeof(string) ||
                type == typeof(bool) ||
                type == typeof(int) ||
                type == typeof(decimal) ||
                type == typeof(double) ||
                type == typeof(DateTime))
            {
                return true;
            }

            // Nullable-Typen prüfen
            if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Nullable<>))
            {
                Type unterTyp = Nullable.GetUnderlyingType(type);
                return unterTyp == typeof(string) ||
                       unterTyp == typeof(bool) ||
                       unterTyp == typeof(int) ||
                       unterTyp == typeof(decimal) ||
                       unterTyp == typeof(double) ||
                       unterTyp == typeof(DateTime);
            }

            return false;
        }

        /// <summary>
        /// Prüft, ob es sich um eine Befehlstaste handelt.
        /// </summary>
        /// <param name="modifier">Die Tastenmodifikatoren.</param>
        /// <returns>True, wenn Control oder Meta gedrückt ist, sonst False.</returns>
        public static bool IstBefehlstaste(KeyModifiers modifier)
        {
            return (modifier & (KeyModifiers.Control | KeyModifiers.Meta)) != 0;
        }
    }
}

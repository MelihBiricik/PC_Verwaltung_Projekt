using System;
using System.Collections.ObjectModel;

namespace PCVerwaltung
{
    /// <summary>
    /// Stellt statische Hilfsmethoden für die Arbeit mit Listen bereit.
    /// </summary>
    public static class Listenhelfer
    {
        /// <summary>
        /// Ersetzt ein Element in einer ObservableCollection.
        /// </summary>
        /// <typeparam name="T">Der Typ der Elemente in der Auflistung.</typeparam>
        /// <param name="sammlung">Die ObservableCollection, in der ersetzt werden soll.</param>
        /// <param name="alt">Das zu ersetzende Element.</param>
        /// <param name="neu">Das neue Element.</param>
        /// <exception cref="ArgumentException">Wird ausgelöst, wenn das alte Element nicht in der Liste gefunden wird.</exception>
        public static void Ersetzen<T>(ObservableCollection<T> sammlung, T alt, T neu)
        {
            int index = sammlung.IndexOf(alt);
            if (index == -1)
            {
                throw new ArgumentException("Der zu ersetzende Eintrag ist nicht in der Liste.");
            }
            else
            {
                sammlung[index] = neu;
            }
        }
    }
}

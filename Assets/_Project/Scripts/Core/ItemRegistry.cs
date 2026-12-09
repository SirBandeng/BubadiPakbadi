using System.Collections.Generic;
using HorrorSchool.Exceptions;

namespace HorrorSchool.Core
{
    public class ItemRegistry<T> where T : notnull
    {
        private readonly HashSet<T> collectedItems = new HashSet<T>();

        public int Count => collectedItems.Count;
        public IReadOnlyCollection<T> Items => collectedItems;

        public bool Register(T item)
        {
            if (item == null) return false;
            return collectedItems.Add(item);
        }

        public bool Contains(T item)
        {
            if (item == null) return false;
            return collectedItems.Contains(item);
        }

        public bool Remove(T item)
        {
            if (item == null) return false;
            return collectedItems.Remove(item);
        }

        public void ValidateRequiredItems(IEnumerable<T> requiredItems)
        {
            foreach (T req in requiredItems)
            {
                if (!collectedItems.Contains(req))
                {
                    throw new MissingKeyItemException(req.ToString());
                }
            }
        }

        public void Clear()
        {
            collectedItems.Clear();
        }
    }
}
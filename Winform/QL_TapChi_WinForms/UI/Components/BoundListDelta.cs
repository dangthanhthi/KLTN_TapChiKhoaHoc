using System.ComponentModel;

namespace QL_TapChi_WinForms.UI.Components;

internal static class BoundListDelta
{
    internal static void Apply<T, TKey>(BindingList<T> list, IReadOnlyList<T> desired, Func<T, TKey> key) where TKey : notnull
    {
        var wanted = desired.Select(key).ToHashSet();
        if (wanted.Count != desired.Count) throw new InvalidOperationException("Duplicate bound identity");
        for (int i = list.Count - 1; i >= 0; i--) if (!wanted.Contains(key(list[i]))) list.RemoveAt(i);
        for (int i = 0; i < desired.Count; i++)
        {
            T item = desired[i]; TKey id = key(item);
            int old = -1;
            for (int j = i; j < list.Count; j++) if (EqualityComparer<TKey>.Default.Equals(key(list[j]), id)) { old = j; break; }
            if (old < 0) list.Insert(i, item);
            else
            {
                if (old != i) { T moving = list[old]; list.RemoveAt(old); list.Insert(i, moving); }
                if (!EqualityComparer<T>.Default.Equals(list[i], item)) list[i] = item;
            }
        }
    }
}

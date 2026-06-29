using System;
using System.Collections.Generic;
using System.Reflection;
using System.Windows.Controls;
using System.Windows.Threading;

public sealed class ViewCache
{
    private readonly int _capacity;

    private sealed class Entry
    {
        public UserControl View;
        public LinkedListNode<string> Node;
        public Action<UserControl> OnEvict; // tùy chọn
        public Entry(UserControl view, LinkedListNode<string> node, Action<UserControl> onEvict)
        {
            View = view;
            Node = node;
            OnEvict = onEvict;
        }
    }

    private readonly Dictionary<string, Entry> _map = new Dictionary<string, Entry>();
    private readonly LinkedList<string> _lru = new LinkedList<string>(); // đầu = mới dùng nhất

    public ViewCache(int capacity = 3)
    {
        _capacity = Math.Max(1, capacity);
    }

    public UserControl GetOrCreate(string key, Func<UserControl> factory, Action<UserControl> onEvict = null)
    {
        Entry hit;
        if (_map.TryGetValue(key, out hit))
        {
            _lru.Remove(hit.Node);
            _lru.AddFirst(hit.Node);
            return hit.View;
        }

        var view = factory();
        var node = new LinkedListNode<string>(key);
        _lru.AddFirst(node);
        _map[key] = new Entry(view, node, onEvict);

        if (_map.Count > _capacity)
            EvictOldest();

        return view;
    }

    /// <summary>
    /// Gọi khi rời màn nhưng vẫn giữ trong cache (không dispose): dừng timer, gọi Deactivate nếu có.
    /// </summary>
    public static void BestEffortDeactivate(UserControl view)
    {
        try
        {
            // 1) Gọi Deactivate() nếu có (trên View & DataContext)
            InvokeIfExists(view, "Deactivate");
            if (view.DataContext != null) InvokeIfExists(view.DataContext, "Deactivate");

            // 2) Dừng DispatcherTimer trong View & DataContext
            StopDispatcherTimers(view);
            if (view.DataContext != null) StopDispatcherTimers(view.DataContext);
        }
        catch { }
    }

    private void EvictOldest()
    {
        var lastNode = _lru.Last;
        if (lastNode == null) return;

        var lastKey = lastNode.Value;
        var entry = _map[lastKey];

        try { if (entry.OnEvict != null) entry.OnEvict(entry.View); } catch { }

        // Dọn triệt để khi bị loại
        TryBestEffortCleanup(entry.View);

        _lru.RemoveLast();
        _map.Remove(lastKey);
    }

    /// <summary>
    /// Dọn dẹp khi bị loại khỏi cache: Dispose/Cleanup/Stop/Shutdown + dừng DispatcherTimer (View & DataContext) + Dispose DataContext.
    /// </summary>
    private static void TryBestEffortCleanup(UserControl view)
    {
        try
        {
            // View: gọi Cleanup/Close/Stop/Shutdown nếu có
            InvokeIfExists(view, "Cleanup");
            InvokeIfExists(view, "Close");
            InvokeIfExists(view, "Stop");
            InvokeIfExists(view, "Shutdown");

            // DataContext: gọi Cleanup/Close/Stop/Shutdown nếu có
            if (view.DataContext != null)
            {
                InvokeIfExists(view.DataContext, "Cleanup");
                InvokeIfExists(view.DataContext, "Close");
                InvokeIfExists(view.DataContext, "Stop");
                InvokeIfExists(view.DataContext, "Shutdown");
            }

            // Dừng tất cả DispatcherTimer ở cả View & DataContext
            StopDispatcherTimers(view);
            if (view.DataContext != null) StopDispatcherTimers(view.DataContext);

            // Dispose View & DataContext nếu có
            var dv = view as IDisposable;
            if (dv != null) dv.Dispose();

            var dc = view.DataContext as IDisposable;
            if (dc != null) dc.Dispose();
        }
        catch { }
    }

    private static void InvokeIfExists(object target, string methodName)
    {
        var mi = target.GetType().GetMethod(
            methodName,
            BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic,
            null,
            Type.EmptyTypes,
            null
        );
        if (mi != null) mi.Invoke(target, null);
    }

    private static void StopDispatcherTimers(object target)
    {
        var fields = target.GetType().GetFields(BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
        for (int i = 0; i < fields.Length; i++)
        {
            var f = fields[i];

            if (typeof(DispatcherTimer).IsAssignableFrom(f.FieldType))
            {
                var timer = f.GetValue(target) as DispatcherTimer;
                if (timer != null) timer.Stop();
                continue;
            }

            if (typeof(System.Collections.IEnumerable).IsAssignableFrom(f.FieldType)
                && f.FieldType != typeof(string))
            {
                var enumerable = f.GetValue(target) as System.Collections.IEnumerable;
                if (enumerable == null) continue;

                foreach (var item in enumerable)
                {
                    var t = item as DispatcherTimer;
                    if (t != null) t.Stop();
                }
            }
        }
    }
}

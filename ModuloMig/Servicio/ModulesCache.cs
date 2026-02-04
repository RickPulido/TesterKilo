using System;
using System.Data;
using System.Threading.Tasks;
using ModuloMig.Servicio;


namespace ModuloMig.Servicio
{
    /// <summary>
    /// Cache para módulos precargados.
    /// </summary>
    public static class ModulesCache
    {
        private static DataTable _cache;
        private static readonly object _lock = new object();
        private static TaskCompletionSource<bool> _loadTcs;

        public static DataTable Modules
        {
            get
            {
                lock (_lock)
                {
                    return _cache;
                }
            }
            set
            {
                lock (_lock)
                {
                    _cache = value;
                    _loadTcs?.TrySetResult(true);
                }
            }
        }

        public static bool TryGetModules(out DataTable dt)
        {
            lock (_lock)
            {
                dt = _cache;
                return dt != null;
            }
        }

        public static void Clear()
        {
            lock (_lock)
            {
                _cache = null;
            }
        }

        public static async Task WaitForLoad()
        {
            TaskCompletionSource<bool> tcs;
            lock (_lock)
            {
                if (_cache != null)
                    return;

                if (_loadTcs == null)
                    _loadTcs = new TaskCompletionSource<bool>();
                
                tcs = _loadTcs;
            }

            await tcs.Task;
        }
    }
}

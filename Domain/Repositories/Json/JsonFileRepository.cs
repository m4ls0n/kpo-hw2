using System.Text.Json;

namespace FinancePatternsApp.Domain.Repositories
{
    /// <summary>
    /// файловая JSON-реализация репозитория, хранит массив объектов в одном файле
    /// </summary>
    public class JsonFileRepository<T> : IRepository<T> where T: class
    {
        private readonly string _file;
        private readonly Func<T, Guid> _id;
        private readonly JsonSerializerOptions _opts = new() { WriteIndented = true };

        /// <summary>конструктор</summary>
        public JsonFileRepository(string file, Func<T, Guid> id)
        {
            _file = file;
            _id = id;
            Ensure();
        }

        private void Ensure()
        {
            var d = Path.GetDirectoryName(_file);
            if (!string.IsNullOrEmpty(d) && !Directory.Exists(d))
            {
                Directory.CreateDirectory(d);
            }
            if (!File.Exists(_file))
            {
                File.WriteAllText(_file, "[]");
            }
        }

        private List<T> Load() => JsonSerializer.Deserialize<List<T>>(File.ReadAllText(_file)) ?? new();

        private void Save(List<T> items) => File.WriteAllText(_file, JsonSerializer.Serialize(items,_opts));

        public void Add(T e)
        {
            var items = Load();
            items.RemoveAll(x => _id(x) == _id(e));
            items.Add(e);
            Save(items);
        }

        public void Update(T e)
        {
            var items = Load();
            var id = _id(e);
            var idx = items.FindIndex(x => _id(x) == id);
            if (idx >= 0)
            {
                items[idx] = e;
            }
            Save(items);
        }

        public void Delete(Guid id)
        {
            var items = Load();
            items.RemoveAll(x => _id(x) == id);
            Save(items);
        }

        public T? GetById(Guid id) => Load().FirstOrDefault(x => _id(x) == id);

        public IReadOnlyList<T> GetAll() => Load();
    }
}
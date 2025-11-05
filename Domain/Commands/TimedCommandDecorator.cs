namespace FinancePatternsApp.Domain.Commands
{
    /// <summary>декоратор, измеряющий время выполнения команды</summary>
    public sealed class TimedCommandDecorator<T> : ICommand<T>
    {
        private readonly ICommand<T> _inner;
        private readonly Action<string, TimeSpan> _cb;
        public string Name => _inner.Name;

        /// <summary>конструктор</summary>
        public TimedCommandDecorator(ICommand<T> inner, Action<string, TimeSpan> cb)
        {
            _inner = inner;
            _cb = cb;
        }
        public T Execute()
        {
            var sw = System.Diagnostics.Stopwatch.StartNew();
            var r = _inner.Execute();
            sw.Stop();
            _cb(Name, sw.Elapsed);
            return r;
        }
    }
}

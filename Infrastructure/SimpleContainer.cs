using System.Collections.Concurrent;

namespace FinancePatternsApp.Infrastructure
{
    /// <summary>DI-контейнер для регистрации фабрик и получения сервисов</summary>
    public sealed class SimpleContainer
    {
        private readonly ConcurrentDictionary<Type, Func<SimpleContainer, object>> _factories = new();

        /// <summary>зарегистрировать фабрику для сервиса</summary>
        public void Register<TService>(Func<SimpleContainer, TService> factory) where TService: class => _factories[typeof(TService)] = c => factory(c)!;

        /// <summary>получить ранее зарегистрированный сервис</summary>
        public TService Get<TService>() where TService: class => (TService)_factories[typeof(TService)](this);
    }
}
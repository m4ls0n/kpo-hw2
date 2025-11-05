namespace FinancePatternsApp.Domain.Commands
{
    /// <summary>команда прикладного сценария</summary>
    public interface ICommand<out T>
    {
        /// <summary>выполнить команду</summary>
        T Execute();
        string Name { get; }
    }
}